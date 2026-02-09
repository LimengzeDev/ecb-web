using System;
using System.Runtime.Serialization;

namespace Newtonsoft.Json
{
	// Token: 0x0200006F RID: 111
	[Serializable]
	public class JsonReaderException : JsonException
	{
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x000112A5 File Offset: 0x0000F4A5
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x000112AD File Offset: 0x0000F4AD
		public int LineNumber { get; private set; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x000112B6 File Offset: 0x0000F4B6
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x000112BE File Offset: 0x0000F4BE
		public int LinePosition { get; private set; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x000112C7 File Offset: 0x0000F4C7
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x000112CF File Offset: 0x0000F4CF
		public string Path { get; private set; }

		// Token: 0x060004A0 RID: 1184 RVA: 0x000112D8 File Offset: 0x0000F4D8
		public JsonReaderException()
		{
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x000112E0 File Offset: 0x0000F4E0
		public JsonReaderException(string message) : base(message)
		{
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x000112E9 File Offset: 0x0000F4E9
		public JsonReaderException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x000112F3 File Offset: 0x0000F4F3
		public JsonReaderException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x000112FD File Offset: 0x0000F4FD
		internal JsonReaderException(string message, Exception innerException, string path, int lineNumber, int linePosition) : base(message, innerException)
		{
			this.Path = path;
			this.LineNumber = lineNumber;
			this.LinePosition = linePosition;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0001131E File Offset: 0x0000F51E
		internal static JsonReaderException Create(JsonReader reader, string message)
		{
			return JsonReaderException.Create(reader, message, null);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00011328 File Offset: 0x0000F528
		internal static JsonReaderException Create(JsonReader reader, string message, Exception ex)
		{
			return JsonReaderException.Create(reader as IJsonLineInfo, reader.Path, message, ex);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00011340 File Offset: 0x0000F540
		internal static JsonReaderException Create(IJsonLineInfo lineInfo, string path, string message, Exception ex)
		{
			message = JsonPosition.FormatMessage(lineInfo, path, message);
			int lineNumber;
			int linePosition;
			if (lineInfo != null && lineInfo.HasLineInfo())
			{
				lineNumber = lineInfo.LineNumber;
				linePosition = lineInfo.LinePosition;
			}
			else
			{
				lineNumber = 0;
				linePosition = 0;
			}
			return new JsonReaderException(message, ex, path, lineNumber, linePosition);
		}
	}
}
