using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Question_depended
{
    internal class Trueadfalse : Question
    {
        #region ovverriding
        public override bool CheckAnswer(int answerId)
        {
            if (rightanswer != null)
            {
                return rightanswer.Answerid == answerId;
            }
            return false;
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"{Headofquestion}: {Bodyofquestion} ({mark} Marks)");

            if (arr != null)
            {
                foreach (var ans in arr)
                {
                    Console.WriteLine($"{ans.Answerid}. {ans.Answertext}");
                }

            }
        }
        #endregion
    }
}

