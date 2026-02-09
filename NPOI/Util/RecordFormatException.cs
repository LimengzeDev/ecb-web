using System;

namespace NPOI.Util
{
	// Token: 0x02000194 RID: 404
	[Serializable]
	public class RecordFormatException : RuntimeException
	{
		// Token: 0x06000C9E RID: 3230 RVA: 0x00030C91 File Offset: 0x0002EE91
		public RecordFormatException(string exception) : base(exception)
		{
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x00030C9A File Offset: 0x0002EE9A
		public RecordFormatException(string exception, Exception ex) : base(exception, ex)
		{
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00030CA4 File Offset: 0x0002EEA4
		public RecordFormatException(Exception ex) : base(ex)
		{
		}
	}
}
