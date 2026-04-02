using Implement.Models;

namespace Implement.Actions
{
    internal class SubjectAction : IAction<Subject>
    {
        List<Subject> subjects = new List<Subject>();

        public void Create(Subject model)
        {
            subjects.Add(model);
            Console.WriteLine($"{model.name} Yarandi");
        }

        public void Remove(int id)
        {
            var student3 = subjects.FirstOrDefault(a => a.id == id);
            subjects.Remove(student3);
            Console.WriteLine($"{student3.name} Silindi");
        }

        public List<Subject> GetAll()
        {
            return subjects;
        }

        public Subject GetById(int id)
        {
            return subjects.FirstOrDefault(a => a.id == id);
        }

    }
}
