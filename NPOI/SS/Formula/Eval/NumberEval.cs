using System;
using System.Globalization;
using System.Text;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Util;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003E6 RID: 998
	public class NumberEval : NumericValueEval, StringValueEval, ValueEval
	{
		// Token: 0x06002740 RID: 10048 RVA: 0x0007EC71 File Offset: 0x0007CE71
		public NumberEval(Ptg ptg)
		{
			if (ptg is IntPtg)
			{
				this._value = (double)((IntPtg)ptg).Value;
				return;
			}
			if (ptg is NumberPtg)
			{
				this._value = ((NumberPtg)ptg).Value;
			}
		}

		// Token: 0x06002741 RID: 10049 RVA: 0x0007ECAD File Offset: 0x0007CEAD
		public NumberEval(double value)
		{
			this._value = value;
		}

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x06002742 RID: 10050 RVA: 0x0007ECBC File Offset: 0x0007CEBC
		public double NumberValue
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x06002743 RID: 10051 RVA: 0x0007ECC4 File Offset: 0x0007CEC4
		public string StringValue
		{
			get
			{
				if (this._stringValue == null)
				{
					this._stringValue = NumberToTextConverter.ToText(this._value);
				}
				return this._stringValue;
			}
		}

		// Token: 0x06002744 RID: 10052 RVA: 0x0007ECE8 File Offset: 0x0007CEE8
		protected void MakeString()
		{
			if (!double.IsNaN(this._value))
			{
				double num = Math.Round(this._value);
				if (num == this._value)
				{
					this._stringValue = num.ToString(CultureInfo.CurrentCulture);
					return;
				}
				this._stringValue = this._value.ToString(CultureInfo.CurrentCulture);
			}
		}

		// Token: 0x06002745 RID: 10053 RVA: 0x0007ED40 File Offset: 0x0007CF40
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.StringValue);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040012F8 RID: 4856
		public static readonly NumberEval ZERO = new NumberEval(0.0);

		// Token: 0x040012F9 RID: 4857
		private double _value;

		// Token: 0x040012FA RID: 4858
		private string _stringValue;
	}
}
