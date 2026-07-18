using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace UnityDiff.UnityFiles
{
	// Token: 0x02000024 RID: 36
	public class Variables
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x000044BE File Offset: 0x000026BE
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x000044B5 File Offset: 0x000026B5
		[XmlAttribute]
		public string name { get; set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x000044CF File Offset: 0x000026CF
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x000044C6 File Offset: 0x000026C6
		[XmlAttribute]
		public string typeName { get; set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000044E0 File Offset: 0x000026E0
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x000044D7 File Offset: 0x000026D7
		[XmlElement]
		public string comment { get; set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000FB RID: 251 RVA: 0x000044F1 File Offset: 0x000026F1
		// (set) Token: 0x060000FA RID: 250 RVA: 0x000044E8 File Offset: 0x000026E8
		[XmlArrayItem("attribute")]
		public List<Attrib> attribute { get; set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00004502 File Offset: 0x00002702
		// (set) Token: 0x060000FC RID: 252 RVA: 0x000044F9 File Offset: 0x000026F9
		[XmlAttribute("topologicalAddress")]
		public string topologicalAddress { get; set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00004513 File Offset: 0x00002713
		// (set) Token: 0x060000FE RID: 254 RVA: 0x0000450A File Offset: 0x0000270A
		[XmlElement]
		public VariableInit variableInit { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00004524 File Offset: 0x00002724
		// (set) Token: 0x06000100 RID: 256 RVA: 0x0000451B File Offset: 0x0000271B
		[XmlElement("instanceElementDesc")]
		public List<InstanceElementDesc> instanceElementDesc { get; set; }
	}
}
