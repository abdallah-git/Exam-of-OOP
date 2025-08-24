using Exam.Examm_dependend;
using Exam.Question_depended;

namespace Exam
{
    internal class Program
    {


        static void Main(string[] args)
        {




            Console.Write("Enter Subject Id: ");
            int subjId = int.Parse(Console.ReadLine());

            Console.Write("Enter Subject Name: ");
            string subjName = Console.ReadLine(); 


            Subject subj = new Subject(subjId, subjName);


            Console.Write("Choose Exam Type [1 : Final, 2 : Practical]: ");
            int examTypeNum = int.Parse(Console.ReadLine());
            examtype chosenType = examTypeNum == 1 ? examtype.final : examtype.Practical;



            Console.Write("Enter number of questions: ");
            int numOfQuestions = int.Parse(Console.ReadLine());


            Question[] questions = new Question[numOfQuestions];






            for (int i = 0; i < numOfQuestions; i++)
            {
                Console.WriteLine($"\n--- Question {i + 1} ---");

                if (chosenType == examtype.final)
                {
                    Console.Write("Question Type [1=True/False, 2=MCQ]: ");
                    int qType = int.Parse(Console.ReadLine());

                    if (qType == 1)
                    {

                        Console.Write("Enter Question Body: ");
                        string body = Console.ReadLine();

                        Console.Write("Enter Mark: ");
                        int mark = int.Parse(Console.ReadLine());

                        var q = new Trueadfalse
                        {
                            Headofquestion = "True/False",
                            Bodyofquestion = body,
                            mark = mark,
                            arr = new Answer[]
                             {
                            new Answer("True", 1),
                            new Answer("False", 2)
                             }
                        };




                        Console.Write("Correct Answer (1=True, 2=False): ");
                        int correctId = int.Parse(Console.ReadLine());
                        q.rightanswer = q.arr[correctId - 1];

                        questions[i] = q;
                    }
                    else
                    {
                        // Create MCQ
                        Console.Write("Enter Question Body: ");
                        string body = Console.ReadLine();

                        Console.Write("Enter Mark: ");
                        int mark = int.Parse(Console.ReadLine());

                        var q = new MSQ
                        {
                            Headofquestion = "MCQ",
                            Bodyofquestion = body,
                            mark = mark,
                            arr = new Answer[4]
                        };

                        for (int j = 0; j < 4; j++)
                        {
                            Console.Write($"Choice {j + 1}: ");
                            q.arr[j] = new Answer(Console.ReadLine(), j + 1);
                        }

                        Console.Write("Correct Answer Id (1-4): ");
                        int correctId = int.Parse(Console.ReadLine());
                        q.rightanswer = q.arr[correctId - 1];

                        questions[i] = q;
                    }
                }
                else 
                {
                    Console.Write("Enter Question Body: ");
                    string body = Console.ReadLine();

                    Console.Write("Enter Mark: ");
                    int mark = int.Parse(Console.ReadLine());

                    var q = new Trueadfalse
                    {
                        Headofquestion = "True/False",
                        Bodyofquestion = body,
                        mark = mark,
                        arr = new Answer[]
                        {
                        new Answer("True", 1),
                        new Answer("False", 2)
                        }
                    };

                    Console.Write("Correct Answer (1=True, 2=False): ");
                    int correctId = int.Parse(Console.ReadLine());
                    q.rightanswer = q.arr[correctId - 1];

                    questions[i] = q;
                }
            }

            Exammm exam = chosenType == examtype.Practical
                ? new practical_exam(30, numOfQuestions, questions.OfType<Trueadfalse>().ToArray(), chosenType)
                : new final_exam(60, numOfQuestions, questions, chosenType);

       
            subj.examtype1 = chosenType;
            subj.exam = exam;

           
            Console.Write("\nStart exam? (y/n): ");
            if (Console.ReadLine().Trim().ToLower() == "y")
            {
                Console.Clear();
                subj.exam.ShowExam();
            }
            else
            {
                Console.WriteLine("Exam cancelled.");
            }












        }

    }


}
        
    

        
    

