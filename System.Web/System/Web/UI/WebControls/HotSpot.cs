using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000431 RID: 1073
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public abstract class HotSpot : IStateManager
	{
		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x06003401 RID: 13313 RVA: 0x000A97B0 File Offset: 0x000A79B0
		// (set) Token: 0x06003402 RID: 13314 RVA: 0x000A97DD File Offset: 0x000A79DD
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("Accessibility")]
		[WebSysDescription("HotSpot_AccessKey")]
		public virtual string AccessKey
		{
			get
			{
				string text = (string)this.ViewState["AccessKey"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				if (value != null && value.Length > 1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["AccessKey"] = value;
			}
		}

		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06003403 RID: 13315 RVA: 0x000A9808 File Offset: 0x000A7A08
		// (set) Token: 0x06003404 RID: 13316 RVA: 0x000A9835 File Offset: 0x000A7A35
		[Localizable(true)]
		[Bindable(true)]
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("HotSpot_AlternateText")]
		[NotifyParentProperty(true)]
		public virtual string AlternateText
		{
			get
			{
				object obj = this.ViewState["AlternateText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["AlternateText"] = value;
			}
		}

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06003405 RID: 13317 RVA: 0x000A9848 File Offset: 0x000A7A48
		// (set) Token: 0x06003406 RID: 13318 RVA: 0x000A9871 File Offset: 0x000A7A71
		[WebCategory("Behavior")]
		[DefaultValue(HotSpotMode.NotSet)]
		[WebSysDescription("HotSpot_HotSpotMode")]
		[NotifyParentProperty(true)]
		public virtual HotSpotMode HotSpotMode
		{
			get
			{
				object obj = this.ViewState["HotSpotMode"];
				if (obj != null)
				{
					return (HotSpotMode)obj;
				}
				return HotSpotMode.NotSet;
			}
			set
			{
				if (value < HotSpotMode.NotSet || value > HotSpotMode.Inactive)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["HotSpotMode"] = value;
			}
		}

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06003407 RID: 13319 RVA: 0x000A989C File Offset: 0x000A7A9C
		// (set) Token: 0x06003408 RID: 13320 RVA: 0x000A98C9 File Offset: 0x000A7AC9
		[Bindable(true)]
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("HotSpot_PostBackValue")]
		[NotifyParentProperty(true)]
		public string PostBackValue
		{
			get
			{
				object obj = this.ViewState["PostBackValue"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["PostBackValue"] = value;
			}
		}

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x06003409 RID: 13321
		protected internal abstract string MarkupName { get; }

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x0600340A RID: 13322 RVA: 0x000A98DC File Offset: 0x000A7ADC
		// (set) Token: 0x0600340B RID: 13323 RVA: 0x000A9909 File Offset: 0x000A7B09
		[Bindable(true)]
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("HotSpot_NavigateUrl")]
		[NotifyParentProperty(true)]
		[UrlProperty]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public string NavigateUrl
		{
			get
			{
				object obj = this.ViewState["NavigateUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["NavigateUrl"] = value;
			}
		}

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x0600340C RID: 13324 RVA: 0x000A991C File Offset: 0x000A7B1C
		// (set) Token: 0x0600340D RID: 13325 RVA: 0x000A9945 File Offset: 0x000A7B45
		[DefaultValue(0)]
		[WebCategory("Accessibility")]
		[WebSysDescription("HotSpot_TabIndex")]
		public virtual short TabIndex
		{
			get
			{
				object obj = this.ViewState["TabIndex"];
				if (obj != null)
				{
					return (short)obj;
				}
				return 0;
			}
			set
			{
				this.ViewState["TabIndex"] = value;
			}
		}

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x0600340E RID: 13326 RVA: 0x000A9960 File Offset: 0x000A7B60
		// (set) Token: 0x0600340F RID: 13327 RVA: 0x000A998D File Offset: 0x000A7B8D
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[TypeConverter(typeof(TargetConverter))]
		[WebSysDescription("HotSpot_Target")]
		[NotifyParentProperty(true)]
		public virtual string Target
		{
			get
			{
				object obj = this.ViewState["Target"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Target"] = value;
			}
		}

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06003410 RID: 13328 RVA: 0x000A99A0 File Offset: 0x000A7BA0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x06003411 RID: 13329
		public abstract string GetCoordinates();

		// Token: 0x06003412 RID: 13330 RVA: 0x000A99CF File Offset: 0x000A7BCF
		internal void SetDirty()
		{
			if (this._viewState != null)
			{
				this._viewState.SetDirty(true);
			}
		}

		// Token: 0x06003413 RID: 13331 RVA: 0x000A99E5 File Offset: 0x000A7BE5
		public override string ToString()
		{
			return base.GetType().Name;
		}

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06003414 RID: 13332 RVA: 0x000A99F2 File Offset: 0x000A7BF2
		protected virtual bool IsTrackingViewState
		{
			get
			{
				return this._isTrackingViewState;
			}
		}

		// Token: 0x06003415 RID: 13333 RVA: 0x000A99FA File Offset: 0x000A7BFA
		protected virtual void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				this.ViewState.LoadViewState(savedState);
			}
		}

		// Token: 0x06003416 RID: 13334 RVA: 0x000A9A0B File Offset: 0x000A7C0B
		protected virtual object SaveViewState()
		{
			if (this._viewState != null)
			{
				return this._viewState.SaveViewState();
			}
			return null;
		}

		// Token: 0x06003417 RID: 13335 RVA: 0x000A9A22 File Offset: 0x000A7C22
		protected virtual void TrackViewState()
		{
			this._isTrackingViewState = true;
			if (this._viewState != null)
			{
				this._viewState.TrackViewState();
			}
		}

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06003418 RID: 13336 RVA: 0x000A9A3E File Offset: 0x000A7C3E
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		// Token: 0x06003419 RID: 13337 RVA: 0x000A9A46 File Offset: 0x000A7C46
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		// Token: 0x0600341A RID: 13338 RVA: 0x000A9A4F File Offset: 0x000A7C4F
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x0600341B RID: 13339 RVA: 0x000A9A57 File Offset: 0x000A7C57
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x0400218C RID: 8588
		private bool _isTrackingViewState;

		// Token: 0x0400218D RID: 8589
		private StateBag _viewState;
	}
}
