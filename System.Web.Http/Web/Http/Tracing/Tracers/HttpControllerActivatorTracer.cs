using System;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;
using System.Web.Http.Properties;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000DB RID: 219
	internal class HttpControllerActivatorTracer : IHttpControllerActivator
	{
		// Token: 0x06000583 RID: 1411 RVA: 0x00013B77 File Offset: 0x00011D77
		public HttpControllerActivatorTracer(IHttpControllerActivator innerActivator, ITraceWriter traceWriter)
		{
			this._innerActivator = innerActivator;
			this._traceWriter = traceWriter;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00013BE8 File Offset: 0x00011DE8
		IHttpController IHttpControllerActivator.Create(HttpRequestMessage request, HttpControllerDescriptor controllerDescriptor, Type controllerType)
		{
			IHttpController controller = null;
			Action<TraceRecord> beginTrace = null;
			Action execute = delegate()
			{
				controller = this._innerActivator.Create(request, controllerDescriptor, controllerType);
			};
			Action<TraceRecord> endTrace = delegate(TraceRecord tr)
			{
				tr.Message = ((controller == null) ? SRResources.TraceNoneObjectMessage : controller.GetType().FullName);
			};
			Action<TraceRecord> errorTrace = null;
			this._traceWriter.TraceBeginEnd(request, TraceCategories.ControllersCategory, TraceLevel.Info, this._innerActivator.GetType().Name, "Create", beginTrace, execute, endTrace, errorTrace);
			if (controller != null && !(controller is HttpControllerTracer))
			{
				controller = new HttpControllerTracer(request, controller, this._traceWriter);
			}
			return controller;
		}

		// Token: 0x040001AB RID: 427
		private const string CreateMethodName = "Create";

		// Token: 0x040001AC RID: 428
		private readonly IHttpControllerActivator _innerActivator;

		// Token: 0x040001AD RID: 429
		private readonly ITraceWriter _traceWriter;
	}
}
