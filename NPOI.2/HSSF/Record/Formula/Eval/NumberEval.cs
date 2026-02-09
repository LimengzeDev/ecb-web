using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x020002CB RID: 715
	public class NumberEval : NumericValueEval, StringValueEval, ValueEval
	{
		// Token: 0x060019F2 RID: 6642 RVA: 0x00048DBC File Offset: 0x00046FBC
		public NumberEval(Ptg ptg)
		{
			if (ptg is IntPtg)
			{
				this.value = (double)((IntPtg)ptg).Value;
				return;
			}
			if (ptg is NumberPtg)
			{
				this.value = ((NumberPtg)ptg).Value;
			}
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x00048DF8 File Offset: 0x00046FF8
		public NumberEval(double value)
		{
			this.value = value;
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x060019F4 RID: 6644 RVA: 0x00048E07 File Offset: 0x00047007
		public double NumberValue
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x060019F5 RID: 6645 RVA: 0x00048E0F File Offset: 0x0004700F
		public string StringValue
		{
			get
			{
				if (this.stringValue == null)
				{
					this.MakeString();
				}
				return this.stringValue;
			}
		}

		// Token: 0x060019F6 RID: 6646 RVA: 0x00048E28 File Offset: 0x00047028
		protected void MakeString()
		{
			if (!double.IsNaN(this.value))
			{
				double num = Math.Round(this.value);
				if (num == this.value)
				{
					this.stringValue = num.ToString();
					return;
				}
				this.stringValue = this.value.ToString();
			}
		}

		// Token: 0x04000C40 RID: 3136
		public static NumberEval ZERO = new NumberEval(0.0);

		// Token: 0x04000C41 RID: 3137
		private double value;

		// Token: 0x04000C42 RID: 3138
		private string stringValue;
	}
}
