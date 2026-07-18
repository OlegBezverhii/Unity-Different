using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace UnityDiff.UnityFiles
{
	// Token: 0x02000016 RID: 22
	public class FBSource
	{
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00003FDE File Offset: 0x000021DE
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00003FD5 File Offset: 0x000021D5
		[XmlAttribute("nameOfFBType")]
		public string nameOfFBType { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00003FEF File Offset: 0x000021EF
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00003FE6 File Offset: 0x000021E6
		[XmlAttribute]
		public string version { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00004000 File Offset: 0x00002200
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00003FF7 File Offset: 0x000021F7
		[XmlAttribute]
		public string dateTime { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00004011 File Offset: 0x00002211
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00004008 File Offset: 0x00002208
		[XmlElement]
		public string comment { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00004022 File Offset: 0x00002222
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00004019 File Offset: 0x00002219
		[XmlElement("attribute")]
		public List<Attrib> attribute { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00004033 File Offset: 0x00002233
		// (set) Token: 0x06000087 RID: 135 RVA: 0x0000402A File Offset: 0x0000222A
		[XmlArray("inputParameters")]
		[XmlArrayItem("variables")]
		public List<Variables> inputParameters { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00004044 File Offset: 0x00002244
		// (set) Token: 0x06000089 RID: 137 RVA: 0x0000403B File Offset: 0x0000223B
		[XmlArray("outputParameters")]
		[XmlArrayItem("variables")]
		public List<Variables> outputParameters { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00004055 File Offset: 0x00002255
		// (set) Token: 0x0600008B RID: 139 RVA: 0x0000404C File Offset: 0x0000224C
		[XmlArray("publicLocalVariables")]
		[XmlArrayItem("variables")]
		public List<Variables> publicLocalVariables { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00004066 File Offset: 0x00002266
		// (set) Token: 0x0600008D RID: 141 RVA: 0x0000405D File Offset: 0x0000225D
		[XmlArray("inOutParameters")]
		[XmlArrayItem("variables")]
		public List<Variables> inOutParameters { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00004077 File Offset: 0x00002277
		// (set) Token: 0x0600008F RID: 143 RVA: 0x0000406E File Offset: 0x0000226E
		[XmlArray("privateLocalVariables")]
		[XmlArrayItem("variables")]
		public List<Variables> privateLocalVariables { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00004088 File Offset: 0x00002288
		// (set) Token: 0x06000091 RID: 145 RVA: 0x0000407F File Offset: 0x0000227F
		[XmlElement("FBProgram")]
		public List<FBProgram> FBProgram { get; set; }
	}
}
