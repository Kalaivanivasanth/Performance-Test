using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PERFAutomationTests.DataObjects
{

    public class TestData
    {
        public string DataType { get; set; }
        public string Value { get; set; }
        public string CargoItems { get; set; }

        public TestData() { }

        public void FromCSV(TestContext testContext)
        {

            DataType = testContext.DataRow[0].ToString();
            Value = testContext.DataRow[1].ToString();
            CargoItems = testContext.DataRow[2].ToString();

            PrintOutAllDetails();
        }

        public void PrintOutAllDetails()
        {
            Console.WriteLine("\r\n\r\nRoad Receive Release Information");
            Console.WriteLine($"Data Type: {DataType}");
            Console.WriteLine($"Value: {Value}");
            Console.WriteLine($"Cargo Items: {CargoItems}");

        }
    }
}