using Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestLogic
{
    public class TestEducationalElt
    {
        [Fact]
        public void TestName()
        {
            EducationalElement element = new EducationalElement();
            Assert.Throws<Exception>(() => { element.Name = ""; });
            element.Name = "toto";
            Assert.Equal("toto", element.Name);
        }
    }
}
