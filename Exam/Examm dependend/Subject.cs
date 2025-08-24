using Exam.Question_depended;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Exam.Examm_dependend
{
    internal class Subject
    {

        public int subjectid { get; set; }

        public string? name { get; set; }


        public Exammm? exam { get; set; }


        public Subject(int idd, string name)
        {
            subjectid = idd;
            this.name = name;
        }

        public examtype examtype1 { get; set; }



        public void CreateExam(int time, int numOfQuestions, Question[] questions, examtype type)
        {
            examtype1 = type;

            switch (type)
            {
                case examtype.final:
                    exam = new final_exam(time, numOfQuestions, questions, type);
                    break;

                case examtype.Practical:
                    exam = new practical_exam(time, numOfQuestions, questions.OfType<MSQ>().ToArray(), type);
                    break;






            }

        }
    }
}

   

