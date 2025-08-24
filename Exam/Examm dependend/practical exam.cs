using Exam.Question_depended;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Examm_dependend
{
    internal class practical_exam : Exammm
    {

        #region ctor 
        public practical_exam(int time, int numOfQuestions, Question[] questions, examtype examtype) : base(time, numOfQuestions, questions, examtype)
      
        {


        }
        #endregion

        #region methods 
        public override void ShowExam()
        {
            bool parse;

            foreach (Question q in Questions)
            {
                q.DisplayQuestion();
                Console.Write("Answer: ");
                parse = int.TryParse(Console.ReadLine(), out int answer); // this to let user enter the answers 
            }


            if (Type == examtype.Practical) 
            {
                Console.WriteLine("\nCorrect Answers:");
                foreach (Question q in Questions)

                {

                    if (q.rightanswer is not null)
                        Console.WriteLine($"{q.Headofquestion} , the reight answer is   {q.rightanswer.Answertext}");
                }

            }
            #endregion 


            // this to show the right answer 





        }
    }
}
