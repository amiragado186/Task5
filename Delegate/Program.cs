using System.Reflection.Metadata;

namespace Delegate
{
    internal class Program
    {
        public enum Level
        {
            easy,
            medium,
            hard
        }
        class BaseClass
        {


            public BaseClass(string header, int marks, Level level)
            {
                Header = header;
                Marks = marks;
                Level = level;
            }

            public string Header { get; set; }
            public int Marks { get; set; }
            public Level Level { get; set; }

            public virtual void Display()
            {

            }
            public virtual bool CheckAnswer() { return false; }
           
        }
        class TrueFalseQuestion : BaseClass
        {
            public TrueFalseQuestion(string header, int marks, Level level, bool correctAns) : base(header, marks, level)
            {
                CorrectAns = correctAns;
            }



            public bool CorrectAns { get; set; }

            public override void Display()
            {
                Console.WriteLine($"{Header} - (True/false) - Marks:{Marks} ");
                Console.Write("Your Answer : ");

            }
            public override bool CheckAnswer()
            {
                bool InputAns = Convert.ToBoolean(Console.ReadLine());
                if (InputAns == CorrectAns) { return true; }
                return false;
            }

        }
        class ChooseOneQuestion : BaseClass
        {
            public ChooseOneQuestion(string header, int marks, Level level, List<string> fourChoices, int correctAns) : base(header, marks, level)
            {
                FourChoices = fourChoices;
                CorrectAns = correctAns;
            }

            List<string> FourChoices = new List<string>();
            public int CorrectAns { get; set; }
            public override void Display() { 
            Console.WriteLine($"{Header}  -  (Choose One) - Marks: {Marks}");
                for (int i = 0; i < FourChoices.Count; i++)
                {
                    Console.WriteLine($"{i + 1}- {FourChoices[i]} .");
                }
                Console.WriteLine("Enter you Answer: ");
            }
            public override bool CheckAnswer()
            {
                int Answer=Convert.ToInt32(Console.ReadLine());
                if (Answer == CorrectAns) { return true; }
                return false;
            }
        }
        class MultipleChoiceQuestion : BaseClass
        {
            public MultipleChoiceQuestion(string header, int marks, Level level, List<string> fourChoices, string correctAns) : base(header, marks, level)
            {
                FourChoices = fourChoices;
                CorrectAns = correctAns;
            }
            List<string> FourChoices = new List<string>();
            public string CorrectAns { get; set; }
            public override void Display()
            {
                Console.WriteLine($"{Header}  -  (Multiple Choice) - Marks: {Marks}");
                for (int i = 0; i < FourChoices.Count; i++)
                {
                    Console.WriteLine($"{i + 1}- {FourChoices[i]} .");
                }
                Console.WriteLine("Enter you Answer: ");
            }
            public override bool CheckAnswer()
            {
                string Answer = Console.ReadLine();
                if (Answer == CorrectAns) { return true; }
                return false;
            }
        }
        class Doctor
        {
            public void DoctorMode(List<BaseClass> list)
            {
                Console.Write("How many questions do you want to add?");
                int NumOfQ = Convert.ToInt32(Console.ReadLine());

                for (int i = 1; i <= NumOfQ; i++)
                {
                    Console.WriteLine($"Adding question {i}:");
                    Console.WriteLine("Select question type: 1- True/false, 2- Choose one, 3- Multiple Choice ");
                    int C = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter Question level (Easy, Medium, Hard)");
                    string inputL = Console.ReadLine();
                    Level level = Enum.Parse<Level>(inputL);
                    Console.Write("Enter Question Header : ");
                    string inputH = Console.ReadLine();
                    Console.Write("Enter Question Marks : ");
                    int inputM = Convert.ToInt32(Console.ReadLine());
                    if (C == 1)
                    {
                        Console.Write("Enter correct answer: ");
                        bool inputCorrect = Convert.ToBoolean(Console.ReadLine());
                        var a = new TrueFalseQuestion(inputH, inputM, level, inputCorrect);
                        list.Add(a);
                    }
                    else if (C == 2)
                    {
                        Console.WriteLine("Enter four Choices: ");
                        List<string> OneChoiceChoices = new List<string>();
                        for (int j = 0; j < 4; j++)
                        {
                            Console.Write($"Choice {j + 1}: ");
                            string s1 = Console.ReadLine();
                            OneChoiceChoices.Add(s1);
                        }
                        Console.Write("Enter correct answer: ");
                        int inputChoice = Convert.ToInt32(Console.ReadLine());
                        var b = new ChooseOneQuestion(inputH, inputM, level, OneChoiceChoices, inputChoice);
                        list.Add(b);
                    }
                    else if (C == 3)
                    {
                        Console.WriteLine("Enter four Choices: ");
                        List<string> OneChoiceChoices = new List<string>();
                        for (int j = 0; j < 4; j++)
                        {
                            Console.Write($"Choice {j + 1}: ");
                            string s1 = Console.ReadLine();
                            OneChoiceChoices.Add(s1);
                        }
                        Console.Write("Enter correct answer: ");
                        string inputChoices = Console.ReadLine();
                        var b = new MultipleChoiceQuestion(inputH, inputM, level, OneChoiceChoices, inputChoices);
                        list.Add(b);
                    }



                }

            }
        }
        class Student
        {
            public void StudentMode(List<BaseClass> list)
            {
                int marks = 0;
                Console.Write("Choose Exam Type :1- Practical Exam, 2- Final Exam : ");
                int ExamType = Convert.ToInt32(Console.ReadLine());
                Console.Write("Enter Question level (Easy, Medium, Hard)");
                string inputL = Console.ReadLine();
                Level level = Enum.Parse<Level>(inputL);
                int length = list.Count();
                if (ExamType == 1) length /= 2;
                Console.WriteLine("\n\n---------Start Exam-----------\n\n");
                for (int i = 0; i < length; i++)
                {
                    if (list[i].Level == level)
                    {
                        list[i].Display();
                        bool a = list[i].CheckAnswer();
                        if (a) marks += list[i].Marks;
                    }
                }
                Console.WriteLine($"\n\n Your Result {marks}\n\n");





            }
        }

            static void Main(string[] args)
            {
                int Choice;
                List<BaseClass> list = new List<BaseClass>();
                Doctor d = new Doctor();
                Student s = new Student();
                do
                {
                    Console.WriteLine("Main Menu:");
                    Console.WriteLine("1. Doctor Mode");
                    Console.WriteLine("2. Student Mode");
                    Console.WriteLine("3. Exit");
                    Console.Write("Choose: ");
                    Choice = Convert.ToInt32(Console.ReadLine());
                    switch (Choice)
                    {
                        case 1:
                            d.DoctorMode(list);
                            break;

                        case 2:
                            s.StudentMode(list);
                            break;
                    }
                } while (Choice != 3);
            }
        
    }
}
