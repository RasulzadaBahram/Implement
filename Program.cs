using Implement.Actions;
using Implement.Models;

namespace Implement
{
    internal class Program
    {
        static void Main(string[] args)
        {

            IAction<Student> action = new StudentAction();
            Student student = new Student()
            {
                id = 1,
                firstname = "Test",
            };
            Student student1 = new Student()
            {
                id = 2,
                firstname = "Quiz",
            };

            action.Create(student);
            action.Create(student1);
            action.Remove(2);

            IAction<Group> action1 = new GroupAction();
            Group group = new Group()
            {
                id = 1,
                firstname = "Test",
            };
            Group group1 = new Group()
            {
                id = 2,
                firstname = "Quiz",
            };

            action1.Create(group);
            action1.Create(group1);
            action1.Remove(1);


            IAction<Teacher> action2 = new TeacherAction();
            Teacher teacher = new Teacher()
            {
                id = 1,
                firstname = "Test",
            };
            Teacher teacher1 = new Teacher()
            {
                id = 2,
                firstname = "Quiz",
            };

            action1.Create(group);
            action1.Create(group1);
            action1.Remove(1);
        }

    }
}
