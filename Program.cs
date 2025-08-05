namespace Exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Select Exam Type and Enter Exam Info
            Console.WriteLine("Select Exam Type:");
            Console.WriteLine("1. Final Exam");
            Console.WriteLine("2. Practical Exam");
            int examType;
            while (true)
            {
                Console.Write("Enter choice (1 or 2): ");
                if (int.TryParse(Console.ReadLine(), out examType) && (examType == 1 || examType == 2))
                    break;
                Console.WriteLine("Invalid input. Please enter 1 or 2.");
            }

            int time;
            while (true)
            {
                Console.Write("Enter exam time in minutes (30-180): ");
                if (int.TryParse(Console.ReadLine(), out time) && time >= 30 && time <= 180)
                    break;
                Console.WriteLine("Invalid time. Please enter a value between 30 and 180.");
            }

            int numQuestions;
            while (true)
            {
                Console.Write("Enter number of questions: ");
                if (int.TryParse(Console.ReadLine(), out numQuestions) && numQuestions > 0)
                    break;
                Console.WriteLine("Invalid number. Please enter a positive integer.");
            }

            // Fixing CS0029: Correctly initialize the Exam object based on the examType
            Exam exam;
            if (examType == 1)
            {
                exam = new FinalExam(time, numQuestions);
            }
            else
            {
                exam = new PracticalExam(time, numQuestions);
            }

            // 2. Enter Questions
            for (int i = 0; i < numQuestions; i++)
            {
                Console.WriteLine($"\nQuestion {i + 1}:");
                Console.WriteLine("Select Question Type:");
                Console.WriteLine("1. MCQ");
                Console.WriteLine("2. True/False");
                int qType;
                while (true)
                {
                    Console.Write("Enter choice (1 or 2): ");
                    if (int.TryParse(Console.ReadLine(), out qType) && (qType == 1 || qType == 2))
                        break;
                    Console.WriteLine("Invalid input. Please enter 1 or 2.");
                }

                Console.Write("Enter question body: ");
                string? body = Console.ReadLine();

                int mark;
                while (true)
                {
                    Console.Write("Enter mark for this question: ");
                    if (int.TryParse(Console.ReadLine(), out mark) && mark > 0)
                        break;
                    Console.WriteLine("Invalid mark. Please enter a positive integer.");
                }

                Question ? question = null;
                if (qType == 2) // True/False
                {
                    var answers = new Answer[]
                    {
                            new Answer(1, "True"),
                            new Answer(2, "False")
                    };
                    Console.Write("Enter correct answer (True/False): ");
                    string ? correct = Console.ReadLine();
                    Answer rightAnswer = correct.Equals("True", StringComparison.OrdinalIgnoreCase) ? answers[0] : answers[1];
                    question = new TrueFalseQuestion($"Q{i + 1}", body, mark, answers, rightAnswer);
                }
                else // MCQ
                {
                    int numChoices;
                    while (true)
                    {
                        Console.Write("Enter number of choices: ");
                        if (int.TryParse(Console.ReadLine(), out numChoices) && numChoices >= 2)
                            break;
                        Console.WriteLine("Invalid number. Please enter at least 2.");
                    }
                    var answers = new Answer[numChoices];
                    for (int c = 0; c < numChoices; c++)
                    {
                        Console.Write($"Enter text for choice {c + 1}: ");
                        answers[c] = new Answer(c + 1, Console.ReadLine());
                    }
                    int correctChoice;
                    while (true)
                    {
                        Console.Write("Enter the number of the correct choice: ");
                        if (int.TryParse(Console.ReadLine(), out correctChoice) && correctChoice >= 1 && correctChoice <= numChoices)
                            break;
                        Console.WriteLine("Invalid choice. Please enter a valid choice number.");
                    }
                    question = examType == 2
                        ? new PracticalExam($"Q{i + 1}", body, mark, answers, answers[correctChoice - 1])
                        : new MCQQuestion($"Q{i + 1}", body, mark, answers, answers[correctChoice - 1]);
                }

                exam.Questions.Add(question);
            }

            // 3. Confirmation Screen
            Console.Write("\nDo you want to start the exam? (y/n): ");
            string ? start = Console.ReadLine();
            if (start.Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("\nStarting Exam...");
                exam.ShowExam();
            }
            else
            {
                Console.WriteLine("Exam cancelled.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

