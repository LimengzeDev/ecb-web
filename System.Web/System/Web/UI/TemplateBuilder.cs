using System;
using System.Collections;
using System.ComponentModel.Design;

namespace System.Web.UI
{
	// Token: 0x0200030B RID: 779
	public class TemplateBuilder : ControlBuilder, ITemplate
	{
		// Token: 0x060023FC RID: 9212 RVA: 0x000758DD File Offset: 0x00073ADD
		public TemplateBuilder()
		{
			this._allowMultipleInstances = true;
		}

		// Token: 0x060023FD RID: 9213 RVA: 0x000758EC File Offset: 0x00073AEC
		public override void Init(TemplateParser parser, ControlBuilder parentBuilder, Type type, string tagName, string ID, IDictionary attribs)
		{
			base.Init(parser, parentBuilder, type, tagName, ID, attribs);
			if (base.InPageTheme && base.ParentBuilder != null && base.ParentBuilder.IsControlSkin)
			{
				((PageThemeParser)base.Parser).CurrentSkinBuilder = parentBuilder;
			}
		}

		// Token: 0x060023FE RID: 9214 RVA: 0x0007592B File Offset: 0x00073B2B
		public override void CloseControl()
		{
			base.CloseControl();
			if (base.InPageTheme && base.ParentBuilder != null && base.ParentBuilder.IsControlSkin)
			{
				((PageThemeParser)base.Parser).CurrentSkinBuilder = null;
			}
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x060023FF RID: 9215 RVA: 0x00075961 File Offset: 0x00073B61
		// (set) Token: 0x06002400 RID: 9216 RVA: 0x00075969 File Offset: 0x00073B69
		internal bool AllowMultipleInstances
		{
			get
			{
				return this._allowMultipleInstances;
			}
			set
			{
				this._allowMultipleInstances = value;
			}
		}

		// Token: 0x06002401 RID: 9217 RVA: 0x00004441 File Offset: 0x00002641
		public override object BuildObject()
		{
			return this;
		}

		// Token: 0x06002402 RID: 9218 RVA: 0x00075972 File Offset: 0x00073B72
		public override bool NeedsTagInnerText()
		{
			return base.InDesigner;
		}

		// Token: 0x06002403 RID: 9219 RVA: 0x0007597A File Offset: 0x00073B7A
		internal void SetDesignerHost(IDesignerHost designerHost)
		{
			this._designerHost = designerHost;
		}

		// Token: 0x06002404 RID: 9220 RVA: 0x00075983 File Offset: 0x00073B83
		public override void SetTagInnerText(string text)
		{
			this._tagInnerText = text;
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x0007598C File Offset: 0x00073B8C
		public virtual void InstantiateIn(Control container)
		{
			IServiceProvider serviceProvider = null;
			if (this._designerHost != null)
			{
				serviceProvider = this._designerHost;
			}
			else if (!base.IsNoCompile)
			{
				ServiceContainer serviceContainer = new ServiceContainer();
				if (container is IThemeResolutionService)
				{
					serviceContainer.AddService(typeof(IThemeResolutionService), (IThemeResolutionService)container);
				}
				if (container is IFilterResolutionService)
				{
					serviceContainer.AddService(typeof(IFilterResolutionService), (IFilterResolutionService)container);
				}
				serviceProvider = serviceContainer;
			}
			HttpContext httpContext = null;
			TemplateControl templateControl = null;
			TemplateControl templateControl2 = container as TemplateControl;
			if (templateControl2 != null)
			{
				httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					templateControl = httpContext.TemplateControl;
				}
			}
			try
			{
				if (!base.IsNoCompile)
				{
					base.SetServiceProvider(serviceProvider);
				}
				if (httpContext != null)
				{
					httpContext.TemplateControl = templateControl2;
				}
				this.BuildChildren(container);
			}
			finally
			{
				if (!base.IsNoCompile)
				{
					base.SetServiceProvider(null);
				}
				if (httpContext != null)
				{
					httpContext.TemplateControl = templateControl;
				}
			}
		}

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06002406 RID: 9222 RVA: 0x00075A68 File Offset: 0x00073C68
		// (set) Token: 0x06002407 RID: 9223 RVA: 0x00075983 File Offset: 0x00073B83
		public virtual string Text
		{
			get
			{
				return this._tagInnerText;
			}
			set
			{
				this._tagInnerText = value;
			}
		}

		// Token: 0x04001CDE RID: 7390
		internal string _tagInnerText;

		// Token: 0x04001CDF RID: 7391
		private bool _allowMultipleInstances;

		// Token: 0x04001CE0 RID: 7392
		private IDesignerHost _designerHost;
	}
}
