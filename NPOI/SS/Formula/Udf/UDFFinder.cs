using System;
using NPOI.SS.Formula.Atp;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Udf
{
	// Token: 0x020000DB RID: 219
	public abstract class UDFFinder
	{
		// Token: 0x060004FF RID: 1279
		public abstract FreeRefFunction FindFunction(string name);

		// Token: 0x040003A2 RID: 930
		public static readonly UDFFinder DEFAULT = new AggregatingUDFFinder(new UDFFinder[]
		{
			AnalysisToolPak.instance
		});
	}
}
