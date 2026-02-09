using System;

namespace System.Web.UI
{
	// Token: 0x020002DD RID: 733
	public abstract class PageStatePersister
	{
		// Token: 0x0600222B RID: 8747 RVA: 0x0006FDB6 File Offset: 0x0006DFB6
		protected PageStatePersister(Page page)
		{
			if (page == null)
			{
				throw new ArgumentNullException("page", SR.GetString("PageStatePersister_PageCannotBeNull"));
			}
			this._page = page;
		}

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x0600222C RID: 8748 RVA: 0x0006FDDD File Offset: 0x0006DFDD
		// (set) Token: 0x0600222D RID: 8749 RVA: 0x0006FDE5 File Offset: 0x0006DFE5
		public object ControlState
		{
			get
			{
				return this._controlState;
			}
			set
			{
				this._controlState = value;
			}
		}

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x0600222E RID: 8750 RVA: 0x0006FDEE File Offset: 0x0006DFEE
		protected IStateFormatter StateFormatter
		{
			get
			{
				return this.StateFormatter2;
			}
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x0600222F RID: 8751 RVA: 0x0006FDF6 File Offset: 0x0006DFF6
		internal IStateFormatter2 StateFormatter2
		{
			get
			{
				if (this._stateFormatter == null)
				{
					this._stateFormatter = this.Page.CreateStateFormatter();
				}
				return this._stateFormatter;
			}
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06002230 RID: 8752 RVA: 0x0006FE17 File Offset: 0x0006E017
		// (set) Token: 0x06002231 RID: 8753 RVA: 0x0006FE1F File Offset: 0x0006E01F
		protected Page Page
		{
			get
			{
				return this._page;
			}
			set
			{
				this._page = value;
			}
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06002232 RID: 8754 RVA: 0x0006FE28 File Offset: 0x0006E028
		// (set) Token: 0x06002233 RID: 8755 RVA: 0x0006FE30 File Offset: 0x0006E030
		public object ViewState
		{
			get
			{
				return this._viewState;
			}
			set
			{
				this._viewState = value;
			}
		}

		// Token: 0x06002234 RID: 8756
		public abstract void Load();

		// Token: 0x06002235 RID: 8757
		public abstract void Save();

		// Token: 0x04001C29 RID: 7209
		private Page _page;

		// Token: 0x04001C2A RID: 7210
		private object _viewState;

		// Token: 0x04001C2B RID: 7211
		private object _controlState;

		// Token: 0x04001C2C RID: 7212
		private IStateFormatter2 _stateFormatter;
	}
}
