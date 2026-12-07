namespace FirstCoreMVCWebApplication.Models
{
    // Repository Interface:
    // Defines operations to manage and retrieve Student data.
    // Separating the interface from the implementation makes it easy to swap
    // an in-memory data source with a real database later.
    public interface IStudentRepository
    {
        public Student GetStudentById(int StudentId);
    }
}

