using StudentManagement.IRepository;
using StudentManagement.Models;

namespace StudentManagement.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private List<Student> students = new List<Student>();

        public List<Student> GetAll() => students;

        public Student GetById(int id) => students.FirstOrDefault(s => s.Id == id);

        public void Add(Student student) => students.Add(student);

        public void Update(Student student)
        {
            var existing = GetById(student.Id);
            if (existing != null)
            {
                students.Remove(existing);
                students.Add(student);
            }
        }

        public void Delete(int id)
        {
            var student = GetById(id);
            if (student != null) students.Remove(student);
        }
    }

}
