using mapGenerator;

namespace TestProject1
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }


        [Test]
        public void Test1()
        {
            var sut = new GridFactory(1, 1);
            
            

            Assert.Pass();
        }
    }
}