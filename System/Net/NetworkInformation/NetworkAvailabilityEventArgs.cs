using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002DB RID: 731
	public class NetworkAvailabilityEventArgs : EventArgs
	{
		// Token: 0x060019CB RID: 6603 RVA: 0x0007DE8F File Offset: 0x0007C08F
		internal NetworkAvailabilityEventArgs(bool isAvailable)
		{
			this.isAvailable = isAvailable;
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x060019CC RID: 6604 RVA: 0x0007DE9E File Offset: 0x0007C09E
		public bool IsAvailable
		{
			get
			{
				return this.isAvailable;
			}
		}

		// Token: 0x04001A31 RID: 6705
		private bool isAvailable;
	}
}
