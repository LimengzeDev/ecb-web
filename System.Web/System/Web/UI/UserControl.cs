using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Web.Caching;
using System.Web.ModelBinding;
using System.Web.SessionState;

namespace System.Web.UI
{
	// Token: 0x0200031F RID: 799
	[ControlBuilder(typeof(UserControlControlBuilder))]
	[DefaultEvent("Load")]
	[Designer("System.Web.UI.Design.UserControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(IDesigner))]
	[Designer("Microsoft.VisualStudio.Web.WebForms.WebFormDesigner, Microsoft.VisualStudio.Web, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(IRootDesigner))]
	[DesignerCategory("ASPXCodeBehind")]
	[DesignerSerializer("Microsoft.VisualStudio.Web.WebForms.WebFormCodeDomSerializer, Microsoft.VisualStudio.Web, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.ComponentModel.Design.Serialization.TypeCodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(true)]
	[ToolboxItem(false)]
	public class UserControl : TemplateControl, IAttributeAccessor, INonBindingContainer, INamingContainer, IUserControlDesignerAccessor
	{
		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x0600251A RID: 9498 RVA: 0x0007A664 File Offset: 0x00078864
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public AttributeCollection Attributes
		{
			get
			{
				if (this.attributes == null)
				{
					if (this.attributeStorage == null)
					{
						this.attributeStorage = new StateBag(true);
						if (base.IsTrackingViewState)
						{
							this.attributeStorage.TrackViewState();
						}
					}
					this.attributes = new AttributeCollection(this.attributeStorage);
				}
				return this.attributes;
			}
		}

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x0600251B RID: 9499 RVA: 0x0007A6B7 File Offset: 0x000788B7
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HttpApplicationState Application
		{
			get
			{
				return this.Page.Application;
			}
		}

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x0600251C RID: 9500 RVA: 0x0007A6C4 File Offset: 0x000788C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public TraceContext Trace
		{
			get
			{
				return this.Page.Trace;
			}
		}

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x0600251D RID: 9501 RVA: 0x0007A6D1 File Offset: 0x000788D1
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HttpRequest Request
		{
			get
			{
				return this.Page.Request;
			}
		}

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x0600251E RID: 9502 RVA: 0x0007A6DE File Offset: 0x000788DE
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HttpResponse Response
		{
			get
			{
				return this.Page.Response;
			}
		}

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x0600251F RID: 9503 RVA: 0x0007A6EB File Offset: 0x000788EB
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HttpServerUtility Server
		{
			get
			{
				return this.Page.Server;
			}
		}

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x06002520 RID: 9504 RVA: 0x0007A6F8 File Offset: 0x000788F8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Cache Cache
		{
			get
			{
				return this.Page.Cache;
			}
		}

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06002521 RID: 9505 RVA: 0x0007A708 File Offset: 0x00078908
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ControlCachePolicy CachePolicy
		{
			get
			{
				BasePartialCachingControl basePartialCachingControl = this.Parent as BasePartialCachingControl;
				if (basePartialCachingControl != null)
				{
					return basePartialCachingControl.CachePolicy;
				}
				return ControlCachePolicy.GetCachePolicyStub();
			}
		}

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06002522 RID: 9506 RVA: 0x0007A730 File Offset: 0x00078930
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsPostBack
		{
			get
			{
				return this.Page.IsPostBack;
			}
		}

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06002523 RID: 9507 RVA: 0x0007A73D File Offset: 0x0007893D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HttpSessionState Session
		{
			get
			{
				return this.Page.Session;
			}
		}

		// Token: 0x06002524 RID: 9508 RVA: 0x000697AB File Offset: 0x000679AB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void DesignerInitialize()
		{
			this.InitRecursive(null);
		}

		// Token: 0x06002525 RID: 9509 RVA: 0x0007A74C File Offset: 0x0007894C
		protected internal override void OnInit(EventArgs e)
		{
			bool designMode = base.DesignMode;
			if (!designMode && this.Page != null && this.Page.Site != null)
			{
				designMode = this.Page.Site.DesignMode;
			}
			if (!designMode)
			{
				this.InitializeAsUserControlInternal();
			}
			base.OnInit(e);
		}

		// Token: 0x06002526 RID: 9510 RVA: 0x0007A799 File Offset: 0x00078999
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void InitializeAsUserControl(Page page)
		{
			this._page = page;
			this.InitializeAsUserControlInternal();
		}

		// Token: 0x06002527 RID: 9511 RVA: 0x0007A7A8 File Offset: 0x000789A8
		internal void InitializeAsUserControlInternal()
		{
			if (this._fUserControlInitialized)
			{
				return;
			}
			this._fUserControlInitialized = true;
			base.HookUpAutomaticHandlers();
			this.FrameworkInitialize();
		}

		// Token: 0x06002528 RID: 9512 RVA: 0x0007A7C8 File Offset: 0x000789C8
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				Pair pair = (Pair)savedState;
				base.LoadViewState(pair.First);
				if (pair.Second != null)
				{
					if (this.attributeStorage == null)
					{
						this.attributeStorage = new StateBag(true);
						this.attributeStorage.TrackViewState();
					}
					this.attributeStorage.LoadViewState(pair.Second);
				}
			}
		}

		// Token: 0x06002529 RID: 9513 RVA: 0x0007A824 File Offset: 0x00078A24
		protected override object SaveViewState()
		{
			Pair result = null;
			object obj = base.SaveViewState();
			object obj2 = null;
			if (this.attributeStorage != null)
			{
				obj2 = this.attributeStorage.SaveViewState();
			}
			if (obj != null || obj2 != null)
			{
				result = new Pair(obj, obj2);
			}
			return result;
		}

		// Token: 0x0600252A RID: 9514 RVA: 0x0007A85F File Offset: 0x00078A5F
		string IAttributeAccessor.GetAttribute(string name)
		{
			if (this.attributeStorage == null)
			{
				return null;
			}
			return (string)this.attributeStorage[name];
		}

		// Token: 0x0600252B RID: 9515 RVA: 0x0007A87C File Offset: 0x00078A7C
		void IAttributeAccessor.SetAttribute(string name, string value)
		{
			this.Attributes[name] = value;
		}

		// Token: 0x0600252C RID: 9516 RVA: 0x0007A88B File Offset: 0x00078A8B
		public string MapPath(string virtualPath)
		{
			return this.Request.MapPath(VirtualPath.CreateAllowNull(virtualPath), base.TemplateControlVirtualDirectory, true);
		}

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x0600252D RID: 9517 RVA: 0x0007A8A8 File Offset: 0x00078AA8
		// (set) Token: 0x0600252E RID: 9518 RVA: 0x0007A8D5 File Offset: 0x00078AD5
		string IUserControlDesignerAccessor.TagName
		{
			get
			{
				string text = (string)this.ViewState["!DesignTimeTagName"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["!DesignTimeTagName"] = value;
			}
		}

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x0600252F RID: 9519 RVA: 0x0007A8E8 File Offset: 0x00078AE8
		// (set) Token: 0x06002530 RID: 9520 RVA: 0x0007A915 File Offset: 0x00078B15
		string IUserControlDesignerAccessor.InnerText
		{
			get
			{
				string text = (string)this.ViewState["!DesignTimeInnerText"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["!DesignTimeInnerText"] = value;
			}
		}

		// Token: 0x06002531 RID: 9521 RVA: 0x0007A928 File Offset: 0x00078B28
		public virtual void UpdateModel<TModel>(TModel model) where TModel : class
		{
			this.Page.UpdateModel<TModel>(model);
		}

		// Token: 0x06002532 RID: 9522 RVA: 0x0007A936 File Offset: 0x00078B36
		public virtual void UpdateModel<TModel>(TModel model, IValueProvider valueProvider) where TModel : class
		{
			this.Page.UpdateModel<TModel>(model, valueProvider);
		}

		// Token: 0x06002533 RID: 9523 RVA: 0x0007A945 File Offset: 0x00078B45
		public virtual bool TryUpdateModel<TModel>(TModel model) where TModel : class
		{
			return this.Page.TryUpdateModel<TModel>(model);
		}

		// Token: 0x06002534 RID: 9524 RVA: 0x0007A953 File Offset: 0x00078B53
		public virtual bool TryUpdateModel<TModel>(TModel model, IValueProvider valueProvider) where TModel : class
		{
			return this.Page.TryUpdateModel<TModel>(model, valueProvider);
		}

		// Token: 0x04001D6C RID: 7532
		private StateBag attributeStorage;

		// Token: 0x04001D6D RID: 7533
		private AttributeCollection attributes;

		// Token: 0x04001D6E RID: 7534
		private bool _fUserControlInitialized;
	}
}
