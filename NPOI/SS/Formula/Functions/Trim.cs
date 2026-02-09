using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004BB RID: 1211
	public class Trim : SingleArgTextFunc
	{
		// Token: 0x06002A59 RID: 10841 RVA: 0x000890A4 File Offset: 0x000872A4
		public override ValueEval Evaluate(string arg)
		{
			return new StringEval(arg.Trim());
		}
	}
}
