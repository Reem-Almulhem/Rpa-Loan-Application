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
    public class CodedTestCase1 : CodedWorkflow
    {

        [TestCase]
        public void Execute()
        {
            // Open the RPA Challenge website
            var app = uiAutomation.Open(Descriptors.Chrome__Rpa_Challenge_app.Chrome__Rpa_Challenge);

            // Fill in the form with sample data
            app.TypeInto(Descriptors.Chrome__Rpa_Challenge_app.Chrome__Rpa_Challenge.First_Name, "John");
            app.TypeInto(Descriptors.Chrome__Rpa_Challenge_app.Chrome__Rpa_Challenge.Last_Name, "Smith");
            app.TypeInto(Descriptors.Chrome__Rpa_Challenge_app.Chrome__Rpa_Challenge.Company_Name, "ACME Corporation");
            app.TypeInto(Descriptors.Chrome__Rpa_Challenge_app.Chrome__Rpa_Challenge.Role_in_Company, "Automation Specialist");
            app.TypeInto(Descriptors.Chrome__Rpa_Challenge_app.Chrome__Rpa_Challenge.Address, "123 Automation Lane, Tech City");
            app.TypeInto(Descriptors.Chrome__Rpa_Challenge_app.Chrome__Rpa_Challenge.Email, "john.smith@acme.corp");
            app.TypeInto(Descriptors.Chrome__Rpa_Challenge_app.Chrome__Rpa_Challenge.Phone_Number, "1234567890");

            // Click the submit button
            app.Click(Descriptors.Chrome__Rpa_Challenge_app.Chrome__Rpa_Challenge.Submit);
        }
    
    }
}