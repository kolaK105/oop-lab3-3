namespace DAL
{
    public class Student
    {
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public int Height { get; set; }
        public double Weight { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public string Passport { get; set; } = string.Empty;
    }
}