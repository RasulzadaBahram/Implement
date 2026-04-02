using Implement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Implement.Actions
{
    internal class StudentAction : IAction<Student>
    {
        List<Student> students = new List<Student>();

        public void Create(Student model)
        {
            students.Add(model);
            Console.WriteLine($"{model.firstname} Yarandi");
        }

        public void Remove(int id)
        {
            var student3 = students.FirstOrDefault(a => a.id == id);
            students.Remove(student3);
            Console.WriteLine($"{student3.firstname} Silindi");
        }

        public List<Student> GetAll()
        {
            return students;
        }

        public Student GetById(int id)
        {
            return students.FirstOrDefault(a => a.id == id);
        }

    }
}
