using System;
using System.Net.Http;
using System.Threading;
using System.Web.Http.Controllers;
using System.Web.Http.Internal;
using System.Web.Http.Properties;

namespace System.Web.Http.Dispatcher
{
	// Token: 0x02000047 RID: 71
	public class DefaultHttpControllerActivator : IHttpControllerActivator
	{
		// Token: 0x0600018C RID: 396 RVA: 0x00007B40 File Offset: 0x00005D40
		public IHttpController Create(HttpRequestMessage request, HttpControllerDescriptor controllerDescriptor, Type controllerType)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (controllerDescriptor == null)
			{
				throw Error.ArgumentNull("controllerDescriptor");
			}
			if (controllerType == null)
			{
				throw Error.ArgumentNull("controllerType");
			}
			IHttpController result;
			try
			{
				Func<IHttpController> func;
				object obj;
				if (this._fastCache == null)
				{
					IHttpController instanceOrActivator = DefaultHttpControllerActivator.GetInstanceOrActivator(request, controllerType, out func);
					if (instanceOrActivator != null)
					{
						return instanceOrActivator;
					}
					Tuple<HttpControllerDescriptor, Func<IHttpController>> value = Tuple.Create<HttpControllerDescriptor, Func<IHttpController>>(controllerDescriptor, func);
					Interlocked.CompareExchange<Tuple<HttpControllerDescriptor, Func<IHttpController>>>(ref this._fastCache, value, null);
				}
				else if (this._fastCache.Item1 == controllerDescriptor)
				{
					func = this._fastCache.Item2;
				}
				else if (controllerDescriptor.Properties.TryGetValue(this._cacheKey, out obj))
				{
					func = (Func<IHttpController>)obj;
				}
				else
				{
					IHttpController instanceOrActivator2 = DefaultHttpControllerActivator.GetInstanceOrActivator(request, controllerType, out func);
					if (instanceOrActivator2 != null)
					{
						return instanceOrActivator2;
					}
					controllerDescriptor.Properties.TryAdd(this._cacheKey, func);
				}
				result = func();
			}
			catch (Exception innerException)
			{
				throw Error.InvalidOperation(innerException, SRResources.DefaultControllerFactory_ErrorCreatingController, new object[]
				{
					controllerType.Name
				});
			}
			return result;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00007C54 File Offset: 0x00005E54
		private static IHttpController GetInstanceOrActivator(HttpRequestMessage request, Type controllerType, out Func<IHttpController> activator)
		{
			IHttpController httpController = (IHttpController)request.GetDependencyScope().GetService(controllerType);
			if (httpController != null)
			{
				activator = null;
				return httpController;
			}
			activator = TypeActivator.Create<IHttpController>(controllerType);
			return null;
		}

		// Token: 0x04000073 RID: 115
		private Tuple<HttpControllerDescriptor, Func<IHttpController>> _fastCache;

		// Token: 0x04000074 RID: 116
		private object _cacheKey = new object();
	}
}
