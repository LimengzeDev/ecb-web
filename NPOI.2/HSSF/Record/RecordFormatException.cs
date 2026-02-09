using System;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000209 RID: 521
	public class RecordFormatException : Exception
	{
		// Token: 0x060012BD RID: 4797 RVA: 0x000307F0 File Offset: 0x0002E9F0
		public RecordFormatException(string exception) : base(exception)
		{
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x000307F9 File Offset: 0x0002E9F9
		public RecordFormatException(string exception, Exception thr) : base(exception, thr)
		{
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x00030803 File Offset: 0x0002EA03
		public RecordFormatException(Exception thr) : base("", thr)
		{
		}
	}
}
