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
using MTNForms.FormObjects.Misc;
using PERFAutomationTests.DataObjects;
using MTNForms.FormObjects;
using MTNGlobal;
using MTNGlobal.EnumsStructs;

namespace PERFAutomationTests.TestCases.Performance_Tests
{
    [TestClass, TestCategory(TestCategories.MTN)]
    public class TestCase62136 : MTNBase
    {
        TrainEnquiryForm _trainEnquiryForm;
        WorkOrderEnquiryForm _workOrderEnquiryForm;
        WorkOrderOperationsForm _workOrderOperationsForm;
        ConfirmationFormYesNo _confirmationFormYesNo;
        NewWorkOrderForm _newWorkOrderForm;
        MoveWagonsForm _moveWagonsForm;
        TrainMaintenanceForm _trainMaintenanceForm;
        TrainDepartureForm _trainDepartureForm;
        RailOperationsForm _railOperationsForm;

        TimingDetails _overallTimings = new TimingDetails();
        TimingDetails _sectionTimings = new TimingDetails();

        static string _csvFilePath = string.Empty;
        const string TerminalId = "MTNQ";

        static ControlData _controlData;

        const string DataSourceFullPath = @".\Data\RailRelease.csv";

        [ClassInitialize]
        public static void ClassInitialize(TestContext testContext)
        {
            BaseClassInitialize_New(testContext);

            var machineName = Environment.MachineName;

            GetControlData(testContext);

            if (!_controlData.Run)
                return;

            var performanceDataLocation =
                testContext.GetRunSettingValue("PerformanceTestingLocationEUPRailProcessRelease");
            var fullPath = $"{performanceDataLocation}{machineName}.csv";
            Console.WriteLine($"fullPath: {fullPath}");

            if (!Directory.Exists(@".\Data"))
                Directory.CreateDirectory(@".\Data");


            File.Copy(fullPath, DataSourceFullPath, true);

            if (!File.Exists(DataSourceFullPath))
                throw new Exception("File 'RailRelease.csv' does not exist in the Data directory");

            _csvFilePath = $"{saveDirectory}TimingsLog_{Environment.MachineName}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.csv";

            //StartJMeter(@"\\cnwchcm24\cnwpod$\Releases\JMTFiles\PerformanceTesting\EUPRailProcessRelease\EUPRailProcessRelease.jmx");
            var jmeterPath =
                $"{testContext.GetRunSettingValue("PerformanceTestingLocationEUPRailProcessRelease")}EUPRailProcessRelease.jmx";
            StartJMeter(jmeterPath);

            Miscellaneous.WaitForSeconds(_controlData.DelayStartingByXSeconds + 61);  //120);

            Miscellaneous.GetCreateSaveCompareDirectoryName(testContext);

            // Delete the existing CSV file if it exists
            Miscellaneous.DeleteFile(_csvFilePath);

            // Create a header for the CSV file
            var header = "Start time of assigning the train and approving the Work Orders,End time of assigning the train and approving the Work Orders" +
                         ",Difference of time to assign the train and approve the work orders,Start time of planning the wagon,End time of planning the wagon" +
                         ",Difference of time to plan the wagon,Start time of arriving the train,End time of arriving the train" +
                         ",Difference of time to arrive the train,Start time of assigning releases to wagon,End time of assigning releases to wagon" +
                         ",Difference of time assigning releases to wagon,Start time to find the jobs,End time to find the jobs" +
                         ",Difference of time to find the job,Start time to allocate the jobs to gangs,End time to allocate the jobs to gangs" +
                         ",Total time taken to assign jobs to gangs" +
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
            "RailRelease#csv", DataAccessMethod.Sequential)]
        [TestMethod]
        public void PerformanceTestingTheRailReleaseProcess()
        {
            Console.WriteLine("************************* PerformanceTestingTheRailReleaseProcess");

            var railTestData = new RailReceiveReleaseData();
            railTestData.FromCSV(TestContext);

            Console.WriteLine($"Value: {railTestData.Value}");
            Console.WriteLine($"Rake: {railTestData.Rake}");
            Console.WriteLine($"Wagon Class: {railTestData.WagonClass}");
            Console.WriteLine($"Rail Area: {railTestData.RailArea}");
            Console.WriteLine($"Number Of Wagons: {railTestData.NumberOfWagons}");
            Console.WriteLine($"Cargo Items: {railTestData.CargoItems}");

            ExecuteTestForWorkOrderId(railTestData.Value, railTestData.WagonClass, railTestData.Rake, railTestData.RailArea, railTestData.NumberOfWagons, railTestData.CargoItems);

            TestContext.AddResultFile(_csvFilePath);
        }

        /// <summary>
        /// Get the control data row based on machine name and column Run set to true
        /// </summary>
        static void GetControlData(TestContext testContext)
        {
            var performanceDataLocation = testContext.GetRunSettingValue("PerformanceTestingLocationEUPRailProcessRelease");
            var fullPath = $"{performanceDataLocation}EUPRailProcessReleaseControl.csv";
            Console.WriteLine($"fullPath: {fullPath}");

            var performanceTestData =
                 ControlData.ConvertCSVToList(fullPath);

            _controlData = performanceTestData.FirstOrDefault(c => c.MachineToRunOn == Environment.MachineName);

            _controlData?.PrintDetails();
        }

        /// <summary>
        /// Test steps to execute
        /// </summary>
        /// <param name="trainId">Train to use for</param>
        private void ExecuteTestForWorkOrderId(string trainId, string wagonClass, string rakePosition, string railArea, string numberOfWagons, string cargoItems)
        {
            var varWorkOrderId = $"{wagonClass}{trainId}WGN";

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

            //Open Rail Operations form
            Console.WriteLine("Opening Rail Operations form...");

            Retry.WhileException(() =>
            {
                FormObjectBase.MainForm.OpenRailOperationsFromToolbar();
            }, TimeSpan.FromMinutes(1), null, true);

            Retry.WhileException(() =>
            {
                _railOperationsForm = new RailOperationsForm();
            }, TimeSpan.FromMinutes(1), null, true);

            Miscellaneous.WaitForSeconds(80);

            //Start Time to assign the train to the work order
            _overallTimings.SetStartTime();
            _sectionTimings.SetStartTime(_overallTimings.GetStartTime())
            .WriteStartTime("Start time of assigning the train and approving the Work Orders: ");

            //Open Work Order Enquiry form and action the work order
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
            Console.WriteLine($"Set Work Order Id: {varWorkOrderId}");

            Retry.WhileException(() =>
            {
                _workOrderEnquiryForm.txtWorkOrderId.SetValue(varWorkOrderId);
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

            Miscellaneous.WaitForSeconds(10);

            //Assigining a train and approving the work order
            for (int i = 1; i <= int.Parse(numberOfWagons); i++)
            {
                Console.WriteLine($"Assigning a train and approving the work order: {varWorkOrderId}{i}");
                
                Retry.WhileException(() =>
                {
                    _workOrderEnquiryForm.TblData.FindClickRow(
                    new[] { $"Work Order #^{varWorkOrderId}{i}" },
                    ClickType.DoubleClick);
                }, TimeSpan.FromMinutes(1), null, true);

                _newWorkOrderForm = new NewWorkOrderForm($"Cargo Work Order New Screen {TerminalId}");
                _newWorkOrderForm.GetTaskDetailsTab(@"Release");

                Retry.WhileException(() =>
                {
                    _newWorkOrderForm.cmbTrain.SetValue($"{wagonClass}{trainId}TRN", doDownArrow: true, searchSubStringTo: 6, additionalWaitTimeout: 1000);
                }, TimeSpan.FromMinutes(1), null, true);

                _newWorkOrderForm.btnSave.DoClick();

                Miscellaneous.WaitForSeconds(8);

                Retry.WhileException(() =>
                {
                    //Approve the Work Order
                    _workOrderEnquiryForm.TblData.FindClickRow(
                    new[] { $"Work Order #^{varWorkOrderId}{i}" },
                    ClickType.ContextClick);
                    _workOrderEnquiryForm.ContextMenuSelect(@"Set Approved");
                }, TimeSpan.FromMinutes(1), null, true);

                Console.WriteLine("Selected 'Set Approved' from context menu...");
            }

            //End time to assign the train and approve the work order using Work Order Enquiry form
            _sectionTimings.SetEndTime()
                .SetDoFirstTotalToTrue()
                .WriteEndTime("End time of assigning the train and approving the Work Orders: ")
                .WriteDifference("Difference of time to assign the train and approve the Work Orders: ")
                .AppendToFile(_csvFilePath)
                .SetDoFirstTotalToFalse();

            //Start Time to plan the wagon
            _sectionTimings.SetStartTime(_overallTimings.GetStartTime())
            .WriteStartTime("Start time of planning the wagon: ");

            //Open Train Enquiry form
            Console.WriteLine("Opening Train Enquiry form...");

            Retry.WhileException(() =>
            {
                FormObjectBase.MainForm.OpenTrainEnquiryFromToolbar();
            }, TimeSpan.FromMinutes(1), null, true);

            Retry.WhileException(() =>
            {
                _trainEnquiryForm = new TrainEnquiryForm($"{TrainEnquiryForm.FormTitle} {TerminalId}");
            }, TimeSpan.FromMinutes(1), null, true);

            _trainEnquiryForm.GetSearcherTab();

            //Search for the Train
            Console.WriteLine($"Search for the Train Id: {wagonClass}{trainId}TRN");

            Retry.WhileException(() =>
            {
                _trainEnquiryForm.txtTrainCode.SetValue($"{wagonClass}{trainId}TRN");
            }, TimeSpan.FromMinutes(1), null, true);

            _trainEnquiryForm.DoFindTrain();

            Retry.WhileException(() =>
            {
                // MTNControlBase.FindClickRowInTable(_trainEnquiryForm.tblTrain, $"Code^{wagonClass}{trainId}TRN", ClickType.DoubleClick);
                _trainEnquiryForm.TblTrain.FindClickRow([$"Code^{wagonClass}{trainId}TRN"], ClickType.DoubleClick);
            }, TimeSpan.FromMinutes(1), null, true);

            //Found the Train and open the Train Maintenance form
            Console.WriteLine("Found the Train and open the Train Maintenance form...");

            Retry.WhileException(() =>
            {
                _trainMaintenanceForm = new TrainMaintenanceForm();
            }, TimeSpan.FromMinutes(1), null, true);

            var numberOfWagonsInt = int.Parse(numberOfWagons);
            var wagonsToFind = new string[numberOfWagonsInt];
            for (var i = 0; i < numberOfWagonsInt; i++)
                wagonsToFind[i] = $"Wagon Number^{wagonClass}{trainId}WGN{i + 1}";

            Console.WriteLine("Finding the wagons...");

            Retry.WhileException(() =>
            {
                MTNControlBase.FindClickRowInTableMulti(_trainMaintenanceForm.TblWagon.GetElement(), wagonsToFind);

            }, TimeSpan.FromSeconds(20), null, true);

            Console.WriteLine("Plan the Wagons...");

            Retry.WhileException(() =>
            {
                _trainMaintenanceForm.DoMoveIt();
            }, TimeSpan.FromSeconds(20), null, true);

            _moveWagonsForm = new MoveWagonsForm();
            _moveWagonsForm.cmbMoveMode.SetValue(@"Planned");
            _moveWagonsForm.cmbRailArea.SetValue(railArea);
            _moveWagonsForm.cmbRailLine.SetValue(rakePosition);
            _moveWagonsForm.btnMove.DoClick();

            _sectionTimings.SetEndTime()
                .WriteEndTime("End time of planning the wagon: ")
                .WriteDifference("Difference of time to plan the wagon: ")
                .AppendToFile(_csvFilePath);

            Miscellaneous.WaitForSeconds(20);

            //Arrive the Train
            _trainMaintenanceForm.SetFocusToForm();

            Console.WriteLine("Arrive the Train...");

            Retry.WhileException(() =>
            {
                _trainMaintenanceForm.DoTrainHasArrived();
            }, TimeSpan.FromSeconds(20), null, true);

            //Start Time to arrive the train
            _sectionTimings.SetStartTime(_overallTimings.GetStartTime())
            .WriteStartTime("Start time of arriving the train: ");

            Retry.WhileException(() =>
            {
                ConfirmationFormOKwithText confirmationFormOKwithText = new ConfirmationFormOKwithText($"Train Arrival {TerminalId}", controlType: ControlType.Pane);
                confirmationFormOKwithText.btnOK.DoClick();

            }, TimeSpan.FromSeconds(20), null, true);

            _sectionTimings.SetEndTime()
               .WriteEndTime("End time of arriving the train: ")
               .WriteDifference("Difference of time to arrive the train: ")
               .AppendToFile(_csvFilePath);

            //Start Time to Assign releases to Wagon
            _sectionTimings.SetStartTime(_overallTimings.GetStartTime())
            .WriteStartTime("Start time of assigning releases to wagon: ");

            _railOperationsForm.SetFocusToForm();

            Console.WriteLine("Assigning releases to wagons...");

            Retry.WhileException(() =>
            {
                _railOperationsForm.radioBtnOutward.Click();
            }, TimeSpan.FromSeconds(20), null, true);

            _railOperationsForm.DoSelectTrainFromToolbar();

            _railOperationsForm.GetSelectRailArea();
            MTNControlBase.FindClickRowInList(_railOperationsForm.lstRailAreas, railArea);

            _railOperationsForm.btnShow.DoClick();

            for (int i = 1; i <= int.Parse(numberOfWagons); i++)
            {
                int multiplier = (i - 1) * 4 + 1;

                _railOperationsForm.PerformClickBasedOnRakePosition(rakePosition, multiplier);

                Retry.WhileException(() =>
                {
                    _railOperationsForm.contextMenu.MenuSelect($"{wagonClass}{trainId}WGN{i} Assign Bulk Release Detail");
                }, TimeSpan.FromSeconds(20), null, true);

                Miscellaneous.WaitForSeconds(2);

                AssignReleaseDetailToWagons assignReleaseDetailToWagons = new AssignReleaseDetailToWagons();

                Retry.WhileException(() =>
                {
                    // MTNControlBase.FindClickRowInTable(assignReleaseDetailToWagons.tblRelease, $"Release Number^{wagonClass}{trainId}WGN{i} Paper", xOffset: 50);
                    assignReleaseDetailToWagons.TblRelease.FindClickRow([$"Release Number^{wagonClass}{trainId}WGN{i} Paper"], xOffset: 50);

                    assignReleaseDetailToWagons.btnSave.DoClick();

                }, TimeSpan.FromSeconds(20), null, true);
            }

            _sectionTimings.SetEndTime()
            .WriteEndTime("End time of assigning releases to wagons: ")
            .WriteDifference("Difference of time to assigning releases to wagon: ")
            .AppendToFile(_csvFilePath);

            //Finding jobs using WO Operations form
            _sectionTimings.SetStartTime()
                 .WriteStartTime("Start time to find the jobs:");

            _workOrderOperationsForm.SetFocusToForm();

            Retry.WhileException(() =>
            {
                _workOrderOperationsForm.cmbOperationMode.SetValue(@"Rail");
            }, TimeSpan.FromSeconds(20), null, true);

            _workOrderOperationsForm.chkFilterCriteria.DoClick();
            _workOrderOperationsForm.GetFilterCriteria();
           /* Retry.WhileException(() =>
            {
                _workOrderOperationsForm.cmbShiftFrom.SetValue(@" ");
            }, TimeSpan.FromMinutes(1), null, true);

            Retry.WhileException(() =>
            {
                _workOrderOperationsForm.cmbShiftTo.SetValue(@" ");
            }, TimeSpan.FromMinutes(1), null, true);*/
            _workOrderOperationsForm.chkJobSheet.DoClick(false);
            _workOrderOperationsForm.cmbTrain.SetValue($"{wagonClass}{trainId}TRN", doDownArrow: true);
            _workOrderOperationsForm.btnSearch.DoClick();

            Retry.WhileException(() =>
            {
                _workOrderOperationsForm.GetTabTableGeneric(@"Unallocated");
            }, TimeSpan.FromSeconds(20), null, true);

            _sectionTimings.SetEndTime()
            .WriteEndTime("End time to find the job: ")
            .WriteDifference("Total time taken to find the job: ")
            .AppendToFile(_csvFilePath);

            //Start time to assign the jobs to gangs
            _sectionTimings.SetStartTime()
                 .WriteStartTime("Start time to assign the job to gangs: ");

            // Allocate jobs to gangs
            AllocateJobsToGangs(trainId, wagonClass, int.Parse(numberOfWagons));

           /* for (int i = 1; i <= int.Parse(numberOfWagons); i++)
            {
                Retry.WhileException(() =>
                {
                    MTNControlBase.FindClickRowInTable(_workOrderOperationsForm.tblGeneric, $"Job Type^Release Cargo - Rail~Train^{trainId}~Wagon^{wagonClass}{trainId}WGN{i}", ClickType.ContextClick, rowHeight: 16);
                    _workOrderOperationsForm.ContextMenuSelect(@"Allocate to job sheet...|RAILGANG");

                    Miscellaneous.WaitForSeconds(4);
                    _confirmationFormYesNo = new ConfirmationFormYesNo(@"Allocate to job sheet...");

                    Retry.WhileException(() =>
                    {
                        _confirmationFormYesNo.btnYes.DoClick();
                    }, TimeSpan.FromSeconds(30), null, true);

                }, TimeSpan.FromSeconds(60), null, true);

            }*/

            // End Time processing for jobs to gangs
            _sectionTimings.SetEndTime()
                .WriteEndTime("End time to assign the jobs to gangs:")
                .WriteDifference("Total time taken to assign jobs to gangs:")
            .AppendToFile(_csvFilePath);

            _workOrderOperationsForm.CloseForm();

            Miscellaneous.WaitForHours(2);
            /*_workOrderEnquiryForm.SetFocusToForm();

            // This method is to check if the work order is complete or not
            CheckIfTheWorkOrderIsComplete(numberOfWagons, varWorkOrderId);

            _workOrderEnquiryForm.CloseForm();
            _railOperationsForm.CloseForm();

            //_railOperationsForm.SetFocusToForm();

            //Miscellaneous.WaitForHours(2);

            // This method will check if the row is not present on the rail operations table lopping every 2min for max 2 hours and exit if the row not found
            //cargoId EXAMPLE format trainId=01MP40(MAX 5 characters), numberOfWagons=3, cargoItems=15
            //string cargoId = $"{trainId}{numberOfWagons}{cargoItems}-{trainId}{numberOfWagons}1";
            //_railOperationsForm.WaitForRowToAppear(cargoId);

            _trainMaintenanceForm.SetFocusToForm();
            _trainMaintenanceForm.DoTrainDeparture();

            Miscellaneous.WaitForSeconds(4);

            //Depart the Train
            _trainDepartureForm = new TrainDepartureForm($"Train Departure {TerminalId}");
            Miscellaneous.WaitForSeconds(5);
            _trainDepartureForm.GetDepartureDetails();
            _trainDepartureForm.chckboxConfirmOutwards.DoClick();
            _trainDepartureForm.GetReportDetails();
            _trainDepartureForm.chckboxPrintTrainManifest.DoClick(set: false);
            _trainDepartureForm.chckboxPrintCargoReport.DoClick(set: false);
            _trainDepartureForm.chckboxPrintPreview.DoClick(set: false);

            //Start time to depart the train
            _sectionTimings.SetStartTime()
                 .WriteStartTime("Start time before save to depart the train: ");

            _trainDepartureForm.btnSave.DoClick();

            //End Time to depart the train
            _sectionTimings.SetEndTime()
                .WriteEndTime("End time after save to depart the train: ")
                .WriteDifference("Total time taken to save to depart the train: ")
            .AppendToFile(_csvFilePath);

            Retry.WhileException(() =>
            {
                warningErrorForm = new WarningErrorForm(formTitle: $"Warnings for Clear Rail Rake {TerminalId}");
                warningErrorForm.btnSave.DoClick();
            }, TimeSpan.FromSeconds(20), null, true);*/

            //End Time taken for Whole Process
            _overallTimings.SetEndTime(_sectionTimings.GetEndTime())
                    //.SetDoFirstTotalToTrue()
                    .WriteDifference("Total time taken for the whole process: ")
                    .AppendToFileOverall(_csvFilePath)
                    .SetDoFirstTotalToTrue();
        }

        /// <summary>
        /// This method is to assign the release detail to the wagons
        /// </summary>
        /// <param name="trainId"></param>
        /// <param name="wagonClass"></param>
        /// <param name="numberOfWagons"></param>
        private void AllocateJobsToGangs(string trainId, string wagonClass, int numberOfWagons)
        {
            for (int i = 1; i <= numberOfWagons; i++)
            {
                AllocateJobToGang(trainId, wagonClass, i);
            }
        }

        /// <summary>
        /// This method is to allocate the job to the gang
        /// </summary>
        /// <param name="trainId"></param>
        /// <param name="wagonClass"></param>
        /// <param name="wagonNumber"></param>
        private void AllocateJobToGang(string trainId, string wagonClass, int wagonNumber)
        {
            Retry.WhileException(() =>
            {
                string searchCriteria = $"Job Type^Release Cargo - Rail~Train^{trainId}~Wagon^{wagonClass}{trainId}WGN{wagonNumber}";
                // MTNControlBase.FindClickRowInTable(_workOrderOperationsForm.tblGeneric, searchCriteria, ClickType.ContextClick, rowHeight: 16);
                _workOrderOperationsForm.TabGeneric.TableWithHeader.FindClickRow([searchCriteria], ClickType.ContextClick);
                _workOrderOperationsForm.ContextMenuSelect(@"Allocate to job sheet...|RAILGANG");

                Miscellaneous.WaitForSeconds(4);
                _confirmationFormYesNo = new ConfirmationFormYesNo(@"Allocate to job sheet...");

                Retry.WhileException(() =>
                {
                    _confirmationFormYesNo.btnYes.DoClick();
                }, TimeSpan.FromSeconds(30), null, true);

            }, TimeSpan.FromSeconds(60), null, true);
        }
        /*
                /// <summary>
                /// This method is to check if the work order is complete or not 
                /// </summary>
                /// <param name="numberOfWagons"></param>
                /// <param name="varWorkOrderId"></param>
                /// <exception cref="TimeoutException"></exception>
                public void CheckIfTheWorkOrderIsComplete(string numberOfWagons, string varWorkOrderId)
                {
                    const int timeoutInMinutes = 120; // 2 hours
                    const int checkIntervalInMinutes = 5; // 2 minutes
                    int elapsedTime = 0;

                    // Get the last work order ID
                    int totalWagonCount = int.Parse(numberOfWagons);
                    string lastWorkOrderId = $"{varWorkOrderId}{totalWagonCount}";
                    string[] rowDetails = new[] { $"Status^Complete~Work Order #^{lastWorkOrderId}" };

                    while (elapsedTime < timeoutInMinutes * 60)
                    {
                        var rowFound = _workOrderEnquiryForm.TblData.FindClickRow(rowDetails, ClickType.None, doAssert: false, searchType: SearchType.Exact);

                        if (string.IsNullOrEmpty(rowFound))
                        {
                            // If the last work order is complete, exit the loop
                            break;
                        }

                        // Wait for the next check interval
                        Task.Delay(checkIntervalInMinutes * 60 * 1000).Wait();
                        elapsedTime += checkIntervalInMinutes;
                    }

                    if (elapsedTime >= timeoutInMinutes * 60)
                    {
                        throw new TimeoutException("The last work order was not marked as complete within the timeout period.");
                    }
                }*/
    }

}



