using System;
using System.ComponentModel;

namespace UnityDiff
{
	// Token: 0x0200000B RID: 11
	public class ProgressDialogViewModel : INotifyPropertyChanged
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00003A10 File Offset: 0x00001C10
		// (set) Token: 0x0600004C RID: 76 RVA: 0x000039F1 File Offset: 0x00001BF1
		public int FullProgress
		{
			get
			{
				return this._fullProgress;
			}
			set
			{
				this._fullProgress = value;
				this.PropertyChanged(this, new PropertyChangedEventArgs("FullProgress"));
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00003A37 File Offset: 0x00001C37
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00003A18 File Offset: 0x00001C18
		public int TaskProgress
		{
			get
			{
				return this._taskProgress;
			}
			set
			{
				this._taskProgress = value;
				this.PropertyChanged(this, new PropertyChangedEventArgs("TaskProgress"));
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00003A5E File Offset: 0x00001C5E
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00003A3F File Offset: 0x00001C3F
		public string ProgressStatus
		{
			get
			{
				return this._status;
			}
			set
			{
				this._status = value;
				this.PropertyChanged(this, new PropertyChangedEventArgs("ProgressStatus"));
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003A85 File Offset: 0x00001C85
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00003A66 File Offset: 0x00001C66
		public string TaskStatus
		{
			get
			{
				return this._taskstatus;
			}
			set
			{
				this._taskstatus = value;
				this.PropertyChanged(this, new PropertyChangedEventArgs("TaskStatus"));
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000054 RID: 84 RVA: 0x00003A90 File Offset: 0x00001C90
		// (remove) Token: 0x06000055 RID: 85 RVA: 0x00003AC8 File Offset: 0x00001CC8
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x04000025 RID: 37
		private int _fullProgress;

		// Token: 0x04000026 RID: 38
		private int _taskProgress;

		// Token: 0x04000027 RID: 39
		private string _status;

		// Token: 0x04000028 RID: 40
		private string _taskstatus;
	}
}
