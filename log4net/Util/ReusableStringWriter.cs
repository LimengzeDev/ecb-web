using System;
using System.IO;
using System.Text;

namespace log4net.Util
{
	// Token: 0x0200010A RID: 266
	public class ReusableStringWriter : StringWriter
	{
		// Token: 0x060007F1 RID: 2033 RVA: 0x0001F160 File Offset: 0x0001E160
		public ReusableStringWriter(IFormatProvider formatProvider) : base(formatProvider)
		{
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x0001F16C File Offset: 0x0001E16C
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0001F170 File Offset: 0x0001E170
		public void Reset(int maxCapacity, int defaultSize)
		{
			StringBuilder stringBuilder = this.GetStringBuilder();
			stringBuilder.Length = 0;
			if (stringBuilder.Capacity > maxCapacity)
			{
				stringBuilder.Capacity = defaultSize;
			}
		}
	}
}
