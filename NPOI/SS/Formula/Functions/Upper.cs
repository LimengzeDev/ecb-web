using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004BC RID: 1212
	public class Upper : SingleArgTextFunc
	{
		// Token: 0x06002A5B RID: 10843 RVA: 0x000890B9 File Offset: 0x000872B9
		public override ValueEval Evaluate(string arg)
		{
			return new StringEval(arg.ToUpper());
		}
	}
}
