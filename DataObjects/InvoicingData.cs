using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PERFAutomationTests.DataObjects
{
    public class InvoicingData
    {
        public string Value { get; set; }

        public InvoicingData() { }

        public void FromCSV(TestContext testContext)
        {

            Value = testContext.DataRow[0].ToString();

            PrintOutAllDetails();
        }

        
        

        public void PrintOutAllDetails()
        {
            Console.WriteLine("\r\n\r\nInvoicing Information");
            Console.WriteLine($"Value: {Value}");
        }

      

    }
}