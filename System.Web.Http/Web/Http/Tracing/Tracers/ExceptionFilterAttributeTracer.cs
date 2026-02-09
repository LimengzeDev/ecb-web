using System;
using System.Net.Http;
using System.Web.Http.Filters;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000DD RID: 221
	internal class ExceptionFilterAttributeTracer : ExceptionFilterAttribute
	{
		// Token: 0x06000588 RID: 1416 RVA: 0x00013E1A File Offset: 0x0001201A
		public ExceptionFilterAttributeTracer(ExceptionFilterAttribute innerFilter, ITraceWriter traceWriter)
		{
			this._innerFilter = innerFilter;
			this._traceStore = traceWriter;
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x00013E30 File Offset: 0x00012030
		public override bool AllowMultiple
		{
			get
			{
				return this._innerFilter.AllowMultiple;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x00013E3D File Offset: 0x0001203D
		public override object TypeId
		{
			get
			{
				return this._innerFilter.TypeId;
			}
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00013E4A File Offset: 0x0001204A
		public override bool Equals(object obj)
		{
			return this._innerFilter.Equals(obj);
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00013E58 File Offset: 0x00012058
		public override int GetHashCode()
		{
			return this._innerFilter.GetHashCode();
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00013E65 File Offset: 0x00012065
		public override bool IsDefaultAttribute()
		{
			return this._innerFilter.IsDefaultAttribute();
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00013E72 File Offset: 0x00012072
		public override bool Match(object obj)
		{
			return this._innerFilter.Match(obj);
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00013F38 File Offset: 0x00012138
		public override void OnException(HttpActionExecutedContext actionExecutedContext)
		{
			Action<TraceRecord> beginTrace = delegate(TraceRecord tr)
			{
				HttpResponseMessage response = actionExecutedContext.Response;
				if (response != null)
				{
					tr.Status = response.StatusCode;
				}
			};
			Action execute = delegate()
			{
				this._innerFilter.OnException(actionExecutedContext);
			};
			Action<TraceRecord> endTrace = delegate(TraceRecord tr)
			{
				Exception exception = actionExecutedContext.Exception;
				tr.Level = ((exception == null) ? TraceLevel.Info : TraceLevel.Error);
				tr.Exception = exception;
				HttpResponseMessage response = actionExecutedContext.Response;
				if (response != null)
				{
					tr.Status = response.StatusCode;
				}
			};
			Action<TraceRecord> errorTrace = delegate(TraceRecord tr)
			{
				HttpResponseMessage response = actionExecutedContext.Response;
				if (response != null)
				{
					tr.Status = response.StatusCode;
				}
			};
			this._traceStore.TraceBeginEnd(actionExecutedContext.Request, TraceCategories.FiltersCategory, TraceLevel.Info, this._innerFilter.GetType().Name, "OnException", beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x040001B1 RID: 433
		private const string OnExceptionMethodName = "OnException";

		// Token: 0x040001B2 RID: 434
		private readonly ExceptionFilterAttribute _innerFilter;

		// Token: 0x040001B3 RID: 435
		private readonly ITraceWriter _traceStore;
	}
}
