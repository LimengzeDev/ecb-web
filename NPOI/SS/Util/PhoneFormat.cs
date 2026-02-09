using System;
using System.Globalization;
using System.Text;

namespace NPOI.SS.Util
{
	// Token: 0x0200055E RID: 1374
	public class PhoneFormat : FormatBase
	{
		// Token: 0x06002E13 RID: 11795 RVA: 0x000930A7 File Offset: 0x000912A7
		private PhoneFormat()
		{
		}

		// Token: 0x06002E14 RID: 11796 RVA: 0x000930B0 File Offset: 0x000912B0
		public override string Format(object obj, CultureInfo culture)
		{
			string text = ((double)obj).ToString(PhoneFormat.df, culture);
			StringBuilder stringBuilder = new StringBuilder();
			int length = text.Length;
			if (length <= 4)
			{
				return text;
			}
			string value = text.Substring(length - 4);
			int num = Math.Max(0, length - 7);
			string text2 = text.Substring(Math.Max(0, length - 7), length - 4 - num);
			num = Math.Max(0, length - 10);
			string text3 = text.Substring(num, Math.Max(0, length - 7) - num);
			if (text3 != null && text3.Trim().Length > 0)
			{
				stringBuilder.Append('(').Append(text3).Append(") ");
			}
			if (text2 != null && text2.Trim().Length > 0)
			{
				stringBuilder.Append(text2).Append('-');
			}
			stringBuilder.Append(value);
			return stringBuilder.ToString();
		}

		// Token: 0x06002E15 RID: 11797 RVA: 0x00093194 File Offset: 0x00091394
		public override StringBuilder Format(object obj, StringBuilder toAppendTo, CultureInfo culture)
		{
			return toAppendTo.Append(this.Format(obj, culture));
		}

		// Token: 0x06002E16 RID: 11798 RVA: 0x000931A4 File Offset: 0x000913A4
		public override object ParseObject(string source, int pos)
		{
			string s = source.Substring(pos);
			return long.Parse(s, CultureInfo.InvariantCulture);
		}

		// Token: 0x0400172E RID: 5934
		public static FormatBase instance = new PhoneFormat();

		// Token: 0x0400172F RID: 5935
		private static string df = "##########";
	}
}
