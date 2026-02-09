using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200007F RID: 127
	public class Radians : OneArg
	{
		// Token: 0x060003E9 RID: 1001 RVA: 0x000098FD File Offset: 0x00007AFD
		public override double Evaluate(double d)
		{
			return d * 3.141592653589793 / 180.0;
		}
	}
}
