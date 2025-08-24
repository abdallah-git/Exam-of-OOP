using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Question_depended
{
    internal class MSQ : Question

    {
        #region overriding
        public override bool CheckAnswer(int answerId)
        {

            if (rightanswer is  not  null)
            {
                return rightanswer.Answerid == answerId;
            }
            return false;

        } 

        public override void DisplayQuestion()
        {
            Console.WriteLine($"{Headofquestion}: {Bodyofquestion} ({mark} Marks)");

            if (arr == null) return;

            for (int i = 0; i < arr.Length; i++)
                Console.WriteLine($"{arr[i].Answerid}. {arr[i].Answertext}");
        }
    }
    #endregion 
}
