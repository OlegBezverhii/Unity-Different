using System;
using System.Xml.Serialization;

namespace UnityDiff.UnityFiles
{
	// Token: 0x02000023 RID: 35
	public class IdentProgram
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000EE RID: 238 RVA: 0x0000448B File Offset: 0x0000268B
		// (set) Token: 0x060000ED RID: 237 RVA: 0x00004482 File Offset: 0x00002682
		[XmlAttribute]
		public string name { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x0000449C File Offset: 0x0000269C
		// (set) Token: 0x060000EF RID: 239 RVA: 0x00004493 File Offset: 0x00002693
		[XmlAttribute]
		public string type { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x000044AD File Offset: 0x000026AD
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x000044A4 File Offset: 0x000026A4
		[XmlAttribute]
		public string task { get; set; }
	}
}
