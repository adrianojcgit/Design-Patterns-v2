using Adapter.Domain;

namespace Adapter.Adaptee
{
    //Adaptee
    public class SystemMonthly
    {
        public void CalculateMontlhy(List<Student> students)
        {
            foreach (Student student in students)
            {
                Console.WriteLine($"Nome: {student.Name} - Mensalidade R$ {student.Monthly}");
            }
        }
    }
}