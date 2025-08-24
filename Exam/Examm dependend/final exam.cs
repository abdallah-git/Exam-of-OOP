using Exam.Question_depended;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Examm_dependend
{
    internal class final_exam : Exammm
    {
        public final_exam(int time, int numOfQuestions, Question[] questions , examtype examtype ) : base(time, numOfQuestions, questions, examtype)
        {

        }

        
        
        

        public override void ShowExam()
        {
            bool parse; 
            int total = 0;
            int grade = 0; 
            foreach (Question q in Questions ) 
            {
                q.DisplayQuestion();
                Console.Write("Answer: ");
                parse = int.TryParse(Console.ReadLine(), out int ansswer); 

                if (q.CheckAnswer(ansswer))
                {
                    grade += q.mark;
                    total += q.mark;

                }

                if (Type ==  examtype.final && q.rightanswer != null)
                {
                    Console.WriteLine($"Correct Answer: {q.rightanswer.Answertext}");
                }

                

            Console.WriteLine($"Your Grade: {grade}/{total}");



        }



        }
    }
}
