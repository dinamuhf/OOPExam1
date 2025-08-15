using System;
using System.Collections.Generic;

public abstract class Question
{
    public string Body { get; set; }
    public int Mark { get; set; }
    public Answer CorrectAnswer { get; set; }
    public List<Answer> Answers { get; set; } = new List<Answer>();

    public abstract void ShowQuestion();
}

public class MCQQuestion : Question
{
    public override void ShowQuestion()
    {
        Console.WriteLine(Body);
        foreach (var ans in Answers)
        {
            Console.WriteLine($"{ans.AnswerId}. {ans.AnswerText}");
        }
    }
}

public class TFQuestion : Question
{
    public override void ShowQuestion()
    {
        Console.WriteLine(Body);
        Console.WriteLine("1. True");
        Console.WriteLine("2. False");
    }
}

public class Answer
{
    public int AnswerId { get; set; }
    public string AnswerText { get; set; }
}

public abstract class Exam
{
    public int Time { get; set; }
    public List<Question> Questions { get; set; } = new List<Question>();

    public abstract void ShowExam();
}

public class PracticalExam : Exam
{
    public override void ShowExam()
    {
        Console.WriteLine("===== Practical Exam =====");
        foreach (var q in Questions)
        {
            q.ShowQuestion();
        }
    }
}

public class FinalExam : Exam
{
    public override void ShowExam()
    {
        Console.WriteLine("===== Final Exam =====");
        foreach (var q in Questions)
        {
            q.ShowQuestion();
            Console.WriteLine($"Correct Answer: {q.CorrectAnswer.AnswerText}");
        }
    }
}

class Program
{
    static void Main()
    {

        Console.WriteLine("Please Enter the type of Exam (1 for Practical | 2 for Final)");
        int examType = int.Parse(Console.ReadLine());


        Console.WriteLine("Please Enter the Time For Exam From (30 min to 180 min)");
        int time = int.Parse(Console.ReadLine());


        Console.WriteLine("Please Enter the Type of Question (1 for MCQ | 2 For True | False)");
        int questionType = int.Parse(Console.ReadLine());


        Console.WriteLine("Please Enter the Number of questions for this type");
        int numQuestions = int.Parse(Console.ReadLine());


        Exam exam;
        if (examType == 1)
            exam = new PracticalExam();
        else
            exam = new FinalExam();

        exam.Time = time;

       
       
        for (int i = 0; i < numQuestions; i++)
        {
            Question q;

            if (questionType == 1)
            {
                q = new MCQQuestion();

                Console.WriteLine($"Enter the body of question {i + 1}:");
                q.Body = Console.ReadLine();

                for (int j = 0; j < 3; j++)
                {
                    Console.WriteLine($"Enter choice {j + 1}:");
                    string ansText = Console.ReadLine();
                    q.Answers.Add(new Answer { AnswerId = j + 1, AnswerText = ansText });
                }

                Console.WriteLine("Enter the correct answer number:");
                int correctId = int.Parse(Console.ReadLine());
                q.CorrectAnswer = q.Answers.Find(a => a.AnswerId == correctId);
            }
            else
            {
                q = new TFQuestion();

                Console.WriteLine($"Enter the body of question {i + 1}:");
                q.Body = Console.ReadLine();

                q.Answers.Add(new Answer { AnswerId = 1, AnswerText = "True" });
                q.Answers.Add(new Answer { AnswerId = 2, AnswerText = "False" });

                Console.WriteLine("Enter the correct answer number (1 for True, 2 for False):");
                int correctId = int.Parse(Console.ReadLine());
                q.CorrectAnswer = q.Answers.Find(a => a.AnswerId == correctId);
            }

            exam.Questions.Add(q);
        }

        
        exam.ShowExam();
    }
}
