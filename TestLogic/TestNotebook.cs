using Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestLogic
{
    public class TestNotebook
    {
        [Fact]
        public void TestListUnits()
        {
            Notebook nb = new Notebook();
            var list = nb.ListUnits();
            Assert.NotNull(list);
            Assert.Empty(list);
        }
        [Fact]
        public void TestAddUnit()
        {
            var nb = new Notebook();
            Unit u1 = new Unit();
            u1.Name = "UETest";
            //u1.Coef = 13;
            nb.AddUnit(u1);
            var units = nb.ListUnits();
            Assert.Single(units);
            Assert.Same(u1, units.First());
        }
        [Fact]
        public void TestRemoveUnit()
        {
            Notebook nb = new Notebook();
            Unit u1 = new Unit();
            u1.Name = "Test";
            //u1.Coef = 1;
            nb.AddUnit(u1);
            nb.RemoveUnit(u1);
            var units = nb.ListUnits();
            Assert.Empty(units);
        }
        [Fact]
        public void TestListModules()
        {
            Notebook nb = new Notebook();
            var list = nb.ListModules();
            Assert.NotNull(list);
            Assert.Empty(list);
        }


        //[Fact]
        /*public void TestAddListExams()
        {
            Notebook nb = new Notebook();
            Unit u1 = new Unit();
            u1.Name = "UE1";
            u1.Coef = 12;
            nb.AddUnit(u1);
            Unit u2 = new Unit() { Coef = 11, Name = "UE2" };
            nb.AddUnit(u2);
            Module m1 = new Module() { Name = "M1101", Coef = 0 };
            Module m2 = new Module() { Name = "M1102", Coef = 0 };
            u1.AddRole(m1);
            u1.AddRole(m2);
            Module m3 = new Module() { Name = "M1210", Coef = 0 };
            u2.AddModule(m3);

            Exam test = new Exam() { Coef = 1, DateExam = DateTime.Now, IsAbsent = false, Module = m1, Score = 14.5f, Teacher = "test" };
            nb.AddExam(test);
            var list = nb.ListExams();
            Assert.Single(list);
            Assert.Same(test, list[0]);
        }*/
    }
}
