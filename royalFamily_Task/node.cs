using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace royalFamily_Task
{
    public class node
    {
        public royalMember Member { get; set; }
        public List<node> Children { get; set; }

        public node(royalMember member)
        {
            Member = member;
            Children = new List<node>();
        }
        public void AddChild(node childNode)
        {
            Children.Add(childNode);
        }


    }
}
