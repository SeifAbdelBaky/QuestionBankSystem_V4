namespace QuestionBankSystem
{
    public class Question
    {
        public int QuestionID { get; set; }
        public string QuestionText { get; set; } = "";
        public string Subject { get; set; } = "";
        public string Difficulty { get; set; } = "";
        public string Option1 { get; set; } = "";
        public string Option2 { get; set; } = "";
        public string Option3 { get; set; } = "";
        public string Option4 { get; set; } = "";
        public string CorrectAnswer { get; set; } = "";
    }
}
