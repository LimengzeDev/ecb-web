using System;
using System.Text;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004B9 RID: 1209
	public class Substitute : TextFunction
	{
		// Token: 0x06002A52 RID: 10834 RVA: 0x00088E98 File Offset: 0x00087098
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

		// Token: 0x06002A53 RID: 10835 RVA: 0x00088F30 File Offset: 0x00087130
		private static string ReplaceAllOccurrences(string oldStr, string searchStr, string newStr)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			for (;;)
			{
				int num2 = oldStr.IndexOf(searchStr, num, StringComparison.CurrentCulture);
				if (num2 < 0)
				{
					break;
				}
				stringBuilder.Append(oldStr.Substring(num, num2 - num));
				stringBuilder.Append(newStr);
				num = num2 + searchStr.Length;
			}
			stringBuilder.Append(oldStr.Substring(num));
			return stringBuilder.ToString();
		}

		// Token: 0x06002A54 RID: 10836 RVA: 0x00088F90 File Offset: 0x00087190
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
				num2 = oldStr.IndexOf(searchStr, startIndex, StringComparison.CurrentCulture);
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
	}
}
