using System;
using System.Text;

namespace NPOI.SS.Util
{
	// Token: 0x02000124 RID: 292
	public abstract class FormatBase
	{
		// Token: 0x06000A4C RID: 2636 RVA: 0x00017F1F File Offset: 0x0001611F
		public FormatBase()
		{
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00017F27 File Offset: 0x00016127
		public virtual string Format(object obj)
		{
			return obj.ToString();
		}

		// Token: 0x06000A4E RID: 2638
		public abstract StringBuilder Format(object obj, StringBuilder toAppendTo);

		// Token: 0x06000A4F RID: 2639
		public abstract object ParseObject(string source, int pos);
	}
}
