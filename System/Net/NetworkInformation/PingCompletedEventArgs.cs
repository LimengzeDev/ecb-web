using System;
using System.ComponentModel;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002E9 RID: 745
	public class PingCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001A0F RID: 6671 RVA: 0x0007E774 File Offset: 0x0007C974
		internal PingCompletedEventArgs(PingReply reply, Exception error, bool cancelled, object userToken) : base(error, cancelled, userToken)
		{
			this.reply = reply;
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06001A10 RID: 6672 RVA: 0x0007E787 File Offset: 0x0007C987
		public PingReply Reply
		{
			get
			{
				return this.reply;
			}
		}

		// Token: 0x04001A51 RID: 6737
		private PingReply reply;
	}
}
