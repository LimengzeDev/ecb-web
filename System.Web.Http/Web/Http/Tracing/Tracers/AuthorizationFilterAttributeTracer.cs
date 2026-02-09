using System;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000D8 RID: 216
	internal class AuthorizationFilterAttributeTracer : AuthorizationFilterAttribute
	{
		// Token: 0x0600056E RID: 1390 RVA: 0x00013578 File Offset: 0x00011778
		public AuthorizationFilterAttributeTracer(AuthorizationFilterAttribute innerFilter, ITraceWriter traceWriter)
		{
			this._innerFilter = innerFilter;
			this._traceStore = traceWriter;
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x0001358E File Offset: 0x0001178E
		public override bool AllowMultiple
		{
			get
			{
				return this._innerFilter.AllowMultiple;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x0001359B File Offset: 0x0001179B
		public override object TypeId
		{
			get
			{
				return this._innerFilter.TypeId;
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x000135A8 File Offset: 0x000117A8
		public override bool Equals(object obj)
		{
			return this._innerFilter.Equals(obj);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x000135B6 File Offset: 0x000117B6
		public override int GetHashCode()
		{
			return this._innerFilter.GetHashCode();
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x000135C3 File Offset: 0x000117C3
		public override bool IsDefaultAttribute()
		{
			return this._innerFilter.IsDefaultAttribute();
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x000135D0 File Offset: 0x000117D0
		public override bool Match(object obj)
		{
			return this._innerFilter.Match(obj);
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00013678 File Offset: 0x00011878
		public override void OnAuthorization(HttpActionContext actionContext)
		{
			Action<TraceRecord> beginTrace = delegate(TraceRecord tr)
			{
				HttpResponseMessage response = actionContext.Response;
				if (response != null)
				{
					tr.Status = response.StatusCode;
				}
			};
			Action execute = delegate()
			{
				this._innerFilter.OnAuthorization(actionContext);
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
			this._traceStore.TraceBeginEnd(actionContext.ControllerContext.Request, TraceCategories.FiltersCategory, TraceLevel.Info, this._innerFilter.GetType().Name, "OnAuthorization", beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x040001A3 RID: 419
		private const string OnAuthorizationMethodName = "OnAuthorization";

		// Token: 0x040001A4 RID: 420
		private readonly AuthorizationFilterAttribute _innerFilter;

		// Token: 0x040001A5 RID: 421
		private readonly ITraceWriter _traceStore;
	}
}
