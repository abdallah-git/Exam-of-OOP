using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Question_depended
{
    internal class Answer :  ICloneable  ,  IComparable<Answer> 
    {

        #region property 
        public string? Answertext { get; set; } 

        public int Answerid { get; set; }

        public Answer ( string x , int y )
        {
            Answerid = y;
            Answertext = x; 
        }

        public object Clone()
        {
            return new Answer(Answertext, Answerid); 


        }

        public int CompareTo(Answer? other)
        {
            if (Answerid == this.Answerid && Answertext == this.Answertext)
                return 1;
            else
                return -1; 
            
               
                
        }






        #endregion






    }
}
