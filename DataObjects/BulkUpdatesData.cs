using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PERFAutomationTests.DataObjects
{
    public class BulkUpdatesData
    {
        public string Value { get; set; }

        public BulkUpdatesData() { }

        public void FromCSV(TestContext testContext)
        {

            Value = testContext.DataRow[0].ToString();

            PrintOutAllDetails();
        }

        public void PrintOutAllDetails()
        {
            Console.WriteLine("\r\n\r\nBulk Updates Information");
            Console.WriteLine($"Value: {Value}");
        }



    }
}