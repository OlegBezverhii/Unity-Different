using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using UnityDiff.UnityFiles;

namespace UnityDiff
{
	// Token: 0x02000009 RID: 9
	internal class Model : INotifyPropertyChanged
	{
		// Token: 0x06000027 RID: 39 RVA: 0x000036CC File Offset: 0x000018CC
		private Model()
		{
			this.CompareCommand = new CompareCmd();
			this.ReportItems = new ObservableCollection<BaseReportElement>();
			this.ReportItems.CollectionChanged += this.ReportItems_CollectionChanged;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003747 File Offset: 0x00001947
		private void ReportItems_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs("ReportItems"));
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003760 File Offset: 0x00001960
		public void AddReportItem(BaseReportElement item)
		{
			if (this.parent != null)
			{
				this.parent.Dispatcher.BeginInvoke(new Action(delegate()
				{
					this.ReportItems.Add(item);
				}), Array.Empty<object>());
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000037AB File Offset: 0x000019AB
		public static Model Instance
		{
			get
			{
				return Model.instance;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002C RID: 44 RVA: 0x000037C9 File Offset: 0x000019C9
		// (set) Token: 0x0600002B RID: 43 RVA: 0x000037B2 File Offset: 0x000019B2
		public ZEFExchangeFile OldFile
		{
			get
			{
				return this.oldFile;
			}
			set
			{
				if (value != null)
				{
					this.oldFile = value;
					this.CompareCommand.Invalidate();
					this.PropertyChanged(this, new PropertyChangedEventArgs("HasComparison"));
				}
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600002D RID: 45 RVA: 0x000037D4 File Offset: 0x000019D4
		// (remove) Token: 0x0600002E RID: 46 RVA: 0x0000380C File Offset: 0x00001A0C
		public event PropertyChangedEventHandler PropertyChanged = delegate { };

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00003858 File Offset: 0x00001A58
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00003841 File Offset: 0x00001A41
		public ZEFExchangeFile NewFile
		{
			get
			{
				return this.newFile;
			}
			set
			{
				if (value != null)
				{
					this.newFile = value;
					this.CompareCommand.Invalidate();
					this.PropertyChanged(this, new PropertyChangedEventArgs("HasComparison"));
				}
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00003869 File Offset: 0x00001A69
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00003860 File Offset: 0x00001A60
		public CompareCmd CompareCommand { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000034 RID: 52 RVA: 0x0000387A File Offset: 0x00001A7A
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00003871 File Offset: 0x00001A71
		public bool AllowCompareST { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000036 RID: 54 RVA: 0x0000388B File Offset: 0x00001A8B
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00003882 File Offset: 0x00001A82
		public bool AllowCompareVariables { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000038 RID: 56 RVA: 0x0000389C File Offset: 0x00001A9C
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00003893 File Offset: 0x00001A93
		public bool AllowCompareFB { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000038AD File Offset: 0x00001AAD
		// (set) Token: 0x06000039 RID: 57 RVA: 0x000038A4 File Offset: 0x00001AA4
		public ObservableCollection<BaseReportElement> ReportItems { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000038BE File Offset: 0x00001ABE
		// (set) Token: 0x0600003B RID: 59 RVA: 0x000038B5 File Offset: 0x00001AB5
		public ObservableCollection<BaseReportElement> ModelReportItems { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003E RID: 62 RVA: 0x000038E5 File Offset: 0x00001AE5
		// (set) Token: 0x0600003D RID: 61 RVA: 0x000038C6 File Offset: 0x00001AC6
		public int StatusProgress
		{
			get
			{
				return this._progress;
			}
			set
			{
				this._progress = value;
				this.PropertyChanged(this, new PropertyChangedEventArgs("StatusProgress"));
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000040 RID: 64 RVA: 0x0000390C File Offset: 0x00001B0C
		// (set) Token: 0x0600003F RID: 63 RVA: 0x000038ED File Offset: 0x00001AED
		public string StatusCaption
		{
			get
			{
				return this._statusCaption;
			}
			set
			{
				this._statusCaption = value;
				this.PropertyChanged(this, new PropertyChangedEventArgs("StatusCaption"));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00003933 File Offset: 0x00001B33
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00003914 File Offset: 0x00001B14
		public bool IsRunning
		{
			get
			{
				return this._isRunning;
			}
			set
			{
				this._isRunning = value;
				this.PropertyChanged(this, new PropertyChangedEventArgs("IsRunning"));
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000044 RID: 68 RVA: 0x0000395A File Offset: 0x00001B5A
		// (set) Token: 0x06000043 RID: 67 RVA: 0x0000393B File Offset: 0x00001B3B
		public string filenameOld
		{
			get
			{
				return this._filenameOld;
			}
			set
			{
				this._filenameOld = value;
				this.PropertyChanged(this, new PropertyChangedEventArgs("filenameOld"));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00003981 File Offset: 0x00001B81
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00003962 File Offset: 0x00001B62
		public string filenameNew
		{
			get
			{
				return this._filenameNew;
			}
			set
			{
				this._filenameNew = value;
				this.PropertyChanged(this, new PropertyChangedEventArgs("filenameNew"));
			}
		}

		public bool HasComparison
		{
			get
			{
				return this.oldFile != null && this.newFile != null;
			}
		}

		// Token: 0x04000014 RID: 20
		public MainWindow parent;

		// Token: 0x04000015 RID: 21
		private static Model instance = new Model();

		// Token: 0x04000016 RID: 22
		private ZEFExchangeFile oldFile;

		// Token: 0x04000017 RID: 23
		private ZEFExchangeFile newFile;

		// Token: 0x0400001F RID: 31
		private int _progress;

		// Token: 0x04000020 RID: 32
		private string _statusCaption;

		// Token: 0x04000021 RID: 33
		private bool _isRunning;

		// Token: 0x04000022 RID: 34
		private string _filenameOld = "";

		// Token: 0x04000023 RID: 35
		private string _filenameNew = "";
	}
}
