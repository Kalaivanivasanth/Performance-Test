using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace PERFAutomationTests.DataObjects
{
    public class CompleteJobDischargeTestData
    {
        public string DataType { get; set; }

        public string Value { get; set; }

        public CompleteJobDischargeTestData() { }

        public void FromCSV(TestContext testContext)
        {

            DataType = testContext.DataRow[0].ToString();
            Value = testContext.DataRow[1].ToString();

            PrintOutAllDetails();
        }

        public void PrintOutAllDetails()
        {
            Console.WriteLine("\r\n\r\nComplete Job Discharge Information");
            Console.WriteLine($"Data Type: {DataType}");
            Console.WriteLine($"Value: {Value}");

        }

    }
}