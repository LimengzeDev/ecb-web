using System;
using System.Collections;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200037C RID: 892
	[DefaultEvent("SelectedIndexChanged")]
	[DefaultProperty("DataSource")]
	[Designer("System.Web.UI.Design.WebControls.BaseDataListDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class BaseDataList : WebControl
	{
		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06002931 RID: 10545 RVA: 0x00085418 File Offset: 0x00083618
		// (set) Token: 0x06002932 RID: 10546 RVA: 0x00085445 File Offset: 0x00083645
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("Accessibility")]
		[WebSysDescription("DataControls_Caption")]
		public virtual string Caption
		{
			get
			{
				string text = (string)this.ViewState["Caption"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["Caption"] = value;
			}
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06002933 RID: 10547 RVA: 0x00085458 File Offset: 0x00083658
		// (set) Token: 0x06002934 RID: 10548 RVA: 0x00085481 File Offset: 0x00083681
		[DefaultValue(TableCaptionAlign.NotSet)]
		[WebCategory("Accessibility")]
		[WebSysDescription("WebControl_CaptionAlign")]
		public virtual TableCaptionAlign CaptionAlign
		{
			get
			{
				object obj = this.ViewState["CaptionAlign"];
				if (obj == null)
				{
					return TableCaptionAlign.NotSet;
				}
				return (TableCaptionAlign)obj;
			}
			set
			{
				if (value < TableCaptionAlign.NotSet || value > TableCaptionAlign.Right)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["CaptionAlign"] = value;
			}
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06002935 RID: 10549 RVA: 0x000854AC File Offset: 0x000836AC
		// (set) Token: 0x06002936 RID: 10550 RVA: 0x000854C8 File Offset: 0x000836C8
		[WebCategory("Layout")]
		[DefaultValue(-1)]
		[WebSysDescription("BaseDataList_CellPadding")]
		public virtual int CellPadding
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return -1;
				}
				return ((TableStyle)base.ControlStyle).CellPadding;
			}
			set
			{
				((TableStyle)base.ControlStyle).CellPadding = value;
			}
		}

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06002937 RID: 10551 RVA: 0x000854DB File Offset: 0x000836DB
		// (set) Token: 0x06002938 RID: 10552 RVA: 0x000854F7 File Offset: 0x000836F7
		[WebCategory("Layout")]
		[DefaultValue(0)]
		[WebSysDescription("BaseDataList_CellSpacing")]
		public virtual int CellSpacing
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return 0;
				}
				return ((TableStyle)base.ControlStyle).CellSpacing;
			}
			set
			{
				((TableStyle)base.ControlStyle).CellSpacing = value;
			}
		}

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06002939 RID: 10553 RVA: 0x0008550A File Offset: 0x0008370A
		public override ControlCollection Controls
		{
			get
			{
				this.EnsureChildControls();
				return base.Controls;
			}
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x0600293A RID: 10554 RVA: 0x00085518 File Offset: 0x00083718
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("BaseDataList_DataKeys")]
		public DataKeyCollection DataKeys
		{
			get
			{
				if (this.dataKeysCollection == null)
				{
					this.dataKeysCollection = new DataKeyCollection(this.DataKeysArray);
				}
				return this.dataKeysCollection;
			}
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x0600293B RID: 10555 RVA: 0x0008553C File Offset: 0x0008373C
		protected ArrayList DataKeysArray
		{
			get
			{
				object obj = this.ViewState["DataKeys"];
				if (obj == null)
				{
					obj = new ArrayList();
					this.ViewState["DataKeys"] = obj;
				}
				return (ArrayList)obj;
			}
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x0600293C RID: 10556 RVA: 0x0008557C File Offset: 0x0008377C
		// (set) Token: 0x0600293D RID: 10557 RVA: 0x000855A9 File Offset: 0x000837A9
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Data")]
		[WebSysDescription("BaseDataList_DataKeyField")]
		public virtual string DataKeyField
		{
			get
			{
				object obj = this.ViewState["DataKeyField"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["DataKeyField"] = value;
			}
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x0600293E RID: 10558 RVA: 0x000855BC File Offset: 0x000837BC
		// (set) Token: 0x0600293F RID: 10559 RVA: 0x000855E9 File Offset: 0x000837E9
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Data")]
		[WebSysDescription("BaseDataList_DataMember")]
		public string DataMember
		{
			get
			{
				object obj = this.ViewState["DataMember"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["DataMember"] = value;
				this.OnDataPropertyChanged();
			}
		}

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06002940 RID: 10560 RVA: 0x00085602 File Offset: 0x00083802
		// (set) Token: 0x06002941 RID: 10561 RVA: 0x0008560C File Offset: 0x0008380C
		[Bindable(true)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Themeable(false)]
		[WebCategory("Data")]
		[WebSysDescription("BaseDataBoundControl_DataSource")]
		public virtual object DataSource
		{
			get
			{
				return this.dataSource;
			}
			set
			{
				if (value == null || value is IListSource || value is IEnumerable)
				{
					this.dataSource = value;
					this.OnDataPropertyChanged();
					return;
				}
				throw new ArgumentException(SR.GetString("Invalid_DataSource_Type", new object[]
				{
					this.ID
				}));
			}
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06002942 RID: 10562 RVA: 0x00085658 File Offset: 0x00083858
		// (set) Token: 0x06002943 RID: 10563 RVA: 0x00085685 File Offset: 0x00083885
		[DefaultValue("")]
		[IDReferenceProperty(typeof(DataSourceControl))]
		[Themeable(false)]
		[WebCategory("Data")]
		[WebSysDescription("BaseDataBoundControl_DataSourceID")]
		public virtual string DataSourceID
		{
			get
			{
				object obj = this.ViewState["DataSourceID"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["DataSourceID"] = value;
				this.OnDataPropertyChanged();
			}
		}

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06002944 RID: 10564 RVA: 0x0008569E File Offset: 0x0008389E
		// (set) Token: 0x06002945 RID: 10565 RVA: 0x000856BA File Offset: 0x000838BA
		[WebCategory("Appearance")]
		[DefaultValue(GridLines.Both)]
		[WebSysDescription("DataControls_GridLines")]
		public virtual GridLines GridLines
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return GridLines.Both;
				}
				return ((TableStyle)base.ControlStyle).GridLines;
			}
			set
			{
				((TableStyle)base.ControlStyle).GridLines = value;
			}
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06002946 RID: 10566 RVA: 0x000856CD File Offset: 0x000838CD
		// (set) Token: 0x06002947 RID: 10567 RVA: 0x000856E9 File Offset: 0x000838E9
		[Category("Layout")]
		[DefaultValue(HorizontalAlign.NotSet)]
		[WebSysDescription("WebControl_HorizontalAlign")]
		public virtual HorizontalAlign HorizontalAlign
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return HorizontalAlign.NotSet;
				}
				return ((TableStyle)base.ControlStyle).HorizontalAlign;
			}
			set
			{
				((TableStyle)base.ControlStyle).HorizontalAlign = value;
			}
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x06002948 RID: 10568 RVA: 0x000856FC File Offset: 0x000838FC
		protected bool Initialized
		{
			get
			{
				return this._inited;
			}
		}

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06002949 RID: 10569 RVA: 0x00085704 File Offset: 0x00083904
		protected bool IsBoundUsingDataSourceID
		{
			get
			{
				return this.DataSourceID.Length > 0;
			}
		}

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x0600294A RID: 10570 RVA: 0x000851EC File Offset: 0x000833EC
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x0600294B RID: 10571 RVA: 0x00085714 File Offset: 0x00083914
		// (set) Token: 0x0600294C RID: 10572 RVA: 0x0008571C File Offset: 0x0008391C
		protected bool RequiresDataBinding
		{
			get
			{
				return this._requiresDataBinding;
			}
			set
			{
				this._requiresDataBinding = value;
			}
		}

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x0600294D RID: 10573 RVA: 0x00085725 File Offset: 0x00083925
		protected DataSourceSelectArguments SelectArguments
		{
			get
			{
				if (this._arguments == null)
				{
					this._arguments = this.CreateDataSourceSelectArguments();
				}
				return this._arguments;
			}
		}

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x0600294E RID: 10574 RVA: 0x00085744 File Offset: 0x00083944
		// (set) Token: 0x0600294F RID: 10575 RVA: 0x0008576D File Offset: 0x0008396D
		[DefaultValue(false)]
		[WebCategory("Accessibility")]
		[WebSysDescription("Table_UseAccessibleHeader")]
		public virtual bool UseAccessibleHeader
		{
			get
			{
				object obj = this.ViewState["UseAccessibleHeader"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["UseAccessibleHeader"] = value;
			}
		}

		// Token: 0x1400004C RID: 76
		// (add) Token: 0x06002950 RID: 10576 RVA: 0x00085785 File Offset: 0x00083985
		// (remove) Token: 0x06002951 RID: 10577 RVA: 0x00085798 File Offset: 0x00083998
		[WebCategory("Action")]
		[WebSysDescription("BaseDataList_OnSelectedIndexChanged")]
		public event EventHandler SelectedIndexChanged
		{
			add
			{
				base.Events.AddHandler(BaseDataList.EventSelectedIndexChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(BaseDataList.EventSelectedIndexChanged, value);
			}
		}

		// Token: 0x06002952 RID: 10578 RVA: 0x00003A85 File Offset: 0x00001C85
		protected override void AddParsedSubObject(object obj)
		{
		}

		// Token: 0x06002953 RID: 10579 RVA: 0x000857AC File Offset: 0x000839AC
		private DataSourceView ConnectToDataSourceView()
		{
			if (this._currentViewValid && !base.DesignMode)
			{
				return this._currentView;
			}
			if (this._currentView != null && this._currentViewIsFromDataSourceID)
			{
				this._currentView.DataSourceViewChanged -= this.OnDataSourceViewChanged;
			}
			IDataSource dataSource = null;
			string dataSourceID = this.DataSourceID;
			if (dataSourceID.Length != 0)
			{
				Control control = DataBoundControlHelper.FindControl(this, dataSourceID);
				if (control == null)
				{
					throw new HttpException(SR.GetString("DataControl_DataSourceDoesntExist", new object[]
					{
						this.ID,
						dataSourceID
					}));
				}
				dataSource = (control as IDataSource);
				if (dataSource == null)
				{
					throw new HttpException(SR.GetString("DataControl_DataSourceIDMustBeDataControl", new object[]
					{
						this.ID,
						dataSourceID
					}));
				}
			}
			if (dataSource == null)
			{
				dataSource = new ReadOnlyDataSource(this.DataSource, this.DataMember);
			}
			else if (this.DataSource != null)
			{
				throw new InvalidOperationException(SR.GetString("DataControl_MultipleDataSources", new object[]
				{
					this.ID
				}));
			}
			DataSourceView view = dataSource.GetView(this.DataMember);
			if (view == null)
			{
				throw new InvalidOperationException(SR.GetString("DataControl_ViewNotFound", new object[]
				{
					this.ID
				}));
			}
			this._currentViewIsFromDataSourceID = this.IsBoundUsingDataSourceID;
			this._currentView = view;
			if (this._currentView != null && this._currentViewIsFromDataSourceID)
			{
				this._currentView.DataSourceViewChanged += this.OnDataSourceViewChanged;
			}
			this._currentViewValid = true;
			return this._currentView;
		}

		// Token: 0x06002954 RID: 10580 RVA: 0x00085919 File Offset: 0x00083B19
		protected internal override void CreateChildControls()
		{
			this.Controls.Clear();
			if (this.ViewState["_!ItemCount"] == null)
			{
				if (this.RequiresDataBinding)
				{
					this.EnsureDataBound();
					return;
				}
			}
			else
			{
				this.CreateControlHierarchy(false);
				base.ClearChildViewState();
			}
		}

		// Token: 0x06002955 RID: 10581
		protected abstract void CreateControlHierarchy(bool useDataSource);

		// Token: 0x06002956 RID: 10582 RVA: 0x00085954 File Offset: 0x00083B54
		public override void DataBind()
		{
			if (this.IsBoundUsingDataSourceID && base.DesignMode && base.Site == null)
			{
				return;
			}
			this.RequiresDataBinding = false;
			this.OnDataBinding(EventArgs.Empty);
		}

		// Token: 0x06002957 RID: 10583 RVA: 0x00085981 File Offset: 0x00083B81
		protected virtual DataSourceSelectArguments CreateDataSourceSelectArguments()
		{
			return DataSourceSelectArguments.Empty;
		}

		// Token: 0x06002958 RID: 10584 RVA: 0x00085988 File Offset: 0x00083B88
		protected void EnsureDataBound()
		{
			try
			{
				this._throwOnDataPropertyChange = true;
				if (this.RequiresDataBinding && this.DataSourceID.Length > 0)
				{
					this.DataBind();
				}
			}
			finally
			{
				this._throwOnDataPropertyChange = false;
			}
		}

		// Token: 0x06002959 RID: 10585 RVA: 0x000859D4 File Offset: 0x00083BD4
		protected virtual IEnumerable GetData()
		{
			this.ConnectToDataSourceView();
			if (this._currentView != null)
			{
				return this._currentView.ExecuteSelect(this.SelectArguments);
			}
			return null;
		}

		// Token: 0x0600295A RID: 10586 RVA: 0x000859F8 File Offset: 0x00083BF8
		public static bool IsBindableType(Type type)
		{
			return type.IsPrimitive || type == typeof(string) || type == typeof(DateTime) || type == typeof(decimal);
		}

		// Token: 0x0600295B RID: 10587 RVA: 0x00085A38 File Offset: 0x00083C38
		protected override void OnDataBinding(EventArgs e)
		{
			base.OnDataBinding(e);
			this.Controls.Clear();
			base.ClearChildViewState();
			this.dataKeysCollection = null;
			this.CreateControlHierarchy(true);
			base.ChildControlsCreated = true;
			this.TrackViewState();
		}

		// Token: 0x0600295C RID: 10588 RVA: 0x00085A6D File Offset: 0x00083C6D
		protected virtual void OnDataPropertyChanged()
		{
			if (this._throwOnDataPropertyChange)
			{
				throw new HttpException(SR.GetString("DataBoundControl_InvalidDataPropertyChange", new object[]
				{
					this.ID
				}));
			}
			if (this._inited)
			{
				this.RequiresDataBinding = true;
			}
			this._currentViewValid = false;
		}

		// Token: 0x0600295D RID: 10589 RVA: 0x00085AAC File Offset: 0x00083CAC
		protected virtual void OnDataSourceViewChanged(object sender, EventArgs e)
		{
			this.RequiresDataBinding = true;
		}

		// Token: 0x0600295E RID: 10590 RVA: 0x00085AB8 File Offset: 0x00083CB8
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Page != null)
			{
				this.Page.PreLoad += this.OnPagePreLoad;
				if (!base.IsViewStateEnabled && this.Page.IsPostBack)
				{
					this.RequiresDataBinding = true;
				}
			}
		}

		// Token: 0x0600295F RID: 10591 RVA: 0x00085B08 File Offset: 0x00083D08
		protected internal override void OnLoad(EventArgs e)
		{
			this._inited = true;
			this.ConnectToDataSourceView();
			if (this.Page != null && !this._pagePreLoadFired && this.ViewState["_!ItemCount"] == null)
			{
				if (!this.Page.IsPostBack)
				{
					this.RequiresDataBinding = true;
				}
				else if (base.IsViewStateEnabled)
				{
					this.RequiresDataBinding = true;
				}
			}
			base.OnLoad(e);
		}

		// Token: 0x06002960 RID: 10592 RVA: 0x00085B74 File Offset: 0x00083D74
		private void OnPagePreLoad(object sender, EventArgs e)
		{
			this._inited = true;
			if (this.Page != null)
			{
				this.Page.PreLoad -= this.OnPagePreLoad;
				if (!this.Page.IsPostBack)
				{
					this.RequiresDataBinding = true;
				}
				if (this.Page.IsPostBack && base.IsViewStateEnabled && this.ViewState["_!ItemCount"] == null)
				{
					this.RequiresDataBinding = true;
				}
			}
			this._pagePreLoadFired = true;
		}

		// Token: 0x06002961 RID: 10593 RVA: 0x00085BF0 File Offset: 0x00083DF0
		protected internal override void OnPreRender(EventArgs e)
		{
			this.EnsureDataBound();
			base.OnPreRender(e);
		}

		// Token: 0x06002962 RID: 10594 RVA: 0x00085C00 File Offset: 0x00083E00
		protected virtual void OnSelectedIndexChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[BaseDataList.EventSelectedIndexChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002963 RID: 10595
		protected internal abstract void PrepareControlHierarchy();

		// Token: 0x06002964 RID: 10596 RVA: 0x00085C2E File Offset: 0x00083E2E
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.PrepareControlHierarchy();
			this.RenderContents(writer);
		}

		// Token: 0x04001E4A RID: 7754
		private static readonly object EventSelectedIndexChanged = new object();

		// Token: 0x04001E4B RID: 7755
		internal const string ItemCountViewStateKey = "_!ItemCount";

		// Token: 0x04001E4C RID: 7756
		private object dataSource;

		// Token: 0x04001E4D RID: 7757
		private DataKeyCollection dataKeysCollection;

		// Token: 0x04001E4E RID: 7758
		private bool _requiresDataBinding;

		// Token: 0x04001E4F RID: 7759
		private bool _inited;

		// Token: 0x04001E50 RID: 7760
		private bool _throwOnDataPropertyChange;

		// Token: 0x04001E51 RID: 7761
		private DataSourceView _currentView;

		// Token: 0x04001E52 RID: 7762
		private bool _currentViewIsFromDataSourceID;

		// Token: 0x04001E53 RID: 7763
		private bool _currentViewValid;

		// Token: 0x04001E54 RID: 7764
		private DataSourceSelectArguments _arguments;

		// Token: 0x04001E55 RID: 7765
		private bool _pagePreLoadFired;
	}
}
