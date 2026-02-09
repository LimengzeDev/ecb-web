using System;
using NPOI.HSSF.Record.Formula.Atp;
using NPOI.HSSF.Record.Formula.Functions;

namespace NPOI.HSSF.Record.Formula.Udf
{
	// Token: 0x02000250 RID: 592
	public abstract class UDFFinder
	{
		// Token: 0x060015FD RID: 5629
		public abstract FreeRefFunction FindFunction(string name);

		// Token: 0x040009C8 RID: 2504
		public static UDFFinder DEFAULT = new AggregatingUDFFinder(new UDFFinder[]
		{
			AnalysisToolPak.instance
		});
	}
}
