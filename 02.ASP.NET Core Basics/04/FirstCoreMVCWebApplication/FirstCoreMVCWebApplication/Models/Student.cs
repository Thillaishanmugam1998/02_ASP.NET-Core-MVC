namespace FirstCoreMVCWebApplication.Models
{
    // Student Model Class:
    // Represents domain/business data (student entity) in memory.
    // Storing model classes inside the Models folder is the standard MVC convention.
    public class Student
    {
        public int StudentId { get; set; }
        public string? Name { get; set; }
        public string? Branch { get; set; }
        public string? Section { get; set; }
        public string? Gender { get; set; }
    }
}

