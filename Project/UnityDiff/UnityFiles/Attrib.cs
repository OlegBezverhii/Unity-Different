using System;
using System.Xml.Serialization;

namespace UnityDiff.UnityFiles
{
	// Token: 0x02000026 RID: 38
	public class Attrib
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00004546 File Offset: 0x00002746
		// (set) Token: 0x06000106 RID: 262 RVA: 0x0000453D File Offset: 0x0000273D
		[XmlAttribute]
		public string name { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00004557 File Offset: 0x00002757
		// (set) Token: 0x06000108 RID: 264 RVA: 0x0000454E File Offset: 0x0000274E
		[XmlAttribute]
		public string value { get; set; }
	}
}
