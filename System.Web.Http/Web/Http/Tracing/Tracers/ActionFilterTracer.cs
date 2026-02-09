using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000D2 RID: 210
	internal class ActionFilterTracer : FilterTracer, IActionFilter, IFilter
	{
		// Token: 0x06000557 RID: 1367 RVA: 0x00012E5D File Offset: 0x0001105D
		public ActionFilterTracer(IActionFilter innerFilter, ITraceWriter traceWriter) : base(innerFilter, traceWriter)
		{
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x00012E67 File Offset: 0x00011067
		private IActionFilter InnerActionFilter
		{
			get
			{
				return base.InnerFilter as IActionFilter;
			}
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x00012EB4 File Offset: 0x000110B4
		Task<HttpResponseMessage> IActionFilter.ExecuteActionFilterAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation)
		{
			Action<TraceRecord> beginTrace = null;
			Func<Task<HttpResponseMessage>> execute = () => this.InnerActionFilter.ExecuteActionFilterAsync(actionContext, cancellationToken, continuation);
			Action<TraceRecord, HttpResponseMessage> endTrace = delegate(TraceRecord tr, HttpResponseMessage response)
			{
				if (response != null)
				{
					tr.Status = response.StatusCode;
				}
			};
			Action<TraceRecord> errorTrace = null;
			return base.TraceWriter.TraceBeginEndAsync(actionContext.Request, TraceCategories.FiltersCategory, TraceLevel.Info, this.InnerActionFilter.GetType().Name, "ExecuteActionFilterAsync", beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x0400018F RID: 399
		private const string ExecuteActionFilterAsyncMethodName = "ExecuteActionFilterAsync";
	}
}
