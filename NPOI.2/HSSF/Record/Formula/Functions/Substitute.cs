using System;
using System.Text;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200013A RID: 314
	public class Substitute : TextFunction
	{
		// Token: 0x06000B54 RID: 2900 RVA: 0x0001B160 File Offset: 0x00019360
		public override ValueEval EvaluateFunc(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			if (args.Length < 3 || args.Length > 4)
			{
				return ErrorEval.VALUE_INVALID;
			}
			string oldStr = TextFunction.EvaluateStringArg(args[0], srcCellRow, srcCellCol);
			string searchStr = TextFunction.EvaluateStringArg(args[1], srcCellRow, srcCellCol);
			string newStr = TextFunction.EvaluateStringArg(args[2], srcCellRow, srcCellCol);
			string value;
			switch (args.Length)
			{
			case 3:
				value = Substitute.ReplaceAllOccurrences(oldStr, searchStr, newStr);
				break;
			case 4:
			{
				int num = TextFunction.EvaluateIntArg(args[3], srcCellRow, srcCellCol);
				if (num < 1)
				{
					return ErrorEval.VALUE_INVALID;
				}
				value = Substitute.ReplaceOneOccurrence(oldStr, searchStr, newStr, num);
				break;
			}
			default:
				throw new InvalidOperationException("Cannot happen");
			}
			return new StringEval(value);
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0001B1F8 File Offset: 0x000193F8
		private static string ReplaceAllOccurrences(string oldStr, string searchStr, string newStr)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int startIndex = 0;
			for (;;)
			{
				int num = oldStr.IndexOf(searchStr, startIndex);
				if (num < 0)
				{
					break;
				}
				stringBuilder.Append(oldStr.Substring(startIndex, num));
				stringBuilder.Append(newStr);
				startIndex = num + searchStr.Length;
			}
			stringBuilder.Append(oldStr.Substring(startIndex));
			return stringBuilder.ToString();
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0001B254 File Offset: 0x00019454
		private static string ReplaceOneOccurrence(string oldStr, string searchStr, string newStr, int instanceNumber)
		{
			if (searchStr.Length < 1)
			{
				return oldStr;
			}
			int startIndex = 0;
			int num = 0;
			int num2;
			for (;;)
			{
				num2 = oldStr.IndexOf(searchStr, startIndex);
				if (num2 < 0)
				{
					break;
				}
				num++;
				if (num == instanceNumber)
				{
					goto Block_3;
				}
				startIndex = num2 + searchStr.Length;
			}
			return oldStr;
			Block_3:
			StringBuilder stringBuilder = new StringBuilder(oldStr.Length + newStr.Length);
			stringBuilder.Append(oldStr.Substring(0, num2));
			stringBuilder.Append(newStr);
			stringBuilder.Append(oldStr.Substring(num2 + searchStr.Length));
			return stringBuilder.ToString();
		}

		// Token: 0x04000445 RID: 1093
		private static int Replace_ALL = -1;
	}
}
