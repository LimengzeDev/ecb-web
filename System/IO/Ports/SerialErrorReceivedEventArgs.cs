using System;

namespace System.IO.Ports
{
	// Token: 0x0200040B RID: 1035
	public class SerialErrorReceivedEventArgs : EventArgs
	{
		// Token: 0x060026AF RID: 9903 RVA: 0x000B1CA9 File Offset: 0x000AFEA9
		internal SerialErrorReceivedEventArgs(SerialError eventCode)
		{
			this.errorType = eventCode;
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x060026B0 RID: 9904 RVA: 0x000B1CB8 File Offset: 0x000AFEB8
		public SerialError EventType
		{
			get
			{
				return this.errorType;
			}
		}

		// Token: 0x040020E6 RID: 8422
		private SerialError errorType;
	}
}
