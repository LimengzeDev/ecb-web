using System;

namespace System.IO.Ports
{
	// Token: 0x0200040E RID: 1038
	public class SerialPinChangedEventArgs : EventArgs
	{
		// Token: 0x060026B5 RID: 9909 RVA: 0x000B1CC0 File Offset: 0x000AFEC0
		internal SerialPinChangedEventArgs(SerialPinChange eventCode)
		{
			this.pinChanged = eventCode;
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x060026B6 RID: 9910 RVA: 0x000B1CCF File Offset: 0x000AFECF
		public SerialPinChange EventType
		{
			get
			{
				return this.pinChanged;
			}
		}

		// Token: 0x040020ED RID: 8429
		private SerialPinChange pinChanged;
	}
}
