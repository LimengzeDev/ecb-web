using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000D9 RID: 217
	internal class AuthorizationFilterTracer : FilterTracer, IAuthorizationFilter, IFilter
	{
		// Token: 0x06000576 RID: 1398 RVA: 0x00013709 File Offset: 0x00011909
		public AuthorizationFilterTracer(IAuthorizationFilter innerFilter, ITraceWriter traceWriter) : base(innerFilter, traceWriter)
		{
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x00013713 File Offset: 0x00011913
		private IAuthorizationFilter InnerAuthorizationFilter
		{
			get
			{
				return base.InnerFilter as IAuthorizationFilter;
			}
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00013760 File Offset: 0x00011960
		public Task<HttpResponseMessage> ExecuteAuthorizationFilterAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation)
		{
			Action<TraceRecord> beginTrace = null;
			Func<Task<HttpResponseMessage>> execute = () => this.InnerAuthorizationFilter.ExecuteAuthorizationFilterAsync(actionContext, cancellationToken, continuation);
			Action<TraceRecord, HttpResponseMessage> endTrace = delegate(TraceRecord tr, HttpResponseMessage response)
			{
				if (response != null)
				{
					tr.Status = response.StatusCode;
				}
			};
			Action<TraceRecord> errorTrace = null;
			return base.TraceWriter.TraceBeginEndAsync(actionContext.Request, TraceCategories.FiltersCategory, TraceLevel.Info, this.InnerAuthorizationFilter.GetType().Name, "ExecuteAuthorizationFilterAsync", beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x040001A6 RID: 422
		private const string ExecuteAuthorizationFilterAsyncMethodName = "ExecuteAuthorizationFilterAsync";
	}
}
