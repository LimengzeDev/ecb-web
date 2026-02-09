using System;

namespace Newtonsoft.Json
{
	// Token: 0x02000031 RID: 49
	public class JsonWriterException : Exception
	{
		// Token: 0x0600025A RID: 602 RVA: 0x0000B794 File Offset: 0x00009994
		public JsonWriterException()
		{
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000B79C File Offset: 0x0000999C
		public JsonWriterException(string message) : base(message)
		{
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000B7A8 File Offset: 0x000099A8
		public JsonWriterException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
