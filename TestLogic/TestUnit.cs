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
            var list = unit.ListModUnits();
            Assert.Empty(list);
            // pas d'autre test possible pour l'instant
        }
        [Fact]
        public void TestAdd()
        {
            Unit unit = new Unit();
            ModUnit r = new ModUnit();
            r.Coef = 1.5f;
            r.Name = "test";
            unit.AddModUnit(r);
            var list = unit.ListModUnits();
            Assert.Single(list);
            Assert.Same(r, list[0]);
        }

        [Fact]
        public void TestRemove()
        {
            Unit unit = new Unit();
            ModUnit m = new ModUnit();
            m.Coef = 1.5f;
            m.Name = "test";
            unit.AddModUnit(m);
            unit.RemoveModUnit(m);
            var list = unit.ListModUnits();
            Assert.Empty(list);
            unit.AddModUnit(m);
            ModUnit m2 = new ModUnit();
            m2.Coef = 3;
            m2.Name = "dummy";
            unit.AddModUnit(m2);
            unit.RemoveModUnit(m);
            list = unit.ListModUnits();
            Assert.Single(list);
            Assert.Same(m2, list[0]);
        }
    }
}
