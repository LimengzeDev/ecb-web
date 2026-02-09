using System;
using System.Globalization;
using System.Text;

namespace NPOI.SS.Util
{
	// Token: 0x02000533 RID: 1331
	public class SimpleDateFormat : FormatBase
	{
		// Token: 0x06002D39 RID: 11577 RVA: 0x0008FFF1 File Offset: 0x0008E1F1
		public SimpleDateFormat()
		{
		}

		// Token: 0x06002D3A RID: 11578 RVA: 0x0008FFF9 File Offset: 0x0008E1F9
		public SimpleDateFormat(string pattern)
		{
			this.pattern = pattern;
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x00090008 File Offset: 0x0008E208
		public override string Format(object obj)
		{
			return this.Format(obj, CultureInfo.CurrentCulture);
		}

		// Token: 0x06002D3C RID: 11580 RVA: 0x00090018 File Offset: 0x0008E218
		public override string Format(object obj, CultureInfo culture)
		{
			return ((DateTime)obj).ToString(this.pattern, culture);
		}

		// Token: 0x06002D3D RID: 11581 RVA: 0x0009003C File Offset: 0x0008E23C
		public override StringBuilder Format(object obj, StringBuilder toAppendTo, CultureInfo culture)
		{
			return toAppendTo.Append(this.Format((DateTime)obj, culture));
		}

		// Token: 0x06002D3E RID: 11582 RVA: 0x00090058 File Offset: 0x0008E258
		public override object ParseObject(string source, int pos)
		{
			return DateTime.Parse(source.Substring(pos), CultureInfo.InvariantCulture).ToUniversalTime();
		}

		// Token: 0x06002D3F RID: 11583 RVA: 0x00090083 File Offset: 0x0008E283
		public DateTime Parse(string source)
		{
			return DateTime.Parse(source, CultureInfo.InvariantCulture);
		}

		// Token: 0x04001556 RID: 5462
		protected string pattern;
	}
}
