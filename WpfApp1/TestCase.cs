using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    //[DataContract(Name = "TestCase")]
    class TestCase : INotifyPropertyChanged
    {
       // [DataMember(Name = "TestCaseNumber")]
        private string testCaseNumber;
      //  [DataMember(Name = "Title")]
        private string title;
      //  [DataMember(Name = "Status")]
        private string status;

        public string TestCaseNumber
        {
            get { return testCaseNumber; }
            set
            {
                title = value;
                OnPropertyChanged("TestCaseNumber");
            }
        }

        public string Title
        {
            get { return title; }
            set
            {
                title = value;
                OnPropertyChanged("Title");
            }
        }

        public string Status
        {
            get { return status; }
            set
            {
                status = value;
                OnPropertyChanged("Status");
            }
        }

        private void OnPropertyChanged([CallerMemberName]string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
