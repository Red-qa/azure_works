using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    class JsonFileService : IFileService
    {
        public List<TestCaseResult> Open(string filename)
        {
            List<TestCaseResult> testCaseResults = new List<TestCaseResult>();
            DataContractJsonSerializer jsonFormatter = new DataContractJsonSerializer(typeof(List<TestCaseResult>));
            using (FileStream fs = new FileStream(filename, FileMode.OpenOrCreate))
            {
                testCaseResults = jsonFormatter.ReadObject(fs) as List<TestCaseResult>;
            }
            return testCaseResults;
        }

        public void Save(string filename, List<TestCaseResult> phoneList)
        {
            DataContractJsonSerializer jsonFormatter = new DataContractJsonSerializer(typeof(List<TestCaseResult>));
            using (FileStream fs = new FileStream(filename, FileMode.Create))
            {
                jsonFormatter.WriteObject(fs, phoneList);
            }
        }
    }
}
