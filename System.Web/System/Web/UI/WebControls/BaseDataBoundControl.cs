using System;
using System.Collections;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200037B RID: 891
	[Designer("System.Web.UI.Design.WebControls.BaseDataBoundControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultProperty("DataSourceID")]
	public abstract class BaseDataBoundControl : WebControl
	{
		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x06002917 RID: 10519 RVA: 0x0008513E File Offset: 0x0008333E
		// (set) Token: 0x06002918 RID: 10520 RVA: 0x00085146 File Offset: 0x00083346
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
				return this._dataSource;
			}
			set
			{
				if (value != null)
				{
					this.ValidateDataSource(value);
				}
				this._dataSource = value;
				this.OnDataPropertyChanged();
			}
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x06002919 RID: 10521 RVA: 0x00085160 File Offset: 0x00083360
		// (set) Token: 0x0600291A RID: 10522 RVA: 0x0008518D File Offset: 0x0008338D
		[DefaultValue("")]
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
				if (string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(this.DataSourceID))
				{
					this._requiresBindToNull = true;
				}
				this.ViewState["DataSourceID"] = value;
				this.OnDataPropertyChanged();
			}
		}

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x0600291B RID: 10523 RVA: 0x000851C2 File Offset: 0x000833C2
		protected bool Initialized
		{
			get
			{
				return this._inited;
			}
		}

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x0600291C RID: 10524 RVA: 0x0000782E File Offset: 0x00005A2E
		protected virtual bool IsUsingModelBinders
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x0600291D RID: 10525 RVA: 0x000851CA File Offset: 0x000833CA
		protected bool IsBoundUsingDataSourceID
		{
			get
			{
				return this.DataSourceID.Length > 0;
			}
		}

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x0600291E RID: 10526 RVA: 0x000851DA File Offset: 0x000833DA
		protected internal bool IsDataBindingAutomatic
		{
			get
			{
				return this.IsBoundUsingDataSourceID || this.IsUsingModelBinders;
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x0600291F RID: 10527 RVA: 0x000851EC File Offset: 0x000833EC
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06002920 RID: 10528 RVA: 0x000851FE File Offset: 0x000833FE
		// (set) Token: 0x06002921 RID: 10529 RVA: 0x00085206 File Offset: 0x00083406
		protected bool RequiresDataBinding
		{
			get
			{
				return this._requiresDataBinding;
			}
			set
			{
				if (value && this._preRendered && this.IsDataBindingAutomatic && this.Page != null && !this.Page.IsCallback)
				{
					this._requiresDataBinding = true;
					this.EnsureDataBound();
					return;
				}
				this._requiresDataBinding = value;
			}
		}

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x06002922 RID: 10530 RVA: 0x00085245 File Offset: 0x00083445
		// (remove) Token: 0x06002923 RID: 10531 RVA: 0x00085258 File Offset: 0x00083458
		[WebCategory("Data")]
		[WebSysDescription("BaseDataBoundControl_OnDataBound")]
		public event EventHandler DataBound
		{
			add
			{
				base.Events.AddHandler(BaseDataBoundControl.EventDataBound, value);
			}
			remove
			{
				base.Events.RemoveHandler(BaseDataBoundControl.EventDataBound, value);
			}
		}

		// Token: 0x06002924 RID: 10532 RVA: 0x0008526B File Offset: 0x0008346B
		protected void ConfirmInitState()
		{
			this._inited = true;
		}

		// Token: 0x06002925 RID: 10533 RVA: 0x00085274 File Offset: 0x00083474
		public override void DataBind()
		{
			if (base.DesignMode)
			{
				IDictionary designModeState = this.GetDesignModeState();
				if ((designModeState == null || designModeState["EnableDesignTimeDataBinding"] == null) && base.Site == null)
				{
					return;
				}
			}
			this.PerformSelect();
		}

		// Token: 0x06002926 RID: 10534 RVA: 0x000852B0 File Offset: 0x000834B0
		protected virtual void EnsureDataBound()
		{
			try
			{
				this._throwOnDataPropertyChange = true;
				if (this.RequiresDataBinding && (this.IsDataBindingAutomatic || this._requiresBindToNull))
				{
					this.DataBind();
					this._requiresBindToNull = false;
				}
			}
			finally
			{
				this._throwOnDataPropertyChange = false;
			}
		}

		// Token: 0x06002927 RID: 10535 RVA: 0x00085304 File Offset: 0x00083504
		internal void InternalEnsureDataBound()
		{
			this.EnsureDataBound();
		}

		// Token: 0x06002928 RID: 10536 RVA: 0x0008530C File Offset: 0x0008350C
		protected virtual void OnDataBound(EventArgs e)
		{
			EventHandler eventHandler = base.Events[BaseDataBoundControl.EventDataBound] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002929 RID: 10537 RVA: 0x0008533A File Offset: 0x0008353A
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
		}

		// Token: 0x0600292A RID: 10538 RVA: 0x00085374 File Offset: 0x00083574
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

		// Token: 0x0600292B RID: 10539 RVA: 0x000853C4 File Offset: 0x000835C4
		protected virtual void OnPagePreLoad(object sender, EventArgs e)
		{
			this._inited = true;
			if (this.Page != null)
			{
				this.Page.PreLoad -= this.OnPagePreLoad;
			}
		}

		// Token: 0x0600292C RID: 10540 RVA: 0x000853ED File Offset: 0x000835ED
		protected internal override void OnPreRender(EventArgs e)
		{
			this._preRendered = true;
			this.EnsureDataBound();
			base.OnPreRender(e);
		}

		// Token: 0x0600292D RID: 10541
		protected abstract void PerformSelect();

		// Token: 0x0600292E RID: 10542
		protected abstract void ValidateDataSource(object dataSource);

		// Token: 0x04001E43 RID: 7747
		private static readonly object EventDataBound = new object();

		// Token: 0x04001E44 RID: 7748
		private object _dataSource;

		// Token: 0x04001E45 RID: 7749
		private bool _requiresDataBinding;

		// Token: 0x04001E46 RID: 7750
		private bool _inited;

		// Token: 0x04001E47 RID: 7751
		private bool _preRendered;

		// Token: 0x04001E48 RID: 7752
		private bool _requiresBindToNull;

		// Token: 0x04001E49 RID: 7753
		private bool _throwOnDataPropertyChange;
	}
}
