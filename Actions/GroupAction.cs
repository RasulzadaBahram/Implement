using Implement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Implement.Actions
{
    public class GroupAction : IAction<Group>
    {
        List<Group> groups = new List<Group>();

        public void Create(Group model)
        {
            groups.Add(model);
            Console.WriteLine($"{model.firstname} Yarandi");
        }

        public void Remove(int id)
        {
            var Group3 = groups.FirstOrDefault(a => a.id == id);
            groups.Remove(Group3);
            Console.WriteLine($"{Group3.firstname} Silindi");
        }

        public List<Group> GetAll()
        {
            return groups;
        }

        public Group GetById(int id)
        {
            return groups.FirstOrDefault(a => a.id == id);
        }
    }
}
