using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020000C9 RID: 201
	public class Int : OneArg
	{
		// Token: 0x06000697 RID: 1687 RVA: 0x0000F08F File Offset: 0x0000D28F
		public override double Evaluate(double d)
		{
			return Math.Round(d - 0.5);
		}
	}
}
