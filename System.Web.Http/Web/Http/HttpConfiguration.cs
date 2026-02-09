using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Web.Http.Controllers;
using System.Web.Http.Dependencies;
using System.Web.Http.Filters;
using System.Web.Http.Hosting;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;
using System.Web.Http.Services;
using System.Web.Http.Tracing;
using System.Web.Http.Validation;

namespace System.Web.Http
{
	// Token: 0x0200011B RID: 283
	public class HttpConfiguration : IDisposable
	{
		// Token: 0x060006E7 RID: 1767 RVA: 0x00019515 File Offset: 0x00017715
		public HttpConfiguration() : this(new HttpRouteCollection(string.Empty))
		{
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00019528 File Offset: 0x00017728
		public HttpConfiguration(HttpRouteCollection routes)
		{
			this._properties = new ConcurrentDictionary<object, object>();
			this._formatters = HttpConfiguration.DefaultFormatters();
			this._messageHandlers = new Collection<DelegatingHandler>();
			this._filters = new HttpFilterCollection();
			this._dependencyResolver = EmptyResolver.Instance;
			this._initializer = new Action<HttpConfiguration>(HttpConfiguration.DefaultInitializer);
			this._resourcesToDispose = new List<IDisposable>();
			base..ctor();
			if (routes == null)
			{
				throw Error.ArgumentNull("routes");
			}
			this._routes = routes;
			this.Services = new DefaultServices(this);
			this.ParameterBindingRules = DefaultActionValueBinder.GetDefaultParameterBinders();
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x000195C8 File Offset: 0x000177C8
		private HttpConfiguration(HttpConfiguration configuration, HttpControllerSettings settings)
		{
			this._properties = new ConcurrentDictionary<object, object>();
			this._formatters = HttpConfiguration.DefaultFormatters();
			this._messageHandlers = new Collection<DelegatingHandler>();
			this._filters = new HttpFilterCollection();
			this._dependencyResolver = EmptyResolver.Instance;
			this._initializer = new Action<HttpConfiguration>(HttpConfiguration.DefaultInitializer);
			this._resourcesToDispose = new List<IDisposable>();
			base..ctor();
			this._routes = configuration.Routes;
			this._filters = configuration.Filters;
			this._messageHandlers = configuration.MessageHandlers;
			this._properties = configuration.Properties;
			this._dependencyResolver = configuration.DependencyResolver;
			this.IncludeErrorDetailPolicy = configuration.IncludeErrorDetailPolicy;
			this.Services = (settings.IsServiceCollectionInitialized ? settings.Services : configuration.Services);
			this._formatters = (settings.IsFormatterCollectionInitialized ? settings.Formatters : configuration.Formatters);
			this.ParameterBindingRules = (settings.IsParameterBindingRuleCollectionInitialized ? settings.ParameterBindingRules : configuration.ParameterBindingRules);
			this.Initializer = configuration.Initializer;
			if (settings.IsServiceCollectionInitialized && !settings.Services.GetModelValidatorProviders().SequenceEqual(configuration.Services.GetModelValidatorProviders()))
			{
				ModelValidatorCache modelValidatorCache = new ModelValidatorCache(new Lazy<IEnumerable<ModelValidatorProvider>>(() => this.Services.GetModelValidatorProviders()));
				this.RegisterForDispose(modelValidatorCache);
				settings.Services.Replace(typeof(IModelValidatorCache), modelValidatorCache);
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x00019737 File Offset: 0x00017937
		// (set) Token: 0x060006EB RID: 1771 RVA: 0x0001973F File Offset: 0x0001793F
		public Action<HttpConfiguration> Initializer
		{
			get
			{
				return this._initializer;
			}
			set
			{
				if (value == null)
				{
					throw Error.ArgumentNull("value");
				}
				this._initializer = value;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x00019756 File Offset: 0x00017956
		public HttpFilterCollection Filters
		{
			get
			{
				return this._filters;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x0001975E File Offset: 0x0001795E
		public Collection<DelegatingHandler> MessageHandlers
		{
			get
			{
				return this._messageHandlers;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x00019766 File Offset: 0x00017966
		public HttpRouteCollection Routes
		{
			get
			{
				return this._routes;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x0001976E File Offset: 0x0001796E
		public ConcurrentDictionary<object, object> Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x00019776 File Offset: 0x00017976
		public string VirtualPathRoot
		{
			get
			{
				return this._routes.VirtualPathRoot;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x00019783 File Offset: 0x00017983
		// (set) Token: 0x060006F2 RID: 1778 RVA: 0x0001978B File Offset: 0x0001798B
		public IDependencyResolver DependencyResolver
		{
			get
			{
				return this._dependencyResolver;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._dependencyResolver = value;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x0001979D File Offset: 0x0001799D
		// (set) Token: 0x060006F4 RID: 1780 RVA: 0x000197A5 File Offset: 0x000179A5
		public ServicesContainer Services { get; internal set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x000197AE File Offset: 0x000179AE
		// (set) Token: 0x060006F6 RID: 1782 RVA: 0x000197B6 File Offset: 0x000179B6
		public ParameterBindingRulesCollection ParameterBindingRules { get; internal set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x000197BF File Offset: 0x000179BF
		// (set) Token: 0x060006F8 RID: 1784 RVA: 0x000197C7 File Offset: 0x000179C7
		public IncludeErrorDetailPolicy IncludeErrorDetailPolicy { get; set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060006F9 RID: 1785 RVA: 0x000197D0 File Offset: 0x000179D0
		public MediaTypeFormatterCollection Formatters
		{
			get
			{
				return this._formatters;
			}
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x000197D8 File Offset: 0x000179D8
		private static MediaTypeFormatterCollection DefaultFormatters()
		{
			return new MediaTypeFormatterCollection
			{
				new JQueryMvcFormUrlEncodedFormatter()
			};
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x000197F8 File Offset: 0x000179F8
		internal static HttpConfiguration ApplyControllerSettings(HttpControllerSettings settings, HttpConfiguration configuration)
		{
			if (!settings.IsFormatterCollectionInitialized && !settings.IsParameterBindingRuleCollectionInitialized && !settings.IsServiceCollectionInitialized)
			{
				return configuration;
			}
			HttpConfiguration httpConfiguration = new HttpConfiguration(configuration, settings);
			httpConfiguration.Initializer(httpConfiguration);
			return httpConfiguration;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00019834 File Offset: 0x00017A34
		private static void DefaultInitializer(HttpConfiguration configuration)
		{
			ModelMetadataProvider modelMetadataProvider = configuration.Services.GetModelMetadataProvider();
			IEnumerable<ModelValidatorProvider> modelValidatorProviders = configuration.Services.GetModelValidatorProviders();
			IRequiredMemberSelector requiredMemberSelector = new ModelValidationRequiredMemberSelector(modelMetadataProvider, modelValidatorProviders);
			foreach (MediaTypeFormatter mediaTypeFormatter in configuration.Formatters)
			{
				if (mediaTypeFormatter.RequiredMemberSelector == null)
				{
					mediaTypeFormatter.RequiredMemberSelector = requiredMemberSelector;
				}
			}
			ITraceManager traceManager = configuration.Services.GetTraceManager();
			traceManager.Initialize(configuration);
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x000198C4 File Offset: 0x00017AC4
		internal bool ShouldIncludeErrorDetail(HttpRequestMessage request)
		{
			switch (this.IncludeErrorDetailPolicy)
			{
			case IncludeErrorDetailPolicy.Default:
			{
				Lazy<bool> lazy;
				if (request.Properties.TryGetValue(HttpPropertyKeys.IncludeErrorDetailKey, out lazy))
				{
					return lazy.Value;
				}
				break;
			}
			case IncludeErrorDetailPolicy.LocalOnly:
				break;
			case IncludeErrorDetailPolicy.Always:
				return true;
			case IncludeErrorDetailPolicy.Never:
				return false;
			default:
				return false;
			}
			Lazy<bool> lazy2;
			return request != null && request.Properties.TryGetValue(HttpPropertyKeys.IsLocalKey, out lazy2) && lazy2.Value;
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00019930 File Offset: 0x00017B30
		internal void RegisterForDispose(IDisposable resource)
		{
			if (resource == null)
			{
				return;
			}
			this._resourcesToDispose.Add(resource);
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00019942 File Offset: 0x00017B42
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00019954 File Offset: 0x00017B54
		protected virtual void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				this._disposed = true;
				if (disposing)
				{
					this._routes.Dispose();
					this.Services.Dispose();
					this.DependencyResolver.Dispose();
					foreach (IDisposable disposable in this._resourcesToDispose)
					{
						disposable.Dispose();
					}
				}
			}
		}

		// Token: 0x04000211 RID: 529
		private readonly HttpRouteCollection _routes;

		// Token: 0x04000212 RID: 530
		private readonly ConcurrentDictionary<object, object> _properties;

		// Token: 0x04000213 RID: 531
		private readonly MediaTypeFormatterCollection _formatters;

		// Token: 0x04000214 RID: 532
		private readonly Collection<DelegatingHandler> _messageHandlers;

		// Token: 0x04000215 RID: 533
		private readonly HttpFilterCollection _filters;

		// Token: 0x04000216 RID: 534
		private IDependencyResolver _dependencyResolver;

		// Token: 0x04000217 RID: 535
		private Action<HttpConfiguration> _initializer;

		// Token: 0x04000218 RID: 536
		private List<IDisposable> _resourcesToDispose;

		// Token: 0x04000219 RID: 537
		private bool _disposed;
	}
}
