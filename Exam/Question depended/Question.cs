using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Question_depended
{
    internal abstract class Question
    {
        #region property 
        public string? Headofquestion { get; set; } 

        public string? Bodyofquestion { get; set; }

        public int mark { get; set; } 


        public Answer[] ? arr { get; set; } 


        public Answer ?  rightanswer { get; set; }

        #endregion


        #region methods 

        public abstract void DisplayQuestion();


        public abstract bool CheckAnswer(int answerId);

        #endregion 






    }
}
