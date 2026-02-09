using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002AF RID: 687
	internal class SystemGatewayIPAddressInformation : GatewayIPAddressInformation
	{
		// Token: 0x0600198D RID: 6541 RVA: 0x0007DC01 File Offset: 0x0007BE01
		private SystemGatewayIPAddressInformation(IPAddress address)
		{
			this.address = address;
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x0600198E RID: 6542 RVA: 0x0007DC10 File Offset: 0x0007BE10
		public override IPAddress Address
		{
			get
			{
				return this.address;
			}
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x0007DC18 File Offset: 0x0007BE18
		internal static GatewayIPAddressInformationCollection ToGatewayIpAddressInformationCollection(IPAddressCollection addresses)
		{
			GatewayIPAddressInformationCollection gatewayIPAddressInformationCollection = new GatewayIPAddressInformationCollection();
			foreach (IPAddress ipaddress in addresses)
			{
				gatewayIPAddressInformationCollection.InternalAdd(new SystemGatewayIPAddressInformation(ipaddress));
			}
			return gatewayIPAddressInformationCollection;
		}

		// Token: 0x040018F2 RID: 6386
		private IPAddress address;
	}
}
