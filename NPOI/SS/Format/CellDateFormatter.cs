using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Format
{
	// Token: 0x02000214 RID: 532
	public class CellDateFormatter : CellFormatter
	{
		// Token: 0x060013BD RID: 5053 RVA: 0x00047438 File Offset: 0x00045638
		static CellDateFormatter()
		{
			DateTime excel_EPOCH_DATE = new DateTime(1904, 1, 1);
			CellDateFormatter.EXCEL_EPOCH_DATE = excel_EPOCH_DATE;
			CellDateFormatter.EXCEL_EPOCH_TIME = excel_EPOCH_DATE.TimeOfDay;
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x00047474 File Offset: 0x00045674
		public CellDateFormatter(string format) : base(format)
		{
			CellDateFormatter.DatePartHandler datePartHandler = new CellDateFormatter.DatePartHandler(this);
			StringBuilder stringBuilder = CellFormatPart.ParseFormat(format, CellFormatType.DATE, datePartHandler);
			datePartHandler.Finish(stringBuilder);
			this.dateFmt = new SimpleDateFormat(stringBuilder.ToString());
			string pattern = Regex.Replace(stringBuilder.ToString(), "((y)(?!y))(?<!yy)", "yy");
			this.dateFmt = new SimpleDateFormat(pattern);
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x000474D8 File Offset: 0x000456D8
		public override void FormatValue(StringBuilder toAppendTo, object value)
		{
			if (value == null)
			{
				value = 0.0;
			}
			if (Number.IsNumber(value))
			{
				double num;
				double.TryParse(value.ToString(), out num);
				if (num == 0.0)
				{
					value = CellDateFormatter.EXCEL_EPOCH_DATE;
				}
				else
				{
					value = new DateTime((long)((double)CellDateFormatter.EXCEL_EPOCH_TIME.Ticks + num));
				}
			}
			DateTime dateTime = (DateTime)value;
			if (this.millisecondPartLength > 0)
			{
				double num2 = (double)dateTime.Millisecond / 1000.0 * Math.Pow(10.0, (double)this.millisecondPartLength);
				num2 -= Math.Truncate(num2);
				if (num2 >= 0.5)
				{
					dateTime = dateTime.AddMilliseconds((1.0 - num2) / Math.Pow(10.0, (double)this.millisecondPartLength) * 1000.0);
				}
			}
			this.dateFmt.Format(dateTime, toAppendTo, CultureInfo.CurrentCulture);
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x000475DE File Offset: 0x000457DE
		public override void SimpleValue(StringBuilder toAppendTo, object value)
		{
			CellDateFormatter.SIMPLE_DATE.FormatValue(toAppendTo, value);
		}

		// Token: 0x04000B05 RID: 2821
		private bool amPmUpper;

		// Token: 0x04000B06 RID: 2822
		private bool ShowM;

		// Token: 0x04000B07 RID: 2823
		private bool ShowAmPm;

		// Token: 0x04000B08 RID: 2824
		private FormatBase dateFmt;

		// Token: 0x04000B09 RID: 2825
		private string sFmt;

		// Token: 0x04000B0A RID: 2826
		private int millisecondPartLength;

		// Token: 0x04000B0B RID: 2827
		private static readonly TimeSpan EXCEL_EPOCH_TIME;

		// Token: 0x04000B0C RID: 2828
		private static readonly DateTime EXCEL_EPOCH_DATE;

		// Token: 0x04000B0D RID: 2829
		private static readonly CellFormatter SIMPLE_DATE = new CellDateFormatter("mm/d/y");

		// Token: 0x02000218 RID: 536
		private class DatePartHandler : CellFormatPart.IPartHandler
		{
			// Token: 0x060013D8 RID: 5080 RVA: 0x000480C8 File Offset: 0x000462C8
			public DatePartHandler(CellDateFormatter formatter)
			{
				this._formatter = formatter;
			}

			// Token: 0x060013D9 RID: 5081 RVA: 0x000480E8 File Offset: 0x000462E8
			public string HandlePart(Match m, string part, CellFormatType type, StringBuilder desc)
			{
				int length = desc.Length;
				char c = part[0];
				char c2 = c;
				if (c2 > 'S')
				{
					if (c2 <= 'h')
					{
						if (c2 <= 'a')
						{
							if (c2 != 'Y')
							{
								if (c2 != 'a')
								{
									goto IL_271;
								}
								goto IL_1F8;
							}
						}
						else
						{
							if (c2 == 'd')
							{
								goto IL_132;
							}
							if (c2 != 'h')
							{
								goto IL_271;
							}
							goto IL_111;
						}
					}
					else if (c2 <= 'p')
					{
						if (c2 == 'm')
						{
							goto IL_140;
						}
						if (c2 != 'p')
						{
							goto IL_271;
						}
						goto IL_1F8;
					}
					else
					{
						if (c2 == 's')
						{
							goto IL_D8;
						}
						if (c2 != 'y')
						{
							goto IL_271;
						}
					}
					this.mStart = -1;
					if (part.Length == 3)
					{
						part = "yyyy";
					}
					return part.ToLower();
				}
				if (c2 <= 'D')
				{
					if (c2 == '0')
					{
						this.mStart = -1;
						int length2 = part.Length;
						this._formatter.sFmt = string.Concat(new object[]
						{
							"%0",
							length2 + 2,
							".",
							length2,
							"f"
						});
						this._formatter.millisecondPartLength = length2;
						return part.Replace('0', 'f');
					}
					if (c2 == 'A')
					{
						goto IL_1F8;
					}
					if (c2 != 'D')
					{
						goto IL_271;
					}
					goto IL_132;
				}
				else if (c2 <= 'M')
				{
					if (c2 == 'H')
					{
						goto IL_111;
					}
					if (c2 != 'M')
					{
						goto IL_271;
					}
					goto IL_140;
				}
				else
				{
					if (c2 == 'P')
					{
						goto IL_1F8;
					}
					if (c2 != 'S')
					{
						goto IL_271;
					}
				}
				IL_D8:
				if (this.mStart >= 0)
				{
					for (int i = 0; i < this.mLen; i++)
					{
						desc[this.mStart + i] = 'm';
					}
					this.mStart = -1;
				}
				return part.ToLower();
				IL_111:
				this.mStart = -1;
				this.hStart = length;
				this.hLen = part.Length;
				return part.ToLower();
				IL_132:
				this.mStart = -1;
				return part.ToLower();
				IL_140:
				this.mStart = length;
				this.mLen = part.Length;
				if (this.hStart >= 0)
				{
					return part.ToLower();
				}
				return part.ToUpper();
				IL_1F8:
				if (part.Length <= 1)
				{
					return null;
				}
				this.mStart = -1;
				this._formatter.ShowAmPm = true;
				this._formatter.ShowM = (char.ToLower(part[1]) == 'm');
				this._formatter.amPmUpper = (this._formatter.ShowM || char.IsUpper(part[0]));
				if (this._formatter.ShowM)
				{
					return "tt";
				}
				return "t";
				IL_271:
				return null;
			}

			// Token: 0x060013DA RID: 5082 RVA: 0x00048368 File Offset: 0x00046568
			public void Finish(StringBuilder toAppendTo)
			{
				if (this.hStart >= 0 && !this._formatter.ShowAmPm)
				{
					for (int i = 0; i < this.hLen; i++)
					{
						toAppendTo[this.hStart + i] = 'H';
					}
				}
			}

			// Token: 0x04000B1C RID: 2844
			private CellDateFormatter _formatter;

			// Token: 0x04000B1D RID: 2845
			private int mStart = -1;

			// Token: 0x04000B1E RID: 2846
			private int mLen;

			// Token: 0x04000B1F RID: 2847
			private int hStart = -1;

			// Token: 0x04000B20 RID: 2848
			private int hLen;
		}
	}
}
