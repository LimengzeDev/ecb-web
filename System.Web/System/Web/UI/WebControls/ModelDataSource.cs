using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000479 RID: 1145
	public class ModelDataSource : IDataSource, IStateManager
	{
		// Token: 0x06003895 RID: 14485 RVA: 0x000B8042 File Offset: 0x000B6242
		public ModelDataSource(Control dataControl)
		{
			if (dataControl == null)
			{
				throw new ArgumentNullException("dataControl");
			}
			this.DataControl = dataControl;
		}

		// Token: 0x06003896 RID: 14486 RVA: 0x000B805F File Offset: 0x000B625F
		public void UpdateProperties(string modelTypeName, string selectMethod)
		{
			this.UpdateProperties(modelTypeName, selectMethod, string.Empty, string.Empty, string.Empty, string.Empty);
		}

		// Token: 0x06003897 RID: 14487 RVA: 0x000B807D File Offset: 0x000B627D
		public void UpdateProperties(string modelTypeName, string selectMethod, string updateMethod, string insertMethod, string deleteMethod, string dataKeyName)
		{
			this.View.UpdateProperties(modelTypeName, selectMethod, updateMethod, insertMethod, deleteMethod, dataKeyName);
		}

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x06003898 RID: 14488 RVA: 0x000B8093 File Offset: 0x000B6293
		// (set) Token: 0x06003899 RID: 14489 RVA: 0x000B809B File Offset: 0x000B629B
		public Control DataControl { get; private set; }

		// Token: 0x140000BD RID: 189
		// (add) Token: 0x0600389A RID: 14490 RVA: 0x000B80A4 File Offset: 0x000B62A4
		// (remove) Token: 0x0600389B RID: 14491 RVA: 0x000B80B2 File Offset: 0x000B62B2
		public event CallingDataMethodsEventHandler CallingDataMethods
		{
			add
			{
				this.View.CallingDataMethods += value;
			}
			remove
			{
				this.View.CallingDataMethods -= value;
			}
		}

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x0600389C RID: 14492 RVA: 0x000B80C0 File Offset: 0x000B62C0
		public virtual ModelDataSourceView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new ModelDataSourceView(this);
				}
				return this._view;
			}
		}

		// Token: 0x0600389D RID: 14493 RVA: 0x000B80DC File Offset: 0x000B62DC
		protected virtual bool IsTrackingViewState()
		{
			return ((IStateManager)this.View).IsTrackingViewState;
		}

		// Token: 0x0600389E RID: 14494 RVA: 0x000B80E9 File Offset: 0x000B62E9
		protected virtual void LoadViewState(object savedState)
		{
			((IStateManager)this.View).LoadViewState(savedState);
		}

		// Token: 0x0600389F RID: 14495 RVA: 0x000B80F7 File Offset: 0x000B62F7
		protected virtual object SaveViewState()
		{
			return ((IStateManager)this.View).SaveViewState();
		}

		// Token: 0x060038A0 RID: 14496 RVA: 0x000B8104 File Offset: 0x000B6304
		protected virtual void TrackViewState()
		{
			((IStateManager)this.View).TrackViewState();
		}

		// Token: 0x060038A1 RID: 14497 RVA: 0x000B8111 File Offset: 0x000B6311
		private DataSourceView GetView(string viewName)
		{
			return this.View;
		}

		// Token: 0x060038A2 RID: 14498 RVA: 0x000B8119 File Offset: 0x000B6319
		private ICollection GetViewNames()
		{
			if (this._viewNames == null)
			{
				this._viewNames = new string[]
				{
					"DefaultView"
				};
			}
			return this._viewNames;
		}

		// Token: 0x140000BE RID: 190
		// (add) Token: 0x060038A3 RID: 14499 RVA: 0x000B813D File Offset: 0x000B633D
		// (remove) Token: 0x060038A4 RID: 14500 RVA: 0x000B8156 File Offset: 0x000B6356
		event EventHandler DataSourceChanged;

		// Token: 0x060038A5 RID: 14501 RVA: 0x000B816F File Offset: 0x000B636F
		DataSourceView IDataSource.GetView(string viewName)
		{
			return this.GetView(viewName);
		}

		// Token: 0x060038A6 RID: 14502 RVA: 0x000B8178 File Offset: 0x000B6378
		ICollection IDataSource.GetViewNames()
		{
			return this.GetViewNames();
		}

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x060038A7 RID: 14503 RVA: 0x000B8180 File Offset: 0x000B6380
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState();
			}
		}

		// Token: 0x060038A8 RID: 14504 RVA: 0x000B8188 File Offset: 0x000B6388
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x000B8191 File Offset: 0x000B6391
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x000B8199 File Offset: 0x000B6399
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x0400228B RID: 8843
		internal const string DefaultViewName = "DefaultView";

		// Token: 0x0400228C RID: 8844
		private ModelDataSourceView _view;

		// Token: 0x0400228D RID: 8845
		private ICollection _viewNames;

		// Token: 0x0400228E RID: 8846
		private EventHandler DataSourceChanged;
	}
}
