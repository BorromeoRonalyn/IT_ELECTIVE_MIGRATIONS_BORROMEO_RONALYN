namespace WebApplication2.Data
{
    public class Student
    {
        public int Id { get; set; }

        public string StudentName { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public string StudentEmail { get; set; }

        public string StudentAddress { get; set; }
    }
}