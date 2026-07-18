using System;

namespace UnityDiff.UnityFiles
{
	// Token: 0x02000022 RID: 34
	public abstract class BaseUnityProgram
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000EA RID: 234 RVA: 0x0000447A File Offset: 0x0000267A
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x00004471 File Offset: 0x00002671
		public string STSource { get; set; }

		// Token: 0x060000EB RID: 235
		public abstract string GetName();
	}
}
