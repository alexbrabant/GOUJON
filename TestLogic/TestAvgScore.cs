using Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestLogic
{
    public class TestAvgScore
    {
        [Fact]
        public void TestName()
        {
            Module m = new Module() { Name = "Test", Coef = 2 };
            AvgScore avg = new AvgScore(10, m);
            Assert.Equal("Test", avg.Element.Name);
            Assert.Equal(10, (double)avg.Average, 3);
        }
        [Fact]
        public void TestComputeUnit()
        {
            Unit u1 = new Unit() { Coef = 25, Name = "UE31" };

            Module m = new Module() { Name = "R301", Coef = 0 };
            ModUnit r = new ModUnit() { Unit = u1, Module = m, Coef = 15, Name = "R301" };

            Exam e1 = new Exam() { Coef = 2, Module = m, Score = 9 };
            Exam e2 = new Exam() { Coef = 1.5f, Module = m, Score = 14.5f };

            Module m2 = new Module() { Name = "R302", Coef = 0 };
            ModUnit r2 = new ModUnit() { Unit = u1, Module = m2, Coef = 10, Name = "R302" };

            Exam e3 = new Exam() { Coef = 3, Module = m2, Score = 15 };
            List<Exam> exams = new List<Exam>() { e1, e2, e3 };

            var expectedAvg = (14.5 * 1.5 + 9 * 2) / 3.5;
            var expectedAvg2 = 15;

            u1.AddModUnit(r);
            u1.AddModUnit(r2);

            var list = u1.ComputeAverages(exams);

            Assert.NotNull(list);
            Assert.Equal(2, list.Length);
            Assert.Equal(m.Name, list[0].Element.Name);
            Assert.Equal(m2.Name, list[1].Element.Name);
            Assert.Equal(expectedAvg, list[0].Average, 3);
            Assert.Equal(expectedAvg2, (double)list[1].Average, 3);
        }
    }
}
