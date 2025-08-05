using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    public class FinalExam : Exam
    {
        public FinalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions) { }

        public override void ShowExam()
        {
            int grade = 0;
            foreach (var q in Questions)
            {
                q.Show();
                Console.Write("Your Answer: ");
                var input = Console.ReadLine();
                if (input != null && input.Trim().Equals(q.RightAnswer.AnswerText, StringComparison.OrdinalIgnoreCase))
                {
                    grade += q.Mark;
                    Console.WriteLine($"Correct! You earned {q.Mark} marks for this question.");
                }
                else
                {
                    Console.WriteLine("Incorrect. You earned 0 marks for this question.");
                }
            }
            int totalMark = 0;
            foreach (var q in Questions)
                totalMark += q.Mark;
            Console.WriteLine($"\nYour Total Grade: {grade}/{totalMark}");
        }
    }
}
