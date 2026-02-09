using System;
using System.Runtime.Serialization;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x02000081 RID: 129
	[Serializable]
	public class JsonSchemaException : JsonException
	{
		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x000160CC File Offset: 0x000142CC
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x000160D4 File Offset: 0x000142D4
		public int LineNumber { get; private set; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x000160DD File Offset: 0x000142DD
		// (set) Token: 0x0600067E RID: 1662 RVA: 0x000160E5 File Offset: 0x000142E5
		public int LinePosition { get; private set; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x000160EE File Offset: 0x000142EE
		// (set) Token: 0x06000680 RID: 1664 RVA: 0x000160F6 File Offset: 0x000142F6
		public string Path { get; private set; }

		// Token: 0x06000681 RID: 1665 RVA: 0x000160FF File Offset: 0x000142FF
		public JsonSchemaException()
		{
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00016107 File Offset: 0x00014307
		public JsonSchemaException(string message) : base(message)
		{
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00016110 File Offset: 0x00014310
		public JsonSchemaException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0001611A File Offset: 0x0001431A
		public JsonSchemaException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00016124 File Offset: 0x00014324
		internal JsonSchemaException(string message, Exception innerException, string path, int lineNumber, int linePosition) : base(message, innerException)
		{
			this.Path = path;
			this.LineNumber = lineNumber;
			this.LinePosition = linePosition;
		}
	}
}
