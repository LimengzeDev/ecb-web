using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web.Http.Internal;
using System.Web.Http.Properties;

namespace System.Web.Http.Controllers
{
	// Token: 0x02000099 RID: 153
	public class ApiControllerActionSelector : IHttpActionSelector
	{
		// Token: 0x0600034D RID: 845 RVA: 0x0000D2C8 File Offset: 0x0000B4C8
		public virtual HttpActionDescriptor SelectAction(HttpControllerContext controllerContext)
		{
			if (controllerContext == null)
			{
				throw Error.ArgumentNull("controllerContext");
			}
			ApiControllerActionSelector.ActionSelectorCacheItem internalSelector = this.GetInternalSelector(controllerContext.ControllerDescriptor);
			return internalSelector.SelectAction(controllerContext);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000D2F8 File Offset: 0x0000B4F8
		public virtual ILookup<string, HttpActionDescriptor> GetActionMapping(HttpControllerDescriptor controllerDescriptor)
		{
			if (controllerDescriptor == null)
			{
				throw Error.ArgumentNull("controllerDescriptor");
			}
			ApiControllerActionSelector.ActionSelectorCacheItem internalSelector = this.GetInternalSelector(controllerDescriptor);
			return internalSelector.GetActionMapping();
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000D338 File Offset: 0x0000B538
		private ApiControllerActionSelector.ActionSelectorCacheItem GetInternalSelector(HttpControllerDescriptor controllerDescriptor)
		{
			if (this._fastCache == null)
			{
				ApiControllerActionSelector.ActionSelectorCacheItem actionSelectorCacheItem = new ApiControllerActionSelector.ActionSelectorCacheItem(controllerDescriptor);
				Interlocked.CompareExchange<ApiControllerActionSelector.ActionSelectorCacheItem>(ref this._fastCache, actionSelectorCacheItem, null);
				return actionSelectorCacheItem;
			}
			if (this._fastCache.HttpControllerDescriptor == controllerDescriptor)
			{
				return this._fastCache;
			}
			return (ApiControllerActionSelector.ActionSelectorCacheItem)controllerDescriptor.Properties.GetOrAdd(this._cacheKey, (object _) => new ApiControllerActionSelector.ActionSelectorCacheItem(controllerDescriptor));
		}

		// Token: 0x040000EC RID: 236
		private const string ActionRouteKey = "action";

		// Token: 0x040000ED RID: 237
		private const string ControllerRouteKey = "controller";

		// Token: 0x040000EE RID: 238
		private ApiControllerActionSelector.ActionSelectorCacheItem _fastCache;

		// Token: 0x040000EF RID: 239
		private readonly object _cacheKey = new object();

		// Token: 0x0200009A RID: 154
		private class ActionSelectorCacheItem
		{
			// Token: 0x06000351 RID: 849 RVA: 0x0000D420 File Offset: 0x0000B620
			public ActionSelectorCacheItem(HttpControllerDescriptor controllerDescriptor)
			{
				this._controllerDescriptor = controllerDescriptor;
				MethodInfo[] methods = this._controllerDescriptor.ControllerType.GetMethods(BindingFlags.Instance | BindingFlags.Public);
				MethodInfo[] array = Array.FindAll<MethodInfo>(methods, new Predicate<MethodInfo>(ApiControllerActionSelector.ActionSelectorCacheItem.IsValidActionMethod));
				this._actionDescriptors = new ReflectedHttpActionDescriptor[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					MethodInfo methodInfo = array[i];
					ReflectedHttpActionDescriptor reflectedHttpActionDescriptor = new ReflectedHttpActionDescriptor(this._controllerDescriptor, methodInfo);
					this._actionDescriptors[i] = reflectedHttpActionDescriptor;
					HttpActionBinding actionBinding = reflectedHttpActionDescriptor.ActionBinding;
					this._actionParameterNames.Add(reflectedHttpActionDescriptor, (from binding in actionBinding.ParameterBindings
					where !binding.Descriptor.IsOptional && TypeHelper.IsSimpleUnderlyingType(binding.Descriptor.ParameterType) && binding.WillReadUri()
					select binding.Descriptor.Prefix ?? binding.Descriptor.ParameterName).ToArray<string>());
				}
				this._actionNameMapping = this._actionDescriptors.ToLookup((ReflectedHttpActionDescriptor actionDesc) => actionDesc.ActionName, StringComparer.OrdinalIgnoreCase);
				int num = this._cacheListVerbKinds.Length;
				this._cacheListVerbs = new ReflectedHttpActionDescriptor[num][];
				for (int j = 0; j < num; j++)
				{
					this._cacheListVerbs[j] = this.FindActionsForVerbWorker(this._cacheListVerbKinds[j]);
				}
			}

			// Token: 0x17000092 RID: 146
			// (get) Token: 0x06000352 RID: 850 RVA: 0x0000D5AD File Offset: 0x0000B7AD
			public HttpControllerDescriptor HttpControllerDescriptor
			{
				get
				{
					return this._controllerDescriptor;
				}
			}

			// Token: 0x06000353 RID: 851 RVA: 0x0000D5D0 File Offset: 0x0000B7D0
			public HttpActionDescriptor SelectAction(HttpControllerContext controllerContext)
			{
				string text;
				bool flag = controllerContext.RouteData.Values.TryGetValue("action", out text);
				HttpMethod incomingMethod = controllerContext.Request.Method;
				ReflectedHttpActionDescriptor[] array2;
				if (flag)
				{
					ReflectedHttpActionDescriptor[] array = this._actionNameMapping[text].ToArray<ReflectedHttpActionDescriptor>();
					if (array.Length == 0)
					{
						throw new HttpResponseException(controllerContext.Request.CreateErrorResponse(HttpStatusCode.NotFound, Error.Format(SRResources.ResourceNotFound, new object[]
						{
							controllerContext.Request.RequestUri
						}), Error.Format(SRResources.ApiControllerActionSelector_ActionNameNotFound, new object[]
						{
							this._controllerDescriptor.ControllerName,
							text
						})));
					}
					array2 = (from actionDescriptor in array
					where actionDescriptor.SupportedHttpMethods.Contains(incomingMethod)
					select actionDescriptor).ToArray<ReflectedHttpActionDescriptor>();
				}
				else
				{
					array2 = this.FindActionsForVerb(incomingMethod);
				}
				if (array2.Length == 0)
				{
					throw new HttpResponseException(controllerContext.Request.CreateErrorResponse(HttpStatusCode.MethodNotAllowed, Error.Format(SRResources.ApiControllerActionSelector_HttpMethodNotSupported, new object[]
					{
						incomingMethod
					})));
				}
				IEnumerable<ReflectedHttpActionDescriptor> descriptorsFound = this.FindActionUsingRouteAndQueryParameters(controllerContext, array2, flag);
				List<ReflectedHttpActionDescriptor> list = ApiControllerActionSelector.ActionSelectorCacheItem.RunSelectionFilters(controllerContext, descriptorsFound);
				switch (list.Count)
				{
				case 0:
					throw new HttpResponseException(controllerContext.Request.CreateErrorResponse(HttpStatusCode.NotFound, Error.Format(SRResources.ResourceNotFound, new object[]
					{
						controllerContext.Request.RequestUri
					}), Error.Format(SRResources.ApiControllerActionSelector_ActionNotFound, new object[]
					{
						this._controllerDescriptor.ControllerName
					})));
				case 1:
					return list[0];
				default:
				{
					string text2 = ApiControllerActionSelector.ActionSelectorCacheItem.CreateAmbiguousMatchList(list);
					throw Error.InvalidOperation(SRResources.ApiControllerActionSelector_AmbiguousMatch, new object[]
					{
						text2
					});
				}
				}
			}

			// Token: 0x06000354 RID: 852 RVA: 0x0000D7B8 File Offset: 0x0000B9B8
			public ILookup<string, HttpActionDescriptor> GetActionMapping()
			{
				return new ApiControllerActionSelector.LookupAdapter
				{
					Source = this._actionNameMapping
				};
			}

			// Token: 0x06000355 RID: 853 RVA: 0x0000D82C File Offset: 0x0000BA2C
			private IEnumerable<ReflectedHttpActionDescriptor> FindActionUsingRouteAndQueryParameters(HttpControllerContext controllerContext, IEnumerable<ReflectedHttpActionDescriptor> actionsFound, bool hasActionRouteKey)
			{
				IDictionary<string, object> values = controllerContext.RouteData.Values;
				HashSet<string> hashSet = new HashSet<string>(values.Keys, StringComparer.OrdinalIgnoreCase);
				hashSet.Remove("controller");
				if (hasActionRouteKey)
				{
					hashSet.Remove("action");
				}
				HttpRequestMessage request = controllerContext.Request;
				Uri requestUri = request.RequestUri;
				bool flag = requestUri != null && !string.IsNullOrEmpty(requestUri.Query);
				if (hashSet.Count != 0 || flag)
				{
					HashSet<string> combinedParameterNames = new HashSet<string>(hashSet, StringComparer.OrdinalIgnoreCase);
					if (flag)
					{
						foreach (KeyValuePair<string, string> keyValuePair in request.GetQueryNameValuePairs())
						{
							combinedParameterNames.Add(keyValuePair.Key);
						}
					}
					actionsFound = from descriptor in actionsFound
					where ApiControllerActionSelector.ActionSelectorCacheItem.IsSubset(this._actionParameterNames[descriptor], combinedParameterNames)
					select descriptor;
					if (actionsFound.Count<ReflectedHttpActionDescriptor>() > 1)
					{
						actionsFound = (from descriptor in actionsFound
						group descriptor by this._actionParameterNames[descriptor].Length into g
						orderby g.Key descending
						select g).First<IGrouping<int, ReflectedHttpActionDescriptor>>();
					}
				}
				else
				{
					actionsFound = from descriptor in actionsFound
					where this._actionParameterNames[descriptor].Length == 0
					select descriptor;
				}
				return actionsFound;
			}

			// Token: 0x06000356 RID: 854 RVA: 0x0000D9B4 File Offset: 0x0000BBB4
			private static bool IsSubset(string[] actionParameters, HashSet<string> routeAndQueryParameters)
			{
				foreach (string item in actionParameters)
				{
					if (!routeAndQueryParameters.Contains(item))
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x06000357 RID: 855 RVA: 0x0000DA14 File Offset: 0x0000BC14
			private static List<ReflectedHttpActionDescriptor> RunSelectionFilters(HttpControllerContext controllerContext, IEnumerable<HttpActionDescriptor> descriptorsFound)
			{
				List<ReflectedHttpActionDescriptor> list = null;
				List<ReflectedHttpActionDescriptor> list2 = new List<ReflectedHttpActionDescriptor>();
				ReflectedHttpActionDescriptor actionDescriptor;
				foreach (HttpActionDescriptor httpActionDescriptor in descriptorsFound)
				{
					actionDescriptor = (ReflectedHttpActionDescriptor)httpActionDescriptor;
					IActionMethodSelector[] cacheAttrsIActionMethodSelector = actionDescriptor.CacheAttrsIActionMethodSelector;
					if (cacheAttrsIActionMethodSelector.Length == 0)
					{
						list2.Add(actionDescriptor);
					}
					else
					{
						bool flag = Array.TrueForAll<IActionMethodSelector>(cacheAttrsIActionMethodSelector, (IActionMethodSelector selector) => selector.IsValidForRequest(controllerContext, actionDescriptor.MethodInfo));
						if (flag)
						{
							if (list == null)
							{
								list = new List<ReflectedHttpActionDescriptor>();
							}
							list.Add(actionDescriptor);
						}
					}
				}
				if (list != null && list.Count > 0)
				{
					return list;
				}
				return list2;
			}

			// Token: 0x06000358 RID: 856 RVA: 0x0000DAF4 File Offset: 0x0000BCF4
			private ReflectedHttpActionDescriptor[] FindActionsForVerb(HttpMethod verb)
			{
				for (int i = 0; i < this._cacheListVerbKinds.Length; i++)
				{
					if (object.ReferenceEquals(verb, this._cacheListVerbKinds[i]))
					{
						return this._cacheListVerbs[i];
					}
				}
				return this.FindActionsForVerbWorker(verb);
			}

			// Token: 0x06000359 RID: 857 RVA: 0x0000DB34 File Offset: 0x0000BD34
			private ReflectedHttpActionDescriptor[] FindActionsForVerbWorker(HttpMethod verb)
			{
				List<ReflectedHttpActionDescriptor> list = new List<ReflectedHttpActionDescriptor>();
				foreach (ReflectedHttpActionDescriptor reflectedHttpActionDescriptor in this._actionDescriptors)
				{
					if (reflectedHttpActionDescriptor.SupportedHttpMethods.Contains(verb))
					{
						list.Add(reflectedHttpActionDescriptor);
					}
				}
				return list.ToArray();
			}

			// Token: 0x0600035A RID: 858 RVA: 0x0000DB7C File Offset: 0x0000BD7C
			private static string CreateAmbiguousMatchList(IEnumerable<HttpActionDescriptor> ambiguousDescriptors)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (HttpActionDescriptor httpActionDescriptor in ambiguousDescriptors)
				{
					ReflectedHttpActionDescriptor reflectedHttpActionDescriptor = (ReflectedHttpActionDescriptor)httpActionDescriptor;
					MethodInfo methodInfo = reflectedHttpActionDescriptor.MethodInfo;
					stringBuilder.AppendLine();
					stringBuilder.Append(Error.Format(SRResources.ActionSelector_AmbiguousMatchType, new object[]
					{
						methodInfo,
						methodInfo.DeclaringType.FullName
					}));
				}
				return stringBuilder.ToString();
			}

			// Token: 0x0600035B RID: 859 RVA: 0x0000DC0C File Offset: 0x0000BE0C
			private static bool IsValidActionMethod(MethodInfo methodInfo)
			{
				return !methodInfo.IsSpecialName && !methodInfo.GetBaseDefinition().DeclaringType.IsAssignableFrom(TypeHelper.ApiControllerType);
			}

			// Token: 0x040000F0 RID: 240
			private readonly HttpControllerDescriptor _controllerDescriptor;

			// Token: 0x040000F1 RID: 241
			private readonly ReflectedHttpActionDescriptor[] _actionDescriptors;

			// Token: 0x040000F2 RID: 242
			private readonly IDictionary<ReflectedHttpActionDescriptor, string[]> _actionParameterNames = new Dictionary<ReflectedHttpActionDescriptor, string[]>();

			// Token: 0x040000F3 RID: 243
			private readonly ILookup<string, ReflectedHttpActionDescriptor> _actionNameMapping;

			// Token: 0x040000F4 RID: 244
			private readonly HttpMethod[] _cacheListVerbKinds = new HttpMethod[]
			{
				HttpMethod.Get,
				HttpMethod.Put,
				HttpMethod.Post
			};

			// Token: 0x040000F5 RID: 245
			private readonly ReflectedHttpActionDescriptor[][] _cacheListVerbs;
		}

		// Token: 0x0200009B RID: 155
		private class LookupAdapter : ILookup<string, HttpActionDescriptor>, IEnumerable<IGrouping<string, HttpActionDescriptor>>, IEnumerable
		{
			// Token: 0x17000093 RID: 147
			// (get) Token: 0x06000362 RID: 866 RVA: 0x0000DC32 File Offset: 0x0000BE32
			public int Count
			{
				get
				{
					return this.Source.Count;
				}
			}

			// Token: 0x17000094 RID: 148
			public IEnumerable<HttpActionDescriptor> this[string key]
			{
				get
				{
					return this.Source[key];
				}
			}

			// Token: 0x06000364 RID: 868 RVA: 0x0000DC4D File Offset: 0x0000BE4D
			public bool Contains(string key)
			{
				return this.Source.Contains(key);
			}

			// Token: 0x06000365 RID: 869 RVA: 0x0000DC5B File Offset: 0x0000BE5B
			public IEnumerator<IGrouping<string, HttpActionDescriptor>> GetEnumerator()
			{
				return this.Source.GetEnumerator();
			}

			// Token: 0x06000366 RID: 870 RVA: 0x0000DC68 File Offset: 0x0000BE68
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.Source.GetEnumerator();
			}

			// Token: 0x040000FA RID: 250
			public ILookup<string, ReflectedHttpActionDescriptor> Source;
		}
	}
}
