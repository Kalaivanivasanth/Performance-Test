using Microsoft.VisualStudio.TestTools.UnitTesting;
using MTNBaseClasses.BaseClasses.MasterTerminal;
using MTNForms.Controls;
using MTNForms.FormObjects.Gate_Functions.Road_Gate;
using MTNUtilityClasses.Classes;
using DataObjects.LogInOutBO;
using DataObjects;
using MTNForms.FormObjects.Yard_Functions.Work_Order;
using MTNForms.FormObjects.Message_Dialogs;
using System.IO;
using System;
using System.Linq;
using FlaUI.Core.Tools;
using PERFAutomationTests.DataObjects;
using MTNForms.FormObjects;
using MTNForms.FormObjects.Yard_Functions.Road_Operations;
using MTNForms.FormObjects.Gate_Functions;
using MTNGlobal;
using MTNGlobal.EnumsStructs;

namespace PERFAutomationTests.TestCases.Performance_Tests
{
    [TestClass, TestCategory(TestCategories.MTN)]
    public class TestCase61120 : MTNBase
    {
        WorkOrderEnquiryForm _workOrderEnquiryForm;
        WorkOrderOperationsForm _workOrderOperationsForm;
        ConfirmationFormYesNo _confirmationFormYesNo;
        RoadGatePickerForm _roadGatePickerForm;
        RoadExitForm _roadExitForm;

        TimingDetails _overallTimings = new TimingDetails();
        TimingDetails _sectionTimings = new TimingDetails();
        TimingDetails _gateInTimings = new TimingDetails();

        static string _csvFilePath = string.Empty;
        const string TerminalId = "MTNQ";
       
        static ControlData _controlData;

        const string DataSourceFullPath = @".\Data\GateReceive.csv";

        [ClassInitialize]
        public static void ClassInitialize(TestContext testContext)
        {
            BaseClassInitialize_New(testContext);

            var machineName = Environment.MachineName;

            GetControlData(testContext);

            if (!_controlData.Run)
                return;

            var performanceDataLocation =
                testContext.GetRunSettingValue("PerformanceTestingLocationEUPGateProcess");
            var fullPath = $"{performanceDataLocation}{machineName}.csv";
            Console.WriteLine($"fullPath: {fullPath}");

            if (!Directory.Exists(@".\Data"))
                Directory.CreateDirectory(@".\Data");

            File.Copy(fullPath, DataSourceFullPath, true);

            if (!File.Exists(DataSourceFullPath))
                throw new Exception("File 'GateReceive.csv' does not exist in the Data directory");

            _csvFilePath = $"{saveDirectory}TimingsLog_{Environment.MachineName}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.csv";

            var jmeterPath =
                $"{testContext.GetRunSettingValue("PerformanceTestingLocationEUPGateProcess")}EUPGateProcess.jmx";
            StartJMeter(jmeterPath);
            //StartJMeter(@"\\cnwchcm24\cnwpod$\Releases\JMTFiles\PerformanceTesting\EUPGateProcess\EUPGateProcess.jmx");

            Miscellaneous.WaitForSeconds(_controlData.DelayStartingByXSeconds + 61);  //120);

            Miscellaneous.GetCreateSaveCompareDirectoryName(testContext);

            //Delete the existing CSV file if it exists
            Miscellaneous.DeleteFile(_csvFilePath);

            //Create a header for the CSV file
            var header = "Start time of searching the Work Order,End time of searching the Work Order,Difference of time to search for the work order" +
                            ",Start time of approving the Work Order,End time of approving the Work Order,Difference of time to approve the work order" +
                            ",startTime of Truck Gate In Process,endTime to enter Registration details,Difference of time to enter registration details" +
                            ",startTime before save,End Time after save,Time for Big Save" +
                            ",endTime of the Truck Gate In Process,Total time for the Truck Gate in Process" +
                            ",Start time to find the job,End time to find the job,Difference of time to find the job" +
                            ",Start time to allocate the job to gangs,End time to allocate the job to gangs,Total time taken to allocate jobs to gangs" +
                            ",Start time to process the road exit,End time to process the road exit,Total time taken to process the road exit (seconds)" +
                            ",Total time taken for the whole process (seconds)\r\n";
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
           "GateReceive#csv", DataAccessMethod.Sequential)]
        [TestMethod]
        public void PerformanceTestingGateInProcessUsingWorkOrders()
        {
            Console.WriteLine("************************* PerformanceTestingTheGateProcess");
           
            var regoTestData = new TestData();
            regoTestData.FromCSV(TestContext);

            Console.WriteLine($"Value: {regoTestData.Value}");
            Console.WriteLine($"Cargo Items: {regoTestData.CargoItems}");
            ExecuteTestForWorkOrderId(regoTestData.Value, regoTestData.CargoItems);

            TestContext.AddResultFile(_csvFilePath);
        }

       /// <summary>
       /// Get the control data row based on machine name and column Run set to true
       /// </summary>
       static void GetControlData(TestContext testContext)
       {
           var performanceDataLocation = testContext.GetRunSettingValue("PerformanceTestingLocationEUPGateProcess");
           var fullPath = $"{performanceDataLocation}EUPGateProcessControl.csv";
           Console.WriteLine($"fullPath: {fullPath}");

          var performanceTestData =
               ControlData.ConvertCSVToList(fullPath);

            _controlData = performanceTestData.FirstOrDefault(c => c.MachineToRunOn == Environment.MachineName);

            _controlData?.PrintDetails();
        }
            
        /// <summary>
        /// Test steps to execute
        /// </summary>
        /// <param name="vehicleId">Vehicle to run for</param>=     
        private void ExecuteTestForWorkOrderId(string vehicleId, string cargoItems)
        {
            var varWorkOrderID = "VBS" + vehicleId;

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

           /* //Open Road Operations form
            Console.WriteLine("Opening Road Operations form...");

            Retry.WhileException(() =>
            {
                FormObjectBase.MainForm.OpenRoadOperationsFromToolbar();
            }, TimeSpan.FromMinutes(1), null, true);

            Retry.WhileException(() =>
            {
                roadOperationsForm = new RoadOperationsForm($"{RoadOperationsForm.FormTitle} {TerminalId}");
            }, TimeSpan.FromMinutes(1), null, true);*/

            //Start Time to search for the the work order using Work Order Enquiry form
            _overallTimings.SetStartTime();
            _sectionTimings.SetStartTime(_overallTimings.GetStartTime())
                .WriteStartTime("Start time of searching the Work Order: ");

            //Open Work Order Enquiry form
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

            //Search for the Work Order
            Console.WriteLine($"Set Work Order Id: {varWorkOrderID}");

            Retry.WhileException(() =>
            {
                _workOrderEnquiryForm.txtWorkOrderId.SetValue(varWorkOrderID);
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

            _sectionTimings.SetEndTime()
                .SetDoFirstTotalToTrue()
                .WriteEndTime("End Time of searching the work order: ")
                .WriteDifference("Difference of time for searching the work order: ")
                .AppendToFile(_csvFilePath)
                .SetDoFirstTotalToFalse();

            //Start time of approving the work order
            _sectionTimings.SetStartTime()
                .WriteStartTime("Start Time of approving the work order: ");

            Miscellaneous.WaitForSeconds(3);

            //Approve the Work Order
            Console.WriteLine($"Approving Work Order: {varWorkOrderID}");

            Retry.WhileException(() =>
            {
                _workOrderEnquiryForm.TblData.FindClickRow(
                new[] { $"Work Order #^{varWorkOrderID}" },
                ClickType.ContextClick);
                _workOrderEnquiryForm.ContextMenuSelect(@"Set Approved");
            }, TimeSpan.FromMinutes(1), null, true);

            Console.WriteLine("Selected 'Set Approved' from context menu...");

            //End time to approving the work order
            _sectionTimings.SetEndTime()
               .WriteEndTime("End Time of approving the work order: ")
               .WriteDifference("Difference of time for approving the work order: ")
               .AppendToFile(_csvFilePath);

            //Start time of the gate in process
            _gateInTimings.SetStartTime()
               .WriteStartTime("Start Time of Truck Gate In Process:");
            _sectionTimings.SetStartTime(_gateInTimings.GetStartTime());

            //Open Road Gate form
            Console.WriteLine("Opening Road Gate Form...");

            Retry.WhileException(() =>
            {
                FormObjectBase.MainForm.OpenRoadGateFromToolbar();
            }, TimeSpan.FromMinutes(1), null, true);

            Miscellaneous.WaitForSeconds(3);

            Retry.WhileException(() =>
            {
                roadGateForm = new RoadGateForm($"{RoadGateForm.FormTitle} {TerminalId}");
            }, TimeSpan.FromMinutes(1), null, true);

            //Enter Rego details
            Console.WriteLine($"Set registration details for vehicle ID: {vehicleId}");

            roadGateForm.SetRegoCarrierGate(vehicleId, waitTime: 180, checkForMatch: true);

            Retry.WhileException(() =>
            {
                roadGateForm.txtNewItem.SetValue("VBS" + vehicleId);
            }, TimeSpan.FromMinutes(1), null, true);

            Console.WriteLine($"Entered new item: VBS{vehicleId}");

            Miscellaneous.WaitForSeconds(10);

            Retry.WhileException(() =>
            {
                _roadGatePickerForm = new RoadGatePickerForm("Picker");
            }, TimeSpan.FromMinutes(1), null, true);

            Console.WriteLine("Opened Road Gate Picker Form...");

            _roadGatePickerForm.chkMatchPrenotesByBookingItem.DoClick();
            _roadGatePickerForm.btnSelectAll.DoClick();
            _roadGatePickerForm.btnCreateJobsForSelected.DoClick();

            Console.WriteLine("Created jobs for selected items...");

            Miscellaneous.WaitForSeconds(6);

            //End time to enter the rego details and create jobs for selected items
            _sectionTimings.SetEndTime()
                 .WriteEndTime("endTime to enter Registration details:")
                 .WriteDifference("Difference of time to enter registration details:")
                 .AppendToFile(_csvFilePath);

            //Start time before big save on the road gate form
            _sectionTimings.SetStartTime()
                .WriteStartTime("Start Time before save:");

            roadGateForm.SetFocusToForm();
            roadGateForm.btnSave.DoClick();

            Console.WriteLine("Clicked on Big Save on the Road Gate form...");

            Miscellaneous.WaitForSeconds(30);

            //End time before big save on the road gate form
            _sectionTimings.SetEndTime()
                .WriteEndTime("End Time after save:")
                .WriteDifference("Difference of time for the Big Save:")
                .AppendToFile(_csvFilePath);

            roadGateForm.CloseForm();

            //End time of the gate in process
            _gateInTimings.SetEndTime()
                 .WriteEndTime("End Time of the Truck Gate In Process:")
                 .WriteDifference("Total time for the Truck Gate in Process:")
                 .AppendToFileGateIn(_csvFilePath);

            //Finding the jobs on the WO Operations form
            _sectionTimings.SetStartTime()
                 .WriteStartTime("Start time to find the job: ");

            _workOrderOperationsForm.SetFocusToForm();

            Console.WriteLine("Filtering the criteria on the WO opeartions form...");

            Retry.WhileException(() =>
            {
                _workOrderOperationsForm.cmbOperationMode.SetValue(@"Road");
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

            _workOrderOperationsForm.chkJobSheet.DoClick(false);
            _workOrderOperationsForm.btnSearch.DoClick();

            Console.WriteLine("Go to the Unallocated tab...");

            Retry.WhileException(() =>
            {
                _workOrderOperationsForm.GetTabTableGeneric(@"Unallocated");
            }, TimeSpan.FromMinutes(1), null, true);

            Miscellaneous.WaitForSeconds(8);

            //End time to find the job
            _sectionTimings.SetEndTime()
              .WriteEndTime("End time to find the job: ")
              .WriteDifference("Total time taken to find the job: ")
              .AppendToFile(_csvFilePath);

            //Start time to allocate the job to gang
            _sectionTimings.SetStartTime()
                .WriteStartTime("Start time to allocate the job to gang: ");

            Console.WriteLine("Allocating job to gang...");

            Retry.WhileException(() =>
            {
                // MTNControlBase.FindClickRowInTable(_workOrderOperationsForm.tblGeneric, @"Job Type^Receive Cargo - Road~Vehicle Id^" + vehicleId + "", ClickType.ContextClick, rowHeight: 16);
                _workOrderOperationsForm.TabGeneric.TableWithHeader.FindClickRow(["Job Type^Receive Cargo - Road~Vehicle Id^" + vehicleId + ""], ClickType.ContextClick);
                _workOrderOperationsForm.ContextMenuSelect(@"Allocate to job sheet...|ROADGANG");

                Miscellaneous.WaitForSeconds(8);
                _confirmationFormYesNo = new ConfirmationFormYesNo(@"Allocate to job sheet...");

                Retry.WhileException(() =>
                {
                    _confirmationFormYesNo.btnYes.DoClick();
                }, TimeSpan.FromSeconds(30), null, true);

            }, TimeSpan.FromMinutes(1), null, true, "Unable to allocate the job");

            // End Time to allocate the job to gangs
            _sectionTimings.SetEndTime()
            .WriteEndTime("End time to allocate the job to gangs:")
            .WriteDifference("Total time taken to allocate the job to gangs:")
            .AppendToFile(_csvFilePath);

            _workOrderEnquiryForm.CloseForm();

            //roadOperationsForm.SetFocusToForm();

            //Start time for processing the Road Exit
            _sectionTimings.SetStartTime()
                .WriteStartTime("Start time to process the road exit:");

            Retry.WhileException(() =>
            {
                FormObjectBase.MainForm.OpenRoadExitFromToolbar();
            }, TimeSpan.FromMinutes(1), null, true);

            Miscellaneous.WaitForSeconds(2);

            Retry.WhileException(() =>
            {
                _roadExitForm = new RoadExitForm($"Road Exit {TerminalId}");
            }, TimeSpan.FromMinutes(1), null, true);

            Console.WriteLine("Road Exit form opened...");

            _roadExitForm.WaitForRowToAppear(vehicleId);

            Console.WriteLine($"Verified vehicle ID {vehicleId} and processed road exit...");

            _workOrderOperationsForm.CloseForm();

            //End Time processing for Road Exit
            _sectionTimings.SetEndTime()
                .WriteEndTime("End time to process the road exit:")
                .WriteDifference("Total time taken to process the road exit:")
                .AppendToFile(_csvFilePath);

            // End Time processing for Whole Process
            _overallTimings.SetEndTime(_sectionTimings.GetEndTime())
                //.SetDoFirstTotalToTrue()
                .WriteDifference("Total time taken for the whole process: ")
                .AppendToFileOverall(_csvFilePath)
                .SetDoFirstTotalToTrue();  
        }
    } 
}


