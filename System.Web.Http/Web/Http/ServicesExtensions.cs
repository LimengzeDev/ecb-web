using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http.Formatting;
using System.Web.Http.Controllers;
using System.Web.Http.Description;
using System.Web.Http.Dispatcher;
using System.Web.Http.Filters;
using System.Web.Http.Hosting;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;
using System.Web.Http.Properties;
using System.Web.Http.Tracing;
using System.Web.Http.Validation;
using System.Web.Http.ValueProviders;

namespace System.Web.Http
{
	// Token: 0x0200008A RID: 138
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class ServicesExtensions
	{
		// Token: 0x060002DF RID: 735 RVA: 0x0000C304 File Offset: 0x0000A504
		public static IEnumerable<ModelBinderProvider> GetModelBinderProviders(this ServicesContainer services)
		{
			return services.GetServices<ModelBinderProvider>();
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000C30C File Offset: 0x0000A50C
		public static ModelMetadataProvider GetModelMetadataProvider(this ServicesContainer services)
		{
			return services.GetServiceOrThrow<ModelMetadataProvider>();
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000C314 File Offset: 0x0000A514
		public static IEnumerable<ModelValidatorProvider> GetModelValidatorProviders(this ServicesContainer services)
		{
			return services.GetServices<ModelValidatorProvider>();
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000C31C File Offset: 0x0000A51C
		internal static IModelValidatorCache GetModelValidatorCache(this ServicesContainer services)
		{
			return services.GetService<IModelValidatorCache>();
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000C324 File Offset: 0x0000A524
		public static IContentNegotiator GetContentNegotiator(this ServicesContainer services)
		{
			return services.GetService<IContentNegotiator>();
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000C32C File Offset: 0x0000A52C
		public static IHttpControllerActivator GetHttpControllerActivator(this ServicesContainer services)
		{
			return services.GetServiceOrThrow<IHttpControllerActivator>();
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000C334 File Offset: 0x0000A534
		public static IHttpActionSelector GetActionSelector(this ServicesContainer services)
		{
			return services.GetServiceOrThrow<IHttpActionSelector>();
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000C33C File Offset: 0x0000A53C
		public static IHttpActionInvoker GetActionInvoker(this ServicesContainer services)
		{
			return services.GetServiceOrThrow<IHttpActionInvoker>();
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000C344 File Offset: 0x0000A544
		public static IActionValueBinder GetActionValueBinder(this ServicesContainer services)
		{
			return services.GetService<IActionValueBinder>();
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000C34C File Offset: 0x0000A54C
		public static IEnumerable<ValueProviderFactory> GetValueProviderFactories(this ServicesContainer services)
		{
			return services.GetServices<ValueProviderFactory>();
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000C354 File Offset: 0x0000A554
		public static IBodyModelValidator GetBodyModelValidator(this ServicesContainer services)
		{
			return services.GetService<IBodyModelValidator>();
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000C35C File Offset: 0x0000A55C
		public static IHostBufferPolicySelector GetHostBufferPolicySelector(this ServicesContainer services)
		{
			return services.GetService<IHostBufferPolicySelector>();
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000C364 File Offset: 0x0000A564
		public static IHttpControllerSelector GetHttpControllerSelector(this ServicesContainer services)
		{
			return services.GetServiceOrThrow<IHttpControllerSelector>();
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000C36C File Offset: 0x0000A56C
		public static IAssembliesResolver GetAssembliesResolver(this ServicesContainer services)
		{
			return services.GetServiceOrThrow<IAssembliesResolver>();
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000C374 File Offset: 0x0000A574
		public static IHttpControllerTypeResolver GetHttpControllerTypeResolver(this ServicesContainer services)
		{
			return services.GetServiceOrThrow<IHttpControllerTypeResolver>();
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000C37C File Offset: 0x0000A57C
		public static IApiExplorer GetApiExplorer(this ServicesContainer services)
		{
			return services.GetServiceOrThrow<IApiExplorer>();
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000C384 File Offset: 0x0000A584
		public static IDocumentationProvider GetDocumentationProvider(this ServicesContainer services)
		{
			return services.GetService<IDocumentationProvider>();
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000C38C File Offset: 0x0000A58C
		public static IEnumerable<IFilterProvider> GetFilterProviders(this ServicesContainer services)
		{
			return services.GetServices<IFilterProvider>();
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000C394 File Offset: 0x0000A594
		public static ITraceManager GetTraceManager(this ServicesContainer services)
		{
			return services.GetService<ITraceManager>();
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000C39C File Offset: 0x0000A59C
		public static ITraceWriter GetTraceWriter(this ServicesContainer services)
		{
			return services.GetService<ITraceWriter>();
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000C3A4 File Offset: 0x0000A5A4
		private static TService GetService<TService>(this ServicesContainer services)
		{
			if (services == null)
			{
				throw Error.ArgumentNull("services");
			}
			return (TService)((object)services.GetService(typeof(TService)));
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000C3C9 File Offset: 0x0000A5C9
		private static IEnumerable<TService> GetServices<TService>(this ServicesContainer services)
		{
			if (services == null)
			{
				throw Error.ArgumentNull("services");
			}
			return services.GetServices(typeof(TService)).Cast<TService>();
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000C3F0 File Offset: 0x0000A5F0
		private static T GetServiceOrThrow<T>(this ServicesContainer services)
		{
			T service = services.GetService<T>();
			if (service == null)
			{
				throw Error.InvalidOperation(SRResources.DependencyResolverNoService, new object[]
				{
					typeof(T).FullName
				});
			}
			return service;
		}
	}
}
