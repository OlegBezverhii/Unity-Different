using System;
using System.Xml.Serialization;

namespace UnityDiff.UnityFiles
{
	// Token: 0x0200001F RID: 31
	public class FileHeader
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00004337 File Offset: 0x00002537
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x0000432E File Offset: 0x0000252E
		[XmlAttribute]
		public string company { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00004348 File Offset: 0x00002548
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x0000433F File Offset: 0x0000253F
		[XmlAttribute]
		public string product { get; set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00004359 File Offset: 0x00002559
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00004350 File Offset: 0x00002550
		[XmlAttribute]
		public string dateTime { get; set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000DC RID: 220 RVA: 0x0000436A File Offset: 0x0000256A
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00004361 File Offset: 0x00002561
		[XmlAttribute]
		public string content { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000DE RID: 222 RVA: 0x0000437B File Offset: 0x0000257B
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00004372 File Offset: 0x00002572
		[XmlAttribute]
		public string DTDVersion { get; set; }

		// Token: 0x060000DF RID: 223 RVA: 0x00004384 File Offset: 0x00002584
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"FileHeader:",
				Environment.NewLine,
				"   company: ",
				this.company,
				Environment.NewLine,
				"   product: ",
				this.product,
				Environment.NewLine,
				"   dateTime: ",
				this.dateTime,
				Environment.NewLine,
				"   content: ",
				this.content,
				Environment.NewLine,
				"   DTDVersion: ",
				this.DTDVersion,
				Environment.NewLine
			});
		}
	}
}
