using System;
using System.Runtime.Serialization;

namespace System.Web
{
	// Token: 0x0200009C RID: 156
	[Serializable]
	public sealed class HttpRequestValidationException : HttpException
	{
		// Token: 0x06000A04 RID: 2564 RVA: 0x00016DA8 File Offset: 0x00014FA8
		public HttpRequestValidationException()
		{
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x00017157 File Offset: 0x00015357
		public HttpRequestValidationException(string message) : base(message)
		{
			base.SetFormatter(new UnhandledErrorFormatter(this, SR.GetString("Dangerous_input_detected_descr"), null));
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x00016DF3 File Offset: 0x00014FF3
		public HttpRequestValidationException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x00016DE9 File Offset: 0x00014FE9
		private HttpRequestValidationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
