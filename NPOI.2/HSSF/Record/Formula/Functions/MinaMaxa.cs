using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020003F0 RID: 1008
	public abstract class MinaMaxa : MultiOperandNumericFunction
	{
		// Token: 0x0600245A RID: 9306 RVA: 0x0006CEBF File Offset: 0x0006B0BF
		protected MinaMaxa() : base(true, true)
		{
		}

		// Token: 0x04001146 RID: 4422
		public static Function MAXA = new Maxa();

		// Token: 0x04001147 RID: 4423
		public static Function MINA = new Mina();
	}
}
