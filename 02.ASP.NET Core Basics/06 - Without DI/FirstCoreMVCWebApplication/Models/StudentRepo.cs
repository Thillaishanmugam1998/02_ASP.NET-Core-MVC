namespace FirstCoreMVCWebApplication.Models
{
    public class StudentRepo: IStudent
    {

        public List<Student> GetStudents()
        {
            List<Student> students = new List<Student>()
            {
                new Student(){StudentId=1, Name="John", Branch="CSE", Section="A", Gender="Male"},
                new Student(){StudentId=2, Name="Jane", Branch="ECE", Section="B", Gender="Female"},
                new Student(){StudentId=3, Name="Mike", Branch="MECH", Section="C", Gender="Male"},
                new Student(){StudentId=4, Name="Emily", Branch="CIVIL", Section="D", Gender="Female"},
                new Student(){StudentId=5, Name="David", Branch="EEE", Section="E", Gender="Male"}
            };
            return students;
        }
    }
}
