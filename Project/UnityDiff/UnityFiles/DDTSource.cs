using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace UnityDiff.UnityFiles
{
	// Token: 0x02000018 RID: 24
	public class DDTSource
	{
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00004099 File Offset: 0x00002299
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00004090 File Offset: 0x00002290
		[XmlAttribute("DDTName")]
		public string DDTName { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000098 RID: 152 RVA: 0x000040AA File Offset: 0x000022AA
		// (set) Token: 0x06000097 RID: 151 RVA: 0x000040A1 File Offset: 0x000022A1
		[XmlElement]
		public string comment { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000040BB File Offset: 0x000022BB
		// (set) Token: 0x06000099 RID: 153 RVA: 0x000040B2 File Offset: 0x000022B2
		[XmlAttribute("version")]
		public string version { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600009C RID: 156 RVA: 0x000040CC File Offset: 0x000022CC
		// (set) Token: 0x0600009B RID: 155 RVA: 0x000040C3 File Offset: 0x000022C3
		[XmlAttribute("dateTime")]
		public string dateTime { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600009E RID: 158 RVA: 0x000040DD File Offset: 0x000022DD
		// (set) Token: 0x0600009D RID: 157 RVA: 0x000040D4 File Offset: 0x000022D4
		[XmlElement]
		public Attrib attribute { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x000040EE File Offset: 0x000022EE
		// (set) Token: 0x0600009F RID: 159 RVA: 0x000040E5 File Offset: 0x000022E5
		[XmlArray("structure")]
		[XmlArrayItem("variables")]
		public List<Variables> structure { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x000040FF File Offset: 0x000022FF
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x000040F6 File Offset: 0x000022F6
		[XmlElement("array")]
		public string array { get; set; }
	}
}
