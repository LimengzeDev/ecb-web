using System;
using System.Globalization;
using System.Text;

namespace NPOI.SS.Util
{
	// Token: 0x0200055C RID: 1372
	public class SSNFormat : FormatBase
	{
		// Token: 0x06002E09 RID: 11785 RVA: 0x00092F35 File Offset: 0x00091135
		private SSNFormat()
		{
		}

		// Token: 0x06002E0A RID: 11786 RVA: 0x00092F40 File Offset: 0x00091140
		public override string Format(object obj, CultureInfo culture)
		{
			string text = ((double)obj).ToString(SSNFormat.df, culture);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(text.Substring(0, 3)).Append('-');
			stringBuilder.Append(text.Substring(3, 2)).Append('-');
			stringBuilder.Append(text.Substring(5, 4));
			return stringBuilder.ToString();
		}

		// Token: 0x06002E0B RID: 11787 RVA: 0x00092FA9 File Offset: 0x000911A9
		public override StringBuilder Format(object obj, StringBuilder toAppendTo, CultureInfo culture)
		{
			return toAppendTo.Append(this.Format((long)obj, culture));
		}

		// Token: 0x06002E0C RID: 11788 RVA: 0x00092FC4 File Offset: 0x000911C4
		public override object ParseObject(string source, int pos)
		{
			string s = source.Substring(pos);
			return long.Parse(s, CultureInfo.InvariantCulture);
		}

		// Token: 0x0400172A RID: 5930
		public static FormatBase instance = new SSNFormat();

		// Token: 0x0400172B RID: 5931
		private static string df = "000000000";
	}
}
