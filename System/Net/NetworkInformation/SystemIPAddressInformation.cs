using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002F5 RID: 757
	internal class SystemIPAddressInformation : IPAddressInformation
	{
		// Token: 0x06001A95 RID: 6805 RVA: 0x000800B3 File Offset: 0x0007E2B3
		internal SystemIPAddressInformation(IPAddress address, AdapterAddressFlags flags)
		{
			this.address = address;
			this.transient = ((flags & AdapterAddressFlags.Transient) > (AdapterAddressFlags)0);
			this.dnsEligible = ((flags & AdapterAddressFlags.DnsEligible) > (AdapterAddressFlags)0);
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06001A96 RID: 6806 RVA: 0x000800E1 File Offset: 0x0007E2E1
		public override IPAddress Address
		{
			get
			{
				return this.address;
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06001A97 RID: 6807 RVA: 0x000800E9 File Offset: 0x0007E2E9
		public override bool IsTransient
		{
			get
			{
				return this.transient;
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06001A98 RID: 6808 RVA: 0x000800F1 File Offset: 0x0007E2F1
		public override bool IsDnsEligible
		{
			get
			{
				return this.dnsEligible;
			}
		}

		// Token: 0x04001A90 RID: 6800
		private IPAddress address;

		// Token: 0x04001A91 RID: 6801
		internal bool transient;

		// Token: 0x04001A92 RID: 6802
		internal bool dnsEligible = true;
	}
}
