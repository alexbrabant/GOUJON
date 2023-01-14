using Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestLogic
{
    public class TestUnit
    {
        [Fact]
        public void TestListRoles()
        {
            Unit unit = new Unit();
            var list = unit.ListRoles();
            Assert.Empty(list);
            // pas d'autre test possible pour l'instant
        }
        [Fact]
        public void TestAdd()
        {
            Unit unit = new Unit();
            Role r = new Role();
            r.Coef = 1.5f;
            r.Name = "test";
            unit.AddRole(r);
            var list = unit.ListRoles();
            Assert.Single(list);
            Assert.Same(r, list[0]);
        }

        [Fact]
        public void TestRemove()
        {
            Unit unit = new Unit();
            Role m = new Role();
            m.Coef = 1.5f;
            m.Name = "test";
            unit.AddRole(m);
            unit.RemoveRole(m);
            var list = unit.ListRoles();
            Assert.Empty(list);
            unit.AddRole(m);
            Role m2 = new Role();
            m2.Coef = 3;
            m2.Name = "dummy";
            unit.AddRole(m2);
            unit.RemoveRole(m);
            list = unit.ListRoles();
            Assert.Single(list);
            Assert.Same(m2, list[0]);
        }
    }
}
