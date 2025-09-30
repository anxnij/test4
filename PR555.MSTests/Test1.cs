using Mono.Cecil.Cil;
using System.Globalization;
using System.Xml.Linq;

namespace PR555.MSTests
{
    [TestClass]
    public sealed class Test1
    {
        public static IEnumerable<object[]> LoadTestData()
        {
            var doc = XDocument.Load("TestData.xml");
            foreach (var info in doc.Descendants("info"))
            {
                string data = (string)info.Attribute("data");
                int expected = (int)info.Attribute("expected");
                yield return new object[] {data, expected};
            }
        }
        [DataTestMethod]
        [DynamicData(nameof(LoadTestData), DynamicDataSourceType.Method)]
        public void TestSumDigitsInString(string input, int expected)
        {
            var calculator = new StringCalculator();
            int result = calculator.SumDigitsInString(input);
            Assert.AreEqual(expected, result, $"Ошибка для строки: {input}");
        }
    }
}
