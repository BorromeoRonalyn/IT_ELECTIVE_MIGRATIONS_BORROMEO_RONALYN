namespace WebApplication2.Data
{
    public class Course
    {
        public int Id { get; set; }

        public string CourseName { get; set; }

        public string Code { get; set; }

        public ICollection<Student> Students { get; set; }
        public ICollection<Subjects> Subjects { get; set; }
    }
}