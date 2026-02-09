using System;

namespace System.Web.UI
{
	// Token: 0x020002B5 RID: 693
	public interface IStateManager
	{
		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06001FC5 RID: 8133
		bool IsTrackingViewState { get; }

		// Token: 0x06001FC6 RID: 8134
		void LoadViewState(object state);

		// Token: 0x06001FC7 RID: 8135
		object SaveViewState();

		// Token: 0x06001FC8 RID: 8136
		void TrackViewState();
	}
}
