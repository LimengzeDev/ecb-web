using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000396 RID: 918
	public abstract class AggregateFunction : MultiOperandNumericFunction
	{
		// Token: 0x060021BE RID: 8638 RVA: 0x00062DD0 File Offset: 0x00060FD0
		protected AggregateFunction() : base(false, false)
		{
		}

		// Token: 0x04000FFC RID: 4092
		public static Function AVEDEV = new AVEDEV();

		// Token: 0x04000FFD RID: 4093
		public static Function AVERAGE = new AVERAGE();

		// Token: 0x04000FFE RID: 4094
		public static Function DEVSQ = new DEVSQ();

		// Token: 0x04000FFF RID: 4095
		public static Function LARGE = new LARGE();

		// Token: 0x04001000 RID: 4096
		public static Function MAX = new MAX();

		// Token: 0x04001001 RID: 4097
		public static Function MEDIAN = new MEDIAN();

		// Token: 0x04001002 RID: 4098
		public static Function MIN = new MIN();

		// Token: 0x04001003 RID: 4099
		public static Function PRODUCT = new PRODUCT();

		// Token: 0x04001004 RID: 4100
		public static Function SMALL = new SMALL();

		// Token: 0x04001005 RID: 4101
		public static Function STDEV = new STDEV();

		// Token: 0x04001006 RID: 4102
		public static Function SUM = new SUM();

		// Token: 0x04001007 RID: 4103
		public static Function SUMSQ = new SUMSQ();
	}
}
