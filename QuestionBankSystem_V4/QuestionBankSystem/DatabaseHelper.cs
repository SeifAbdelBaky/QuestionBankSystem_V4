using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuestionBankSystem
{
    public static class DatabaseHelper
    {
        
        private const string ConnectionString =
            "Server=localhost\\SQLEXPRESS;Database=QuestionBankSystemDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static void TestConnection()
        {
            using SqlConnection connection = GetConnection();
            connection.Open();
        }

        public static bool RegisterUser(string username, string password, string role)
        {
            using SqlConnection connection = GetConnection();
            connection.Open();
            using SqlCommand command = new SqlCommand(
                "INSERT INTO Users (Username, PasswordText, Role) VALUES (@Username, @Password, @Role);", connection);
            command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
            command.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = password;
            command.Parameters.Add("@Role", SqlDbType.NVarChar, 20).Value = role;
            return command.ExecuteNonQuery() == 1;
        }

        public static User? Login(string username, string password)
        {
            using SqlConnection connection = GetConnection();
            connection.Open();
            using SqlCommand command = new SqlCommand(
                "SELECT UserID, Username, PasswordText, Role FROM Users WHERE Username=@Username AND PasswordText=@Password;", connection);
            command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
            command.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = password;
            using SqlDataReader reader = command.ExecuteReader();
            if (!reader.Read()) return null;
            return new User
            {
                UserID = reader.GetInt32(0),
                Username = reader.GetString(1),
                Password = reader.GetString(2),
                Role = reader.GetString(3)
            };
        }

        public static bool UsernameExists(string username)
        {
            using SqlConnection connection = GetConnection();
            connection.Open();
            using SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username=@Username;", connection);
            command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
            return Convert.ToInt32(command.ExecuteScalar()) > 0;
        }

        public static DataTable GetQuestions(string search = "", string subject = "", string difficulty = "")
        {
            DataTable table = new DataTable();
            using SqlConnection connection = GetConnection();
            using SqlCommand command = new SqlCommand(
                @"SELECT QuestionID, QuestionText, Subject, Difficulty, Option1, Option2, Option3, Option4, CorrectAnswer
                  FROM Questions
                  WHERE (@Search = '' OR QuestionText LIKE @SearchPattern)
                    AND (@Subject = '' OR Subject = @Subject)
                    AND (@Difficulty = '' OR Difficulty = @Difficulty)
                  ORDER BY QuestionID DESC;", connection);
            command.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;
            command.Parameters.Add("@SearchPattern", SqlDbType.NVarChar, 202).Value = "%" + search + "%";
            command.Parameters.Add("@Subject", SqlDbType.NVarChar, 80).Value = subject;
            command.Parameters.Add("@Difficulty", SqlDbType.NVarChar, 20).Value = difficulty;
            using SqlDataAdapter adapter = new SqlDataAdapter(command);
            adapter.Fill(table);
            return table;
        }

        public static DataSet GetQuestionsDataSet(string search = "", string subject = "", string difficulty = "")
        {
            DataSet dataSet = new DataSet();
            using SqlConnection connection = GetConnection();
            using SqlCommand command = new SqlCommand(
                @"SELECT QuestionID, QuestionText, Subject, Difficulty, Option1, Option2, Option3, Option4, CorrectAnswer
                  FROM Questions
                  WHERE (@Search = '' OR QuestionText LIKE @SearchPattern)
                    AND (@Subject = '' OR Subject = @Subject)
                    AND (@Difficulty = '' OR Difficulty = @Difficulty)
                  ORDER BY QuestionID DESC;", connection);
            command.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;
            command.Parameters.Add("@SearchPattern", SqlDbType.NVarChar, 202).Value = "%" + search + "%";
            command.Parameters.Add("@Subject", SqlDbType.NVarChar, 80).Value = subject;
            command.Parameters.Add("@Difficulty", SqlDbType.NVarChar, 20).Value = difficulty;
            using SqlDataAdapter adapter = new SqlDataAdapter(command);
            adapter.Fill(dataSet, "Questions");
            return dataSet;
        }

        public static DataTable GetQuestionsForQuiz(string subject, string difficulty)
        {
            DataTable table = new DataTable();
            using SqlConnection connection = GetConnection();
            using SqlCommand command = new SqlCommand(
                @"SELECT QuestionID, QuestionText, Subject, Difficulty, Option1, Option2, Option3, Option4, CorrectAnswer
                  FROM Questions WHERE Subject=@Subject AND Difficulty=@Difficulty ORDER BY NEWID();", connection);
            command.Parameters.Add("@Subject", SqlDbType.NVarChar, 80).Value = subject;
            command.Parameters.Add("@Difficulty", SqlDbType.NVarChar, 20).Value = difficulty;
            using SqlDataAdapter adapter = new SqlDataAdapter(command);
            adapter.Fill(table);
            return table;
        }

        public static bool SaveQuestion(Question question)
        {
            using SqlConnection connection = GetConnection();
            connection.Open();
            using SqlCommand command = new SqlCommand(
                @"INSERT INTO Questions (QuestionText, Subject, Difficulty, Option1, Option2, Option3, Option4, CorrectAnswer)
                  VALUES (@Text,@Subject,@Difficulty,@O1,@O2,@O3,@O4,@Correct);", connection);
            AddQuestionParameters(command, question);
            return command.ExecuteNonQuery() == 1;
        }

        public static bool UpdateQuestion(Question question)
        {
            using SqlConnection connection = GetConnection();
            connection.Open();
            using SqlCommand command = new SqlCommand(
                @"UPDATE Questions SET QuestionText=@Text, Subject=@Subject, Difficulty=@Difficulty,
                  Option1=@O1, Option2=@O2, Option3=@O3, Option4=@O4, CorrectAnswer=@Correct
                  WHERE QuestionID=@ID;", connection);
            AddQuestionParameters(command, question);
            command.Parameters.Add("@ID", SqlDbType.Int).Value = question.QuestionID;
            return command.ExecuteNonQuery() == 1;
        }

        public static bool DeleteQuestion(int questionId)
        {
            using SqlConnection connection = GetConnection();
            connection.Open();
            using SqlCommand command = new SqlCommand("DELETE FROM Questions WHERE QuestionID=@ID;", connection);
            command.Parameters.Add("@ID", SqlDbType.Int).Value = questionId;
            return command.ExecuteNonQuery() == 1;
        }

        private static void AddQuestionParameters(SqlCommand command, Question q)
        {
            command.Parameters.Add("@Text", SqlDbType.NVarChar, 500).Value = q.QuestionText;
            command.Parameters.Add("@Subject", SqlDbType.NVarChar, 80).Value = q.Subject;
            command.Parameters.Add("@Difficulty", SqlDbType.NVarChar, 20).Value = q.Difficulty;
            command.Parameters.Add("@O1", SqlDbType.NVarChar, 250).Value = q.Option1;
            command.Parameters.Add("@O2", SqlDbType.NVarChar, 250).Value = q.Option2;
            command.Parameters.Add("@O3", SqlDbType.NVarChar, 250).Value = q.Option3;
            command.Parameters.Add("@O4", SqlDbType.NVarChar, 250).Value = q.Option4;
            command.Parameters.Add("@Correct", SqlDbType.NVarChar, 20).Value = q.CorrectAnswer;
        }

        public static int SaveQuizAttempt(int userId, int score, int total, DataTable questions, DataTable answers)
        {
            using SqlConnection connection = GetConnection();
            connection.Open();
            using SqlTransaction transaction = connection.BeginTransaction();
            try
            {
                int attemptId;
                using (SqlCommand command = new SqlCommand(
                    @"INSERT INTO QuizAttempts(UserID, Score, TotalQuestions, AttemptDate)
                      VALUES(@UserID,@Score,@Total,SYSDATETIME()); SELECT CAST(SCOPE_IDENTITY() AS INT);", connection, transaction))
                {
                    command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                    command.Parameters.Add("@Score", SqlDbType.Int).Value = score;
                    command.Parameters.Add("@Total", SqlDbType.Int).Value = total;
                    attemptId = Convert.ToInt32(command.ExecuteScalar());
                }

                foreach (DataRow answer in answers.Rows)
                {
                    using SqlCommand command = new SqlCommand(
                        @"INSERT INTO QuizAnswers(AttemptID, QuestionID, SelectedAnswer, IsCorrect)
                          VALUES(@AttemptID,@QuestionID,@Selected,@Correct);", connection, transaction);
                    command.Parameters.Add("@AttemptID", SqlDbType.Int).Value = attemptId;
                    command.Parameters.Add("@QuestionID", SqlDbType.Int).Value = Convert.ToInt32(answer["QuestionID"]);
                    command.Parameters.Add("@Selected", SqlDbType.NVarChar, 20).Value = Convert.ToString(answer["SelectedAnswer"]) ?? "";
                    command.Parameters.Add("@Correct", SqlDbType.Bit).Value = Convert.ToBoolean(answer["IsCorrect"]);
                    command.ExecuteNonQuery();
                }
                transaction.Commit();
                return attemptId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public static DataTable GetStatistics()
        {
            DataTable table = new DataTable();
            using SqlConnection connection = GetConnection();
            using SqlCommand command = new SqlCommand(
                @"SELECT Subject, Difficulty, COUNT(*) AS QuestionCount
                  FROM Questions GROUP BY Subject, Difficulty ORDER BY Subject, Difficulty;", connection);
            using SqlDataAdapter adapter = new SqlDataAdapter(command);
            adapter.Fill(table);
            return table;
        }

        public static int GetQuestionCount()
        {
            using SqlConnection connection = GetConnection();
            connection.Open();
            using SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM Questions;", connection);
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public static DataTable GetQuizHistory(int userId)
        {
            DataTable table = new DataTable();
            using SqlConnection connection = GetConnection();
            using SqlCommand command = new SqlCommand(
                @"SELECT AttemptID, Score, TotalQuestions, AttemptDate
                  FROM QuizAttempts WHERE UserID=@UserID ORDER BY AttemptDate DESC;", connection);
            command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
            using SqlDataAdapter adapter = new SqlDataAdapter(command);
            adapter.Fill(table);
            return table;
        }
    }
}
