using System;
using System.Xml.Serialization;

namespace UnityDiff.UnityFiles
{
	// Token: 0x0200001C RID: 28
	public class Bandwith
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00004187 File Offset: 0x00002387
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x0000417E File Offset: 0x0000237E
		[XmlAttribute]
		public string animation { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00004198 File Offset: 0x00002398
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x0000418F File Offset: 0x0000238F
		[XmlAttribute]
		public string PLCMonitor { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000BA RID: 186 RVA: 0x000041A9 File Offset: 0x000023A9
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x000041A0 File Offset: 0x000023A0
		[XmlAttribute]
		public string PLCScreen { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000BC RID: 188 RVA: 0x000041BA File Offset: 0x000023BA
		// (set) Token: 0x060000BB RID: 187 RVA: 0x000041B1 File Offset: 0x000023B1
		[XmlAttribute]
		public string diagnostic { get; set; }
	}
}
