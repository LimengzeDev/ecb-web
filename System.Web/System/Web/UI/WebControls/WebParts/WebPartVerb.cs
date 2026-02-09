using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005B2 RID: 1458
	[TypeConverter(typeof(EmptyStringExpandableObjectConverter))]
	public class WebPartVerb : IStateManager
	{
		// Token: 0x060049BC RID: 18876 RVA: 0x000F4E1F File Offset: 0x000F301F
		internal WebPartVerb()
		{
		}

		// Token: 0x060049BD RID: 18877 RVA: 0x000F4E2E File Offset: 0x000F302E
		private WebPartVerb(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("id");
			}
			this._id = id;
		}

		// Token: 0x060049BE RID: 18878 RVA: 0x000F4E57 File Offset: 0x000F3057
		public WebPartVerb(string id, WebPartEventHandler serverClickHandler) : this(id)
		{
			if (serverClickHandler == null)
			{
				throw new ArgumentNullException("serverClickHandler");
			}
			this._serverClickHandler = serverClickHandler;
		}

		// Token: 0x060049BF RID: 18879 RVA: 0x000F4E75 File Offset: 0x000F3075
		public WebPartVerb(string id, string clientClickHandler) : this(id)
		{
			if (string.IsNullOrEmpty(clientClickHandler))
			{
				throw new ArgumentNullException("clientClickHandler");
			}
			this._clientClickHandler = clientClickHandler;
		}

		// Token: 0x060049C0 RID: 18880 RVA: 0x000F4E98 File Offset: 0x000F3098
		public WebPartVerb(string id, WebPartEventHandler serverClickHandler, string clientClickHandler) : this(id)
		{
			if (serverClickHandler == null)
			{
				throw new ArgumentNullException("serverClickHandler");
			}
			if (string.IsNullOrEmpty(clientClickHandler))
			{
				throw new ArgumentNullException("clientClickHandler");
			}
			this._serverClickHandler = serverClickHandler;
			this._clientClickHandler = clientClickHandler;
		}

		// Token: 0x170015A1 RID: 5537
		// (get) Token: 0x060049C1 RID: 18881 RVA: 0x000F4ED0 File Offset: 0x000F30D0
		// (set) Token: 0x060049C2 RID: 18882 RVA: 0x000F4EF9 File Offset: 0x000F30F9
		[DefaultValue(false)]
		[NotifyParentProperty(true)]
		[Themeable(false)]
		[WebSysDescription("WebPartVerb_Checked")]
		public virtual bool Checked
		{
			get
			{
				object obj = this.ViewState["Checked"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["Checked"] = value;
			}
		}

		// Token: 0x170015A2 RID: 5538
		// (get) Token: 0x060049C3 RID: 18883 RVA: 0x000F4F11 File Offset: 0x000F3111
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string ClientClickHandler
		{
			get
			{
				if (this._clientClickHandler != null)
				{
					return this._clientClickHandler;
				}
				return string.Empty;
			}
		}

		// Token: 0x170015A3 RID: 5539
		// (get) Token: 0x060049C4 RID: 18884 RVA: 0x000F4F28 File Offset: 0x000F3128
		// (set) Token: 0x060049C5 RID: 18885 RVA: 0x000EA71A File Offset: 0x000E891A
		[Localizable(true)]
		[NotifyParentProperty(true)]
		[WebSysDefaultValue("")]
		[WebSysDescription("WebPartVerb_Description")]
		public virtual string Description
		{
			get
			{
				object obj = this.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Description"] = value;
			}
		}

		// Token: 0x170015A4 RID: 5540
		// (get) Token: 0x060049C6 RID: 18886 RVA: 0x000F4F58 File Offset: 0x000F3158
		// (set) Token: 0x060049C7 RID: 18887 RVA: 0x000F4F81 File Offset: 0x000F3181
		[DefaultValue(true)]
		[NotifyParentProperty(true)]
		[Themeable(false)]
		[WebSysDescription("WebPartVerb_Enabled")]
		public virtual bool Enabled
		{
			get
			{
				object obj = this.ViewState["Enabled"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["Enabled"] = value;
			}
		}

		// Token: 0x170015A5 RID: 5541
		// (get) Token: 0x060049C8 RID: 18888 RVA: 0x000F4F99 File Offset: 0x000F3199
		// (set) Token: 0x060049C9 RID: 18889 RVA: 0x000F4FAF File Offset: 0x000F31AF
		internal string EventArgument
		{
			get
			{
				if (this._eventArgument == null)
				{
					return string.Empty;
				}
				return this._eventArgument;
			}
			set
			{
				this._eventArgument = value;
			}
		}

		// Token: 0x170015A6 RID: 5542
		// (get) Token: 0x060049CA RID: 18890 RVA: 0x000F4FB8 File Offset: 0x000F31B8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string ID
		{
			get
			{
				if (this._id == null)
				{
					return string.Empty;
				}
				return this._id;
			}
		}

		// Token: 0x170015A7 RID: 5543
		// (get) Token: 0x060049CB RID: 18891 RVA: 0x000F4FD0 File Offset: 0x000F31D0
		// (set) Token: 0x060049CC RID: 18892 RVA: 0x000F4FFD File Offset: 0x000F31FD
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[NotifyParentProperty(true)]
		[UrlProperty]
		[WebSysDescription("WebPartVerb_ImageUrl")]
		public virtual string ImageUrl
		{
			get
			{
				object obj = this.ViewState["ImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ImageUrl"] = value;
			}
		}

		// Token: 0x170015A8 RID: 5544
		// (get) Token: 0x060049CD RID: 18893 RVA: 0x000F5010 File Offset: 0x000F3210
		protected virtual bool IsTrackingViewState
		{
			get
			{
				return this._isTrackingViewState;
			}
		}

		// Token: 0x170015A9 RID: 5545
		// (get) Token: 0x060049CE RID: 18894 RVA: 0x000F5018 File Offset: 0x000F3218
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebPartEventHandler ServerClickHandler
		{
			get
			{
				return this._serverClickHandler;
			}
		}

		// Token: 0x170015AA RID: 5546
		// (get) Token: 0x060049CF RID: 18895 RVA: 0x000F5020 File Offset: 0x000F3220
		// (set) Token: 0x060049D0 RID: 18896 RVA: 0x000EA762 File Offset: 0x000E8962
		[Localizable(true)]
		[NotifyParentProperty(true)]
		[WebSysDefaultValue("")]
		[WebSysDescription("WebPartVerb_Text")]
		public virtual string Text
		{
			get
			{
				object obj = this.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Text"] = value;
			}
		}

		// Token: 0x170015AB RID: 5547
		// (get) Token: 0x060049D1 RID: 18897 RVA: 0x000F504D File Offset: 0x000F324D
		// (set) Token: 0x060049D2 RID: 18898 RVA: 0x000F5055 File Offset: 0x000F3255
		[DefaultValue(true)]
		[NotifyParentProperty(true)]
		[Themeable(false)]
		[WebSysDescription("WebPartVerb_Visible")]
		public virtual bool Visible
		{
			get
			{
				return this._visible;
			}
			set
			{
				this._visible = value;
				this.ViewState["Visible"] = value;
			}
		}

		// Token: 0x170015AC RID: 5548
		// (get) Token: 0x060049D3 RID: 18899 RVA: 0x000F5074 File Offset: 0x000F3274
		protected StateBag ViewState
		{
			get
			{
				if (this._viewState == null)
				{
					this._viewState = new StateBag(false);
					if (this._isTrackingViewState)
					{
						((IStateManager)this._viewState).TrackViewState();
					}
				}
				return this._viewState;
			}
		}

		// Token: 0x060049D4 RID: 18900 RVA: 0x000F50A4 File Offset: 0x000F32A4
		internal string GetEventArgument(string webPartID)
		{
			if (string.IsNullOrEmpty(this._eventArgumentPrefix))
			{
				return string.Empty;
			}
			if (this._id == null)
			{
				return this._eventArgumentPrefix + webPartID;
			}
			return this._eventArgumentPrefix + this._id + ":" + webPartID;
		}

		// Token: 0x060049D5 RID: 18901 RVA: 0x000F50F0 File Offset: 0x000F32F0
		protected virtual void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				((IStateManager)this.ViewState).LoadViewState(savedState);
				object obj = this.ViewState["Visible"];
				if (obj != null)
				{
					this._visible = (bool)obj;
				}
			}
		}

		// Token: 0x060049D6 RID: 18902 RVA: 0x000F512C File Offset: 0x000F332C
		protected virtual object SaveViewState()
		{
			if (this._viewState != null)
			{
				return ((IStateManager)this._viewState).SaveViewState();
			}
			return null;
		}

		// Token: 0x060049D7 RID: 18903 RVA: 0x000F5143 File Offset: 0x000F3343
		internal void SetEventArgumentPrefix(string eventArgumentPrefix)
		{
			this._eventArgumentPrefix = eventArgumentPrefix;
		}

		// Token: 0x060049D8 RID: 18904 RVA: 0x000F514C File Offset: 0x000F334C
		protected virtual void TrackViewState()
		{
			this._isTrackingViewState = true;
			if (this._viewState != null)
			{
				((IStateManager)this._viewState).TrackViewState();
			}
		}

		// Token: 0x170015AD RID: 5549
		// (get) Token: 0x060049D9 RID: 18905 RVA: 0x000F5168 File Offset: 0x000F3368
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		// Token: 0x060049DA RID: 18906 RVA: 0x000F5170 File Offset: 0x000F3370
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		// Token: 0x060049DB RID: 18907 RVA: 0x000F5179 File Offset: 0x000F3379
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x060049DC RID: 18908 RVA: 0x000F5181 File Offset: 0x000F3381
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x040027B3 RID: 10163
		private bool _isTrackingViewState;

		// Token: 0x040027B4 RID: 10164
		private StateBag _viewState;

		// Token: 0x040027B5 RID: 10165
		private bool _visible = true;

		// Token: 0x040027B6 RID: 10166
		private string _id;

		// Token: 0x040027B7 RID: 10167
		private string _clientClickHandler;

		// Token: 0x040027B8 RID: 10168
		private WebPartEventHandler _serverClickHandler;

		// Token: 0x040027B9 RID: 10169
		private string _eventArgument;

		// Token: 0x040027BA RID: 10170
		private string _eventArgumentPrefix;
	}
}
