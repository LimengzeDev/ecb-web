using System;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004BA RID: 1210
	internal class GetRefreshStateEvent : GetBoolValueEvent
	{
		// Token: 0x06005130 RID: 20784 RVA: 0x001502CA File Offset: 0x0014E4CA
		public GetRefreshStateEvent(Com2ShouldRefreshTypes item, bool defValue) : base(defValue)
		{
			this.item = item;
		}

		// Token: 0x04003453 RID: 13395
		private Com2ShouldRefreshTypes item;
	}
}
