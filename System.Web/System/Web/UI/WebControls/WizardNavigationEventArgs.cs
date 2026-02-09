using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000517 RID: 1303
	public class WizardNavigationEventArgs : EventArgs
	{
		// Token: 0x0600422A RID: 16938 RVA: 0x000D8471 File Offset: 0x000D6671
		public WizardNavigationEventArgs(int currentStepIndex, int nextStepIndex)
		{
			this._currentStepIndex = currentStepIndex;
			this._nextStepIndex = nextStepIndex;
		}

		// Token: 0x1700136B RID: 4971
		// (get) Token: 0x0600422B RID: 16939 RVA: 0x000D8487 File Offset: 0x000D6687
		// (set) Token: 0x0600422C RID: 16940 RVA: 0x000D848F File Offset: 0x000D668F
		public bool Cancel
		{
			get
			{
				return this._cancel;
			}
			set
			{
				this._cancel = value;
			}
		}

		// Token: 0x1700136C RID: 4972
		// (get) Token: 0x0600422D RID: 16941 RVA: 0x000D8498 File Offset: 0x000D6698
		public int CurrentStepIndex
		{
			get
			{
				return this._currentStepIndex;
			}
		}

		// Token: 0x1700136D RID: 4973
		// (get) Token: 0x0600422E RID: 16942 RVA: 0x000D84A0 File Offset: 0x000D66A0
		public int NextStepIndex
		{
			get
			{
				return this._nextStepIndex;
			}
		}

		// Token: 0x0600422F RID: 16943 RVA: 0x000D84A8 File Offset: 0x000D66A8
		internal void SetNextStepIndex(int nextStepIndex)
		{
			this._nextStepIndex = nextStepIndex;
		}

		// Token: 0x04002554 RID: 9556
		private int _currentStepIndex;

		// Token: 0x04002555 RID: 9557
		private int _nextStepIndex;

		// Token: 0x04002556 RID: 9558
		private bool _cancel;
	}
}
