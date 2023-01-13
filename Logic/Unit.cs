using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class Unit : EducationalElement
    {
        private List<Role> roles = new List<Role>();
        public Role[] ListRoles()
        {
            return roles.ToArray();
        }
        public void AddRole(Role r)
        {
            roles.Add(r);
        }
        public void Remove(Role r)
        {
            roles.Remove(r);
        }
    }
}
