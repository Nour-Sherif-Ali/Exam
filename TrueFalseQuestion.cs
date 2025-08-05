namespace Exam
{
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string header, string body, int mark, Answer[] answers, Answer rightAnswer)
            : base(header, body, mark, answers, rightAnswer) { }

        public override void Show()
        {
            Console.WriteLine(ToString());
            foreach (var ans in Answers)
                Console.WriteLine(ans);
        }
    }
}
