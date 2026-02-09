using System;
using System.Globalization;
using System.Text;

namespace NPOI.SS.Util
{
	// Token: 0x020002FC RID: 764
	public abstract class FormatBase
	{
		// Token: 0x06001CD8 RID: 7384 RVA: 0x000648B5 File Offset: 0x00062AB5
		public FormatBase()
		{
		}

		// Token: 0x06001CD9 RID: 7385 RVA: 0x000648BD File Offset: 0x00062ABD
		public virtual string Format(object obj, CultureInfo culture)
		{
			return obj.ToString();
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x000648C5 File Offset: 0x00062AC5
		public virtual string Format(object obj)
		{
			return this.Format(obj, new StringBuilder(), 0).ToString();
		}

		// Token: 0x06001CDB RID: 7387 RVA: 0x000648D9 File Offset: 0x00062AD9
		public virtual StringBuilder Format(object obj, StringBuilder sb, int pos)
		{
			return sb.Append(obj.ToString());
		}

		// Token: 0x06001CDC RID: 7388
		public abstract StringBuilder Format(object obj, StringBuilder toAppendTo, CultureInfo culture);

		// Token: 0x06001CDD RID: 7389
		public abstract object ParseObject(string source, int pos);
	}
}
