using Microsoft.VisualStudio.TestTools.UnitTesting;
using MTNBaseClasses.BaseClasses.MasterTerminal;
using MTNForms.Controls;
using MTNUtilityClasses.Classes;
using DataObjects.LogInOutBO;
using DataObjects;
using MTNForms.FormObjects.Yard_Functions.Work_Order;
using MTNForms.FormObjects.Message_Dialogs;
using System.IO;
using System;
using System.Linq;
using FlaUI.Core.Definitions;
using MTNForms.FormObjects.Yard_Functions.Rail_Activities;
using FlaUI.Core.Tools;
using PERFAutomationTests.DataObjects;
using MTNForms.FormObjects;
using System.Threading.Tasks;
using HardcodedData.TerminalData;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Numerics;
using System.Collections.Generic;
using MTNGlobal;
using MTNGlobal.EnumsStructs;

namespace PERFAutomationTests.TestCases.Performance_Tests
{
    [TestClass, TestCategory(TestCategories.MTN)]
    public class TestCaseManu001 : MTNBase
    {
        WorkOrderEnquiryForm _workOrderEnquiryForm;

        const string TerminalId = "MTNQ";

        [ClassInitialize]
        public static void ClassInitialize(TestContext testContext)
        {
            BaseClassInitialize_New(testContext);
        }

        [TestInitialize]
        public new void TestInitialize()
        {
            Console.WriteLine("********TestInitialize");
            MTNInitialize();
        }

        [TestCleanup]
        public new void TestCleanup()
        {
            base.TestCleanup();
        }

        void MTNInitialize()
        {
            userName = "PERFUSER";
            Console.WriteLine("********MTNInitialize - Start");
            TestRunDO.GetInstance().SetDoResetConfigsToFalse();
            TestRunDO.GetInstance().SetKillBPGToFalse();
            LogInto<MTNLogInOutBO>(userName, terminal: TerminalId);
            Console.WriteLine("********MTNInitialize - End");
        }

        [TestMethod]
        public void TestManu001()
        {
            MTNInitialize();
            string varWorkOrderId = "WOMANUTEST01";
            // Open Work Order Enquiry form and action the work order
            _workOrderEnquiryForm = MainFormToolbarWorkOrderEnquiry(TerminalId);

            Retry.WhileException(() =>
            {
                _workOrderEnquiryForm.txtWorkOrderId.SetValue(varWorkOrderId);
            }, TimeSpan.FromSeconds(30), null, true);

            _workOrderEnquiryForm.lstStatus.BtnAllLeft.DoClick();
            _workOrderEnquiryForm.lstStatus.MoveItemsBetweenList(_workOrderEnquiryForm.lstStatus.LstLeft,
                new[] { "Complete" });
            _workOrderEnquiryForm.DoSearch();

            CheckIfTheWorkOrderIsComplete(varWorkOrderId);
        }

        /// <summary>
        /// This method is to check if the work order is complete or not 
        /// </summary>
        /// <param name="numberOfWagons"></param>
        /// <param name="varWorkOrderId"></param>
        /// <exception cref="TimeoutException"></exception>
        public void CheckIfTheWorkOrderIsComplete(string varWorkOrderId)
        {
            const int timeoutInMinutes = 5; // 5 minutes
            const int checkIntervalInSeconds = 30; // 30 seconds
            int elapsedTime = 0;

            string expectedRow = $"Status^Complete~Work Order #^{varWorkOrderId}";
            string[] rowDetails = new[] { expectedRow };

            while (elapsedTime < timeoutInMinutes * 60)
            {
                string rowFound = _workOrderEnquiryForm.TblData.FindClickRow(rowDetails, ClickType.None, doAssert: false, searchType: SearchType.Exact);
                Console.WriteLine($"Found Row: '{rowFound}'");

                if (!string.IsNullOrEmpty(rowFound))
                {
                    Console.WriteLine($"Trimmed Found Row: '{rowFound.Trim()}'");
                    if (rowFound.Trim().Equals(expectedRow, StringComparison.OrdinalIgnoreCase))
                    {
                        // Work order is marked complete, exit the method
                        Console.WriteLine("Work order is marked as complete.");
                        return;
                    }
                    else
                    {
                        Console.WriteLine($"Row found but does not match expected row. Expected: '{expectedRow}', Found: '{rowFound.Trim()}'");
                    }
                }
                else
                {
                    Console.WriteLine("Row not found.");
                }

                // Wait for the next check interval
                Task.Delay(checkIntervalInSeconds * 1000).Wait();
                elapsedTime += checkIntervalInSeconds;
            }

            if (elapsedTime >= timeoutInMinutes * 60)
            {
                throw new TimeoutException("The last work order was not marked as complete within the timeout period.");
            }
        }


    }
}




