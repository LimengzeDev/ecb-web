using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000478 RID: 1144
	internal sealed class MethodParameterValue : IStateManager
	{
		// Token: 0x06003887 RID: 14471 RVA: 0x000B7F33 File Offset: 0x000B6133
		internal void SetOwner(MethodParametersDictionary owner)
		{
			this._owner = owner;
		}

		// Token: 0x06003888 RID: 14472 RVA: 0x000B7F3C File Offset: 0x000B613C
		private void OnParameterChanged()
		{
			if (this._owner != null)
			{
				this._owner.CallOnParametersChanged();
			}
		}

		// Token: 0x06003889 RID: 14473 RVA: 0x000B7F54 File Offset: 0x000B6154
		internal void UpdateValue(object newValue)
		{
			object obj = this.ViewState[MethodParameterValue.s_valueViewStateKey];
			this.ViewState[MethodParameterValue.s_valueViewStateKey] = newValue;
			if ((newValue == null && obj != null) || (newValue != null && !newValue.Equals(obj)))
			{
				this.OnParameterChanged();
			}
		}

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x0600388A RID: 14474 RVA: 0x000B7F9B File Offset: 0x000B619B
		private bool IsTrackingViewState
		{
			get
			{
				return this._tracking;
			}
		}

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x0600388B RID: 14475 RVA: 0x000B7FA3 File Offset: 0x000B61A3
		private StateBag ViewState
		{
			get
			{
				if (this._viewState == null)
				{
					this._viewState = new StateBag();
					if (this._tracking)
					{
						this._viewState.TrackViewState();
					}
				}
				return this._viewState;
			}
		}

		// Token: 0x0600388C RID: 14476 RVA: 0x000B7FD1 File Offset: 0x000B61D1
		private void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				this.ViewState.LoadViewState(savedState);
			}
		}

		// Token: 0x0600388D RID: 14477 RVA: 0x000B7FE2 File Offset: 0x000B61E2
		private object SaveViewState()
		{
			if (this._viewState == null)
			{
				return null;
			}
			return this._viewState.SaveViewState();
		}

		// Token: 0x0600388E RID: 14478 RVA: 0x000B7FF9 File Offset: 0x000B61F9
		private void TrackViewState()
		{
			this._tracking = true;
			if (this._viewState != null)
			{
				this._viewState.TrackViewState();
			}
		}

		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x0600388F RID: 14479 RVA: 0x000B8015 File Offset: 0x000B6215
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		// Token: 0x06003890 RID: 14480 RVA: 0x000B801D File Offset: 0x000B621D
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		// Token: 0x06003891 RID: 14481 RVA: 0x000B8026 File Offset: 0x000B6226
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x06003892 RID: 14482 RVA: 0x000B802E File Offset: 0x000B622E
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x04002287 RID: 8839
		private MethodParametersDictionary _owner;

		// Token: 0x04002288 RID: 8840
		private bool _tracking;

		// Token: 0x04002289 RID: 8841
		private StateBag _viewState;

		// Token: 0x0400228A RID: 8842
		private static readonly string s_valueViewStateKey = "ParameterValue";
	}
}
