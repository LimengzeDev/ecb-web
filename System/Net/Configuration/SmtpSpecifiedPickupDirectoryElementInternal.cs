using System;

namespace System.Net.Configuration
{
	// Token: 0x02000347 RID: 839
	internal sealed class SmtpSpecifiedPickupDirectoryElementInternal
	{
		// Token: 0x06001E16 RID: 7702 RVA: 0x0008D2E7 File Offset: 0x0008B4E7
		internal SmtpSpecifiedPickupDirectoryElementInternal(SmtpSpecifiedPickupDirectoryElement element)
		{
			this.pickupDirectoryLocation = element.PickupDirectoryLocation;
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06001E17 RID: 7703 RVA: 0x0008D2FB File Offset: 0x0008B4FB
		internal string PickupDirectoryLocation
		{
			get
			{
				return this.pickupDirectoryLocation;
			}
		}

		// Token: 0x04001C94 RID: 7316
		private string pickupDirectoryLocation;
	}
}
