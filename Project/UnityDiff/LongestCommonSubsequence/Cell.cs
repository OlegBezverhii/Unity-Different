using System;

namespace LongestCommonSubsequence
{
	// Token: 0x02000002 RID: 2
	public class Cell
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public int LCS { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002061 File Offset: 0x00000261
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002069 File Offset: 0x00000269
		public Cell.Directions Direction { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002072 File Offset: 0x00000272
		// (set) Token: 0x06000006 RID: 6 RVA: 0x0000207A File Offset: 0x0000027A
		public Cell From { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002083 File Offset: 0x00000283
		// (set) Token: 0x06000008 RID: 8 RVA: 0x0000208B File Offset: 0x0000028B
		public int C { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002094 File Offset: 0x00000294
		// (set) Token: 0x0600000A RID: 10 RVA: 0x0000209C File Offset: 0x0000029C
		public int X { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000020A5 File Offset: 0x000002A5
		// (set) Token: 0x0600000C RID: 12 RVA: 0x000020AD File Offset: 0x000002AD
		public int Y { get; set; }

		// Token: 0x0600000D RID: 13 RVA: 0x000020B8 File Offset: 0x000002B8
		public Cell.Directions GetDirection(Cell c)
		{
			if (c.X == this.X - 1 && c.Y == this.Y - 1)
			{
				return Cell.Directions.Diagonal;
			}
			if (c.X == this.X && c.Y == this.Y - 1)
			{
				return Cell.Directions.Up;
			}
			if (c.X == this.X - 1 && c.Y == this.Y)
			{
				return Cell.Directions.Left;
			}
			return Cell.Directions.None;
		}

		// Token: 0x0200002A RID: 42
		public enum Directions
		{
			// Token: 0x04000092 RID: 146
			None,
			// Token: 0x04000093 RID: 147
			Up,
			// Token: 0x04000094 RID: 148
			Left,
			// Token: 0x04000095 RID: 149
			Diagonal
		}
	}
}
