using System;
using System.Collections.Generic;
using LongestCommonSubsequence;

namespace TextCompare
{
	// Token: 0x02000006 RID: 6
	internal class TextCompare
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00002340 File Offset: 0x00000540
		public static bool CompareText(string OldText, string NewText, out string markedOldText, out string markedNewText)
		{
			bool result = false;
			List<int> oldTextHashes = new List<int>();
			List<int> newTextHashes = new List<int>();
			List<string> oldTextLines = new List<string>(OldText.Split(new char[]
			{
				'\n'
			}));
			List<string> newTextLines = new List<string>(NewText.Split(new char[]
			{
				'\n'
			}));
			for (int i = 0; i < oldTextLines.Count; i++)
			{
				oldTextLines[i] = oldTextLines[i].Trim(new char[]
				{
					' '
				});
			}
			for (int j = 0; j < newTextLines.Count; j++)
			{
				newTextLines[j] = newTextLines[j].Trim(new char[]
				{
					' '
				});
			}
			foreach (string line in oldTextLines)
			{
				oldTextHashes.Add(line.GetHashCode());
			}
			foreach (string line2 in newTextLines)
			{
				newTextHashes.Add(line2.GetHashCode());
			}
			int startingEqualLines = 0;
			while (startingEqualLines < oldTextHashes.Count && startingEqualLines < newTextHashes.Count && oldTextHashes[startingEqualLines] == newTextHashes[startingEqualLines])
			{
				startingEqualLines++;
			}
			new List<int>();
			if (startingEqualLines > 0)
			{
				newTextHashes.GetRange(0, startingEqualLines);
				oldTextHashes.RemoveRange(0, startingEqualLines);
				newTextHashes.RemoveRange(0, startingEqualLines);
			}
			if (oldTextHashes.Count == 0 || newTextHashes.Count == 0)
			{
				markedNewText = NewText;
				markedOldText = OldText;
				return false;
			}
			List<int> LCSHashes = new LCS().FindByHash(oldTextHashes, newTextHashes);
			int indxOldLine = 0;
			int indxLCS = 0;
			markedNewText = "";
			markedOldText = "";
			while (indxOldLine < oldTextHashes.Count && indxLCS < LCSHashes.Count)
			{
				if (LCSHashes[indxLCS] == oldTextHashes[indxOldLine])
				{
					indxOldLine++;
					indxLCS++;
				}
				else
				{
					oldTextLines[indxOldLine + startingEqualLines] = "--" + oldTextLines[indxOldLine + startingEqualLines];
					indxOldLine++;
					result = true;
				}
			}
			int indxNewLine = 0;
			indxLCS = 0;
			while (indxNewLine < newTextHashes.Count && indxLCS < LCSHashes.Count)
			{
				if (LCSHashes[indxLCS] == newTextHashes[indxNewLine])
				{
					indxNewLine++;
					indxLCS++;
				}
				else
				{
					newTextLines[indxNewLine + startingEqualLines] = "++" + newTextLines[indxNewLine + startingEqualLines];
					indxNewLine++;
					result = true;
				}
			}
			indxNewLine = 0;
			while (indxNewLine < newTextLines.Count && indxNewLine < oldTextLines.Count)
			{
				bool isAdded = false;
				if (newTextLines[indxNewLine].Length >= 2)
				{
					isAdded = (newTextLines[indxNewLine].Substring(0, 2) == "++");
				}
				bool isRemoved = false;
				if (oldTextLines[indxNewLine].Length >= 2)
				{
					isRemoved = (oldTextLines[indxNewLine].Substring(0, 2) == "--");
				}
				if (isAdded && !isRemoved)
				{
					oldTextLines.Insert(indxNewLine, "");
				}
				else if (isRemoved && !isAdded)
				{
					newTextLines.Insert(indxNewLine, "");
				}
				indxNewLine++;
			}
			foreach (string line3 in newTextLines)
			{
				markedNewText = markedNewText + line3 + Environment.NewLine;
			}
			foreach (string line4 in oldTextLines)
			{
				markedOldText = markedOldText + line4 + Environment.NewLine;
			}
			return result;
		}
	}
}
