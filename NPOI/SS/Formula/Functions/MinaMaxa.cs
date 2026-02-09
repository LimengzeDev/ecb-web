using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200046E RID: 1134
	public abstract class MinaMaxa : MultiOperandNumericFunction
	{
		// Token: 0x06002974 RID: 10612 RVA: 0x00086A40 File Offset: 0x00084C40
		protected MinaMaxa() : base(true, true)
		{
		}

		// Token: 0x040013A7 RID: 5031
		public static readonly Function MAXA = new Maxa();

		// Token: 0x040013A8 RID: 5032
		public static readonly Function MINA = new Mina();
	}
}
