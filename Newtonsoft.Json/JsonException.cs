using System;
using System.Runtime.Serialization;

namespace Newtonsoft.Json
{
	// Token: 0x02000027 RID: 39
	[Serializable]
	public class JsonException : Exception
	{
		// Token: 0x06000181 RID: 385 RVA: 0x0000705C File Offset: 0x0000525C
		public JsonException()
		{
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00007064 File Offset: 0x00005264
		public JsonException(string message) : base(message)
		{
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000706D File Offset: 0x0000526D
		public JsonException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00007077 File Offset: 0x00005277
		public JsonException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
