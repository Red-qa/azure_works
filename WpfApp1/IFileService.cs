using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    interface IFileService
    {
        List<TestCaseResult> Open(string filename);
        void Save(string filename, List<TestCaseResult> phoneList);
    }
}
