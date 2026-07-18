using System;

namespace UnityDiff.UnityFiles
{
	// Token: 0x0200001B RID: 27
	public class CommParameters
	{
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00004154 File Offset: 0x00002354
		// (set) Token: 0x060000AE RID: 174 RVA: 0x0000414B File Offset: 0x0000234B
		public Address PLCAddress { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00004165 File Offset: 0x00002365
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x0000415C File Offset: 0x0000235C
		public Address simulatorAddress { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00004176 File Offset: 0x00002376
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x0000416D File Offset: 0x0000236D
		public Bandwith bandwith { get; set; }
	}
}
