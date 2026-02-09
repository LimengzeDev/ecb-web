using System;
using System.Text;

namespace NPOI.SS.Util
{
	// Token: 0x02000127 RID: 295
	public class PhoneFormat : FormatBase
	{
		// Token: 0x06000A5A RID: 2650 RVA: 0x00018096 File Offset: 0x00016296
		private PhoneFormat()
		{
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x000180A0 File Offset: 0x000162A0
		public override string Format(object obj)
		{
			string text = ((double)obj).ToString(PhoneFormat.df);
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

		// Token: 0x06000A5C RID: 2652 RVA: 0x00018183 File Offset: 0x00016383
		public override StringBuilder Format(object obj, StringBuilder toAppendTo)
		{
			return toAppendTo.Append(this.Format(obj));
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x00018194 File Offset: 0x00016394
		public override object ParseObject(string source, int pos)
		{
			string s = source.Substring(pos);
			return long.Parse(s);
		}

		// Token: 0x0400040C RID: 1036
		public static FormatBase instance = new PhoneFormat();

		// Token: 0x0400040D RID: 1037
		private static string df = "##########";
	}
}
