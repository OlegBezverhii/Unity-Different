using System;
using System.Collections.ObjectModel;

namespace UnityDiff
{
	// Token: 0x0200000D RID: 13
	public class BaseReportElement
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00003B22 File Offset: 0x00001D22
		public BaseReportElement()
		{
			this.Items = new ObservableCollection<BaseReportElement>();
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003B35 File Offset: 0x00001D35
		public BaseReportElement(string header)
		{
			this.Header = header;
			this.Status = ElementCompareStatus.NoChanges;
			this.Items = new ObservableCollection<BaseReportElement>();
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003B5F File Offset: 0x00001D5F
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00003B56 File Offset: 0x00001D56
		public string Header { get; set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00003B70 File Offset: 0x00001D70
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00003B67 File Offset: 0x00001D67
		public ElementCompareStatus Status { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003B81 File Offset: 0x00001D81
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00003B78 File Offset: 0x00001D78
		public string OldDocument { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003B92 File Offset: 0x00001D92
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00003B89 File Offset: 0x00001D89
		public string NewDocument { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003BA3 File Offset: 0x00001DA3
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00003B9A File Offset: 0x00001D9A
		public ObservableCollection<BaseReportElement> Items { get; set; }

		public bool SupportsIOTable { get; set; }

		public string Tag { get; set; }
	}
}
