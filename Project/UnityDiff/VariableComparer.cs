using System;
using System.Collections.Generic;
using UnityDiff.UnityFiles;

namespace UnityDiff
{
	// Token: 0x02000008 RID: 8
	internal class VariableComparer : IComparer<Variables>
	{
		// Token: 0x06000025 RID: 37 RVA: 0x000036AD File Offset: 0x000018AD
		public int Compare(Variables x, Variables y)
		{
			return string.Compare(x.name.ToLower(), y.name.ToLower());
		}
	}
}
