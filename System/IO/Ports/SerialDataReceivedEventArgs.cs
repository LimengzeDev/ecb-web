using System;

namespace System.IO.Ports
{
	// Token: 0x02000412 RID: 1042
	public class SerialDataReceivedEventArgs : EventArgs
	{
		// Token: 0x0600270E RID: 9998 RVA: 0x000B37E0 File Offset: 0x000B19E0
		internal SerialDataReceivedEventArgs(SerialData eventCode)
		{
			this.receiveType = eventCode;
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x0600270F RID: 9999 RVA: 0x000B37EF File Offset: 0x000B19EF
		public SerialData EventType
		{
			get
			{
				return this.receiveType;
			}
		}

		// Token: 0x04002122 RID: 8482
		internal SerialData receiveType;
	}
}
