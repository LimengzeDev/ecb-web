using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000DE RID: 222
	internal class ExceptionFilterTracer : FilterTracer, IExceptionFilter, IFilter
	{
		// Token: 0x06000590 RID: 1424 RVA: 0x00013FC4 File Offset: 0x000121C4
		public ExceptionFilterTracer(IExceptionFilter innerFilter, ITraceWriter traceWriter) : base(innerFilter, traceWriter)
		{
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x00013FCE File Offset: 0x000121CE
		public IExceptionFilter InnerExceptionFilter
		{
			get
			{
				return base.InnerFilter as IExceptionFilter;
			}
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00014028 File Offset: 0x00012228
		public Task ExecuteExceptionFilterAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
		{
			Action<TraceRecord> beginTrace = delegate(TraceRecord tr)
			{
				tr.Exception = actionExecutedContext.Exception;
			};
			Func<Task> execute = () => this.InnerExceptionFilter.ExecuteExceptionFilterAsync(actionExecutedContext, cancellationToken);
			Action<TraceRecord> endTrace = delegate(TraceRecord tr)
			{
				tr.Exception = actionExecutedContext.Exception;
			};
			Action<TraceRecord> errorTrace = null;
			return base.TraceWriter.TraceBeginEndAsync(actionExecutedContext.Request, TraceCategories.FiltersCategory, TraceLevel.Info, this.InnerExceptionFilter.GetType().Name, "ExecuteExceptionFilterAsync", beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x040001B4 RID: 436
		private const string ExecuteExceptionFilterAsyncMethodName = "ExecuteExceptionFilterAsync";
	}
}
