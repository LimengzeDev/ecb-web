using System;
using System.Runtime.Serialization;

namespace Newtonsoft.Json
{
	// Token: 0x0200006E RID: 110
	[Serializable]
	public class JsonWriterException : JsonException
	{
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x0001123B File Offset: 0x0000F43B
		// (set) Token: 0x06000492 RID: 1170 RVA: 0x00011243 File Offset: 0x0000F443
		public string Path { get; private set; }

		// Token: 0x06000493 RID: 1171 RVA: 0x0001124C File Offset: 0x0000F44C
		public JsonWriterException()
		{
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00011254 File Offset: 0x0000F454
		public JsonWriterException(string message) : base(message)
		{
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0001125D File Offset: 0x0000F45D
		public JsonWriterException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00011267 File Offset: 0x0000F467
		public JsonWriterException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00011271 File Offset: 0x0000F471
		internal JsonWriterException(string message, Exception innerException, string path) : base(message, innerException)
		{
			this.Path = path;
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00011282 File Offset: 0x0000F482
		internal static JsonWriterException Create(JsonWriter writer, string message, Exception ex)
		{
			return JsonWriterException.Create(writer.ContainerPath, message, ex);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00011291 File Offset: 0x0000F491
		internal static JsonWriterException Create(string path, string message, Exception ex)
		{
			message = JsonPosition.FormatMessage(null, path, message);
			return new JsonWriterException(message, ex, path);
		}
	}
}
