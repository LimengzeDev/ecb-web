using System;
using System.Runtime.Serialization;

namespace Newtonsoft.Json
{
	// Token: 0x02000072 RID: 114
	[Serializable]
	public class JsonSerializationException : JsonException
	{
		// Token: 0x060004FC RID: 1276 RVA: 0x000121E9 File Offset: 0x000103E9
		public JsonSerializationException()
		{
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x000121F1 File Offset: 0x000103F1
		public JsonSerializationException(string message) : base(message)
		{
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x000121FA File Offset: 0x000103FA
		public JsonSerializationException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00012204 File Offset: 0x00010404
		public JsonSerializationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0001220E File Offset: 0x0001040E
		internal static JsonSerializationException Create(JsonReader reader, string message)
		{
			return JsonSerializationException.Create(reader, message, null);
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00012218 File Offset: 0x00010418
		internal static JsonSerializationException Create(JsonReader reader, string message, Exception ex)
		{
			return JsonSerializationException.Create(reader as IJsonLineInfo, reader.Path, message, ex);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0001222D File Offset: 0x0001042D
		internal static JsonSerializationException Create(IJsonLineInfo lineInfo, string path, string message, Exception ex)
		{
			message = JsonPosition.FormatMessage(lineInfo, path, message);
			return new JsonSerializationException(message, ex);
		}
	}
}
