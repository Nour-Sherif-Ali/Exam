using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Exam
{

    public class PracticalExam : MCQQuestion
    {
        public PracticalExam(string header, string body, int mark, Answer[] answers, Answer rightAnswer)
            : base(header, body, mark, answers, rightAnswer) { }

        public override void Show()
        {
            base.Show();
            Console.WriteLine($"Right Answer: {RightAnswer.AnswerText}");
        }
    }
}
