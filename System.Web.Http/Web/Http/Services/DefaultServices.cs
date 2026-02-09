using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Formatting;
using System.Threading;
using System.Web.Http.Controllers;
using System.Web.Http.Dependencies;
using System.Web.Http.Description;
using System.Web.Http.Dispatcher;
using System.Web.Http.Filters;
using System.Web.Http.Hosting;
using System.Web.Http.Metadata;
using System.Web.Http.Metadata.Providers;
using System.Web.Http.ModelBinding;
using System.Web.Http.ModelBinding.Binders;
using System.Web.Http.Properties;
using System.Web.Http.Tracing;
using System.Web.Http.Validation;
using System.Web.Http.Validation.Providers;
using System.Web.Http.ValueProviders;
using System.Web.Http.ValueProviders.Providers;

namespace System.Web.Http.Services
{
	// Token: 0x0200009E RID: 158
	public class DefaultServices : ServicesContainer
	{
		// Token: 0x06000388 RID: 904 RVA: 0x0000E1C0 File Offset: 0x0000C3C0
		protected DefaultServices()
		{
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0000E1FF File Offset: 0x0000C3FF
		private void SetSingle<T>(T instance) where T : class
		{
			this._defaultServicesSingle[typeof(T)] = instance;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0000E21C File Offset: 0x0000C41C
		private void SetMultiple<T>(params T[] instances) where T : class
		{
			IEnumerable<object> collection = (IEnumerable<object>)instances;
			this._defaultServicesMulti[typeof(T)] = new List<object>(collection);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0000E254 File Offset: 0x0000C454
		public DefaultServices(HttpConfiguration configuration)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			this._configuration = configuration;
			this.SetSingle<IActionValueBinder>(new DefaultActionValueBinder());
			this.SetSingle<IApiExplorer>(new ApiExplorer(configuration));
			this.SetSingle<IAssembliesResolver>(new DefaultAssembliesResolver());
			this.SetSingle<IBodyModelValidator>(new DefaultBodyModelValidator());
			this.SetSingle<IContentNegotiator>(new DefaultContentNegotiator());
			this.SetSingle<IDocumentationProvider>(null);
			this.SetMultiple<IFilterProvider>(new IFilterProvider[]
			{
				new ConfigurationFilterProvider(),
				new ActionDescriptorFilterProvider()
			});
			this.SetSingle<IHostBufferPolicySelector>(null);
			this.SetSingle<IHttpActionInvoker>(new ApiControllerActionInvoker());
			this.SetSingle<IHttpActionSelector>(new ApiControllerActionSelector());
			this.SetSingle<IHttpControllerActivator>(new DefaultHttpControllerActivator());
			this.SetSingle<IHttpControllerSelector>(new DefaultHttpControllerSelector(configuration));
			this.SetSingle<IHttpControllerTypeResolver>(new DefaultHttpControllerTypeResolver());
			this.SetSingle<ITraceManager>(new TraceManager());
			this.SetSingle<ITraceWriter>(null);
			this.SetMultiple<ModelBinderProvider>(new ModelBinderProvider[]
			{
				new TypeConverterModelBinderProvider(),
				new TypeMatchModelBinderProvider(),
				new KeyValuePairModelBinderProvider(),
				new ComplexModelDtoModelBinderProvider(),
				new ArrayModelBinderProvider(),
				new DictionaryModelBinderProvider(),
				new CollectionModelBinderProvider(),
				new MutableObjectModelBinderProvider()
			});
			this.SetSingle<ModelMetadataProvider>(new DataAnnotationsModelMetadataProvider());
			this.SetMultiple<ModelValidatorProvider>(new ModelValidatorProvider[]
			{
				new DataAnnotationsModelValidatorProvider(),
				new DataMemberModelValidatorProvider(),
				new InvalidModelValidatorProvider()
			});
			this.SetMultiple<ValueProviderFactory>(new ValueProviderFactory[]
			{
				new QueryStringValueProviderFactory(),
				new RouteDataValueProviderFactory()
			});
			ModelValidatorCache modelValidatorCache = new ModelValidatorCache(new Lazy<IEnumerable<ModelValidatorProvider>>(() => this.GetModelValidatorProviders()));
			configuration.RegisterForDispose(modelValidatorCache);
			this.SetSingle<IModelValidatorCache>(modelValidatorCache);
			this._serviceTypesSingle = new HashSet<Type>(this._defaultServicesSingle.Keys);
			this._serviceTypesMulti = new HashSet<Type>(this._defaultServicesMulti.Keys);
			this.ResetCache();
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000E465 File Offset: 0x0000C665
		public override bool IsSingleService(Type serviceType)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			return this._serviceTypesSingle.Contains(serviceType);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000E487 File Offset: 0x0000C687
		public override void Dispose()
		{
			this._cacheLock.Dispose();
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000E494 File Offset: 0x0000C694
		public override object GetService(Type serviceType)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (!this._serviceTypesSingle.Contains(serviceType))
			{
				throw Error.Argument("serviceType", SRResources.DefaultServices_InvalidServiceType, new object[]
				{
					serviceType.Name
				});
			}
			if (this._lastKnownDependencyResolver != this._configuration.DependencyResolver)
			{
				this.ResetCache();
			}
			this._cacheLock.EnterReadLock();
			try
			{
				object obj;
				if (this._cacheSingle.TryGetValue(serviceType, out obj))
				{
					return obj;
				}
			}
			finally
			{
				this._cacheLock.ExitReadLock();
			}
			object service = this._configuration.DependencyResolver.GetService(serviceType);
			this._cacheLock.EnterWriteLock();
			object result;
			try
			{
				object obj;
				if (!this._cacheSingle.TryGetValue(serviceType, out obj))
				{
					obj = (service ?? this._defaultServicesSingle[serviceType]);
					this._cacheSingle[serviceType] = obj;
				}
				result = obj;
			}
			finally
			{
				this._cacheLock.ExitWriteLock();
			}
			return result;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000E5B0 File Offset: 0x0000C7B0
		public override IEnumerable<object> GetServices(Type serviceType)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (!this._serviceTypesMulti.Contains(serviceType))
			{
				throw Error.Argument("serviceType", SRResources.DefaultServices_InvalidServiceType, new object[]
				{
					serviceType.Name
				});
			}
			if (this._lastKnownDependencyResolver != this._configuration.DependencyResolver)
			{
				this.ResetCache();
			}
			this._cacheLock.EnterReadLock();
			try
			{
				object[] array;
				if (this._cacheMulti.TryGetValue(serviceType, out array))
				{
					return array;
				}
			}
			finally
			{
				this._cacheLock.ExitReadLock();
			}
			IEnumerable<object> services = this._configuration.DependencyResolver.GetServices(serviceType);
			this._cacheLock.EnterWriteLock();
			IEnumerable<object> result;
			try
			{
				object[] array;
				if (!this._cacheMulti.TryGetValue(serviceType, out array))
				{
					array = (from s in services
					where s != null
					select s).Concat(this._defaultServicesMulti[serviceType]).ToArray<object>();
					this._cacheMulti[serviceType] = array;
				}
				result = array;
			}
			finally
			{
				this._cacheLock.ExitWriteLock();
			}
			return result;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000E6EC File Offset: 0x0000C8EC
		protected override List<object> GetServiceInstances(Type serviceType)
		{
			List<object> result;
			if (!this._defaultServicesMulti.TryGetValue(serviceType, out result))
			{
				throw Error.Argument("serviceType", SRResources.DefaultServices_InvalidServiceType, new object[]
				{
					serviceType.Name
				});
			}
			return result;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0000E72B File Offset: 0x0000C92B
		protected override void ClearSingle(Type serviceType)
		{
			this._defaultServicesSingle[serviceType] = null;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000E73A File Offset: 0x0000C93A
		protected override void ReplaceSingle(Type serviceType, object service)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			this._defaultServicesSingle[serviceType] = service;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0000E760 File Offset: 0x0000C960
		private void ResetCache()
		{
			this._cacheLock.EnterWriteLock();
			try
			{
				this._cacheSingle.Clear();
				this._cacheMulti.Clear();
				this._lastKnownDependencyResolver = this._configuration.DependencyResolver;
			}
			finally
			{
				this._cacheLock.ExitWriteLock();
			}
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0000E7C0 File Offset: 0x0000C9C0
		protected override void ResetCache(Type serviceType)
		{
			this._cacheLock.EnterWriteLock();
			try
			{
				this._cacheSingle.Remove(serviceType);
				this._cacheMulti.Remove(serviceType);
			}
			finally
			{
				this._cacheLock.ExitWriteLock();
			}
		}

		// Token: 0x04000101 RID: 257
		private readonly ReaderWriterLockSlim _cacheLock = new ReaderWriterLockSlim();

		// Token: 0x04000102 RID: 258
		private readonly Dictionary<Type, object[]> _cacheMulti = new Dictionary<Type, object[]>();

		// Token: 0x04000103 RID: 259
		private readonly Dictionary<Type, object> _cacheSingle = new Dictionary<Type, object>();

		// Token: 0x04000104 RID: 260
		private readonly HttpConfiguration _configuration;

		// Token: 0x04000105 RID: 261
		private readonly Dictionary<Type, object> _defaultServicesSingle = new Dictionary<Type, object>();

		// Token: 0x04000106 RID: 262
		private readonly Dictionary<Type, List<object>> _defaultServicesMulti = new Dictionary<Type, List<object>>();

		// Token: 0x04000107 RID: 263
		private IDependencyResolver _lastKnownDependencyResolver;

		// Token: 0x04000108 RID: 264
		private readonly HashSet<Type> _serviceTypesSingle;

		// Token: 0x04000109 RID: 265
		private readonly HashSet<Type> _serviceTypesMulti;
	}
}
