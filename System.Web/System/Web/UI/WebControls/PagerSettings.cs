using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000497 RID: 1175
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public sealed class PagerSettings : IStateManager
	{
		// Token: 0x140000D9 RID: 217
		// (add) Token: 0x06003A59 RID: 14937 RVA: 0x000BD3C4 File Offset: 0x000BB5C4
		// (remove) Token: 0x06003A5A RID: 14938 RVA: 0x000BD3FC File Offset: 0x000BB5FC
		[Browsable(false)]
		public event EventHandler PropertyChanged;

		// Token: 0x06003A5B RID: 14939 RVA: 0x000BD431 File Offset: 0x000BB631
		public PagerSettings()
		{
			this._viewState = new StateBag();
		}

		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x06003A5C RID: 14940 RVA: 0x000BD444 File Offset: 0x000BB644
		// (set) Token: 0x06003A5D RID: 14941 RVA: 0x000BD474 File Offset: 0x000BB674
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("PagerSettings_FirstPageImageUrl")]
		public string FirstPageImageUrl
		{
			get
			{
				object obj = this.ViewState["FirstPageImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				string firstPageImageUrl = this.FirstPageImageUrl;
				if (firstPageImageUrl != value)
				{
					this.ViewState["FirstPageImageUrl"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x06003A5E RID: 14942 RVA: 0x000BD4A8 File Offset: 0x000BB6A8
		// (set) Token: 0x06003A5F RID: 14943 RVA: 0x000BD4D8 File Offset: 0x000BB6D8
		[WebCategory("Appearance")]
		[DefaultValue("&lt;&lt;")]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_FirstPageText")]
		public string FirstPageText
		{
			get
			{
				object obj = this.ViewState["FirstPageText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "&lt;&lt;";
			}
			set
			{
				string firstPageText = this.FirstPageText;
				if (firstPageText != value)
				{
					this.ViewState["FirstPageText"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		// Token: 0x17001104 RID: 4356
		// (get) Token: 0x06003A60 RID: 14944 RVA: 0x000BD50C File Offset: 0x000BB70C
		internal bool IsPagerOnBottom
		{
			get
			{
				PagerPosition position = this.Position;
				return position == PagerPosition.Bottom || position == PagerPosition.TopAndBottom;
			}
		}

		// Token: 0x17001105 RID: 4357
		// (get) Token: 0x06003A61 RID: 14945 RVA: 0x000BD52C File Offset: 0x000BB72C
		internal bool IsPagerOnTop
		{
			get
			{
				PagerPosition position = this.Position;
				return position == PagerPosition.Top || position == PagerPosition.TopAndBottom;
			}
		}

		// Token: 0x17001106 RID: 4358
		// (get) Token: 0x06003A62 RID: 14946 RVA: 0x000BD54C File Offset: 0x000BB74C
		// (set) Token: 0x06003A63 RID: 14947 RVA: 0x000BD57C File Offset: 0x000BB77C
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("PagerSettings_LastPageImageUrl")]
		public string LastPageImageUrl
		{
			get
			{
				object obj = this.ViewState["LastPageImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				string lastPageImageUrl = this.LastPageImageUrl;
				if (lastPageImageUrl != value)
				{
					this.ViewState["LastPageImageUrl"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x06003A64 RID: 14948 RVA: 0x000BD5B0 File Offset: 0x000BB7B0
		// (set) Token: 0x06003A65 RID: 14949 RVA: 0x000BD5E0 File Offset: 0x000BB7E0
		[WebCategory("Appearance")]
		[DefaultValue("&gt;&gt;")]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_LastPageText")]
		public string LastPageText
		{
			get
			{
				object obj = this.ViewState["LastPageText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "&gt;&gt;";
			}
			set
			{
				string lastPageText = this.LastPageText;
				if (lastPageText != value)
				{
					this.ViewState["LastPageText"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x06003A66 RID: 14950 RVA: 0x000BD614 File Offset: 0x000BB814
		// (set) Token: 0x06003A67 RID: 14951 RVA: 0x000BD640 File Offset: 0x000BB840
		[WebCategory("Appearance")]
		[DefaultValue(PagerButtons.Numeric)]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_Mode")]
		public PagerButtons Mode
		{
			get
			{
				object obj = this.ViewState["PagerMode"];
				if (obj != null)
				{
					return (PagerButtons)obj;
				}
				return PagerButtons.Numeric;
			}
			set
			{
				if (value < PagerButtons.NextPrevious || value > PagerButtons.NumericFirstLast)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				PagerButtons mode = this.Mode;
				if (mode != value)
				{
					this.ViewState["PagerMode"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x06003A68 RID: 14952 RVA: 0x000BD688 File Offset: 0x000BB888
		// (set) Token: 0x06003A69 RID: 14953 RVA: 0x000BD6B8 File Offset: 0x000BB8B8
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("PagerSettings_NextPageImageUrl")]
		public string NextPageImageUrl
		{
			get
			{
				object obj = this.ViewState["NextPageImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				string nextPageImageUrl = this.NextPageImageUrl;
				if (nextPageImageUrl != value)
				{
					this.ViewState["NextPageImageUrl"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x06003A6A RID: 14954 RVA: 0x000BD6EC File Offset: 0x000BB8EC
		// (set) Token: 0x06003A6B RID: 14955 RVA: 0x000BD71C File Offset: 0x000BB91C
		[WebCategory("Appearance")]
		[DefaultValue("&gt;")]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_NextPageText")]
		public string NextPageText
		{
			get
			{
				object obj = this.ViewState["NextPageText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "&gt;";
			}
			set
			{
				string nextPageText = this.NextPageText;
				if (nextPageText != value)
				{
					this.ViewState["NextPageText"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		// Token: 0x1700110B RID: 4363
		// (get) Token: 0x06003A6C RID: 14956 RVA: 0x000BD750 File Offset: 0x000BB950
		// (set) Token: 0x06003A6D RID: 14957 RVA: 0x000BD77C File Offset: 0x000BB97C
		[WebCategory("Behavior")]
		[DefaultValue(10)]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_PageButtonCount")]
		public int PageButtonCount
		{
			get
			{
				object obj = this.ViewState["PageButtonCount"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 10;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				int pageButtonCount = this.PageButtonCount;
				if (pageButtonCount != value)
				{
					this.ViewState["PageButtonCount"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		// Token: 0x1700110C RID: 4364
		// (get) Token: 0x06003A6E RID: 14958 RVA: 0x000BD7C0 File Offset: 0x000BB9C0
		// (set) Token: 0x06003A6F RID: 14959 RVA: 0x000BD7E9 File Offset: 0x000BB9E9
		[WebCategory("Layout")]
		[DefaultValue(PagerPosition.Bottom)]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerStyle_Position")]
		public PagerPosition Position
		{
			get
			{
				object obj = this.ViewState["Position"];
				if (obj != null)
				{
					return (PagerPosition)obj;
				}
				return PagerPosition.Bottom;
			}
			set
			{
				if (value < PagerPosition.Bottom || value > PagerPosition.TopAndBottom)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["Position"] = value;
			}
		}

		// Token: 0x1700110D RID: 4365
		// (get) Token: 0x06003A70 RID: 14960 RVA: 0x000BD814 File Offset: 0x000BBA14
		// (set) Token: 0x06003A71 RID: 14961 RVA: 0x000BD844 File Offset: 0x000BBA44
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("PagerSettings_PreviousPageImageUrl")]
		public string PreviousPageImageUrl
		{
			get
			{
				object obj = this.ViewState["PreviousPageImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				string previousPageImageUrl = this.PreviousPageImageUrl;
				if (previousPageImageUrl != value)
				{
					this.ViewState["PreviousPageImageUrl"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		// Token: 0x1700110E RID: 4366
		// (get) Token: 0x06003A72 RID: 14962 RVA: 0x000BD878 File Offset: 0x000BBA78
		// (set) Token: 0x06003A73 RID: 14963 RVA: 0x000BD8A8 File Offset: 0x000BBAA8
		[WebCategory("Appearance")]
		[DefaultValue("&lt;")]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_PreviousPageText")]
		public string PreviousPageText
		{
			get
			{
				object obj = this.ViewState["PreviousPageText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "&lt;";
			}
			set
			{
				string previousPageText = this.PreviousPageText;
				if (previousPageText != value)
				{
					this.ViewState["PreviousPageText"] = value;
					this.OnPropertyChanged();
				}
			}
		}

		// Token: 0x1700110F RID: 4367
		// (get) Token: 0x06003A74 RID: 14964 RVA: 0x000BD8DC File Offset: 0x000BBADC
		// (set) Token: 0x06003A75 RID: 14965 RVA: 0x000BD905 File Offset: 0x000BBB05
		[WebCategory("Appearance")]
		[DefaultValue(true)]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerStyle_Visible")]
		public bool Visible
		{
			get
			{
				object obj = this.ViewState["PagerVisible"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["PagerVisible"] = value;
			}
		}

		// Token: 0x17001110 RID: 4368
		// (get) Token: 0x06003A76 RID: 14966 RVA: 0x000BD91D File Offset: 0x000BBB1D
		private StateBag ViewState
		{
			get
			{
				return this._viewState;
			}
		}

		// Token: 0x06003A77 RID: 14967 RVA: 0x000BD925 File Offset: 0x000BBB25
		private void OnPropertyChanged()
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x06003A78 RID: 14968 RVA: 0x00028862 File Offset: 0x00026A62
		public override string ToString()
		{
			return string.Empty;
		}

		// Token: 0x17001111 RID: 4369
		// (get) Token: 0x06003A79 RID: 14969 RVA: 0x000BD940 File Offset: 0x000BBB40
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._isTracking;
			}
		}

		// Token: 0x06003A7A RID: 14970 RVA: 0x000BD948 File Offset: 0x000BBB48
		void IStateManager.LoadViewState(object state)
		{
			if (state != null)
			{
				((IStateManager)this.ViewState).LoadViewState(state);
			}
		}

		// Token: 0x06003A7B RID: 14971 RVA: 0x000BD95C File Offset: 0x000BBB5C
		object IStateManager.SaveViewState()
		{
			return ((IStateManager)this.ViewState).SaveViewState();
		}

		// Token: 0x06003A7C RID: 14972 RVA: 0x000BD976 File Offset: 0x000BBB76
		void IStateManager.TrackViewState()
		{
			this._isTracking = true;
			this.ViewState.TrackViewState();
		}

		// Token: 0x040022FB RID: 8955
		private StateBag _viewState;

		// Token: 0x040022FC RID: 8956
		private bool _isTracking;
	}
}
