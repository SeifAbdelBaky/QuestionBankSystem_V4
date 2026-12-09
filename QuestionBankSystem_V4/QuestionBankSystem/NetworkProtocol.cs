using System;
using System.Text;

namespace QuestionBankSystem
{
    // Line-based UTF-8 protocol used by the Question Bank TCP client and server.
    public static class NetworkProtocol
    {
        public static string Encode(string value)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(value ?? ""));
        }

        public static string Decode(string value)
        {
            return Encoding.UTF8.GetString(Convert.FromBase64String(value));
        }

        public static string CreateQuestionRequest(string subject, string difficulty)
        {
            return "GET|" + Encode(subject) + "|" + Encode(difficulty);
        }
    }
}
