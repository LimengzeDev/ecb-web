using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200039D RID: 925
	public abstract class CompositeDataBoundControl : DataBoundControl, INamingContainer
	{
		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06002C3F RID: 11327 RVA: 0x0009056F File Offset: 0x0008E76F
		protected override bool IsUsingModelBinders
		{
			get
			{
				return !string.IsNullOrEmpty(this.SelectMethod) || !string.IsNullOrEmpty(this.UpdateMethod) || !string.IsNullOrEmpty(this.DeleteMethod) || !string.IsNullOrEmpty(this.InsertMethod);
			}
		}

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06002C40 RID: 11328 RVA: 0x000905A8 File Offset: 0x0008E7A8
		// (set) Token: 0x06002C41 RID: 11329 RVA: 0x000905B9 File Offset: 0x0008E7B9
		protected internal string UpdateMethod
		{
			get
			{
				return this._updateMethod ?? string.Empty;
			}
			set
			{
				if (!string.Equals(this._updateMethod, value, StringComparison.OrdinalIgnoreCase))
				{
					this._updateMethod = value;
					this.OnDataPropertyChanged();
				}
			}
		}

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x06002C42 RID: 11330 RVA: 0x000905D7 File Offset: 0x0008E7D7
		// (set) Token: 0x06002C43 RID: 11331 RVA: 0x000905E8 File Offset: 0x0008E7E8
		protected internal string DeleteMethod
		{
			get
			{
				return this._deleteMethod ?? string.Empty;
			}
			set
			{
				if (!string.Equals(this._deleteMethod, value, StringComparison.OrdinalIgnoreCase))
				{
					this._deleteMethod = value;
					this.OnDataPropertyChanged();
				}
			}
		}

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x06002C44 RID: 11332 RVA: 0x00090606 File Offset: 0x0008E806
		// (set) Token: 0x06002C45 RID: 11333 RVA: 0x00090617 File Offset: 0x0008E817
		protected internal string InsertMethod
		{
			get
			{
				return this._insertMethod ?? string.Empty;
			}
			set
			{
				if (!string.Equals(this._insertMethod, value, StringComparison.OrdinalIgnoreCase))
				{
					this._insertMethod = value;
					this.OnDataPropertyChanged();
				}
			}
		}

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x06002C46 RID: 11334 RVA: 0x0008550A File Offset: 0x0008370A
		public override ControlCollection Controls
		{
			get
			{
				this.EnsureChildControls();
				return base.Controls;
			}
		}

		// Token: 0x06002C47 RID: 11335 RVA: 0x00090638 File Offset: 0x0008E838
		protected internal override void CreateChildControls()
		{
			this.Controls.Clear();
			object obj = this.ViewState["_!ItemCount"];
			if (obj == null && base.RequiresDataBinding)
			{
				this.EnsureDataBound();
			}
			if (obj != null && (int)obj != -1)
			{
				DummyDataSource dataSource = new DummyDataSource((int)obj);
				this.CreateChildControls(dataSource, false);
				base.ClearChildViewState();
			}
		}

		// Token: 0x06002C48 RID: 11336
		protected abstract int CreateChildControls(IEnumerable dataSource, bool dataBinding);

		// Token: 0x06002C49 RID: 11337 RVA: 0x0009069C File Offset: 0x0008E89C
		protected internal override void PerformDataBinding(IEnumerable data)
		{
			base.PerformDataBinding(data);
			this.Controls.Clear();
			base.ClearChildViewState();
			this.TrackViewState();
			int num = this.CreateChildControls(data, true);
			base.ChildControlsCreated = true;
			this.ViewState["_!ItemCount"] = num;
		}

		// Token: 0x04001F28 RID: 7976
		internal const string ItemCountViewStateKey = "_!ItemCount";

		// Token: 0x04001F29 RID: 7977
		private string _updateMethod;

		// Token: 0x04001F2A RID: 7978
		private string _insertMethod;

		// Token: 0x04001F2B RID: 7979
		private string _deleteMethod;
	}
}
