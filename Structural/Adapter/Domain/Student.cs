namespace Adapter.Domain
{
//Domain
    public class Student
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public string? Course { get; set; }
        public decimal? Monthly { get; set; }
        public Student(int? id, string? name, string? course, decimal? monthly)
        {
            Id = id;
            Name = name;
            Course = course;
            Monthly = monthly;
        }
    }
}