using Microsoft.VisualStudio.TestTools.UnitTesting;
using MTNBaseClasses.BaseClasses.MasterTerminal;
using MTNForms.Controls;
using MTNUtilityClasses.Classes;
using DataObjects.LogInOutBO;
using DataObjects;
using MTNForms.FormObjects.Message_Dialogs;
using System.IO;
using System;
using System.Linq;
using FlaUI.Core.Input;
using MTNForms.FormObjects;
using MTNForms.FormObjects.Invoice_Functions;
using FlaUI.Core.WindowsAPI;
using MTNDesktopFlaUI.Classes;
using MTNGlobal;
using MTNGlobal.EnumsStructs;
using PERFAutomationTests.DataObjects;

namespace PERFAutomationTests.TestCases.Performance_Tests
{
    [TestClass, TestCategory(TestCategories.MTN)]
    public class TestCase64688 : MTNBase
    {
        InvoiceListForm _invoiceListForm;

        TimingDetails _overallTimings = new TimingDetails();
        TimingDetails _sectionTimings = new TimingDetails();

        static string _csvFilePath = string.Empty;
        const string TerminalId = "MTNQ";

        static ControlData _controlData;

        const string DataSourceFullPath = @".\Data\Invoicing.csv";

        [ClassInitialize]
        public static void ClassInitialize(TestContext testContext)
        {
            BaseClassInitialize_New(testContext);

            var machineName = Environment.MachineName;

            GetControlData(testContext);

            if (!_controlData.Run)
                return;

            var performanceDataLocation =
                testContext.GetRunSettingValue("PerformanceTestingLocationEUPInvoicing");
            var fullPath = $"{performanceDataLocation}{machineName}.csv";
            Console.WriteLine($"fullPath: {fullPath}");

            if (!Directory.Exists(@".\Data"))
                Directory.CreateDirectory(@".\Data");


            File.Copy(fullPath, DataSourceFullPath, true);

            if (!File.Exists(DataSourceFullPath))
                throw new Exception("File 'Invoicing.csv' does not exist in the Data directory");
            
            _csvFilePath = $"{saveDirectory}TimingsLog_{Environment.MachineName}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.csv";
          

            Miscellaneous.WaitForSeconds(_controlData.DelayStartingByXSeconds + 61);  //120);

            Miscellaneous.GetCreateSaveCompareDirectoryName(testContext);

            // Delete the existing CSV file if it exists
            Miscellaneous.DeleteFile(_csvFilePath);

            // Create a header for the CSV file
            var header = "Start time of searching the Invoice,End time of searching the Invoice" +
                         ",Difference of time for searching the Invoice,Start time of overriding the rates,End time of overriding the rates" +
                         ",Difference of time for overriding the rates,Start time of Overriding the Tax Code,End time of Overriding the Tax Code" +
                         ",Difference of time for Overriding the Tax Code,Total time taken for the whole process (seconds)\r\n";
            File.AppendAllText(_csvFilePath, header);
        }

        [TestInitialize]
        public new void TestInitialize()
        {

        }

        [TestCleanup]
        public new void TestCleanup()
        {
            if (!string.IsNullOrEmpty(_csvFilePath))
                TestContext.AddResultFile(_csvFilePath);
            base.TestCleanup();
        }
        void MTNInitialize()
        {
            Console.WriteLine("********MTNInitialize - Start");
            Console.WriteLine($"user: {_controlData.User}");
            TestRunDO.GetInstance().SetDoResetConfigsToFalse();
            TestRunDO.GetInstance().SetKillBPGToFalse();
            LogInto<MTNLogInOutBO>(_controlData.User, terminal: TerminalId);
            Console.WriteLine("********MTNInitialize - End");
        }

        [DataTestMethod]
        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.CSV",
            DataSourceFullPath,
            "Invoicing#csv", DataAccessMethod.Sequential)]
        [TestMethod]
        public void PerformanceTestingTheInvoicingProcess()
        {
            Console.WriteLine("************************* PerformanceTestingTheInvoicingProcess");
        
            var invoicingTestData = new InvoicingData();
            invoicingTestData.FromCSV(TestContext);

            Console.WriteLine($"Value: {invoicingTestData.Value}");

            if (int.TryParse(invoicingTestData.Value, out int numberOfExecutions))
            {
                for (int i = 1; i <= numberOfExecutions; i++)
                {

                    MTNInitialize();
                    ExecuteInvoiceTest();
                    try
                    {
                        LogOut<MTNLogInOutBO>();
                    }

                    catch
                    {
                        MTNDesktop.theApp?.Close();
                    }
                    TestContext.AddResultFile(_csvFilePath);
                }
            }
            else
            {
                Console.WriteLine("Invalid Value for number of executions");
            }
        }
        /// <summary>
        /// Get the control data row based on machine name and column Run set to true
        /// </summary>
        static void GetControlData(TestContext testContext)
        {
            var performanceDataLocation = testContext.GetRunSettingValue("PerformanceTestingLocationEUPInvoicing");
            var fullPath = $"{performanceDataLocation}EUPInvoicingControl.csv";
            Console.WriteLine($"fullPath: {fullPath}");

            var performanceTestData =
                 ControlData.ConvertCSVToList(fullPath);

            _controlData = performanceTestData.FirstOrDefault(c => c.MachineToRunOn == Environment.MachineName);

            _controlData?.PrintDetails();

        }
        /// <summary>
        /// Generating a random number between 0 and 1 and add 1 to ensure the range is [1.000000, 1.999999)
        /// </summary>
        static string GenerateNewId()
        {
            Random random = new Random();
            double randomNumber = 1 + random.NextDouble();

            // Formating the number to six decimal places
            return randomNumber.ToString("F6");
        }
        /// <summary>
        /// Test steps to execute
        /// </summary>
        private void ExecuteInvoiceTest()
        {
            // Into superuser mode
            PutIntoSuperUserMode();

            _overallTimings.SetStartTime();
            _sectionTimings.SetStartTime(_overallTimings.GetStartTime()).
             WriteStartTime("Start time of searching the Invoice: ");

            // Search for the invoice
            FormObjectBase.MainForm.OpenInvoiceListFromToolbar();

            ConfirmationFormYesNo confirmationFormYesNo = new ConfirmationFormYesNo(@"Question",
               automationIdMessage: @"2", automationIdYes: @"3", automationIdNo: @"4");
            confirmationFormYesNo.btnYes.DoClick();

            _invoiceListForm = new InvoiceListForm();

            _invoiceListForm.DoSearchForInvOrInvLine();
            _invoiceListForm.GetSearchForInvoiceOrInvoiceLineTab();

            _invoiceListForm.txtInvoiceLineNumber.SetValue(@"4");

            _invoiceListForm.DoFind();
            Miscellaneous.WaitForSeconds(10);

            _invoiceListForm.GetForm().FocusNative();
            _invoiceListForm.GetTable(2, 1);           
            _invoiceListForm.tblDetails1.FindClickRow(new[] { "Status^Open~Debtor^Mediterranean Shipping Co~Items^12000" });

            // End time of searching the invoice
            _sectionTimings.SetEndTime()
                .SetDoFirstTotalToTrue()
                .WriteEndTime("End Time of searching the invoice: ")
                .WriteDifference("Difference of time for searching the invoice: ")
                .AppendToFile(_csvFilePath)
                .SetDoFirstTotalToFalse();

            // Start Time of overriding the rates
            _sectionTimings.SetStartTime(_overallTimings.GetStartTime())
            .WriteStartTime("Start time of overriding the rates: ");

            _invoiceListForm.GetToolbarButtons();
            _invoiceListForm.DoOverrideRate();
             Miscellaneous.WaitForSeconds(10);
            _invoiceListForm.GetOverrideRateGroup();

            string newId = GenerateNewId();

            _invoiceListForm.txtOverrideRateRate.SetValue(newId);
            _invoiceListForm.DoOverrideRateSetRate45398();
            _invoiceListForm.DoOverrideRateSave45398();

            Miscellaneous.WaitForMinutes(2);

            // End time of overriding the rates
            _sectionTimings.SetEndTime()
          .WriteEndTime("End Time of overriding the rates: ")
          .WriteDifference("Difference of time for overriding the rates: ")
          .AppendToFile(_csvFilePath);

            //Start time of Overriding the Tax Code

            _sectionTimings.SetStartTime()
               .WriteStartTime("Start time of Overriding the Tax Code:");

            _invoiceListForm.tblDetails1.FindClickRow(new[] { "Status^Open~Debtor^Mediterranean Shipping Co~Items^12000" }, ClickType.Click);
            Keyboard.Press(VirtualKeyShort.CONTROL);
            Keyboard.Press(VirtualKeyShort.KEY_T);
            Keyboard.Release(VirtualKeyShort.KEY_T);
            Keyboard.Release(VirtualKeyShort.CONTROL);

            Miscellaneous.WaitForSeconds(15);

           OverrideTaxCodeForm overrideTaxCodeform = new OverrideTaxCodeForm(@"Tax Code Override");
            // MTNControlBase.FindClickRowInTable(overrideTaxCodeform.tblTaxCode, @"Service^Discharge From Hold");
            overrideTaxCodeform.TblTaxCode.FindClickRow(["Service^Discharge From Hold"]);

            overrideTaxCodeform.cmbNewTaxCode.SetValue("10386 - BE AR 21% DOM STD", doDownArrow: true, searchSubStringTo: 5, additionalWaitTimeout: 200);
            overrideTaxCodeform.btnOverrideTaxCode.DoClick();

            overrideTaxCodeform.btnSaveChanges.DoClick();

            Miscellaneous.WaitForMinutes(2);

            _invoiceListForm.CloseForm();

            _sectionTimings.SetEndTime()
            .WriteEndTime("End time of overriding the tax code: ")
            .WriteDifference("Difference of time to override the tax code: ")
            .AppendToFile(_csvFilePath);

            // End Time taken for Whole Process
            _overallTimings.SetEndTime(_sectionTimings.GetEndTime())
                    //.SetDoFirstTotalToTrue()
                    .WriteDifference("Total time taken for the whole process: ")
                    .AppendToFileOverall(_csvFilePath)
                    .SetDoFirstTotalToTrue();

        }
      


    }

}




