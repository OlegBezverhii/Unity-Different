using System;

namespace UnityDiff.UnityFiles
{
	// Token: 0x02000020 RID: 32
	public class UnityProgram : BaseUnityProgram
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x0000443B File Offset: 0x0000263B
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00004432 File Offset: 0x00002632
		public IdentProgram identProgram { get; set; }

		// Token: 0x060000E3 RID: 227 RVA: 0x00004443 File Offset: 0x00002643
		public override string GetName()
		{
			return this.identProgram.name;
		}
	}
}
