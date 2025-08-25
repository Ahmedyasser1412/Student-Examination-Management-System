using System;

namespace Student_Examination_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            StudentContact c1 = new StudentContact { Email = "test@mail.com", Address = "Cairo", Phone = "01012345678" };
            RegularStudent s1 = new RegularStudent("Ali Ahmed", "CS", c1);
            s1.AddScore("Math", 90);
            s1.AddScore("OOP", 85);

            ScholarshipStudent s2 = new ScholarshipStudent("Mona Hassan", "IT", c1, 5000);
            s2.AddScore("Networks", 95);

            StudentManager manager = new StudentManager();
            manager.AddStudent(s1, s2);

            manager.ListAllStudents();
            Console.WriteLine("\nTop Student: ");
            manager.GetTopScoringStudent().DisplayInfo();
        }
    }

    public struct StudentContact
    {
        public string Email;
        public string Address;
        public string Phone;  
    }

    interface IAssessble
    {
        void AddScore(string subject, int score);
        void DisplayGrades();
    }

    public abstract class Student : IAssessble
    {
        private static int nextId = 1; 
        public int SudentID { get; private set; }
        public string FullName;
        public string Major;
        public StudentContact Contact;
        public bool IsActive;
        protected string[] subjects;
        protected int[] scores;

        public static int TotalStudentCount { get; private set; }

        public Student()
        {
            SudentID = nextId++;
            IsActive = true;
            subjects = new string[10];
            scores = new int[10];
            TotalStudentCount++;
        }

        public Student(string fullname, string major, StudentContact contact) : this()
        {
            FullName = fullname;
            Major = major;
            Contact = contact;
        }

        public int GetTotalScore()
        {
            int total = 0;
            for (int i = 0; i < subjects.Length; i++)
            {
                if (subjects[i] != null)
                    total += scores[i];
            }
            return total;
        }

        public void AddScore(string subject, int score)
        {
            for (int i = 0; i < subjects.Length; i++)
            {
                if (subjects[i] == null) 
                {
                    subjects[i] = subject;
                    scores[i] = score;
                    break;
                }
            }
        }

        abstract public void DisplayGrades();

        void IAssessble.AddScore(string subject, int score)
        {
            AddScore(subject, score);
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"ID: {SudentID} | Name: {FullName} | Major: {Major} | Address: {Contact.Address} | Email: {Contact.Email}");
        }
    }

    public class RegularStudent : Student
    {
        public RegularStudent() { }
        public RegularStudent(string fullname, string major, StudentContact contact)
            : base(fullname, major, contact) { }

        public override void DisplayGrades()
        {
            Console.WriteLine($"Grades for Regular Student {FullName}:");
            for (int i = 0; i < subjects.Length && subjects[i] != null; i++)
            {
                Console.WriteLine($"{subjects[i]} : {scores[i]}");
            }
        }
    }

    public class ScholarshipStudent : Student
    {
        public int ScholarshipAmount;
        public ScholarshipStudent(string fname, string major, StudentContact contact, int scholarshipAmount)
            : base(fname, major, contact)
        {
            ScholarshipAmount = scholarshipAmount;
        }

        public override void DisplayGrades()
        {
            Console.WriteLine($"Scholarship Student {FullName} Grades:");
            for (int i = 0; i < subjects.Length && subjects[i] != null; i++)
            {
                Console.WriteLine($"{subjects[i]} : {scores[i]}");
            }
            Console.WriteLine($"Scholarship Amount: {ScholarshipAmount}");
        }
    }

    public class TransferStudent : Student
    {
        string PreviousUniversity;
        public TransferStudent(string fname, string major, StudentContact contact, string previousUniversity)
            : base(fname, major, contact)
        {
            PreviousUniversity = previousUniversity;
        }

        public override void DisplayGrades()
        {
            Console.WriteLine($"Transfer Student {FullName} (From {PreviousUniversity}) Grades:");
            for (int i = 0; i < subjects.Length && subjects[i] != null; i++)
            {
                Console.WriteLine($"{subjects[i]} : {scores[i]}");
            }
        }
    }

    public class GraduateStudent : Student
    {
        string ThesisTitle;
        string AdvisorName;

        public GraduateStudent(string fname, string major, StudentContact contact, string thesisTitle, string advisorName)
            : base(fname, major, contact)
        {
            ThesisTitle = thesisTitle;
            AdvisorName = advisorName;
        }

        public override void DisplayGrades()
        {
            Console.WriteLine($"Graduate Student {FullName} Grades:");
            for (int i = 0; i < subjects.Length && subjects[i] != null; i++)
            {
                Console.WriteLine($"{subjects[i]} : {scores[i]}");
            }
            Console.WriteLine($"Thesis: {ThesisTitle}, Advisor: {AdvisorName}");
        }
    }

    public class StudentManager
    {
        private Student[] students = new Student[100];
        private int studentCount = 0;

        public void AddStudent(Student s)
        {
            if (studentCount < students.Length)
            {
                students[studentCount++] = s;
            }
        }

        public void AddStudent(params Student[] newStudents)
        {
            foreach (var s in newStudents)
            {
                AddStudent(s);
            }
        }

        public void AddScoreToStudent(int id, string subject, int score)
        {
            var student = FindById(id);
            if (student != null)
            {
                student.AddScore(subject, score);
            }
        }

        public Student SearchByName(string name)
        {
            for (int i = 0; i < studentCount; i++)
            {
                if (students[i].FullName.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return students[i];
            }
            return null;
        }

        public void ListAllStudents()
        {
            for (int i = 0; i < studentCount; i++)
            {
                students[i].DisplayInfo();
            }
        }

        public void ListActiveStudents()
        {
            for (int i = 0; i < studentCount; i++)
            {
                if (students[i].IsActive)
                    students[i].DisplayInfo();
            }
        }

        public Student GetTopScoringStudent()
        {
            if (studentCount == 0) return null;

            Student top = students[0];
            for (int i = 1; i < studentCount; i++)
            {
                if (students[i].GetTotalScore() > top.GetTotalScore())
                    top = students[i];
            }
            return top;
        }

        public double GetAverageScoreByMajor(string major)
        {
            int sum = 0, count = 0;
            for (int i = 0; i < studentCount; i++)
            {
                if (students[i].Major.Equals(major, StringComparison.OrdinalIgnoreCase))
                {
                    sum += students[i].GetTotalScore();
                    count++;
                }
            }
            return count > 0 ? (double)sum / count : 0.0;
        }

        public void RemoveStudentByID(int id)
        {
            for (int i = 0; i < studentCount; i++)
            {
                if (students[i].SudentID == id)
                {
                    for (int j = i; j < studentCount - 1; j++)
                    {
                        students[j] = students[j + 1];
                    }
                    students[--studentCount] = null;
                    break;
                }
            }
        }

        private Student FindById(int id)
        {
            for (int i = 0; i < studentCount; i++)
            {
                if (students[i].SudentID == id) return students[i];
            }
            return null;
        }
    }
}
