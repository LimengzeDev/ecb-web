using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200041D RID: 1053
	public class SubtotalInstance : AggregateFunction
	{
		// Token: 0x0600283A RID: 10298 RVA: 0x000828A8 File Offset: 0x00080AA8
		public SubtotalInstance(AggregateFunction func)
		{
			this._func = func;
		}

		// Token: 0x0600283B RID: 10299 RVA: 0x000828B7 File Offset: 0x00080AB7
		protected internal override double Evaluate(double[] values)
		{
			return this._func.Evaluate(values);
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x0600283C RID: 10300 RVA: 0x000828C5 File Offset: 0x00080AC5
		public override bool IsSubtotalCounted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001355 RID: 4949
		private AggregateFunction _func;
	}
}
