using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002FC RID: 764
	internal class SystemMulticastIPAddressInformation : MulticastIPAddressInformation
	{
		// Token: 0x06001AFB RID: 6907 RVA: 0x0008106D File Offset: 0x0007F26D
		private SystemMulticastIPAddressInformation()
		{
		}

		// Token: 0x06001AFC RID: 6908 RVA: 0x00081075 File Offset: 0x0007F275
		public SystemMulticastIPAddressInformation(SystemIPAddressInformation addressInfo)
		{
			this.innerInfo = addressInfo;
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06001AFD RID: 6909 RVA: 0x00081084 File Offset: 0x0007F284
		public override IPAddress Address
		{
			get
			{
				return this.innerInfo.Address;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06001AFE RID: 6910 RVA: 0x00081091 File Offset: 0x0007F291
		public override bool IsTransient
		{
			get
			{
				return this.innerInfo.IsTransient;
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001AFF RID: 6911 RVA: 0x0008109E File Offset: 0x0007F29E
		public override bool IsDnsEligible
		{
			get
			{
				return this.innerInfo.IsDnsEligible;
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001B00 RID: 6912 RVA: 0x000810AB File Offset: 0x0007F2AB
		public override PrefixOrigin PrefixOrigin
		{
			get
			{
				return PrefixOrigin.Other;
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001B01 RID: 6913 RVA: 0x000810AE File Offset: 0x0007F2AE
		public override SuffixOrigin SuffixOrigin
		{
			get
			{
				return SuffixOrigin.Other;
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06001B02 RID: 6914 RVA: 0x000810B1 File Offset: 0x0007F2B1
		public override DuplicateAddressDetectionState DuplicateAddressDetectionState
		{
			get
			{
				return DuplicateAddressDetectionState.Invalid;
			}
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001B03 RID: 6915 RVA: 0x000810B4 File Offset: 0x0007F2B4
		public override long AddressValidLifetime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06001B04 RID: 6916 RVA: 0x000810B8 File Offset: 0x0007F2B8
		public override long AddressPreferredLifetime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06001B05 RID: 6917 RVA: 0x000810BC File Offset: 0x0007F2BC
		public override long DhcpLeaseLifetime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x06001B06 RID: 6918 RVA: 0x000810C0 File Offset: 0x0007F2C0
		internal static MulticastIPAddressInformationCollection ToMulticastIpAddressInformationCollection(IPAddressInformationCollection addresses)
		{
			MulticastIPAddressInformationCollection multicastIPAddressInformationCollection = new MulticastIPAddressInformationCollection();
			foreach (IPAddressInformation ipaddressInformation in addresses)
			{
				multicastIPAddressInformationCollection.InternalAdd(new SystemMulticastIPAddressInformation((SystemIPAddressInformation)ipaddressInformation));
			}
			return multicastIPAddressInformationCollection;
		}

		// Token: 0x04001AA9 RID: 6825
		private SystemIPAddressInformation innerInfo;
	}
}
