using System;
using System.Collections.Generic;

namespace LongestCommonSubsequence
{
	// Token: 0x02000003 RID: 3
	public class LCS
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002130 File Offset: 0x00000330
		public List<int> FindByHash(List<int> x, List<int> y)
		{
			int columns = x.Count + 1;
			int rows = y.Count + 1;
			Cell[] cells = new Cell[rows * columns];
			cells[0] = new Cell();
			for (int c = 1; c < columns; c++)
			{
				cells[c] = new Cell
				{
					X = c,
					Y = 0,
					C = x[c - 1]
				};
			}
			for (int r = 1; r < rows; r++)
			{
				cells[r * columns] = new Cell
				{
					X = 0,
					Y = r,
					C = y[r - 1]
				};
			}
			for (int r2 = 1; r2 < rows; r2++)
			{
				for (int c2 = 1; c2 < columns; c2++)
				{
					Cell cell = new Cell
					{
						X = c2,
						Y = r2
					};
					Cell thisrow = cells[r2 * columns];
					Cell thiscol = cells[c2];
					if (thisrow.C == thiscol.C)
					{
						Cell diagcell = cells[(r2 - 1) * columns + c2 - 1];
						cell.LCS = diagcell.LCS + 1;
						cell.From = diagcell;
					}
					else
					{
						Cell uppercell = cells[(r2 - 1) * columns + c2];
						Cell leftcell = cells[r2 * columns + c2 - 1];
						if (leftcell.LCS > uppercell.LCS)
						{
							cell.LCS = leftcell.LCS;
							cell.From = leftcell;
						}
						else
						{
							cell.LCS = uppercell.LCS;
							cell.From = uppercell;
						}
					}
					cells[r2 * columns + c2] = cell;
				}
			}
			Stack<int> stack = new Stack<int>();
			Cell curr = cells[rows * columns - 1];
			int length = curr.LCS;
			while (curr.From != null)
			{
				Cell from = curr.From;
				if (curr.GetDirection(from) == Cell.Directions.Diagonal)
				{
					int c3 = cells[curr.X].C;
					stack.Push(c3);
				}
				curr = from;
			}
			List<int> sbLcs = new List<int>();
			for (int i = 0; i < length; i++)
			{
				sbLcs.Add(stack.Pop());
			}
			return sbLcs;
		}
	}
}
