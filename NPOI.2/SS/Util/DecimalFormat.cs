using System;
using System.Text;

namespace NPOI.SS.Util
{
	// Token: 0x02000128 RID: 296
	public class DecimalFormat : FormatBase
	{
		// Token: 0x06000A5F RID: 2655 RVA: 0x000181CA File Offset: 0x000163CA
		public DecimalFormat()
		{
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x000181D2 File Offset: 0x000163D2
		public DecimalFormat(string pattern)
		{
			if (pattern.IndexOf("'") != -1)
			{
				throw new ArgumentException("invalid pattern");
			}
			this.pattern = pattern;
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x000181FC File Offset: 0x000163FC
		public override string Format(object obj)
		{
			if (this.pattern.IndexOf("'") != -1)
			{
				return ((double)obj).ToString();
			}
			return ((double)obj).ToString(this.pattern);
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x0001823F File Offset: 0x0001643F
		public override StringBuilder Format(object obj, StringBuilder toAppendTo)
		{
			return toAppendTo.Append(this.Format((double)obj));
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x00018258 File Offset: 0x00016458
		public override object ParseObject(string source, int pos)
		{
			return decimal.Parse(source.Substring(pos));
		}

		// Token: 0x0400040E RID: 1038
		private string pattern;
	}
}
