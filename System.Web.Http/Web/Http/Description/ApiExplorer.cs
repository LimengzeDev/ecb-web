using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Text.RegularExpressions;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;
using System.Web.Http.Internal;
using System.Web.Http.Properties;
using System.Web.Http.Routing;

namespace System.Web.Http.Description
{
	// Token: 0x0200002A RID: 42
	public class ApiExplorer : IApiExplorer
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x00004E4B File Offset: 0x0000304B
		public ApiExplorer(HttpConfiguration configuration)
		{
			this._config = configuration;
			this._apiDescriptions = new Lazy<Collection<ApiDescription>>(new Func<Collection<ApiDescription>>(this.InitializeApiDescriptions));
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00004E71 File Offset: 0x00003071
		public Collection<ApiDescription> ApiDescriptions
		{
			get
			{
				return this._apiDescriptions.Value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00004E7E File Offset: 0x0000307E
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00004E86 File Offset: 0x00003086
		public IDocumentationProvider DocumentationProvider { get; set; }

		// Token: 0x060000D6 RID: 214 RVA: 0x00004E90 File Offset: 0x00003090
		public virtual bool ShouldExploreController(string controllerVariableValue, HttpControllerDescriptor controllerDescriptor, IHttpRoute route)
		{
			if (controllerDescriptor == null)
			{
				throw Error.ArgumentNull("controllerDescriptor");
			}
			if (route == null)
			{
				throw Error.ArgumentNull("route");
			}
			ApiExplorerSettingsAttribute apiExplorerSettingsAttribute = controllerDescriptor.GetCustomAttributes<ApiExplorerSettingsAttribute>().FirstOrDefault<ApiExplorerSettingsAttribute>();
			return (apiExplorerSettingsAttribute == null || !apiExplorerSettingsAttribute.IgnoreApi) && ApiExplorer.MatchRegexConstraint(route, "controller", controllerVariableValue);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00004EE0 File Offset: 0x000030E0
		public virtual bool ShouldExploreAction(string actionVariableValue, HttpActionDescriptor actionDescriptor, IHttpRoute route)
		{
			if (actionDescriptor == null)
			{
				throw Error.ArgumentNull("actionDescriptor");
			}
			if (route == null)
			{
				throw Error.ArgumentNull("route");
			}
			ApiExplorerSettingsAttribute apiExplorerSettingsAttribute = actionDescriptor.GetCustomAttributes<ApiExplorerSettingsAttribute>().FirstOrDefault<ApiExplorerSettingsAttribute>();
			NonActionAttribute nonActionAttribute = actionDescriptor.GetCustomAttributes<NonActionAttribute>().FirstOrDefault<NonActionAttribute>();
			return (apiExplorerSettingsAttribute == null || !apiExplorerSettingsAttribute.IgnoreApi) && nonActionAttribute == null && ApiExplorer.MatchRegexConstraint(route, "action", actionVariableValue);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00004F54 File Offset: 0x00003154
		public virtual Collection<HttpMethod> GetHttpMethodsSupportedByAction(IHttpRoute route, HttpActionDescriptor actionDescriptor)
		{
			if (route == null)
			{
				throw Error.ArgumentNull("route");
			}
			if (actionDescriptor == null)
			{
				throw Error.ArgumentNull("actionDescriptor");
			}
			IList<HttpMethod> list = new List<HttpMethod>();
			IList<HttpMethod> supportedHttpMethods = actionDescriptor.SupportedHttpMethods;
			HttpMethodConstraint httpMethodConstraint = route.Constraints.Values.FirstOrDefault((object c) => typeof(HttpMethodConstraint).IsAssignableFrom(c.GetType())) as HttpMethodConstraint;
			if (httpMethodConstraint == null)
			{
				list = supportedHttpMethods;
			}
			else
			{
				list = httpMethodConstraint.AllowedMethods.Intersect(supportedHttpMethods).ToList<HttpMethod>();
			}
			return new Collection<HttpMethod>(list);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00004FDC File Offset: 0x000031DC
		private Collection<ApiDescription> InitializeApiDescriptions()
		{
			Collection<ApiDescription> collection = new Collection<ApiDescription>();
			IHttpControllerSelector httpControllerSelector = this._config.Services.GetHttpControllerSelector();
			IDictionary<string, HttpControllerDescriptor> controllerMapping = httpControllerSelector.GetControllerMapping();
			if (controllerMapping != null)
			{
				foreach (IHttpRoute route in this._config.Routes)
				{
					this.ExploreRouteControllers(controllerMapping, route, collection);
				}
				collection = ApiExplorer.RemoveInvalidApiDescriptions(collection);
			}
			return collection;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00005060 File Offset: 0x00003260
		private void ExploreRouteControllers(IDictionary<string, HttpControllerDescriptor> controllerMappings, IHttpRoute route, Collection<ApiDescription> apiDescriptions)
		{
			string routeTemplate = route.RouteTemplate;
			string key;
			if (ApiExplorer._controllerVariableRegex.IsMatch(routeTemplate))
			{
				using (IEnumerator<KeyValuePair<string, HttpControllerDescriptor>> enumerator = controllerMappings.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, HttpControllerDescriptor> keyValuePair = enumerator.Current;
						key = keyValuePair.Key;
						HttpControllerDescriptor value = keyValuePair.Value;
						if (this.ShouldExploreController(key, value, route))
						{
							string localPath = ApiExplorer._controllerVariableRegex.Replace(routeTemplate, key);
							this.ExploreRouteActions(route, localPath, value, apiDescriptions);
						}
					}
					return;
				}
			}
			HttpControllerDescriptor controllerDescriptor;
			if (route.Defaults.TryGetValue("controller", out key) && controllerMappings.TryGetValue(key, out controllerDescriptor) && this.ShouldExploreController(key, controllerDescriptor, route))
			{
				this.ExploreRouteActions(route, routeTemplate, controllerDescriptor, apiDescriptions);
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00005124 File Offset: 0x00003324
		private void ExploreRouteActions(IHttpRoute route, string localPath, HttpControllerDescriptor controllerDescriptor, Collection<ApiDescription> apiDescriptions)
		{
			ServicesContainer services = controllerDescriptor.Configuration.Services;
			ILookup<string, HttpActionDescriptor> actionMapping = services.GetActionSelector().GetActionMapping(controllerDescriptor);
			if (actionMapping != null)
			{
				string key;
				if (ApiExplorer._actionVariableRegex.IsMatch(localPath))
				{
					using (IEnumerator<IGrouping<string, HttpActionDescriptor>> enumerator = actionMapping.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							IGrouping<string, HttpActionDescriptor> grouping = enumerator.Current;
							key = grouping.Key;
							string localPath2 = ApiExplorer._actionVariableRegex.Replace(localPath, key);
							this.PopulateActionDescriptions(grouping, key, route, localPath2, apiDescriptions);
						}
						return;
					}
				}
				if (route.Defaults.TryGetValue("action", out key))
				{
					this.PopulateActionDescriptions(actionMapping[key], key, route, localPath, apiDescriptions);
					return;
				}
				foreach (IGrouping<string, HttpActionDescriptor> actionDescriptors in actionMapping)
				{
					this.PopulateActionDescriptions(actionDescriptors, null, route, localPath, apiDescriptions);
				}
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00005224 File Offset: 0x00003424
		private void PopulateActionDescriptions(IEnumerable<HttpActionDescriptor> actionDescriptors, string actionVariableValue, IHttpRoute route, string localPath, Collection<ApiDescription> apiDescriptions)
		{
			foreach (HttpActionDescriptor actionDescriptor in actionDescriptors)
			{
				if (this.ShouldExploreAction(actionVariableValue, actionDescriptor, route))
				{
					this.PopulateActionDescriptions(actionDescriptor, route, localPath, apiDescriptions);
				}
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000052B8 File Offset: 0x000034B8
		private void PopulateActionDescriptions(HttpActionDescriptor actionDescriptor, IHttpRoute route, string localPath, Collection<ApiDescription> apiDescriptions)
		{
			string apiDocumentation = this.GetApiDocumentation(actionDescriptor);
			IList<ApiParameterDescription> list = this.CreateParameterDescriptions(actionDescriptor);
			string relativePath;
			if (!ApiExplorer.TryExpandUriParameters(route, localPath, list, out relativePath))
			{
				return;
			}
			ApiParameterDescription bodyParameter = list.FirstOrDefault((ApiParameterDescription description) => description.Source == ApiParameterSource.FromBody);
			IEnumerable<MediaTypeFormatter> source = (bodyParameter != null) ? (from f in actionDescriptor.Configuration.Formatters
			where f.CanReadType(bodyParameter.ParameterDescriptor.ParameterType)
			select f) : Enumerable.Empty<MediaTypeFormatter>();
			Type returnType = actionDescriptor.ReturnType;
			IEnumerable<MediaTypeFormatter> source2 = (returnType != null) ? (from f in actionDescriptor.Configuration.Formatters
			where f.CanWriteType(returnType)
			select f) : Enumerable.Empty<MediaTypeFormatter>();
			IList<HttpMethod> httpMethodsSupportedByAction = this.GetHttpMethodsSupportedByAction(route, actionDescriptor);
			foreach (HttpMethod httpMethod in httpMethodsSupportedByAction)
			{
				apiDescriptions.Add(new ApiDescription
				{
					Documentation = apiDocumentation,
					HttpMethod = httpMethod,
					RelativePath = relativePath,
					ActionDescriptor = actionDescriptor,
					Route = route,
					SupportedResponseFormatters = new Collection<MediaTypeFormatter>(source2.ToList<MediaTypeFormatter>()),
					SupportedRequestBodyFormatters = new Collection<MediaTypeFormatter>(source.ToList<MediaTypeFormatter>()),
					ParameterDescriptions = new Collection<ApiParameterDescription>(list)
				});
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00005434 File Offset: 0x00003634
		private static bool TryExpandUriParameters(IHttpRoute route, string routeTemplate, ICollection<ApiParameterDescription> parameterDescriptions, out string expandedRouteTemplate)
		{
			HttpParsedRoute httpParsedRoute = HttpRouteParser.Parse(routeTemplate);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (ApiParameterDescription apiParameterDescription in parameterDescriptions)
			{
				Type parameterType = apiParameterDescription.ParameterDescriptor.ParameterType;
				if (apiParameterDescription.Source == ApiParameterSource.FromUri && TypeHelper.IsSimpleUnderlyingType(parameterType))
				{
					dictionary.Add(apiParameterDescription.Name, "{" + apiParameterDescription.Name + "}");
				}
			}
			BoundRouteTemplate boundRouteTemplate = httpParsedRoute.Bind(null, dictionary, new HttpRouteValueDictionary(route.Defaults), new HttpRouteValueDictionary(route.Constraints));
			if (boundRouteTemplate == null)
			{
				expandedRouteTemplate = null;
				return false;
			}
			expandedRouteTemplate = Uri.UnescapeDataString(boundRouteTemplate.BoundTemplate);
			return true;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000054FC File Offset: 0x000036FC
		private IList<ApiParameterDescription> CreateParameterDescriptions(HttpActionDescriptor actionDescriptor)
		{
			IList<ApiParameterDescription> list = new List<ApiParameterDescription>();
			HttpActionBinding actionBinding = ApiExplorer.GetActionBinding(actionDescriptor);
			if (actionBinding != null)
			{
				HttpParameterBinding[] parameterBindings = actionBinding.ParameterBindings;
				if (parameterBindings != null)
				{
					foreach (HttpParameterBinding parameterBinding in parameterBindings)
					{
						list.Add(this.CreateParameterDescriptionFromBinding(parameterBinding));
					}
				}
			}
			else
			{
				Collection<HttpParameterDescriptor> parameters = actionDescriptor.GetParameters();
				if (parameters != null)
				{
					foreach (HttpParameterDescriptor parameter in parameters)
					{
						list.Add(this.CreateParameterDescriptionFromDescriptor(parameter));
					}
				}
			}
			return list;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000055A4 File Offset: 0x000037A4
		private ApiParameterDescription CreateParameterDescriptionFromDescriptor(HttpParameterDescriptor parameter)
		{
			return new ApiParameterDescription
			{
				ParameterDescriptor = parameter,
				Name = (parameter.Prefix ?? parameter.ParameterName),
				Documentation = this.GetApiParameterDocumentation(parameter),
				Source = ApiParameterSource.Unknown
			};
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000055EC File Offset: 0x000037EC
		private ApiParameterDescription CreateParameterDescriptionFromBinding(HttpParameterBinding parameterBinding)
		{
			ApiParameterDescription apiParameterDescription = this.CreateParameterDescriptionFromDescriptor(parameterBinding.Descriptor);
			if (parameterBinding.WillReadBody)
			{
				apiParameterDescription.Source = ApiParameterSource.FromBody;
			}
			else if (parameterBinding.WillReadUri())
			{
				apiParameterDescription.Source = ApiParameterSource.FromUri;
			}
			return apiParameterDescription;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00005628 File Offset: 0x00003828
		private string GetApiDocumentation(HttpActionDescriptor actionDescriptor)
		{
			IDocumentationProvider documentationProvider = this.DocumentationProvider ?? actionDescriptor.Configuration.Services.GetDocumentationProvider();
			if (documentationProvider == null)
			{
				return string.Format(CultureInfo.CurrentCulture, SRResources.ApiExplorer_DefaultDocumentation, new object[]
				{
					actionDescriptor.ActionName
				});
			}
			return documentationProvider.GetDocumentation(actionDescriptor);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000567C File Offset: 0x0000387C
		private string GetApiParameterDocumentation(HttpParameterDescriptor parameterDescriptor)
		{
			IDocumentationProvider documentationProvider = this.DocumentationProvider ?? parameterDescriptor.Configuration.Services.GetDocumentationProvider();
			if (documentationProvider == null)
			{
				return string.Format(CultureInfo.CurrentCulture, SRResources.ApiExplorer_DefaultDocumentation, new object[]
				{
					parameterDescriptor.Prefix ?? parameterDescriptor.ParameterName
				});
			}
			return documentationProvider.GetDocumentation(parameterDescriptor);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000056DC File Offset: 0x000038DC
		private static Collection<ApiDescription> RemoveInvalidApiDescriptions(Collection<ApiDescription> apiDescriptions)
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (ApiDescription apiDescription in apiDescriptions)
			{
				string id = apiDescription.ID;
				if (hashSet2.Contains(id))
				{
					hashSet.Add(id);
				}
				else
				{
					hashSet2.Add(id);
				}
			}
			Collection<ApiDescription> collection = new Collection<ApiDescription>();
			foreach (ApiDescription apiDescription2 in apiDescriptions)
			{
				string id2 = apiDescription2.ID;
				if (!hashSet.Contains(id2))
				{
					collection.Add(apiDescription2);
				}
			}
			return collection;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000057B8 File Offset: 0x000039B8
		private static bool MatchRegexConstraint(IHttpRoute route, string parameterName, string parameterValue)
		{
			IDictionary<string, object> constraints = route.Constraints;
			object obj;
			if (constraints != null && constraints.TryGetValue(parameterName, out obj))
			{
				string text = obj as string;
				if (text != null)
				{
					string pattern = "^(" + text + ")$";
					return parameterValue != null && Regex.IsMatch(parameterValue, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
				}
			}
			return true;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00005808 File Offset: 0x00003A08
		private static HttpActionBinding GetActionBinding(HttpActionDescriptor actionDescriptor)
		{
			HttpControllerDescriptor controllerDescriptor = actionDescriptor.ControllerDescriptor;
			if (controllerDescriptor == null)
			{
				return null;
			}
			ServicesContainer services = controllerDescriptor.Configuration.Services;
			IActionValueBinder actionValueBinder = services.GetActionValueBinder();
			return (actionValueBinder != null) ? actionValueBinder.GetBinding(actionDescriptor) : null;
		}

		// Token: 0x04000030 RID: 48
		private const string ActionVariableName = "action";

		// Token: 0x04000031 RID: 49
		private const string ControllerVariableName = "controller";

		// Token: 0x04000032 RID: 50
		private Lazy<Collection<ApiDescription>> _apiDescriptions;

		// Token: 0x04000033 RID: 51
		private readonly HttpConfiguration _config;

		// Token: 0x04000034 RID: 52
		private static readonly Regex _actionVariableRegex = new Regex(string.Format(CultureInfo.CurrentCulture, "{{{0}}}", new object[]
		{
			"action"
		}), RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

		// Token: 0x04000035 RID: 53
		private static readonly Regex _controllerVariableRegex = new Regex(string.Format(CultureInfo.CurrentCulture, "{{{0}}}", new object[]
		{
			"controller"
		}), RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);
	}
}
