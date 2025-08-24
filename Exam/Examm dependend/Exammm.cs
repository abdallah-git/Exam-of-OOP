using Exam.Question_depended;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Examm_dependend
{
    internal abstract  class Exammm
    {

        public int  timeofexam { get; set; } 

        public int numberofquestions { get; set; }

        public Question[] Questions { get; set; }

        public examtype Type { get; set; } 



        public abstract void ShowExam();




        public Exammm(int time, int numOfQuestions, Question[] ? questions , examtype type ) 
        {
            timeofexam = time;
            numberofquestions = numOfQuestions;
            Questions = questions;
            Type = type; 
            
        }












    }
}
