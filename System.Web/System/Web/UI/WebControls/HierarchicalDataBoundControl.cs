using System;
using System.ComponentModel;
using System.Web.UI.WebControls.Adapters;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200042E RID: 1070
	[Designer("System.Web.UI.Design.WebControls.HierarchicalDataBoundControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class HierarchicalDataBoundControl : BaseDataBoundControl
	{
		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x060033ED RID: 13293 RVA: 0x00094802 File Offset: 0x00092A02
		// (set) Token: 0x060033EE RID: 13294 RVA: 0x0009480A File Offset: 0x00092A0A
		[IDReferenceProperty(typeof(HierarchicalDataSourceControl))]
		public override string DataSourceID
		{
			get
			{
				return base.DataSourceID;
			}
			set
			{
				base.DataSourceID = value;
			}
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x000A92D8 File Offset: 0x000A74D8
		private IHierarchicalDataSource ConnectToHierarchicalDataSource()
		{
			if (!this._currentDataSourceValid || base.DesignMode)
			{
				if (this._currentHierarchicalDataSource != null && this._currentDataSourceIsFromControl)
				{
					this._currentHierarchicalDataSource.DataSourceChanged -= this.OnDataSourceChanged;
				}
				this._currentHierarchicalDataSource = this.GetDataSource();
				this._currentDataSourceIsFromControl = base.IsBoundUsingDataSourceID;
				if (this._currentHierarchicalDataSource == null)
				{
					this._currentHierarchicalDataSource = new ReadOnlyHierarchicalDataSource(this.DataSource);
				}
				else if (this.DataSource != null)
				{
					throw new InvalidOperationException(SR.GetString("DataControl_MultipleDataSources", new object[]
					{
						this.ID
					}));
				}
				this._currentDataSourceValid = true;
				if (this._currentHierarchicalDataSource != null && this._currentDataSourceIsFromControl)
				{
					this._currentHierarchicalDataSource.DataSourceChanged += this.OnDataSourceChanged;
				}
				return this._currentHierarchicalDataSource;
			}
			if (!this._currentDataSourceIsFromControl && this.DataSourceID != null && this.DataSourceID.Length != 0)
			{
				throw new InvalidOperationException(SR.GetString("DataControl_MultipleDataSources", new object[]
				{
					this.ID
				}));
			}
			return this._currentHierarchicalDataSource;
		}

		// Token: 0x060033F0 RID: 13296 RVA: 0x000A93F0 File Offset: 0x000A75F0
		protected virtual HierarchicalDataSourceView GetData(string viewPath)
		{
			IHierarchicalDataSource hierarchicalDataSource = this.ConnectToHierarchicalDataSource();
			HierarchicalDataSourceView hierarchicalView = hierarchicalDataSource.GetHierarchicalView(viewPath);
			if (hierarchicalView == null)
			{
				throw new InvalidOperationException(SR.GetString("HierarchicalDataControl_ViewNotFound", new object[]
				{
					this.ID
				}));
			}
			return hierarchicalView;
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x000A9434 File Offset: 0x000A7634
		protected virtual IHierarchicalDataSource GetDataSource()
		{
			if (!base.DesignMode && this._currentDataSourceValid && this._currentHierarchicalDataSource != null)
			{
				return this._currentHierarchicalDataSource;
			}
			IHierarchicalDataSource hierarchicalDataSource = null;
			string dataSourceID = this.DataSourceID;
			if (dataSourceID.Length != 0)
			{
				Control control = DataBoundControlHelper.FindControl(this, dataSourceID);
				if (control == null)
				{
					throw new HttpException(SR.GetString("HierarchicalDataControl_DataSourceDoesntExist", new object[]
					{
						this.ID,
						dataSourceID
					}));
				}
				hierarchicalDataSource = (control as IHierarchicalDataSource);
				if (hierarchicalDataSource == null)
				{
					throw new HttpException(SR.GetString("HierarchicalDataControl_DataSourceIDMustBeHierarchicalDataControl", new object[]
					{
						this.ID,
						dataSourceID
					}));
				}
			}
			return hierarchicalDataSource;
		}

		// Token: 0x060033F2 RID: 13298 RVA: 0x00094ADD File Offset: 0x00092CDD
		protected void MarkAsDataBound()
		{
			this.ViewState["_!DataBound"] = true;
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x000A94CD File Offset: 0x000A76CD
		protected override void OnDataPropertyChanged()
		{
			this._currentDataSourceValid = false;
			base.OnDataPropertyChanged();
		}

		// Token: 0x060033F4 RID: 13300 RVA: 0x000A94DC File Offset: 0x000A76DC
		protected virtual void OnDataSourceChanged(object sender, EventArgs e)
		{
			base.RequiresDataBinding = true;
		}

		// Token: 0x060033F5 RID: 13301 RVA: 0x000A94E8 File Offset: 0x000A76E8
		protected internal override void OnLoad(EventArgs e)
		{
			base.ConfirmInitState();
			this.ConnectToHierarchicalDataSource();
			if (this.Page != null && !this._pagePreLoadFired && this.ViewState["_!DataBound"] == null)
			{
				if (!this.Page.IsPostBack)
				{
					base.RequiresDataBinding = true;
				}
				else if (base.IsViewStateEnabled)
				{
					base.RequiresDataBinding = true;
				}
			}
			base.OnLoad(e);
		}

		// Token: 0x060033F6 RID: 13302 RVA: 0x000A9550 File Offset: 0x000A7750
		protected override void OnPagePreLoad(object sender, EventArgs e)
		{
			base.OnPagePreLoad(sender, e);
			if (this.Page != null)
			{
				if (!this.Page.IsPostBack)
				{
					base.RequiresDataBinding = true;
				}
				else if (base.IsViewStateEnabled && this.ViewState["_!DataBound"] == null)
				{
					base.RequiresDataBinding = true;
				}
			}
			this._pagePreLoadFired = true;
		}

		// Token: 0x060033F7 RID: 13303 RVA: 0x00003A85 File Offset: 0x00001C85
		protected internal virtual void PerformDataBinding()
		{
		}

		// Token: 0x060033F8 RID: 13304 RVA: 0x000A95AC File Offset: 0x000A77AC
		protected override void PerformSelect()
		{
			this.OnDataBinding(EventArgs.Empty);
			if (base.AdapterInternal != null)
			{
				HierarchicalDataBoundControlAdapter hierarchicalDataBoundControlAdapter = base.AdapterInternal as HierarchicalDataBoundControlAdapter;
				if (hierarchicalDataBoundControlAdapter != null)
				{
					hierarchicalDataBoundControlAdapter.PerformDataBinding();
				}
				else
				{
					this.PerformDataBinding();
				}
			}
			else
			{
				this.PerformDataBinding();
			}
			base.RequiresDataBinding = false;
			this.MarkAsDataBound();
			this.OnDataBound(EventArgs.Empty);
		}

		// Token: 0x060033F9 RID: 13305 RVA: 0x000A9609 File Offset: 0x000A7809
		protected override void ValidateDataSource(object dataSource)
		{
			if (dataSource == null || dataSource is IHierarchicalEnumerable || dataSource is IHierarchicalDataSource)
			{
				return;
			}
			throw new InvalidOperationException(SR.GetString("HierarchicalDataBoundControl_InvalidDataSource"));
		}

		// Token: 0x04002180 RID: 8576
		private IHierarchicalDataSource _currentHierarchicalDataSource;

		// Token: 0x04002181 RID: 8577
		private bool _currentDataSourceIsFromControl;

		// Token: 0x04002182 RID: 8578
		private bool _currentDataSourceValid;

		// Token: 0x04002183 RID: 8579
		private bool _pagePreLoadFired;

		// Token: 0x04002184 RID: 8580
		private const string DataBoundViewStateKey = "_!DataBound";
	}
}
