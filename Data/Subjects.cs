namespace WebApplication2.Data
{
    public class Subjects
    {
        public int Id { get; set; }

        public string SubjectName { get; set; }

        public string SubjectCode { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }
    }
}