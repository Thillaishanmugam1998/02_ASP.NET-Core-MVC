namespace DI_LifeTime.Models
{
    public class SomeOtherService
    {
        private readonly IStudentRepository _repository;

        public SomeOtherService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public void SomeMethod()
        {
            // Method logic using _repository
            _repository.GetAllStudent();
        }
    }
}
