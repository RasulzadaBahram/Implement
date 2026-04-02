using Implement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Implement.Actions
{
    public class TeacherAction<Teacher> : IAction<Teacher>
    {
        List<Teacher> teachers = new List<Teacher>();

        public void Create(Teacher model)
        {
            teachers.Add(model);
            Console.WriteLine($"{model.firstname} Yarandi");
        }

        public List<Teacher> GetAll()
        {
            return teachers;
        }

        public Teacher GetById(int id)
        {
            return teachers.FirstOrDefault(a => a.id == id);

        }

        public void Remove(int id)
        {
            var Group3 = teachers.FirstOrDefault(a => a.id == id);
            teachers.Remove(Group3);
            Console.WriteLine($"{Group3.firstname} Silindi");
        }
    }
}
