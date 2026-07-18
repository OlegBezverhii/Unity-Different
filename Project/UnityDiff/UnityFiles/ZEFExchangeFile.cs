using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace UnityDiff.UnityFiles
{
	// Token: 0x02000029 RID: 41
	[XmlRoot("FEFExchangeFile")]
	public class ZEFExchangeFile
	{
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000114 RID: 276 RVA: 0x0000459B File Offset: 0x0000279B
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00004592 File Offset: 0x00002792
		public FileHeader fileHeader { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000116 RID: 278 RVA: 0x000045AC File Offset: 0x000027AC
		// (set) Token: 0x06000115 RID: 277 RVA: 0x000045A3 File Offset: 0x000027A3
		public ContentHeader contentHeader { get; set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000118 RID: 280 RVA: 0x000045BD File Offset: 0x000027BD
		// (set) Token: 0x06000117 RID: 279 RVA: 0x000045B4 File Offset: 0x000027B4
		public CommParameters commParameters { get; set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600011A RID: 282 RVA: 0x000045CE File Offset: 0x000027CE
		// (set) Token: 0x06000119 RID: 281 RVA: 0x000045C5 File Offset: 0x000027C5
		public IOConf IOConf { get; set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600011C RID: 284 RVA: 0x000045DF File Offset: 0x000027DF
		// (set) Token: 0x0600011B RID: 283 RVA: 0x000045D6 File Offset: 0x000027D6
		[XmlElement("EFBSource")]
		public List<EFBSource> EFBSource { get; set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600011E RID: 286 RVA: 0x000045F0 File Offset: 0x000027F0
		// (set) Token: 0x0600011D RID: 285 RVA: 0x000045E7 File Offset: 0x000027E7
		[XmlElement("DDTSource")]
		public List<DDTSource> DDTSource { get; set; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00004601 File Offset: 0x00002801
		// (set) Token: 0x0600011F RID: 287 RVA: 0x000045F8 File Offset: 0x000027F8
		[XmlElement("EFSource")]
		public List<EFSource> EFSource { get; set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00004612 File Offset: 0x00002812
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00004609 File Offset: 0x00002809
		[XmlElement("FBSource")]
		public List<FBSource> FBSource { get; set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00004623 File Offset: 0x00002823
		// (set) Token: 0x06000123 RID: 291 RVA: 0x0000461A File Offset: 0x0000281A
		[XmlArray("dataBlock")]
		[XmlArrayItem("variables")]
		public List<Variables> variables { get; set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00004634 File Offset: 0x00002834
		// (set) Token: 0x06000125 RID: 293 RVA: 0x0000462B File Offset: 0x0000282B
		[XmlElement("program")]
		public List<UnityProgram> program { get; set; }

		// Token: 0x06000127 RID: 295 RVA: 0x0000463C File Offset: 0x0000283C
		public UnityProgram FindSection(string name)
		{
			if (this.program != null && this.program.Count > 0)
			{
				foreach (UnityProgram prg in this.program)
				{
					if (prg.identProgram.name == name)
					{
						return prg;
					}
				}
			}
			return null;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000046B8 File Offset: 0x000028B8
		public FBSource FindFB(string name)
		{
			if (this.FBSource != null && this.FBSource.Count > 0)
			{
				foreach (FBSource fb in this.FBSource)
				{
					if (fb.nameOfFBType == name)
					{
						return fb;
					}
				}
			}
			return null;
		}

		// Token: 0x04000086 RID: 134
		public string filename;

		// Raw XML text for config extraction
		public string RawXml;
	}
}
