namespace PersonalDetails
{
    class Program
    {
        public static void Main(string[] args)
        {
            string name = "Nishu Gurung";
            string address = "Pokhara, Deep";
            long contact_num = 9703605057L;
            string email = "Nishu.Gurung@icp.edu.np";
            string college = "Informatics College Pokhara";
            string course = "Bsc(Hons)Computing";
            int year_of_study = 3;

            Console.WriteLine("========== Personal Details ==========");
            Console.WriteLine($"Name          : {name}");
            Console.WriteLine($"Address       : {address}");
            Console.WriteLine($"Contact Number: {contact_num}");
            Console.WriteLine($"Email         : {email}");
            Console.WriteLine($"College       : {college}");
            Console.WriteLine($"Course        : {course}");
            Console.WriteLine($"Year of Study : {year_of_study}");

            MotivationalQuote quote = new MotivationalQuote("Dream big and work hard.");
            quote.PrintQuote();
        }
    }
}
