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
        public Unit()
        {
            /*Module m = new Module();
            m.Name = "R301";
            Role r = new Role();
            r.Unit = this;
            r.Module = m;
            r.Name = m.Name;
            r.Coef = 1;
            roles.Add(r);*/
        }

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
