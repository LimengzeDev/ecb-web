using System;
using System.Runtime.Serialization;

namespace System.Web
{
	// Token: 0x02000099 RID: 153
	[Serializable]
	public sealed class HttpUnhandledException : HttpException
	{
		// Token: 0x060009E3 RID: 2531 RVA: 0x00016DA8 File Offset: 0x00014FA8
		public HttpUnhandledException()
		{
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x00016DB0 File Offset: 0x00014FB0
		public HttpUnhandledException(string message) : base(message)
		{
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00016DB9 File Offset: 0x00014FB9
		public HttpUnhandledException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetFormatter(new UnhandledErrorFormatter(innerException, message, null));
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x00016DD1 File Offset: 0x00014FD1
		internal HttpUnhandledException(string message, string postMessage, Exception innerException) : base(message, innerException)
		{
			base.SetFormatter(new UnhandledErrorFormatter(innerException, message, postMessage));
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x00016DE9 File Offset: 0x00014FE9
		private HttpUnhandledException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
