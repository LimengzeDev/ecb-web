using System;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x0200081A RID: 2074
	internal abstract class BuildResultNoCompileTemplateControl : BuildResult, ITypedWebObjectFactory, IWebObjectFactory
	{
		// Token: 0x0600635C RID: 25436 RVA: 0x0015BE78 File Offset: 0x0015A078
		internal BuildResultNoCompileTemplateControl(Type baseType, TemplateParser parser)
		{
			this._baseType = baseType;
			this._rootBuilder = parser.RootBuilder;
			this._rootBuilder.PrepareNoCompilePageSupport();
		}

		// Token: 0x0600635D RID: 25437 RVA: 0x0015B3D2 File Offset: 0x001595D2
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.Invalid;
		}

		// Token: 0x17001C1F RID: 7199
		// (get) Token: 0x0600635E RID: 25438 RVA: 0x0000782E File Offset: 0x00005A2E
		internal override bool CacheToDisk
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001C20 RID: 7200
		// (get) Token: 0x0600635F RID: 25439 RVA: 0x0015BE9E File Offset: 0x0015A09E
		internal override TimeSpan MemoryCacheSlidingExpiration
		{
			get
			{
				return TimeSpan.FromMinutes(5.0);
			}
		}

		// Token: 0x17001C21 RID: 7201
		// (get) Token: 0x06006360 RID: 25440 RVA: 0x0015BEAE File Offset: 0x0015A0AE
		internal Type BaseType
		{
			get
			{
				return this._baseType;
			}
		}

		// Token: 0x06006361 RID: 25441 RVA: 0x0015BEB8 File Offset: 0x0015A0B8
		public virtual object CreateInstance()
		{
			TemplateControl templateControl = (TemplateControl)HttpRuntime.FastCreatePublicInstance(this._baseType);
			templateControl.TemplateControlVirtualPath = base.VirtualPath;
			templateControl.TemplateControlVirtualDirectory = base.VirtualPath.Parent;
			templateControl.SetNoCompileBuildResult(this);
			return templateControl;
		}

		// Token: 0x17001C22 RID: 7202
		// (get) Token: 0x06006362 RID: 25442 RVA: 0x0015BEAE File Offset: 0x0015A0AE
		public virtual Type InstantiatedType
		{
			get
			{
				return this._baseType;
			}
		}

		// Token: 0x06006363 RID: 25443 RVA: 0x0015BEFC File Offset: 0x0015A0FC
		internal virtual void FrameworkInitialize(TemplateControl templateControl)
		{
			HttpContext httpContext = HttpContext.Current;
			TemplateControl templateControl2 = httpContext.TemplateControl;
			httpContext.TemplateControl = templateControl;
			try
			{
				if (!this._initialized)
				{
					lock (this)
					{
						this._rootBuilder.InitObject(templateControl);
					}
					this._initialized = true;
				}
				else
				{
					this._rootBuilder.InitObject(templateControl);
				}
			}
			finally
			{
				if (templateControl2 != null)
				{
					httpContext.TemplateControl = templateControl2;
				}
			}
		}

		// Token: 0x04003376 RID: 13174
		protected Type _baseType;

		// Token: 0x04003377 RID: 13175
		protected RootBuilder _rootBuilder;

		// Token: 0x04003378 RID: 13176
		protected bool _initialized;
	}
}
