using System;

namespace NPOI.OpenXml4Net.Exceptions
{
	// Token: 0x02000003 RID: 3
	public class InvalidFormatException : OpenXml4NetException
	{
		// Token: 0x06000003 RID: 3 RVA: 0x000020E3 File Offset: 0x000002E3
		public InvalidFormatException(string message) : base(message)
		{
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020EC File Offset: 0x000002EC
		public InvalidFormatException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x04000002 RID: 2
		private string p;

		// Token: 0x04000003 RID: 3
		private InvalidFormatException ex;
	}
}
