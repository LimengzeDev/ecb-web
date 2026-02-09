using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x020003CF RID: 975
	public class BoolEval : NumericValueEval, StringValueEval, ValueEval
	{
		// Token: 0x06002334 RID: 9012 RVA: 0x00067D81 File Offset: 0x00065F81
		public static BoolEval ValueOf(bool b)
		{
			if (!b)
			{
				return BoolEval.FALSE;
			}
			return BoolEval.TRUE;
		}

		// Token: 0x06002335 RID: 9013 RVA: 0x00067D91 File Offset: 0x00065F91
		public BoolEval(Ptg ptg)
		{
			this.value = ((BoolPtg)ptg).Value;
		}

		// Token: 0x06002336 RID: 9014 RVA: 0x00067DAA File Offset: 0x00065FAA
		private BoolEval(bool value)
		{
			this.value = value;
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x06002337 RID: 9015 RVA: 0x00067DB9 File Offset: 0x00065FB9
		public bool BooleanValue
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x06002338 RID: 9016 RVA: 0x00067DC1 File Offset: 0x00065FC1
		public double NumberValue
		{
			get
			{
				return (double)(this.value ? 1 : 0);
			}
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06002339 RID: 9017 RVA: 0x00067DD0 File Offset: 0x00065FD0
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

		// Token: 0x0600233A RID: 9018 RVA: 0x00067DE8 File Offset: 0x00065FE8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.StringValue);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04001091 RID: 4241
		private bool value;

		// Token: 0x04001092 RID: 4242
		public static BoolEval FALSE = new BoolEval(false);

		// Token: 0x04001093 RID: 4243
		public static BoolEval TRUE = new BoolEval(true);
	}
}
