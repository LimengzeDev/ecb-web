using System;
using System.Text;

namespace NPOI.SS.Util
{
	// Token: 0x02000129 RID: 297
	public class SimpleDateFormat : FormatBase
	{
		// Token: 0x06000A64 RID: 2660 RVA: 0x0001826B File Offset: 0x0001646B
		public SimpleDateFormat()
		{
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x00018273 File Offset: 0x00016473
		public SimpleDateFormat(string pattern)
		{
			this.pattern = pattern;
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x00018284 File Offset: 0x00016484
		public override string Format(object obj)
		{
			return ((DateTime)obj).ToString(this.pattern);
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x000182A7 File Offset: 0x000164A7
		public override StringBuilder Format(object obj, StringBuilder toAppendTo)
		{
			return toAppendTo.Append(this.Format((DateTime)obj));
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x000182C0 File Offset: 0x000164C0
		public override object ParseObject(string source, int pos)
		{
			return DateTime.Parse(source.Substring(pos));
		}

		// Token: 0x0400040F RID: 1039
		private string pattern;
	}
}
