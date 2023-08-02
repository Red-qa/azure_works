using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Net;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections;
using WpfApp1.model6._1;
using System.Web.Script.Serialization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Windows;
using Excel = Microsoft.Office.Interop.Excel;
using System.Diagnostics;

namespace WpfApp1
{

    class ApplicationViewModel : INotifyPropertyChanged
    {
        private TestRun selectedTestRun;
        private TestCaseResult selectedTestCaseResult;
        private TestRunStatistic testRunStatistic;
        private TestCaseResult[] testCaseResultsArray;
        private TeamSettingsIteration selectedTeamSettingsIteration;
        IFileService fileService;
        IDialogService dialogService;
        static string URL_BASE_RUNS = "https://opo-tfs.zav.mir/DefaultCollection/Playground/_apis/test/runs/";

        public ObservableCollection<TestCaseResult> TestCaseResults { get; set; }
        public ObservableCollection<TestRun> TestRuns { get; set; }
        public ObservableCollection<TeamSettingsIteration> Iterations { get; set; }
        public ObservableCollection<WorkItem> WorkInIteration { get; set; }
        public ObservableCollection<RunStatistic> RunStatistics { get; set; }

        private RelayCommand addCommand;
        private RelayCommand getIterations;
        private RelayCommand getIterationsAll;
        private RelayCommand removeCommand;
        private RelayCommand doubleCommand;
        private RelayCommand saveCommand;
        private RelayCommand openCommand;
        public RelayCommand AddCommand
        {
            get
            {
                return addCommand ??
                    (addCommand = new RelayCommand(obj =>
                    {
                        var reportExcel = new Report().Generate(TestCaseResults);
                        File.WriteAllBytes("Report.xlsx", reportExcel);
                        Process.Start("Excel.exe", "Report.xlsx");
                    }));
            }
        }

        public RelayCommand RemoveCommand
        {
            get
            {
                return removeCommand ??
                    (removeCommand = new RelayCommand(obj =>
                    {
                        TestCaseResult testCaseResult = obj as TestCaseResult;
                        if (testCaseResult != null)
                        {
                            TestCaseResults.Remove(testCaseResult);
                        }
                    },
                    (obj) => TestCaseResults.Count > 0
                    ));
            }
        }

        public RelayCommand DoubleCommand
        {
            get
            {
                return doubleCommand ??
                    (doubleCommand = new RelayCommand(obj =>
                    {
                        string id = selectedTestRun.id.ToString();
                        TestCaseResults.Clear();
                        testCaseResultsArray = requestWebApiTestResults(id);

                    }));
            }
        }


        public RelayCommand SaveCommand
        {
            get
            {
                return saveCommand ??
                    (saveCommand = new RelayCommand(obj =>
                    {
                        try
                        {
                            if (dialogService.SaveFileDialog() == true)
                            {
                                fileService.Save(dialogService.FilePath, TestCaseResults.ToList());
                                dialogService.ShowMessage(" Файл сохранен");
                            }
                        }
                        catch (Exception ex)
                        {
                            dialogService.ShowMessage(ex.Message);
                        }
                    }));
            }
        }

        public RelayCommand OpenCommand
        {
            get
            {
                return openCommand ??
                    (openCommand = new RelayCommand(obj =>
                    {
                        try
                        {
                            if (dialogService.OpenFileDialog() == true)
                            {
                                var TestCases = fileService.Open(dialogService.FilePath);
                                TestCases.Clear();
                                foreach (var p in TestCases)
                                    TestCases.Add(p);
                                dialogService.ShowMessage(" Файл открыт");
                            }
                        }
                        catch (Exception ex)
                        {
                            dialogService.ShowMessage(ex.Message);

                        }
                    }));
            }
        }
        public RelayCommand GetIterations
        {

            get
            {
                return getIterations ??
                    (getIterations = new RelayCommand(obj =>
                    {
                        ClearIteration();
                        requestWebApiIterations("?$timeframe=current&api-version=6.1-preview.1");

                    }));
            }
        }
        public RelayCommand GetIterationsAll {
            get
            {
                return getIterationsAll ??
                    (getIterationsAll = new RelayCommand(obj =>
                    {
                        ClearIteration();
                        requestWebApiIterations("?api-version=6.1-preview.1");

                    }));
            }
        }
        private void ClearIteration()
        {
            Iterations.Clear();
        }
        public TestRun SelectedTestRun
        {
            get { return selectedTestRun; }
            set
            {
                selectedTestRun = value;
                OnPropertyChanged("SelectedTestRun");
                string id = selectedTestRun.id.ToString();
                TestCaseResults.Clear();
                testCaseResultsArray = requestWebApiTestResults(id);
            }
        }
        public TestCaseResult SelectedTestCaseResult
        {
            get { return selectedTestCaseResult; }
            set
            {
                selectedTestCaseResult = value;
                OnPropertyChanged("SelectedTestCaseResult");

            }
        }
        public TeamSettingsIteration SelectedTeamSettingsIteration
        {
            get { return selectedTeamSettingsIteration; }
            set
            {
                selectedTeamSettingsIteration = value;
                OnPropertyChanged("SelectedTeamSettingsIteration");
                if (value !=null) 
                    requestWebApiIterationWorksList(value.id);
            }
        }

        public ApplicationViewModel(IDialogService dialogService, IFileService fileService)
        {
            this.dialogService = dialogService;
            this.fileService = fileService;
            TestCaseResults = new ObservableCollection<TestCaseResult>();
            TestRuns = new ObservableCollection<TestRun>();
            Iterations = new ObservableCollection<TeamSettingsIteration>();
            requestWebApiTestRuns();
            requestWebApiIterations("?api-version=6.1-preview.1");
        }
        public TestCaseResult[] requestWebApiTestResults(string id)
        {
            string url61 = URL_BASE_RUNS + id + "/results";
            string urlParameters61 = "?api-version=6.1-preview.3";

            WebRequest request = WebRequest.Create(url61 + urlParameters61);

            request.Credentials = CredentialCache.DefaultCredentials;
            WebResponse response = request.GetResponse();

            string responseFromServer;
            using (Stream dataStream = response.GetResponseStream())
            {
                StreamReader reader = new StreamReader(dataStream);
                responseFromServer = reader.ReadToEnd();
            }

            response.Close();

            var data = JObject.Parse(responseFromServer);

            string value = data["value"].ToString().Replace("\r\n", "");

            TestCaseResult[] testrun = JsonConvert.DeserializeObject<TestCaseResult[]>(value);
            foreach (TestCaseResult testcaseres in testrun)
            {
                TestCaseResults.Add(testcaseres);

            }
            return testrun;
        }
        public void requestWebApiTestRuns()
        {
            string url61 = "https://opo-tfs.zav.mir/DefaultCollection/Playground/_apis/test/runs";
            string urlParameters61 = "?api-version=6.1-preview.3";
            WebRequest request = WebRequest.Create(url61 + urlParameters61);

            request.Credentials = CredentialCache.DefaultCredentials;
            WebResponse response = request.GetResponse();

            string responseFromServer;
            using (Stream dataStream = response.GetResponseStream())
            {
                StreamReader reader = new StreamReader(dataStream);
                responseFromServer = reader.ReadToEnd();
            }

            response.Close();

            var data = JObject.Parse(responseFromServer);

            string value = data["value"].ToString().Replace("\r\n", "");

            TestRun[] testruns = JsonConvert.DeserializeObject<TestRun[]>(value);
            foreach (TestRun testrun in testruns)
            {
                TestRuns.Add(testrun);
            }
        }

        public void requestWebApiIterations(String urlParameter)
        {
            string url61 = "https://opo-tfs.zav.mir/IL120_Testing/Работы%20ИЛ/_apis/work/teamsettings/iterations";
            string urlParameters61 = urlParameter;

            string responseFromServer;
            responseFromServer = webRequest(url61 + urlParameters61);

            var data = JObject.Parse(responseFromServer);
            int count = (int)data["count"];

            string value = data["value"].ToString().Replace("\r\n", "");
            TeamSettingsIteration[] iterations = JsonConvert.DeserializeObject<TeamSettingsIteration[]>(value);

            foreach (TeamSettingsIteration iteration in iterations)
            {
                Iterations.Add(iteration);
            }

        }
        public void requestWebApiIterationWorksList(String id)
        {
            string url61 = "https://opo-tfs.zav.mir/IL120_Testing/Работы%20ИЛ/_apis/work/teamsettings/iterations/";
            string urlParameters61 = "/workitems?api-version=6.1-preview.1";

            string responseFromServer;
            responseFromServer = webRequest(url61 + id + urlParameters61);

            IterationWorkItems workItems = JsonConvert.DeserializeObject<IterationWorkItems>(responseFromServer);

            WorkInIteration = new ObservableCollection<WorkItem>();
            ObservableCollection<FieldsModel> WorksFields = new ObservableCollection<FieldsModel>();
            int workId = -1;
            StreamWriter f = new StreamWriter("Report.txt");
            foreach (WorkItemLink workItem in workItems.workItemRelations)
            {

                if (workItem.source != null & workItem.target != null)
                {
                    workId = workItem.target.id;
                    responseFromServer = webRequest(workItem.target.url);
                    WorkItem item = JsonConvert.DeserializeObject<WorkItem>(responseFromServer);
                    WorkInIteration.Add(item);
                    FieldsModel fields = JsonConvert.DeserializeObject<FieldsModel>(item.fields.ToString());
                    WorksFields.Add(fields);
                }
            }
            foreach (FieldsModel field in WorksFields) {
                if (field.SystemCreatedBy.displayName.Contains("Краснокуц") & field.SystemState.Equals("Active"))
                {
                    f.WriteLine(field.SystemTitle);
                }
              
                if (field.SystemCreatedBy.displayName.Contains("Краснокуц") & field.SystemState.Equals("Closed"))
                {
                    f.WriteLine(field.SystemTitle + "  - Завершено");
                }
            }
            f.Close();
            Process.Start("notepad.exe", "Report.txt");
        }

        //https://opo-tfs.zav.mir/DefaultCollection/Playground/_apis/test/Runs/80047/results/100000?detailsToInclude=Iterations&api-version=6.1-preview.6
        public void requestWebApiTestResultIteration(string idRun, string idTestcase)
        {
            string url61 = URL_BASE_RUNS + idRun + "/results/" + idTestcase;
            string urlParameters61 = "?detailsToInclude=Iterations&api-version=6.1-preview.6";
            string url_Request = url61 + urlParameters61;

            TestCaseResult testResult = JsonConvert.DeserializeObject<TestCaseResult>(webRequest(url_Request));


        }
        private string webRequest(String url)
        {
            WebRequest request = WebRequest.Create(url);

            request.Credentials = CredentialCache.DefaultCredentials;
            WebResponse response = request.GetResponse();

            string responseFromServer;
            using (Stream dataStream = response.GetResponseStream())
            {
                StreamReader reader = new StreamReader(dataStream);
                responseFromServer = reader.ReadToEnd();
            }

            response.Close();
            return responseFromServer;

        }

        private void OnPropertyChanged([CallerMemberName] string prop = "")

        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }


}
