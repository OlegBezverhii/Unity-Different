using System;
using System.Xml.Serialization;

namespace UnityDiff.UnityFiles
{
	// Token: 0x02000025 RID: 37
	public class VariableInit
	{
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00004535 File Offset: 0x00002735
		// (set) Token: 0x06000103 RID: 259 RVA: 0x0000452C File Offset: 0x0000272C
		[XmlAttribute]
		public string value { get; set; }
	}
}
