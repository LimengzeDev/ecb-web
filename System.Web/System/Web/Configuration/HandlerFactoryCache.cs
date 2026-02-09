using System;
using System.Configuration;
using System.Security.Permissions;
using System.Web.Compilation;

namespace System.Web.Configuration
{
	// Token: 0x020006E9 RID: 1769
	internal class HandlerFactoryCache
	{
		// Token: 0x0600551A RID: 21786 RVA: 0x00129640 File Offset: 0x00127840
		internal HandlerFactoryCache(string type)
		{
			object obj = this.Create(type);
			if (obj is IHttpHandler)
			{
				this._factory = new HandlerFactoryWrapper((IHttpHandler)obj, this.GetHandlerType(type));
			}
			else
			{
				if (!(obj is IHttpHandlerFactory))
				{
					throw new HttpException(SR.GetString("Type_not_factory_or_handler", new object[]
					{
						obj.GetType().FullName
					}));
				}
				this._factory = (IHttpHandlerFactory)obj;
			}
			TelemetryLogger.LogHttpHandler(obj.GetType());
		}

		// Token: 0x0600551B RID: 21787 RVA: 0x001296C4 File Offset: 0x001278C4
		internal HandlerFactoryCache(HttpHandlerAction mapping)
		{
			object obj = mapping.Create();
			if (obj is IHttpHandler)
			{
				this._factory = new HandlerFactoryWrapper((IHttpHandler)obj, this.GetHandlerType(mapping));
			}
			else
			{
				if (!(obj is IHttpHandlerFactory))
				{
					throw new HttpException(SR.GetString("Type_not_factory_or_handler", new object[]
					{
						obj.GetType().FullName
					}));
				}
				this._factory = (IHttpHandlerFactory)obj;
			}
			TelemetryLogger.LogHttpHandler(obj.GetType());
		}

		// Token: 0x17001841 RID: 6209
		// (get) Token: 0x0600551C RID: 21788 RVA: 0x00129745 File Offset: 0x00127945
		internal IHttpHandlerFactory Factory
		{
			get
			{
				return this._factory;
			}
		}

		// Token: 0x0600551D RID: 21789 RVA: 0x0012974D File Offset: 0x0012794D
		[FileIOPermission(SecurityAction.Assert, AllFiles = (FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery))]
		private Type GetTypeWithAssert(string type)
		{
			return BuildManager.GetType(type, true, false);
		}

		// Token: 0x0600551E RID: 21790 RVA: 0x00129758 File Offset: 0x00127958
		internal Type GetHandlerType(HttpHandlerAction handlerAction)
		{
			Type typeWithAssert = this.GetTypeWithAssert(handlerAction.Type);
			if (!ConfigUtil.IsTypeHandlerOrFactory(typeWithAssert))
			{
				throw new ConfigurationErrorsException(SR.GetString("Type_not_factory_or_handler", new object[]
				{
					handlerAction.Type
				}), handlerAction.ElementInformation.Source, handlerAction.ElementInformation.LineNumber);
			}
			return typeWithAssert;
		}

		// Token: 0x0600551F RID: 21791 RVA: 0x001297B0 File Offset: 0x001279B0
		internal Type GetHandlerType(string type)
		{
			Type typeWithAssert = this.GetTypeWithAssert(type);
			HttpRuntime.FailIfNoAPTCABit(typeWithAssert, null, null);
			if (!ConfigUtil.IsTypeHandlerOrFactory(typeWithAssert))
			{
				throw new ConfigurationErrorsException(SR.GetString("Type_not_factory_or_handler", new object[]
				{
					type
				}));
			}
			return typeWithAssert;
		}

		// Token: 0x06005520 RID: 21792 RVA: 0x001297F0 File Offset: 0x001279F0
		internal object Create(string type)
		{
			return HttpRuntime.CreateNonPublicInstanceByWebObjectActivator(this.GetHandlerType(type));
		}

		// Token: 0x04002C91 RID: 11409
		private IHttpHandlerFactory _factory;
	}
}
