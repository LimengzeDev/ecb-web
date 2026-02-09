using System;
using System.Text;

namespace NPOI.SS.Util
{
	// Token: 0x02000126 RID: 294
	public class ZipPlusFourFormat : FormatBase
	{
		// Token: 0x06000A55 RID: 2645 RVA: 0x00017FF2 File Offset: 0x000161F2
		private ZipPlusFourFormat()
		{
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00017FFC File Offset: 0x000161FC
		public override string Format(object obj)
		{
			string text = ((double)obj).ToString(ZipPlusFourFormat.df);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(text.Substring(0, 5)).Append('-');
			stringBuilder.Append(text.Substring(5, 4));
			return stringBuilder.ToString();
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x0001804E File Offset: 0x0001624E
		public override StringBuilder Format(object obj, StringBuilder toAppendTo)
		{
			return toAppendTo.Append(this.Format(obj));
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x00018060 File Offset: 0x00016260
		public override object ParseObject(string source, int pos)
		{
			string s = source.Substring(pos);
			return long.Parse(s);
		}

		// Token: 0x0400040A RID: 1034
		public static FormatBase instance = new ZipPlusFourFormat();

		// Token: 0x0400040B RID: 1035
		private static string df = "000000000";
	}
}
