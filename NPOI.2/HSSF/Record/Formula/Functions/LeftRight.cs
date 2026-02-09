using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000175 RID: 373
	public class LeftRight : TextFunction
	{
		// Token: 0x06000E03 RID: 3587 RVA: 0x000231D1 File Offset: 0x000213D1
		public LeftRight(bool isLeft)
		{
			this._isLeft = isLeft;
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x000231E0 File Offset: 0x000213E0
		public override ValueEval EvaluateFunc(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			if (args.Length != 2)
			{
				return ErrorEval.VALUE_INVALID;
			}
			string text = TextFunction.EvaluateStringArg(args[0], srcCellRow, srcCellCol);
			int num = TextFunction.EvaluateIntArg(args[1], srcCellRow, srcCellCol);
			string value;
			if (this._isLeft)
			{
				value = text.Substring(0, Math.Min(text.Length, num));
			}
			else
			{
				value = text.Substring(Math.Max(0, text.Length - num));
			}
			return new StringEval(value);
		}

		// Token: 0x04000556 RID: 1366
		private bool _isLeft;
	}
}
