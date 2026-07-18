using System;

namespace UnityDiff
{
	// Token: 0x0200000C RID: 12
	internal class StatusReport
	{
		// Token: 0x06000057 RID: 87 RVA: 0x00003AFD File Offset: 0x00001CFD
		public StatusReport(int procPercent, int taskPercent, string processStatus, string taskStatus)
		{
			this._processPercent = procPercent;
			this._taskPercent = taskPercent;
			this._processStatus = processStatus;
			this._taskStatus = taskStatus;
		}

		// Token: 0x0400002A RID: 42
		public int _processPercent;

		// Token: 0x0400002B RID: 43
		public int _taskPercent;

		// Token: 0x0400002C RID: 44
		public string _processStatus;

		// Token: 0x0400002D RID: 45
		public string _taskStatus;
	}
}
