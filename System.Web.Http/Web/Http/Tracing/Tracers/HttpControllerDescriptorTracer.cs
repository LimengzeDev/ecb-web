using System;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Web.Http.Properties;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000D6 RID: 214
	internal class HttpControllerDescriptorTracer : HttpControllerDescriptor
	{
		// Token: 0x06000563 RID: 1379 RVA: 0x0001323C File Offset: 0x0001143C
		public HttpControllerDescriptorTracer(HttpConfiguration configuration, string controllerName, Type controllerType, HttpControllerDescriptor innerDescriptor, ITraceWriter traceWriter) : base(configuration, controllerName, controllerType)
		{
			this._innerDescriptor = innerDescriptor;
			this._traceWriter = traceWriter;
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x00013257 File Offset: 0x00011457
		public override ConcurrentDictionary<object, object> Properties
		{
			get
			{
				return this._innerDescriptor.Properties;
			}
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00013264 File Offset: 0x00011464
		public override Collection<T> GetCustomAttributes<T>()
		{
			return this._innerDescriptor.GetCustomAttributes<T>();
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00013271 File Offset: 0x00011471
		public override Collection<IFilter> GetFilters()
		{
			return this._innerDescriptor.GetFilters();
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x000132CC File Offset: 0x000114CC
		public override IHttpController CreateController(HttpRequestMessage request)
		{
			IHttpController controller = null;
			Action<TraceRecord> beginTrace = null;
			Action execute = delegate()
			{
				controller = this._innerDescriptor.CreateController(request);
			};
			Action<TraceRecord> endTrace = delegate(TraceRecord tr)
			{
				tr.Message = ((controller == null) ? SRResources.TraceNoneObjectMessage : HttpControllerTracer.ActualControllerType(controller).FullName);
			};
			Action<TraceRecord> errorTrace = null;
			this._traceWriter.TraceBeginEnd(request, TraceCategories.ControllersCategory, TraceLevel.Info, this._innerDescriptor.GetType().Name, "CreateController", beginTrace, execute, endTrace, errorTrace);
			if (controller != null && !(controller is HttpControllerTracer))
			{
				return new HttpControllerTracer(request, controller, this._traceWriter);
			}
			return controller;
		}

		// Token: 0x0400019A RID: 410
		private const string CreateControllerMethodName = "CreateController";

		// Token: 0x0400019B RID: 411
		private readonly HttpControllerDescriptor _innerDescriptor;

		// Token: 0x0400019C RID: 412
		private readonly ITraceWriter _traceWriter;
	}
}
