using System;
using System.Text;

namespace NPOI.SS.Util
{
	// Token: 0x02000125 RID: 293
	public class SSNFormat : FormatBase
	{
		// Token: 0x06000A50 RID: 2640 RVA: 0x00017F2F File Offset: 0x0001612F
		private SSNFormat()
		{
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x00017F38 File Offset: 0x00016138
		public override string Format(object obj)
		{
			string text = ((double)obj).ToString(SSNFormat.df);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(text.Substring(0, 3)).Append('-');
			stringBuilder.Append(text.Substring(3, 2)).Append('-');
			stringBuilder.Append(text.Substring(5, 4));
			return stringBuilder.ToString();
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x00017FA0 File Offset: 0x000161A0
		public override StringBuilder Format(object obj, StringBuilder toAppendTo)
		{
			return toAppendTo.Append(this.Format((long)obj));
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x00017FBC File Offset: 0x000161BC
		public override object ParseObject(string source, int pos)
		{
			string s = source.Substring(pos);
			return long.Parse(s);
		}

		// Token: 0x04000408 RID: 1032
		public static FormatBase instance = new SSNFormat();

		// Token: 0x04000409 RID: 1033
		private static string df = "000000000";
	}
}
