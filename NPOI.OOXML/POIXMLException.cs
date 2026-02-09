using System;

namespace NPOI
{
	// Token: 0x02000004 RID: 4
	public class POIXMLException : Exception
	{
		// Token: 0x0600002E RID: 46 RVA: 0x00002B49 File Offset: 0x00000D49
		public POIXMLException()
		{
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002B51 File Offset: 0x00000D51
		public POIXMLException(string msg) : base(msg)
		{
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002B5A File Offset: 0x00000D5A
		public POIXMLException(string msg, Exception ex) : base(msg, ex)
		{
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002B64 File Offset: 0x00000D64
		public POIXMLException(Exception ex) : base(string.Empty, ex)
		{
		}
	}
}
