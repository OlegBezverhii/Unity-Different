using System;
using System.Xml.Serialization;

namespace UnityDiff.UnityFiles
{
	// Token: 0x02000021 RID: 33
	public class FBProgram : BaseUnityProgram
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00004461 File Offset: 0x00002661
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00004458 File Offset: 0x00002658
		[XmlAttribute]
		public string name { get; set; }

		// Token: 0x060000E7 RID: 231 RVA: 0x00004469 File Offset: 0x00002669
		public override string GetName()
		{
			return this.name;
		}
	}
}
