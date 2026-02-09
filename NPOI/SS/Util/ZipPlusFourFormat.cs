using System;
using System.Globalization;
using System.Text;

namespace NPOI.SS.Util
{
	// Token: 0x0200055D RID: 1373
	public class ZipPlusFourFormat : FormatBase
	{
		// Token: 0x06002E0E RID: 11790 RVA: 0x00092FFF File Offset: 0x000911FF
		private ZipPlusFourFormat()
		{
		}

		// Token: 0x06002E0F RID: 11791 RVA: 0x00093008 File Offset: 0x00091208
		public override string Format(object obj, CultureInfo culture)
		{
			string text = ((double)obj).ToString(ZipPlusFourFormat.df, culture);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(text.Substring(0, 5)).Append('-');
			stringBuilder.Append(text.Substring(5, 4));
			return stringBuilder.ToString();
		}

		// Token: 0x06002E10 RID: 11792 RVA: 0x0009305B File Offset: 0x0009125B
		public override StringBuilder Format(object obj, StringBuilder toAppendTo, CultureInfo culture)
		{
			return toAppendTo.Append(this.Format(obj, culture));
		}

		// Token: 0x06002E11 RID: 11793 RVA: 0x0009306C File Offset: 0x0009126C
		public override object ParseObject(string source, int pos)
		{
			string s = source.Substring(pos);
			return long.Parse(s, CultureInfo.InvariantCulture);
		}

		// Token: 0x0400172C RID: 5932
		public static FormatBase instance = new ZipPlusFourFormat();

		// Token: 0x0400172D RID: 5933
		private static string df = "000000000";
	}
}
