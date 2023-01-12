using Logic;

namespace TestLogic
{
    public class TestRole
    {
        [Fact]
        public void TestCoef()
        {
            Role role = new Role();
            Assert.Throws<Exception>(() => { role.Coef = 0; });
            role.Coef = 1.5f;
            Assert.Equal(1.5, role.Coef, 3);
        }
    }
}