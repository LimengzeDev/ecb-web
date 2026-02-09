using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace NPOI.SS.Util
{
	// Token: 0x0200055F RID: 1375
	public class DecimalFormat : FormatBase
	{
		// Token: 0x06002E18 RID: 11800 RVA: 0x000931DF File Offset: 0x000913DF
		public DecimalFormat()
		{
		}

		// Token: 0x06002E19 RID: 11801 RVA: 0x000931E7 File Offset: 0x000913E7
		public DecimalFormat(string pattern)
		{
			if (pattern.IndexOf("'", StringComparison.Ordinal) != -1)
			{
				throw new ArgumentException("invalid pattern");
			}
			this.pattern = pattern;
		}

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x06002E1A RID: 11802 RVA: 0x00093210 File Offset: 0x00091410
		public string Pattern
		{
			get
			{
				return this.pattern;
			}
		}

		// Token: 0x06002E1B RID: 11803 RVA: 0x00093218 File Offset: 0x00091418
		public override string Format(object obj)
		{
			return this.Format(obj, CultureInfo.CurrentCulture);
		}

		// Token: 0x06002E1C RID: 11804 RVA: 0x00093228 File Offset: 0x00091428
		public override string Format(object obj, CultureInfo culture)
		{
			this.pattern = DecimalFormat.RegexFraction.Replace(this.pattern, "/");
			if (this.pattern.IndexOf("'", StringComparison.Ordinal) != -1)
			{
				return Convert.ToDouble(obj, CultureInfo.InvariantCulture).ToString(culture);
			}
			return Convert.ToDouble(obj, CultureInfo.InvariantCulture).ToString(this.pattern, culture);
		}

		// Token: 0x06002E1D RID: 11805 RVA: 0x00093293 File Offset: 0x00091493
		public override StringBuilder Format(object obj, StringBuilder toAppendTo, CultureInfo culture)
		{
			return toAppendTo.Append(this.Format((double)obj, culture));
		}

		// Token: 0x06002E1E RID: 11806 RVA: 0x000932AD File Offset: 0x000914AD
		public override object ParseObject(string source, int pos)
		{
			return decimal.Parse(source.Substring(pos), CultureInfo.CurrentCulture);
		}

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x06002E1F RID: 11807 RVA: 0x000932C5 File Offset: 0x000914C5
		// (set) Token: 0x06002E20 RID: 11808 RVA: 0x000932CD File Offset: 0x000914CD
		public bool ParseIntegerOnly
		{
			get
			{
				return this._parseIntegerOnly;
			}
			set
			{
				this._parseIntegerOnly = value;
			}
		}

		// Token: 0x04001730 RID: 5936
		private string pattern;

		// Token: 0x04001731 RID: 5937
		private static readonly Regex RegexFraction = new Regex("#+/#+");

		// Token: 0x04001732 RID: 5938
		private bool _parseIntegerOnly;
	}
}
