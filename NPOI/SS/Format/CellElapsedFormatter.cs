using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace NPOI.SS.Format
{
	// Token: 0x02000219 RID: 537
	public class CellElapsedFormatter : CellFormatter
	{
		// Token: 0x060013DB RID: 5083 RVA: 0x000483AC File Offset: 0x000465AC
		public CellElapsedFormatter(string pattern) : base(pattern)
		{
			this.specs = new List<CellElapsedFormatter.TimeSpec>();
			StringBuilder stringBuilder = CellFormatPart.ParseFormat(pattern, CellFormatType.ELAPSED, new CellElapsedFormatter.ElapsedPartHandler(this));
			for (int i = this.specs.Count - 1; i >= 0; i--)
			{
				CellElapsedFormatter.TimeSpec timeSpec = this.specs[i];
				stringBuilder.Remove(timeSpec.pos, timeSpec.len);
				stringBuilder.Insert(timeSpec.pos, "D" + timeSpec.len);
				if (timeSpec.type != this.topmost.type)
				{
					timeSpec.modBy = CellElapsedFormatter.modFor(timeSpec.type, timeSpec.len);
				}
			}
			this.printfFmt = stringBuilder.ToString();
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x00048470 File Offset: 0x00046670
		private CellElapsedFormatter.TimeSpec AssignSpec(char type, int pos, int len)
		{
			CellElapsedFormatter.TimeSpec timeSpec = new CellElapsedFormatter.TimeSpec(type, pos, len, CellElapsedFormatter.factorFor(type, len));
			this.specs.Add(timeSpec);
			return timeSpec;
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x0004849C File Offset: 0x0004669C
		private static double factorFor(char type, int len)
		{
			if (type <= 'h')
			{
				if (type == '0')
				{
					return 1.1574074074074073E-05 / Math.Pow(10.0, (double)len);
				}
				if (type == 'h')
				{
					return 0.041666666666666664;
				}
			}
			else
			{
				if (type == 'm')
				{
					return 0.0006944444444444444;
				}
				if (type == 's')
				{
					return 1.1574074074074073E-05;
				}
			}
			throw new ArgumentException("Uknown elapsed time spec: " + type);
		}

		// Token: 0x060013DE RID: 5086 RVA: 0x00048518 File Offset: 0x00046718
		private static double modFor(char type, int len)
		{
			if (type <= 'h')
			{
				if (type == '0')
				{
					return Math.Pow(10.0, (double)len);
				}
				if (type == 'h')
				{
					return 24.0;
				}
			}
			else
			{
				if (type == 'm')
				{
					return 60.0;
				}
				if (type == 's')
				{
					return 60.0;
				}
			}
			throw new ArgumentException("Uknown elapsed time spec: " + type);
		}

		// Token: 0x060013DF RID: 5087 RVA: 0x00048588 File Offset: 0x00046788
		public override void FormatValue(StringBuilder toAppendTo, object value)
		{
			double num = (double)value;
			if (num < 0.0)
			{
				toAppendTo.Append('-');
				num = -num;
			}
			long[] array = new long[this.specs.Count];
			for (int i = 0; i < this.specs.Count; i++)
			{
				array[i] = this.specs[i].ValueFor(num);
			}
			string[] array2 = this.printfFmt.Split(":. []".ToCharArray());
			string value2 = string.Empty;
			int num2 = 0;
			int num3 = 0;
			Regex regex = new Regex("D\\d+");
			foreach (string text in array2)
			{
				num2 += text.Length;
				if (num2 < this.printfFmt.Length)
				{
					value2 = this.printfFmt[num2].ToString();
					num2++;
				}
				else
				{
					value2 = string.Empty;
				}
				if (regex.IsMatch(text))
				{
					toAppendTo.Append(array[num3].ToString(text)).Append(value2);
					num3++;
				}
				else
				{
					toAppendTo.Append(text).Append(value2);
				}
			}
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x000486C4 File Offset: 0x000468C4
		public override void SimpleValue(StringBuilder toAppendTo, object value)
		{
			this.FormatValue(toAppendTo, value);
		}

		// Token: 0x04000B21 RID: 2849
		private const double HOUR__FACTOR = 0.041666666666666664;

		// Token: 0x04000B22 RID: 2850
		private const double MIN__FACTOR = 0.0006944444444444444;

		// Token: 0x04000B23 RID: 2851
		private const double SEC__FACTOR = 1.1574074074074073E-05;

		// Token: 0x04000B24 RID: 2852
		private List<CellElapsedFormatter.TimeSpec> specs;

		// Token: 0x04000B25 RID: 2853
		private CellElapsedFormatter.TimeSpec topmost;

		// Token: 0x04000B26 RID: 2854
		private string printfFmt;

		// Token: 0x04000B27 RID: 2855
		private static readonly Regex PERCENTS = new Regex("%");

		// Token: 0x0200021A RID: 538
		private class TimeSpec
		{
			// Token: 0x060013E2 RID: 5090 RVA: 0x000486DF File Offset: 0x000468DF
			public TimeSpec(char type, int pos, int len, double factor)
			{
				this.type = type;
				this.pos = pos;
				this.len = len;
				this.factor = factor;
				this.modBy = 0.0;
			}

			// Token: 0x060013E3 RID: 5091 RVA: 0x00048714 File Offset: 0x00046914
			public long ValueFor(double elapsed)
			{
				double num;
				if (this.modBy == 0.0)
				{
					num = elapsed / this.factor;
				}
				else
				{
					num = elapsed / this.factor % this.modBy;
				}
				if (this.type == '0')
				{
					return (long)Math.Round(num);
				}
				return (long)num;
			}

			// Token: 0x04000B28 RID: 2856
			internal char type;

			// Token: 0x04000B29 RID: 2857
			internal int pos;

			// Token: 0x04000B2A RID: 2858
			internal int len;

			// Token: 0x04000B2B RID: 2859
			internal double factor;

			// Token: 0x04000B2C RID: 2860
			internal double modBy;
		}

		// Token: 0x0200021B RID: 539
		private class ElapsedPartHandler : CellFormatPart.IPartHandler
		{
			// Token: 0x060013E4 RID: 5092 RVA: 0x00048761 File Offset: 0x00046961
			public ElapsedPartHandler(CellElapsedFormatter formatter)
			{
				this._formatter = formatter;
			}

			// Token: 0x060013E5 RID: 5093 RVA: 0x00048770 File Offset: 0x00046970
			public string HandlePart(Match m, string part, CellFormatType type, StringBuilder desc)
			{
				int length = desc.Length;
				char c = part[0];
				char c2 = c;
				if (c2 <= '0')
				{
					if (c2 <= '"')
					{
						if (c2 == '\n')
						{
							return "%n";
						}
						if (c2 != '"')
						{
							return part;
						}
						return part.Substring(1, part.Length - 2);
					}
					else if (c2 != '*')
					{
						if (c2 != '0')
						{
							return part;
						}
					}
					else
					{
						if (part.Length > 1)
						{
							return CellFormatPart.ExpandChar(part);
						}
						return part;
					}
				}
				else if (c2 <= 'h')
				{
					switch (c2)
					{
					case '[':
					{
						if (part.Length < 3)
						{
							return part;
						}
						if (this._formatter.topmost != null)
						{
							throw new ArgumentException("Duplicate '[' times in format");
						}
						part = part.ToLower();
						int num = part.Length - 2;
						this._formatter.topmost = this._formatter.AssignSpec(part[1], length, num);
						return part.Substring(1, num);
					}
					case '\\':
						return part.Substring(1);
					case ']':
					case '^':
						return part;
					case '_':
						return null;
					default:
						if (c2 != 'h')
						{
							return part;
						}
						break;
					}
				}
				else if (c2 != 'm' && c2 != 's')
				{
					return part;
				}
				part = part.ToLower();
				this._formatter.AssignSpec(part[0], length, part.Length);
				return part;
			}

			// Token: 0x04000B2D RID: 2861
			private CellElapsedFormatter _formatter;
		}
	}
}
