using System;
using System.Net.Http;

namespace System.Web.Http.Tracing
{
	// Token: 0x020000C7 RID: 199
	public interface ITraceWriter
	{
		// Token: 0x060004F9 RID: 1273
		void Trace(HttpRequestMessage request, string category, TraceLevel level, Action<TraceRecord> traceAction);
	}
}
