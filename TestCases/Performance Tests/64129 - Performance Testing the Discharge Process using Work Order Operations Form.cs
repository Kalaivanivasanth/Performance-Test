using Microsoft.VisualStudio.TestTools.UnitTesting;
using MTNBaseClasses.BaseClasses.MasterTerminal;
using MTNForms.Controls;
using MTNUtilityClasses.Classes;
using DataObjects.LogInOutBO;
using DataObjects;
using MTNForms.FormObjects.Yard_Functions.Work_Order;
using System;
using FlaUI.Core.Tools;
using System.IO;
using System.Linq;
using MTNForms.FormObjects;
using PERFAutomationTests.DataObjects;
using DataFiles.UserDefinedFiles;
using HardcodedData.SystemData;
using System.Threading.Tasks;
using MTNGlobal;
using MTNGlobal.EnumsStructs;

namespace PERFAutomationTests.TestCases.Performance_Tests
{
    [TestClass, TestCategory(TestCategories.MTN)]
    public class TestCase64129 : MTNBase
    {
        WorkOrderEnquiryForm _workOrderEnquiryForm;
        WorkOrderOperationsForm _workOrderOperationsForm;
        WorkOrderGroupingMethodForm _workOrderGroupingMethodForm;
        AddJobDetailsForm _addJobDetailsForm;
        CompleteJobForm _completeJobForm;

        TimingDetails _overallTimings = new TimingDetails();
        TimingDetails _sectionTimings = new TimingDetails();

        static string _csvFilePath = string.Empty;
        const string TerminalId = "MTNQ";
        const string TestCaseNumber = @"64129";

        static ControlData _controlData;

        const string DataSourceFullPath = @".\Data\CompleteJobDischarge.csv";       

        CallAPI callAPI;
        GetSetArgumentsToCallAPI setArgumentsToCallAPI;
        string baseURL;

        [ClassInitialize]
        public static void ClassInitialize(TestContext testContext)
        {
            BaseClassInitialize_New(testContext);

            var machineName = Environment.MachineName;

            GetControlData(testContext);

            if (!_controlData.Run)
                return;

            var performanceDataLocation =
                testContext.GetRunSettingValue("PerformanceTestingLocationEUPCompleteJobDischarge");
            var fullPath = $"{performanceDataLocation}{machineName}.csv";
            Console.WriteLine($"fullPath: {fullPath}");

            if (!Directory.Exists(@".\Data"))
                Directory.CreateDirectory(@".\Data");


            File.Copy(fullPath, DataSourceFullPath, true);

            if (!File.Exists(DataSourceFullPath))
                throw new Exception("File 'CompleteJobDischarge.csv' does not exist in the Data directory");

            _csvFilePath = $"{saveDirectory}TimingsLog_{Environment.MachineName}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.csv";


            Miscellaneous.WaitForSeconds(_controlData.DelayStartingByXSeconds + 61);  //120);

            Miscellaneous.GetCreateSaveCompareDirectoryName(testContext);

            // Delete the existing CSV file if it exists
            Miscellaneous.DeleteFile(_csvFilePath);

            // Create a header for the CSV file
            var header = "Start time of searching the Work Order,End Time of searching the work order" +
                         ",Difference of time for searching the work order,Start time of approving the Work Order,End time of approving the Work Order" +
                         ",Difference of time for approving the work order,Start time to find the jobs,End time to find the jobs" +
                         ",Difference of time taken to find the job,Start time to allocate the job to gang,End time to allocate the job to gang" +
                         ",Difference of time to allocate the job to gang,Start time to complete the job,End time to complete the job" +
                         ",Difference of time to complete the job,Total time taken for the whole process (seconds)\r\n";
            File.AppendAllText(_csvFilePath, header);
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
            "CompleteJobDischarge#csv", DataAccessMethod.Sequential)]
        [TestMethod]
        public void PerformanceTestingTheDischargeProcessUsingWorkOrderOperations()
        {

            Console.WriteLine("************************* PerformanceTestingTheDischargeProcessUsingWorkOrderOperations");

            var dischargeTestData = new CompleteJobDischargeTestData();
            dischargeTestData.FromCSV(TestContext);

            Console.WriteLine($"Value: {dischargeTestData.Value}");
            ExecuteTestForWorkOrderId(dischargeTestData.Value);

            TestContext.AddResultFile(_csvFilePath);
        }

        /// <summary>
        /// Get the control data row based on machine name and column Run set to true
        /// </summary>
        static void GetControlData(TestContext testContext)
        {
            var performanceDataLocation = testContext.GetRunSettingValue("PerformanceTestingLocationEUPCompleteJobDischarge");
            var fullPath = $"{performanceDataLocation}EUPCompleteJobDischargeControl.csv";
            Console.WriteLine($"fullPath: {fullPath}");

            var performanceTestData =
                 ControlData.ConvertCSVToList(fullPath);

            _controlData = performanceTestData.FirstOrDefault(c => c.MachineToRunOn == Environment.MachineName);
            _controlData?.PrintDetails();

        }
        /// <summary>
        /// Test steps to execute
        /// </summary>
        /// <param name="workOrderId">workorderId to use for</param>
        private void ExecuteTestForWorkOrderId(string workOrderId)
        {
            _overallTimings.SetStartTime();
            _sectionTimings.SetStartTime(_overallTimings.GetStartTime()).
             WriteStartTime("Start time of searching the Work Order: ");

            // Open Work Order Enquiry form
            Console.WriteLine("Opening Work Order Enquiry form...");

            Retry.WhileException(() =>
            {
                FormObjectBase.MainForm.OpenWorkOrderEnquiryFromToolbar();
            }, TimeSpan.FromMinutes(1), null, true);

            Retry.WhileException(() =>
            {
                _workOrderEnquiryForm = new WorkOrderEnquiryForm($"{WorkOrderEnquiryForm.FormTitle} {TerminalId}");
            }, TimeSpan.FromMinutes(1), null, true);

            Miscellaneous.WaitForSeconds(10);

            // Search for the Work Order
            Console.WriteLine($"Set Work Order Id");

            Retry.WhileException(() =>
            {
                _workOrderEnquiryForm.txtWorkOrderId.SetValue($"MTN{workOrderId}");
            }, TimeSpan.FromMinutes(1), null, true);

            _workOrderEnquiryForm.lstStatus.BtnAllLeft.DoClick();

            _workOrderEnquiryForm.lstStatus.MoveItemsBetweenList(_workOrderEnquiryForm.lstStatus.LstLeft,
                new[] { "Pending Approval" });

            _workOrderEnquiryForm.GetGateSearchTab();
            _workOrderEnquiryForm.txtRequiredDateFrom.SetValue("");
            _workOrderEnquiryForm.txtRequiredDateTo.SetValue("");
            _workOrderEnquiryForm.txtRequestedByDateFrom.SetValue("");
            _workOrderEnquiryForm.txtRequestedByDateTo.SetValue("");

            _workOrderEnquiryForm.DoSearch();

            Console.WriteLine("Performed search for the Work Order...");

            // End time of searching the work order
            _sectionTimings.SetEndTime()
                .SetDoFirstTotalToTrue()
                .WriteEndTime("End Time of searching the work order: ")
                .WriteDifference("Difference of time for searching the work order: ")
                .AppendToFile(_csvFilePath)
                .SetDoFirstTotalToFalse();

            // Start Time to approve the work order using Work Order Enquiry form
            _sectionTimings.SetStartTime(_overallTimings.GetStartTime())
            .WriteStartTime("Start time of approving the Work Order: ");

            Miscellaneous.WaitForSeconds(3);

            //Approve the Work Order
            Console.WriteLine($"Approving Work Order");

            Retry.WhileException(() =>
            {
                //Approve the Work Order
                _workOrderEnquiryForm.TblData.FindClickRow(
                new[] { $"Work Order #^MTN{workOrderId}" },
                ClickType.ContextClick);
                _workOrderEnquiryForm.ContextMenuSelect(@"Set Approved");
            }, TimeSpan.FromMinutes(1), null, true);

            Console.WriteLine("Selected 'Set Approved' from context menu...");

            // End time to approving the work order
            _sectionTimings.SetEndTime()
            .WriteEndTime("End Time of approving the work order: ")
            .WriteDifference("Difference of time for approving the work order: ")
            .AppendToFile(_csvFilePath);

            Retry.WhileException(() =>
            {
                _workOrderGroupingMethodForm = new WorkOrderGroupingMethodForm($"Select Work Order Grouping Method {TerminalId}");
                _workOrderGroupingMethodForm.btnApprove.DoClick();
            }, TimeSpan.FromMinutes(1), null, true);

            //SetupAndLoadInitializeDataPlannedMove(workOrderId);
            //Miscellaneous.WaitForMinutes(1);

            Miscellaneous.WaitForSeconds(10);

            // Finding jobs using WO Operations form
            _sectionTimings.SetStartTime()
                 .WriteStartTime("Start time to find the jobs:");

            //Open Work Order Operations form
            Console.WriteLine("Opening Work Order Operations form...");

            Retry.WhileException(() =>
            {
                FormObjectBase.MainForm.OpenWorkOrderOperationsFromToolbar();
            }, TimeSpan.FromMinutes(1), null, true);

            Retry.WhileException(() =>
            {
                _workOrderOperationsForm = new WorkOrderOperationsForm($"{WorkOrderOperationsForm.FormTitle} {TerminalId}");
            }, TimeSpan.FromMinutes(1), null, true);

            Retry.WhileException(() =>
            {
                _workOrderOperationsForm.cmbOperationMode.SetValue(@"Ship");
            }, TimeSpan.FromMinutes(1), null, true);

            _workOrderOperationsForm.chkFilterCriteria.DoClick();
            _workOrderOperationsForm.GetFilterCriteria();
            /*Retry.WhileException(() =>
            {
                _workOrderOperationsForm.cmbShiftFrom.SetValue(@" ");
            }, TimeSpan.FromMinutes(1), null, true);

            Retry.WhileException(() =>
            {
                _workOrderOperationsForm.cmbShiftTo.SetValue(@" ");
            }, TimeSpan.FromMinutes(1), null, true);*/
            _workOrderOperationsForm.GetDetailsForShipOperationMode();
            _workOrderOperationsForm.chkBulkMode.DoClick();
            _workOrderOperationsForm.chkJobSheet.DoClick(false);
            _workOrderOperationsForm.cmbVoyage.SetValue($"MTN{workOrderId}", doDownArrow: true);
            _workOrderOperationsForm.btnSearch.DoClick();

            Console.WriteLine("Go to the Unallocated tab...");

            Retry.WhileException(() =>
            {
                _workOrderOperationsForm.GetTabTableGeneric(@"Unallocated");
            }, TimeSpan.FromMinutes(1), null, true);           

            _sectionTimings.SetEndTime()
            .WriteEndTime("End time to find the job: ")
            .WriteDifference("Difference of time taken to find the job: ")
            .AppendToFile(_csvFilePath);

            // Start Time to allocate the job to gang
            _sectionTimings.SetStartTime()
                 .WriteStartTime("Start time to allocate the job to gang: ");

            Console.WriteLine("Allocating job to gang...");

            Retry.WhileException(() =>
            {
                // MTNControlBase.FindClickRowInTable(_workOrderOperationsForm.tblGeneric, $"Job Type^Receive Cargo - Ship~Work Order^MTN{workOrderId}", ClickType.ContextClick, rowHeight: 16);
                _workOrderOperationsForm.TabGeneric.TableWithHeader.FindClickRow([$"Job Type^Receive Cargo - Ship~Work Order^MTN{workOrderId}"], ClickType.ContextClick);
                _workOrderOperationsForm.ContextMenuSelect($"Allocate to job sheet...|SHIP{TestCaseNumber}");

                Miscellaneous.WaitForSeconds(3);
                _addJobDetailsForm = new AddJobDetailsForm(@"Add Job Details");

                Retry.WhileException(() =>
                {
                    _addJobDetailsForm.btnSave.DoClick();
                }, TimeSpan.FromSeconds(30), null, true);

            }, TimeSpan.FromMinutes(1), null, true, "Unable to allocate the job");

            _sectionTimings.SetEndTime()
                .WriteEndTime("End time to allocate the job to gang: ")
                .WriteDifference("Difference of time taken to allocate the job to gang: ")
                .AppendToFile(_csvFilePath);

            // Start Time to Complete the job
            _sectionTimings.SetStartTime()
            .WriteStartTime("Start time to complete the job: ");

            Console.WriteLine("Go to the Allocated tab...");

            // On the Allocated tab select the Complete Job
            Retry.WhileException(() =>
            {
                _workOrderOperationsForm.GetTabTableGeneric(@"Allocated");
            }, TimeSpan.FromMinutes(1), null, true);

            _workOrderOperationsForm.btnSearch.DoClick();

            Retry.WhileException(() =>
            {
                // MTNControlBase.FindClickRowInTable(_workOrderOperationsForm.tblGeneric, $"Work Order^MTN{workOrderId}~Job Type^Receive Cargo - Ship~Job Status^Job Unactioned", ClickType.ContextClick, rowHeight: 16);
                _workOrderOperationsForm.TabGeneric.TableWithHeader.FindClickRow([$"Work Order^MTN{workOrderId}~Job Type^Receive Cargo - Ship~Job Status^Job Unactioned"], ClickType.ContextClick);
                _workOrderOperationsForm.ContextMenuSelect(@"Complete Job...");
            }, TimeSpan.FromMinutes(1), null, true);

            WaitForCompleteJobFormToOpen();

            // Complete the job by moving the tarcked item to the terminal area
            _completeJobForm.SetFocusToForm();

            _completeJobForm.GetOnShipOnSiteDetails();            
            _completeJobForm.chkSelectAll.DoClick();

            _completeJobForm.GetToLocationDetails();

            // Terminal Area can be BD01, BD02, BD03 and BD04
            Retry.WhileException(() =>
            {
                _completeJobForm.cmbTerminalArea.SetValue(workOrderId);
            }, TimeSpan.FromMinutes(1), null, true);

            _completeJobForm.btnLoadUnload.DoClick();

            //_completeJobForm.WaitForRowToDisappear();
            Miscellaneous.WaitForMinutes(10);

            _sectionTimings.SetEndTime()
                .WriteEndTime("End time to complete the job: ")
                .WriteDifference("Difference of time taken to complete the job: ")
                .AppendToFile(_csvFilePath);

            _workOrderOperationsForm.SetFocusToForm();
            _workOrderOperationsForm.CloseForm();

            // End Time taken for Whole Process
            _overallTimings.SetEndTime(_sectionTimings.GetEndTime())
                    //.SetDoFirstTotalToTrue()
                    .WriteDifference("Total time taken for the whole process: ")
                    .AppendToFileOverall(_csvFilePath)
                    .SetDoFirstTotalToTrue();
        }

        #region - Setup and Run Data Loads
        void SetupAndLoadInitializeDataPlannedMove(string workOrderId)
        {
            var setArgumentsToCallAPI = new GetSetArgumentsToCallAPI
            {
                RequestURL = $"{TestContext.GetRunSettingValue("BaseUrl")}SendEDI?MasterTerminalAPI",
                UserName = _controlData.User,
                Password = "Password1*",
                TerminalId = TerminalId,
                OperatorId = "EuroPorts",
            };

            CallAPI.AddDeleteData(new[] {
               new AddDeleteDataArguments { Data = new [] {
                    new Planned_Move { CargoTypeDescr = CargoType.KeyMark, ID = workOrderId+"1", IsCargoGroup = "Yes", PlannedLocation = workOrderId, TransportCode = "MTN"+workOrderId, Site = "5" },                   
                }, FileType = "Planned_Move", ArgumentsToCallAPIs = setArgumentsToCallAPI }
            });
        }
        #endregion - Setup and Run Data Loads

        /// <summary>
        /// Wait for the Complete Job form to open
        /// </summary>
        /// <exception cref="TimeoutException"></exception>
        public void WaitForCompleteJobFormToOpen()
        {
            const int timeoutInSeconds = 600; // 10 minutes
            const int checkIntervalInSeconds = 2; // 2 seconds
            int elapsedTime = 0;

            while (elapsedTime < timeoutInSeconds)
            {
                try
                {
                    _completeJobForm = new CompleteJobForm($"Complete Job {TerminalId}");

                    if (_completeJobForm != null)
                    {
                        break; 
                    }
                }
                catch
                {
                    
                }
                // Wait for the specified interval before checking again
                Task.Delay(checkIntervalInSeconds * 1000).Wait();
                elapsedTime += checkIntervalInSeconds;
            }

            if (elapsedTime >= timeoutInSeconds)
            {
                throw new TimeoutException($"The form did not open within the timeout period of {timeoutInSeconds / 60} minutes.");
            }
        }
    }
}
