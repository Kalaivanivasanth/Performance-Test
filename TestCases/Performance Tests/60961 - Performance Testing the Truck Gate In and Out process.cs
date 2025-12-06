using FlaUI.Core.WindowsAPI;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MTNBaseClasses.BaseClasses.MasterTerminal;
using MTNForms.Controls;
using MTNForms.FormObjects.Gate_Functions.Road_Gate;
using MTNForms.FormObjects.Yard_Functions.Road_Operations;
using MTNUtilityClasses.Classes;
using Keyboard = MTNUtilityClasses.Classes.MTNKeyboard;
using System;
using MTNForms.FormObjects;
using DataObjects.LogInOutBO;
using DataObjects;
using MTNGlobal.EnumsStructs;

namespace PERFAutomationTests.TestCases.Performance_Tests
{
    [TestClass, TestCategory(TestCategories.MTN)]
    public class TestCase60961 : MTNBase
    {

        RoadGateDetailsReleaseForm _roadGateDetailsReleaseForm;

        const string TerminalId = "MTNQ";
        const string TestCaseNumber = @"60961";
        const string username = "PERFUSER";

        [ClassInitialize]
        public static void ClassInitialize(TestContext testContext)
        {
            searchFor = @"_60961_";
            BaseClassInitialize_New(testContext);
        }

        [TestInitialize]
        public new void TestInitialize() { }

        [TestCleanup]
        public new void TestCleanup()
        {
            base.TestCleanup();
        }


        void MTNInitialize()
        {
            TestRunDO.GetInstance().SetKillBPGToFalse();
            TestRunDO.GetInstance().SetDoResetConfigsToFalse();
            LogInto<MTNLogInOutBO>(username, terminal: TerminalId);

        }

        [TestMethod]
        public void PerformanceTestingTruckGateInAndOutProcess()
        {
            MTNInitialize();

            for (int i = 1; i <= 30; i++)
            {
                string cargoId = $"JLG{TestCaseNumber}A{i:00}";
                ExecuteTestForCargoId(cargoId);
            }
        }

        private void ExecuteTestForCargoId(string cargoId)
        {

            DateTime startTimeGateIn = DateTime.Now;
            Console.WriteLine($"startTime of Truck Gate In Process: {startTimeGateIn}");

            FormObjectBase.MainForm.OpenRoadGateFromToolbar();
            roadGateForm = new RoadGateForm(formTitle: $"Road Gate {TerminalId}", vehicleId: TestCaseNumber);
            roadGateForm.SetRegoCarrierGate(TestCaseNumber);

            DateTime endTimeRegoDetails = DateTime.Now;
            Console.WriteLine($"endTime to enter Registration details: {endTimeRegoDetails}");

            Console.WriteLine($"Difference of time to enter registration details: {endTimeRegoDetails.Subtract(startTimeGateIn).TotalMinutes}");

            DateTime startTimeCargoDetails = DateTime.Now;
            Console.WriteLine($"startTime to enter Cargo Details on the Release empty container form: {startTimeCargoDetails}");
            roadGateForm.btnReleaseEmpty.DoClick();

            _roadGateDetailsReleaseForm = new RoadGateDetailsReleaseForm($"Release Empty Container  {TerminalId}");

            // Step 8 - 10
            _roadGateDetailsReleaseForm.TxtCargoId.SetValue(cargoId);
            Keyboard.Press(VirtualKeyShort.TAB);

            Assert.IsTrue(_roadGateDetailsReleaseForm.TxtCargoId.GetText().Equals(cargoId),
                @"TestCase60961 - Cargo ID - Actual: " + _roadGateDetailsReleaseForm.TxtCargoId.GetText() +
                $" doesn't match Expected: {cargoId}");


            _roadGateDetailsReleaseForm.BtnSave.DoClick();

            roadGateForm.SetFocusToForm();
            // MTNControlBase.FindClickRowInTable(roadGateForm.tblGateItems, @"Type^Release Empty~Detail^" + cargoId + "; MSL; 2210");
            roadGateForm.TblGateItems.FindClickRow(["Type^Release Empty~Detail^" + cargoId + "; MSL; 2210"]);

            DateTime endTimetoSaveCargoDetails = DateTime.Now;
            Console.WriteLine($"endTime to save the cargo details on the Release empty container form: {endTimetoSaveCargoDetails}");

            Console.WriteLine($"Difference of time to save the cargo details: {endTimetoSaveCargoDetails.Subtract(startTimeCargoDetails).TotalMinutes}");

            DateTime startTimeBeforeSave = DateTime.Now;
            Console.WriteLine($"startTime before save: {startTimeBeforeSave}");

            roadGateForm.btnSave.DoClick();

            DateTime endTimeAfterSave = DateTime.Now;
            Console.WriteLine($"End Time after save: {endTimeAfterSave}");

            Console.WriteLine($"Difference of time for the Big Save: {endTimeAfterSave.Subtract(startTimeBeforeSave).TotalMinutes}");

            roadGateForm.CloseForm();

            DateTime endTimeGateIn = DateTime.Now;
            Console.WriteLine($"endTime of the Truck Gate In Process: {endTimeGateIn}");
            Console.WriteLine($"Difference of time for the Truck Gate in Process: {endTimeGateIn.Subtract(startTimeGateIn).TotalMinutes}");

            // Step 20 - 23
            DateTime startTimeGateOut = DateTime.Now;
            Console.WriteLine($"startTime of Truck Gate Out process: {startTimeGateOut}");

            RoadOperationsForm.OpenMoveAllCargoAndRoadExit($"Road Operations {TerminalId}", new[] { TestCaseNumber });

            DateTime endTimeGateOut = DateTime.Now;
            Console.WriteLine($"endTime of the Truck Gate Out Process: {endTimeGateOut}");
            Console.WriteLine($"Difference of time : {endTimeGateOut.Subtract(startTimeGateOut).TotalMinutes}");

            Console.WriteLine($"Total time taken for the truck gate in and out process : {endTimeGateOut.Subtract(startTimeGateIn).TotalMinutes} minutes");
        }
    }

    }


