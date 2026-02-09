using System;
using System.Text;
using NPOI.SS.Formula.PTG;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003DB RID: 987
	public class BoolEval : NumericValueEval, StringValueEval, ValueEval
	{
		// Token: 0x06002711 RID: 10001 RVA: 0x0007D1D9 File Offset: 0x0007B3D9
		public static BoolEval ValueOf(bool b)
		{
			if (!b)
			{
				return BoolEval.FALSE;
			}
			return BoolEval.TRUE;
		}

		// Token: 0x06002712 RID: 10002 RVA: 0x0007D1E9 File Offset: 0x0007B3E9
		public BoolEval(Ptg ptg)
		{
			this.value = ((BoolPtg)ptg).Value;
		}

		// Token: 0x06002713 RID: 10003 RVA: 0x0007D202 File Offset: 0x0007B402
		private BoolEval(bool value)
		{
			this.value = value;
		}

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x06002714 RID: 10004 RVA: 0x0007D211 File Offset: 0x0007B411
		public bool BooleanValue
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06002715 RID: 10005 RVA: 0x0007D219 File Offset: 0x0007B419
		public double NumberValue
		{
			get
			{
				return (double)(this.value ? 1 : 0);
			}
		}

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x06002716 RID: 10006 RVA: 0x0007D228 File Offset: 0x0007B428
		public string StringValue
		{
			get
			{
				if (!this.value)
				{
					return "FALSE";
				}
				return "TRUE";
			}
		}

		// Token: 0x06002717 RID: 10007 RVA: 0x0007D240 File Offset: 0x0007B440
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.StringValue);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040012DB RID: 4827
		private bool value;

		// Token: 0x040012DC RID: 4828
		public static readonly BoolEval FALSE = new BoolEval(false);

		// Token: 0x040012DD RID: 4829
		public static readonly BoolEval TRUE = new BoolEval(true);
	}
}
