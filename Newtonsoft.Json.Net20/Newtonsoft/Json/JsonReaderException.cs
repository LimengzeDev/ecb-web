using System;

namespace Newtonsoft.Json
{
	// Token: 0x02000032 RID: 50
	public class JsonReaderException : Exception
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000B7B4 File Offset: 0x000099B4
		// (set) Token: 0x0600025E RID: 606 RVA: 0x0000B7BC File Offset: 0x000099BC
		public int LineNumber { get; private set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0000B7C8 File Offset: 0x000099C8
		// (set) Token: 0x06000260 RID: 608 RVA: 0x0000B7D0 File Offset: 0x000099D0
		public int LinePosition { get; private set; }

		// Token: 0x06000261 RID: 609 RVA: 0x0000B7DC File Offset: 0x000099DC
		public JsonReaderException()
		{
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000B7E4 File Offset: 0x000099E4
		public JsonReaderException(string message) : base(message)
		{
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000B7F0 File Offset: 0x000099F0
		public JsonReaderException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000B7FC File Offset: 0x000099FC
		internal JsonReaderException(string message, Exception innerException, int lineNumber, int linePosition) : base(message, innerException)
		{
			this.LineNumber = lineNumber;
			this.LinePosition = linePosition;
		}
	}
}
