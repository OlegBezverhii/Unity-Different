using System.ComponentModel;

namespace UnityDiff
{
	public class IOSLineRow : INotifyPropertyChanged
	{
		public string IP { get; set; }
		public string Description { get; set; }
		public string RDMaster { get; set; }
		public string RDCount { get; set; }
		public string WRMaster { get; set; }
		public string WRCount { get; set; }
		public string HealthTimeOut { get; set; }
		public string RepRate { get; set; }
		public ElementCompareStatus Status { get; set; }

		public event PropertyChangedEventHandler PropertyChanged = delegate { };
	}
}
