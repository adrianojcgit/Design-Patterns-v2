using Adapter.Adaptee;
using Adapter.Domain;
using Adapter.Target;

namespace Adapter.Adapter
{
    //Adapter
    public class StudentAdapter : ITarget
    {
        private readonly SystemMonthly systemMonthly = new SystemMonthly();
        public void ProcessCalculateMonthly(string[,] student)
        {
            string? Id = null;
            string? Name = null;
            string? Course = null;
            string? Monthly = null;

            List<Student> students = new List<Student>();
            for (int i = 0; i < student.GetLength(0); i++)
            {
                for (int j = 0; j < student.GetLength(1); j++)
                {
                    if (j == 0)
                        Id = student[i, j];
                    else if (j == 1)
                        Name = student[i, j];
                    else if (j == 2)
                        Course = student[i, j];
                    else
                        Monthly = student[i, j];
                }
               
                students.Add(new Student(Convert.ToInt32(Id), Name, Course, Convert.ToDecimal(Monthly)));
            }
            Console.WriteLine("**************************************************************************************");
            Console.WriteLine($"==> O Adapter converteu o Array[,] para List<> de Students\n");
            Console.WriteLine($"==> Foi delegado ao SystemMonthly o processamento da mensalidade dos Students\n");
            systemMonthly.CalculateMontlhy(students);
        }
    }
}