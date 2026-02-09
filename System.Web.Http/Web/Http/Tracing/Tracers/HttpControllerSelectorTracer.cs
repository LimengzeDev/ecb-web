using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;
using System.Web.Http.Properties;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000DC RID: 220
	internal class HttpControllerSelectorTracer : IHttpControllerSelector
	{
		// Token: 0x06000585 RID: 1413 RVA: 0x00013CA6 File Offset: 0x00011EA6
		public HttpControllerSelectorTracer(IHttpControllerSelector innerSelector, ITraceWriter traceWriter)
		{
			this._innerSelector = innerSelector;
			this._traceWriter = traceWriter;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00013D3C File Offset: 0x00011F3C
		HttpControllerDescriptor IHttpControllerSelector.SelectController(HttpRequestMessage request)
		{
			HttpControllerDescriptor controllerDescriptor = null;
			Action<TraceRecord> beginTrace = delegate(TraceRecord tr)
			{
				tr.Message = Error.Format(SRResources.TraceRouteMessage, new object[]
				{
					FormattingUtilities.RouteToString(request.GetRouteData())
				});
			};
			Action execute = delegate()
			{
				controllerDescriptor = this._innerSelector.SelectController(request);
			};
			Action<TraceRecord> endTrace = delegate(TraceRecord tr)
			{
				tr.Message = ((controllerDescriptor == null) ? SRResources.TraceNoneObjectMessage : controllerDescriptor.ControllerName);
			};
			Action<TraceRecord> errorTrace = null;
			this._traceWriter.TraceBeginEnd(request, TraceCategories.ControllersCategory, TraceLevel.Info, this._innerSelector.GetType().Name, "SelectController", beginTrace, execute, endTrace, errorTrace);
			if (controllerDescriptor != null && !(controllerDescriptor is HttpControllerDescriptorTracer))
			{
				return new HttpControllerDescriptorTracer(controllerDescriptor.Configuration, controllerDescriptor.ControllerName, controllerDescriptor.ControllerType, controllerDescriptor, this._traceWriter);
			}
			return controllerDescriptor;
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00013E0D File Offset: 0x0001200D
		IDictionary<string, HttpControllerDescriptor> IHttpControllerSelector.GetControllerMapping()
		{
			return this._innerSelector.GetControllerMapping();
		}

		// Token: 0x040001AE RID: 430
		private const string SelectControllerMethodName = "SelectController";

		// Token: 0x040001AF RID: 431
		private readonly IHttpControllerSelector _innerSelector;

		// Token: 0x040001B0 RID: 432
		private readonly ITraceWriter _traceWriter;
	}
}
