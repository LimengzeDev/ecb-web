using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200035A RID: 858
	public class Acosh : OneArg
	{
		// Token: 0x06002003 RID: 8195 RVA: 0x0005CF24 File Offset: 0x0005B124
		public override double Evaluate(double d)
		{
			return MathX.acosh(d);
		}
	}
}
