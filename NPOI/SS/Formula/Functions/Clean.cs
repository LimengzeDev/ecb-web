using System;
using System.Text;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004B0 RID: 1200
	public class Clean : SingleArgTextFunc
	{
		// Token: 0x06002A3C RID: 10812 RVA: 0x00088A8C File Offset: 0x00086C8C
		public override ValueEval Evaluate(string arg)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in arg)
			{
				if (TextFunction.IsPrintable(c))
				{
					stringBuilder.Append(c);
				}
			}
			return new StringEval(stringBuilder.ToString());
		}
	}
}
