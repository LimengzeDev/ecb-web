using System;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Web.Http.Properties;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000D0 RID: 208
	internal class ActionFilterAttributeTracer : ActionFilterAttribute
	{
		// Token: 0x06000545 RID: 1349 RVA: 0x00012971 File Offset: 0x00010B71
		public ActionFilterAttributeTracer(ActionFilterAttribute innerFilter, ITraceWriter traceWriter)
		{
			this._innerFilter = innerFilter;
			this._traceWriter = traceWriter;
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x00012987 File Offset: 0x00010B87
		public override bool AllowMultiple
		{
			get
			{
				return this._innerFilter.AllowMultiple;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x00012994 File Offset: 0x00010B94
		public override object TypeId
		{
			get
			{
				return this._innerFilter.TypeId;
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x000129A1 File Offset: 0x00010BA1
		public override bool Equals(object obj)
		{
			return this._innerFilter.Equals(obj);
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x000129AF File Offset: 0x00010BAF
		public override int GetHashCode()
		{
			return this._innerFilter.GetHashCode();
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x000129BC File Offset: 0x00010BBC
		public override bool IsDefaultAttribute()
		{
			return this._innerFilter.IsDefaultAttribute();
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x000129C9 File Offset: 0x00010BC9
		public override bool Match(object obj)
		{
			return this._innerFilter.Match(obj);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00012AC8 File Offset: 0x00010CC8
		public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
		{
			Action<TraceRecord> beginTrace = delegate(TraceRecord tr)
			{
				tr.Message = Error.Format(SRResources.TraceActionFilterMessage, new object[]
				{
					FormattingUtilities.ActionDescriptorToString(actionExecutedContext.ActionContext.ActionDescriptor)
				});
				tr.Exception = actionExecutedContext.Exception;
				HttpResponseMessage response = actionExecutedContext.Response;
				if (response != null)
				{
					tr.Status = response.StatusCode;
				}
			};
			Action execute = delegate()
			{
				this._innerFilter.OnActionExecuted(actionExecutedContext);
			};
			Action<TraceRecord> endTrace = delegate(TraceRecord tr)
			{
				tr.Exception = actionExecutedContext.Exception;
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
			this._traceWriter.TraceBeginEnd(actionExecutedContext.Request, TraceCategories.FiltersCategory, TraceLevel.Info, this._innerFilter.GetType().Name, "ActionExecuted", beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00012C18 File Offset: 0x00010E18
		public override void OnActionExecuting(HttpActionContext actionContext)
		{
			Action<TraceRecord> beginTrace = delegate(TraceRecord tr)
			{
				tr.Message = Error.Format(SRResources.TraceActionFilterMessage, new object[]
				{
					FormattingUtilities.ActionDescriptorToString(actionContext.ActionDescriptor)
				});
				HttpResponseMessage response = actionContext.Response;
				if (response != null)
				{
					tr.Status = response.StatusCode;
				}
			};
			Action execute = delegate()
			{
				this._innerFilter.OnActionExecuting(actionContext);
			};
			Action<TraceRecord> endTrace = delegate(TraceRecord tr)
			{
				HttpResponseMessage response = actionContext.Response;
				if (response != null)
				{
					tr.Status = response.StatusCode;
				}
			};
			Action<TraceRecord> errorTrace = delegate(TraceRecord tr)
			{
				HttpResponseMessage response = actionContext.Response;
				if (response != null)
				{
					tr.Status = response.StatusCode;
				}
			};
			this._traceWriter.TraceBeginEnd(actionContext.Request, TraceCategories.FiltersCategory, TraceLevel.Info, this._innerFilter.GetType().Name, "ActionExecuting", beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x04000189 RID: 393
		private const string ActionExecutedMethodName = "ActionExecuted";

		// Token: 0x0400018A RID: 394
		private const string ActionExecutingMethodName = "ActionExecuting";

		// Token: 0x0400018B RID: 395
		private readonly ActionFilterAttribute _innerFilter;

		// Token: 0x0400018C RID: 396
		private readonly ITraceWriter _traceWriter;
	}
}
