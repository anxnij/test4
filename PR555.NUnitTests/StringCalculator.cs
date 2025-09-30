namespace PR555.NUnitTests
{
    [TestFixture]
    public class StringCalculator
    {

        [Test]
        [TestCase("123gg", 6)]
        [TestCase("hello", 0)]
        [TestCase("55", 10)]
        public void GetSumNumberTest(string text, int expected)
        {
            int actual = new PR555.StringCalculator().SumDigitsInString(text);
            Assert.AreEqual(expected, actual);
        }
    }
}