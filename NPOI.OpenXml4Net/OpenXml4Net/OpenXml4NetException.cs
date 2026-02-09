using System;
using NPOI.OpenXml4Net.Exceptions;

namespace NPOI.OpenXml4Net
{
	// Token: 0x02000002 RID: 2
	public class OpenXml4NetException : Exception
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		public OpenXml4NetException(string msg) : base(msg)
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020D9 File Offset: 0x000002D9
		public OpenXml4NetException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x04000001 RID: 1
		private InvalidFormatException ex;
	}
}
