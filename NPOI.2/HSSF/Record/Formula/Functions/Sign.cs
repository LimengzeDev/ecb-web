using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020001AC RID: 428
	public class Sign : OneArg
	{
		// Token: 0x0600107D RID: 4221 RVA: 0x0002BF50 File Offset: 0x0002A150
		public override double Evaluate(double d)
		{
			return (double)MathX.sign(d);
		}
	}
}
