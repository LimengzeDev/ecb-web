using System;
using System.Text;
using NPOI.Util;

namespace NPOI.SS.Format
{
	// Token: 0x0200022C RID: 556
	public class CellGeneralFormatter : CellFormatter
	{
		// Token: 0x06001420 RID: 5152 RVA: 0x00049362 File Offset: 0x00047562
		public CellGeneralFormatter() : base("General")
		{
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x00049370 File Offset: 0x00047570
		public override void FormatValue(StringBuilder toAppendTo, object value)
		{
			if (Number.IsNumber(value))
			{
				double num;
				double.TryParse(value.ToString(), out num);
				if (num == 0.0)
				{
					toAppendTo.Append('0');
					return;
				}
				double num2 = Math.Log10(Math.Abs(num));
				bool flag = true;
				string text;
				if (num2 > 10.0 || num2 < -9.0)
				{
					text = "E5";
				}
				else if ((double)((long)num) != num)
				{
					text = "F9";
				}
				else
				{
					text = "F0";
					flag = false;
				}
				toAppendTo.Append(num.ToString(text));
				if (flag)
				{
					int num3;
					if (text.StartsWith("E"))
					{
						num3 = toAppendTo.ToString().LastIndexOf("E") - 1;
					}
					else
					{
						num3 = toAppendTo.Length - 1;
					}
					while (toAppendTo[num3] == '0')
					{
						toAppendTo.Remove(num3--, 1);
					}
					if (toAppendTo[num3] == '.')
					{
						toAppendTo.Remove(num3--, 1);
					}
					string text2 = toAppendTo.ToString();
					num3 = toAppendTo.ToString().LastIndexOf("E");
					if (num3 > 0)
					{
						num3++;
						if (text2[num3] == '+' || text2[num3] == '-')
						{
							num3++;
						}
						int num4 = 0;
						while (num3 + num4 < text2.Length && text2[num3 + num4] == '0')
						{
							num4++;
						}
						toAppendTo.Remove(num3, num4);
						return;
					}
				}
			}
			else
			{
				if (value is bool)
				{
					toAppendTo.Append(value.ToString().ToUpper());
					return;
				}
				toAppendTo.Append(value.ToString());
			}
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x0004950F File Offset: 0x0004770F
		public override void SimpleValue(StringBuilder toAppendTo, object value)
		{
			this.FormatValue(toAppendTo, value);
		}
	}
}
