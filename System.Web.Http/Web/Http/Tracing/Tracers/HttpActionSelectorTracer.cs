using System;
using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000D4 RID: 212
	internal class HttpActionSelectorTracer : IHttpActionSelector
	{
		// Token: 0x0600055E RID: 1374 RVA: 0x0001308D File Offset: 0x0001128D
		public HttpActionSelectorTracer(IHttpActionSelector innerSelector, ITraceWriter traceWriter)
		{
			this._innerSelector = innerSelector;
			this._traceWriter = traceWriter;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x000130A3 File Offset: 0x000112A3
		public ILookup<string, HttpActionDescriptor> GetActionMapping(HttpControllerDescriptor controllerDescriptor)
		{
			return this._innerSelector.GetActionMapping(controllerDescriptor);
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x0001310C File Offset: 0x0001130C
		HttpActionDescriptor IHttpActionSelector.SelectAction(HttpControllerContext controllerContext)
		{
			HttpActionDescriptor actionDescriptor = null;
			Action<TraceRecord> beginTrace = null;
			Action execute = delegate()
			{
				actionDescriptor = this._innerSelector.SelectAction(controllerContext);
			};
			Action<TraceRecord> endTrace = delegate(TraceRecord tr)
			{
				tr.Message = Error.Format(SRResources.TraceActionSelectedMessage, new object[]
				{
					FormattingUtilities.ActionDescriptorToString(actionDescriptor)
				});
			};
			Action<TraceRecord> errorTrace = null;
			this._traceWriter.TraceBeginEnd(controllerContext.Request, TraceCategories.ActionCategory, TraceLevel.Info, this._innerSelector.GetType().Name, "SelectAction", beginTrace, execute, endTrace, errorTrace);
			if (actionDescriptor != null)
			{
				return new HttpActionDescriptorTracer(controllerContext, actionDescriptor, this._traceWriter);
			}
			return null;
		}

		// Token: 0x04000195 RID: 405
		private const string SelectActionMethodName = "SelectAction";

		// Token: 0x04000196 RID: 406
		private readonly IHttpActionSelector _innerSelector;

		// Token: 0x04000197 RID: 407
		private readonly ITraceWriter _traceWriter;
	}
}
