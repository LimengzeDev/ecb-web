using System;

namespace com.igetui.api.openservice.payload
{
	// Token: 0x0200003D RID: 61
	public class SimpleAlertMsg : AlertMsg
	{
		// Token: 0x060004F1 RID: 1265 RVA: 0x0000BF2B File Offset: 0x0000A12B
		public SimpleAlertMsg(string alertMsg)
		{
			this.alertMsg = alertMsg;
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0000209A File Offset: 0x0000029A
		public SimpleAlertMsg()
		{
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0000BF3A File Offset: 0x0000A13A
		public object getAlertMsg()
		{
			return this.alertMsg;
		}

		// Token: 0x040002D8 RID: 728
		private string alertMsg;
	}
}
