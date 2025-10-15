using System;
using System.Collections.Generic;
using System.Data;
using Testcloud.ObjectRepository;
using UiPath.Activities.System.Jobs.Coded;
using UiPath.CodedWorkflows;
using UiPath.Core;
using UiPath.Core.Activities.Storage;
using UiPath.Orchestrator.Client.Models;
using UiPath.Testing;
using UiPath.Testing.Activities.Api.Models;
using UiPath.Testing.Activities.Models;
using UiPath.Testing.Activities.TestData;
using UiPath.Testing.Activities.TestDataQueues.Enums;
using UiPath.Testing.Enums;
using UiPath.UIAutomationNext.API.Contracts;
using UiPath.UIAutomationNext.API.Models;
using UiPath.UIAutomationNext.Enums;

namespace Testcloud
{
    public class CodedTestCase : CodedWorkflow
    {
        [TestCase]
        public void Execute()
        {
            // Arrange
            Log("Test run started for CodedTestCase.");





            var app = uiAutomation.Open(Descriptors.Chrome__UiBank_Loan_Apply_app.Chrome__UiBank_Loan_Apply);






            //i want to automate loan application in uibankh websitefill in the relavent details using any sample data take the ui element from the object respiorityvar app = uiAutomation.Open(Descriptors.Chrome__UiBank_Loan_Apply_app.Chrome__UiBank_Loan_Apply);
            app.TypeInto(Descriptors.Chrome__UiBank_Loan_Apply_app.Chrome__UiBank_Loan_Apply.Email_Address_of_Reques_, "test.user@uipath.com");
            app.TypeInto(Descriptors.Chrome__UiBank_Loan_Apply_app.Chrome__UiBank_Loan_Apply.Loan_Amount_Requested, "50000");
            app.SelectItem(Descriptors.Chrome__UiBank_Loan_Apply_app.Chrome__UiBank_Loan_Apply.Loan_Term, "5");
            app.TypeInto(Descriptors.Chrome__UiBank_Loan_Apply_app.Chrome__UiBank_Loan_Apply.Current_Yearly_Income___, "120000");
            app.TypeInto(Descriptors.Chrome__UiBank_Loan_Apply_app.Chrome__UiBank_Loan_Apply.Age, "35");
            app.Click(Descriptors.Chrome__UiBank_Loan_Apply_app.Chrome__UiBank_Loan_Apply.Submit_Loan_Application);

            // Act
            // For accessing UI Elements from Object Repository, you can use the Descriptors class e.g:
            // var screen = uiAutomation.Open(Descriptors.MyApp.FirstScreen);
            // screen.Click(Descriptors.MyApp.FirstScreen.SettingsButton);

            // Assert
            // To start using activities, use IntelliSense (CTRL + Space) to discover the available services, e.g. testing.VerifyExpression(...).
        }
    }
}