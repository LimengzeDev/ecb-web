using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;
using System.Web.Http.Routing;

namespace System.Web.Http.Dispatcher
{
	// Token: 0x02000087 RID: 135
	public class DefaultHttpControllerSelector : IHttpControllerSelector
	{
		// Token: 0x060002CF RID: 719 RVA: 0x0000BDAC File Offset: 0x00009FAC
		public DefaultHttpControllerSelector(HttpConfiguration configuration)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			this._controllerInfoCache = new Lazy<ConcurrentDictionary<string, HttpControllerDescriptor>>(new Func<ConcurrentDictionary<string, HttpControllerDescriptor>>(this.InitializeControllerInfoCache));
			this._configuration = configuration;
			this._controllerTypeCache = new HttpControllerTypeCache(this._configuration);
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000BDFC File Offset: 0x00009FFC
		public virtual HttpControllerDescriptor SelectController(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			string controllerName = this.GetControllerName(request);
			if (string.IsNullOrEmpty(controllerName))
			{
				throw new HttpResponseException(request.CreateErrorResponse(HttpStatusCode.NotFound, Error.Format(SRResources.ResourceNotFound, new object[]
				{
					request.RequestUri
				}), Error.Format(SRResources.ControllerNameNotFound, new object[]
				{
					request.RequestUri
				})));
			}
			HttpControllerDescriptor result;
			if (this._controllerInfoCache.Value.TryGetValue(controllerName, out result))
			{
				return result;
			}
			ICollection<Type> controllerTypes = this._controllerTypeCache.GetControllerTypes(controllerName);
			if (controllerTypes.Count == 0)
			{
				throw new HttpResponseException(request.CreateErrorResponse(HttpStatusCode.NotFound, Error.Format(SRResources.ResourceNotFound, new object[]
				{
					request.RequestUri
				}), Error.Format(SRResources.DefaultControllerFactory_ControllerNameNotFound, new object[]
				{
					controllerName
				})));
			}
			throw DefaultHttpControllerSelector.CreateAmbiguousControllerException(request.GetRouteData().Route, controllerName, controllerTypes);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000BF0C File Offset: 0x0000A10C
		public virtual IDictionary<string, HttpControllerDescriptor> GetControllerMapping()
		{
			return this._controllerInfoCache.Value.ToDictionary((KeyValuePair<string, HttpControllerDescriptor> c) => c.Key, (KeyValuePair<string, HttpControllerDescriptor> c) => c.Value, StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000BF68 File Offset: 0x0000A168
		public virtual string GetControllerName(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			IHttpRouteData routeData = request.GetRouteData();
			if (routeData == null)
			{
				return null;
			}
			string result = null;
			routeData.Values.TryGetValue("controller", out result);
			return result;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000BFA8 File Offset: 0x0000A1A8
		private static Exception CreateAmbiguousControllerException(IHttpRoute route, string controllerName, ICollection<Type> matchingTypes)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Type type in matchingTypes)
			{
				stringBuilder.AppendLine();
				stringBuilder.Append(type.FullName);
			}
			string message = Error.Format(SRResources.DefaultControllerFactory_ControllerNameAmbiguous_WithRouteTemplate, new object[]
			{
				controllerName,
				route.RouteTemplate,
				stringBuilder
			});
			return new InvalidOperationException(message);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000C034 File Offset: 0x0000A234
		private ConcurrentDictionary<string, HttpControllerDescriptor> InitializeControllerInfoCache()
		{
			ConcurrentDictionary<string, HttpControllerDescriptor> concurrentDictionary = new ConcurrentDictionary<string, HttpControllerDescriptor>(StringComparer.OrdinalIgnoreCase);
			HashSet<string> hashSet = new HashSet<string>();
			Dictionary<string, ILookup<string, Type>> cache = this._controllerTypeCache.Cache;
			foreach (KeyValuePair<string, ILookup<string, Type>> keyValuePair in cache)
			{
				string key = keyValuePair.Key;
				foreach (IGrouping<string, Type> grouping in keyValuePair.Value)
				{
					foreach (Type controllerType in grouping)
					{
						if (concurrentDictionary.Keys.Contains(key))
						{
							hashSet.Add(key);
							break;
						}
						concurrentDictionary.TryAdd(key, new HttpControllerDescriptor(this._configuration, key, controllerType));
					}
				}
			}
			foreach (string key2 in hashSet)
			{
				HttpControllerDescriptor httpControllerDescriptor;
				concurrentDictionary.TryRemove(key2, out httpControllerDescriptor);
			}
			return concurrentDictionary;
		}

		// Token: 0x040000CA RID: 202
		private const string ControllerKey = "controller";

		// Token: 0x040000CB RID: 203
		public static readonly string ControllerSuffix = "Controller";

		// Token: 0x040000CC RID: 204
		private readonly HttpConfiguration _configuration;

		// Token: 0x040000CD RID: 205
		private readonly HttpControllerTypeCache _controllerTypeCache;

		// Token: 0x040000CE RID: 206
		private readonly Lazy<ConcurrentDictionary<string, HttpControllerDescriptor>> _controllerInfoCache;
	}
}
