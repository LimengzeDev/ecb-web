using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;
using System.Web.Http.Tracing.Tracers;

namespace System.Web.Http.Tracing
{
	// Token: 0x020000C9 RID: 201
	internal class TraceManager : ITraceManager
	{
		// Token: 0x0600050F RID: 1295 RVA: 0x00012014 File Offset: 0x00010214
		public void Initialize(HttpConfiguration configuration)
		{
			ITraceWriter traceWriter = configuration.Services.GetTraceWriter();
			if (traceWriter != null)
			{
				TraceManager.CreateAllTracers(configuration, traceWriter);
			}
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00012037 File Offset: 0x00010237
		private static void CreateAllTracers(HttpConfiguration configuration, ITraceWriter traceWriter)
		{
			TraceManager.CreateActionInvokerTracer(configuration, traceWriter);
			TraceManager.CreateActionSelectorTracer(configuration, traceWriter);
			TraceManager.CreateActionValueBinderTracer(configuration, traceWriter);
			TraceManager.CreateContentNegotiatorTracer(configuration, traceWriter);
			TraceManager.CreateControllerActivatorTracer(configuration, traceWriter);
			TraceManager.CreateControllerSelectorTracer(configuration, traceWriter);
			TraceManager.CreateMessageHandlerTracers(configuration, traceWriter);
			TraceManager.CreateMediaTypeFormatterTracers(configuration, traceWriter);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00012071 File Offset: 0x00010271
		private static TService GetService<TService>(ServicesContainer services)
		{
			return (TService)((object)services.GetService(typeof(TService)));
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00012088 File Offset: 0x00010288
		private static void CreateActionInvokerTracer(HttpConfiguration configuration, ITraceWriter traceWriter)
		{
			IHttpActionInvoker service = TraceManager.GetService<IHttpActionInvoker>(configuration.Services);
			if (service != null && !(service is HttpActionInvokerTracer))
			{
				HttpActionInvokerTracer service2 = new HttpActionInvokerTracer(service, traceWriter);
				configuration.Services.Replace(typeof(IHttpActionInvoker), service2);
			}
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x000120CC File Offset: 0x000102CC
		private static void CreateActionSelectorTracer(HttpConfiguration configuration, ITraceWriter traceWriter)
		{
			IHttpActionSelector service = TraceManager.GetService<IHttpActionSelector>(configuration.Services);
			if (service != null && !(service is HttpActionSelectorTracer))
			{
				HttpActionSelectorTracer service2 = new HttpActionSelectorTracer(service, traceWriter);
				configuration.Services.Replace(typeof(IHttpActionSelector), service2);
			}
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00012110 File Offset: 0x00010310
		private static void CreateActionValueBinderTracer(HttpConfiguration configuration, ITraceWriter traceWriter)
		{
			IActionValueBinder service = TraceManager.GetService<IActionValueBinder>(configuration.Services);
			if (service != null && !(service is ActionValueBinderTracer))
			{
				ActionValueBinderTracer service2 = new ActionValueBinderTracer(service, traceWriter);
				configuration.Services.Replace(typeof(IActionValueBinder), service2);
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00012154 File Offset: 0x00010354
		private static void CreateContentNegotiatorTracer(HttpConfiguration configuration, ITraceWriter traceWriter)
		{
			IContentNegotiator contentNegotiator = configuration.Services.GetContentNegotiator();
			if (contentNegotiator != null && !(contentNegotiator is ContentNegotiatorTracer))
			{
				ContentNegotiatorTracer service = new ContentNegotiatorTracer(contentNegotiator, traceWriter);
				configuration.Services.Replace(typeof(IContentNegotiator), service);
			}
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00012198 File Offset: 0x00010398
		private static void CreateControllerActivatorTracer(HttpConfiguration configuration, ITraceWriter traceWriter)
		{
			IHttpControllerActivator service = TraceManager.GetService<IHttpControllerActivator>(configuration.Services);
			if (service != null && !(service is HttpControllerActivatorTracer))
			{
				HttpControllerActivatorTracer service2 = new HttpControllerActivatorTracer(service, traceWriter);
				configuration.Services.Replace(typeof(IHttpControllerActivator), service2);
			}
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x000121DC File Offset: 0x000103DC
		private static void CreateControllerSelectorTracer(HttpConfiguration configuration, ITraceWriter traceWriter)
		{
			IHttpControllerSelector httpControllerSelector = configuration.Services.GetHttpControllerSelector();
			if (httpControllerSelector != null && !(httpControllerSelector is HttpControllerSelectorTracer))
			{
				HttpControllerSelectorTracer service = new HttpControllerSelectorTracer(httpControllerSelector, traceWriter);
				configuration.Services.Replace(typeof(IHttpControllerSelector), service);
			}
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00012220 File Offset: 0x00010420
		private static void CreateMediaTypeFormatterTracers(HttpConfiguration configuration, ITraceWriter traceWriter)
		{
			for (int i = 0; i < configuration.Formatters.Count; i++)
			{
				MediaTypeFormatter mediaTypeFormatter = configuration.Formatters[i];
				if (!(mediaTypeFormatter is IFormatterTracer))
				{
					Collection<MediaTypeFormatter> formatters = configuration.Formatters;
					int index = i;
					HttpRequestMessage request = null;
					formatters[index] = MediaTypeFormatterTracer.CreateTracer(configuration.Formatters[i], traceWriter, request);
				}
			}
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0001227C File Offset: 0x0001047C
		private static void CreateMessageHandlerTracers(HttpConfiguration configuration, ITraceWriter traceWriter)
		{
			int count = configuration.MessageHandlers.Count;
			if (count > 0 && configuration.MessageHandlers[0].InnerHandler != null)
			{
				return;
			}
			for (int i = 0; i < count * 2; i += 2)
			{
				DelegatingHandler innerHandler = configuration.MessageHandlers[i];
				DelegatingHandler item = new MessageHandlerTracer(innerHandler, traceWriter);
				configuration.MessageHandlers.Insert(i + 1, item);
			}
			configuration.MessageHandlers.Add(new RequestMessageHandlerTracer(traceWriter));
		}
	}
}
