using System;
using System.Xml.Serialization;

namespace UnityDiff.UnityFiles
{
	// Token: 0x0200001A RID: 26
	public class PLC
	{
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00004121 File Offset: 0x00002321
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00004118 File Offset: 0x00002318
		[XmlAttribute]
		public string autoRun { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00004132 File Offset: 0x00002332
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x00004129 File Offset: 0x00002329
		[XmlAttribute]
		public string MWInitZero { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00004143 File Offset: 0x00002343
		// (set) Token: 0x060000AB RID: 171 RVA: 0x0000413A File Offset: 0x0000233A
		[XmlAttribute]
		public string ColdStartOnly { get; set; }
	}
}
