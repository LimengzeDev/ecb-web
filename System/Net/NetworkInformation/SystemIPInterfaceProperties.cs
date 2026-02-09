using System;
using System.Net.Sockets;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002F8 RID: 760
	internal class SystemIPInterfaceProperties : IPInterfaceProperties
	{
		// Token: 0x06001ABB RID: 6843 RVA: 0x00080B7C File Offset: 0x0007ED7C
		internal SystemIPInterfaceProperties(FixedInfo fixedInfo, IpAdapterAddresses ipAdapterAddresses)
		{
			this.adapterFlags = ipAdapterAddresses.flags;
			this.dnsSuffix = ipAdapterAddresses.dnsSuffix;
			this.dnsEnabled = fixedInfo.EnableDns;
			this.dynamicDnsEnabled = ((ipAdapterAddresses.flags & AdapterFlags.DnsEnabled) > (AdapterFlags)0);
			this.multicastAddresses = SystemMulticastIPAddressInformation.ToMulticastIpAddressInformationCollection(IpAdapterAddress.MarshalIpAddressInformationCollection(ipAdapterAddresses.firstMulticastAddress));
			this.dnsAddresses = IpAdapterAddress.MarshalIpAddressCollection(ipAdapterAddresses.firstDnsServerAddress);
			this.anycastAddresses = IpAdapterAddress.MarshalIpAddressInformationCollection(ipAdapterAddresses.firstAnycastAddress);
			this.unicastAddresses = SystemUnicastIPAddressInformation.MarshalUnicastIpAddressInformationCollection(ipAdapterAddresses.firstUnicastAddress);
			this.winsServersAddresses = IpAdapterAddress.MarshalIpAddressCollection(ipAdapterAddresses.firstWinsServerAddress);
			this.gatewayAddresses = SystemGatewayIPAddressInformation.ToGatewayIpAddressInformationCollection(IpAdapterAddress.MarshalIpAddressCollection(ipAdapterAddresses.firstGatewayAddress));
			this.dhcpServers = new IPAddressCollection();
			if (ipAdapterAddresses.dhcpv4Server.address != IntPtr.Zero)
			{
				this.dhcpServers.InternalAdd(ipAdapterAddresses.dhcpv4Server.MarshalIPAddress());
			}
			if (ipAdapterAddresses.dhcpv6Server.address != IntPtr.Zero)
			{
				this.dhcpServers.InternalAdd(ipAdapterAddresses.dhcpv6Server.MarshalIPAddress());
			}
			if ((this.adapterFlags & AdapterFlags.IPv4Enabled) != (AdapterFlags)0)
			{
				this.ipv4Properties = new SystemIPv4InterfaceProperties(fixedInfo, ipAdapterAddresses);
			}
			if ((this.adapterFlags & AdapterFlags.IPv6Enabled) != (AdapterFlags)0)
			{
				this.ipv6Properties = new SystemIPv6InterfaceProperties(ipAdapterAddresses.ipv6Index, ipAdapterAddresses.mtu, ipAdapterAddresses.zoneIndices);
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001ABC RID: 6844 RVA: 0x00080CE2 File Offset: 0x0007EEE2
		public override bool IsDnsEnabled
		{
			get
			{
				return this.dnsEnabled;
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001ABD RID: 6845 RVA: 0x00080CEA File Offset: 0x0007EEEA
		public override bool IsDynamicDnsEnabled
		{
			get
			{
				return this.dynamicDnsEnabled;
			}
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x00080CF2 File Offset: 0x0007EEF2
		public override IPv4InterfaceProperties GetIPv4Properties()
		{
			if ((this.adapterFlags & AdapterFlags.IPv4Enabled) == (AdapterFlags)0)
			{
				throw new NetworkInformationException(SocketError.ProtocolNotSupported);
			}
			return this.ipv4Properties;
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x00080D13 File Offset: 0x0007EF13
		public override IPv6InterfaceProperties GetIPv6Properties()
		{
			if ((this.adapterFlags & AdapterFlags.IPv6Enabled) == (AdapterFlags)0)
			{
				throw new NetworkInformationException(SocketError.ProtocolNotSupported);
			}
			return this.ipv6Properties;
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001AC0 RID: 6848 RVA: 0x00080D34 File Offset: 0x0007EF34
		public override string DnsSuffix
		{
			get
			{
				return this.dnsSuffix;
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001AC1 RID: 6849 RVA: 0x00080D3C File Offset: 0x0007EF3C
		public override IPAddressInformationCollection AnycastAddresses
		{
			get
			{
				return this.anycastAddresses;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001AC2 RID: 6850 RVA: 0x00080D44 File Offset: 0x0007EF44
		public override UnicastIPAddressInformationCollection UnicastAddresses
		{
			get
			{
				return this.unicastAddresses;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06001AC3 RID: 6851 RVA: 0x00080D4C File Offset: 0x0007EF4C
		public override MulticastIPAddressInformationCollection MulticastAddresses
		{
			get
			{
				return this.multicastAddresses;
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06001AC4 RID: 6852 RVA: 0x00080D54 File Offset: 0x0007EF54
		public override IPAddressCollection DnsAddresses
		{
			get
			{
				return this.dnsAddresses;
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06001AC5 RID: 6853 RVA: 0x00080D5C File Offset: 0x0007EF5C
		public override GatewayIPAddressInformationCollection GatewayAddresses
		{
			get
			{
				return this.gatewayAddresses;
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06001AC6 RID: 6854 RVA: 0x00080D64 File Offset: 0x0007EF64
		public override IPAddressCollection DhcpServerAddresses
		{
			get
			{
				return this.dhcpServers;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001AC7 RID: 6855 RVA: 0x00080D6C File Offset: 0x0007EF6C
		public override IPAddressCollection WinsServersAddresses
		{
			get
			{
				return this.winsServersAddresses;
			}
		}

		// Token: 0x04001A99 RID: 6809
		private bool dnsEnabled;

		// Token: 0x04001A9A RID: 6810
		private bool dynamicDnsEnabled;

		// Token: 0x04001A9B RID: 6811
		private IPAddressCollection dnsAddresses;

		// Token: 0x04001A9C RID: 6812
		private UnicastIPAddressInformationCollection unicastAddresses;

		// Token: 0x04001A9D RID: 6813
		private MulticastIPAddressInformationCollection multicastAddresses;

		// Token: 0x04001A9E RID: 6814
		private IPAddressInformationCollection anycastAddresses;

		// Token: 0x04001A9F RID: 6815
		private AdapterFlags adapterFlags;

		// Token: 0x04001AA0 RID: 6816
		private string dnsSuffix;

		// Token: 0x04001AA1 RID: 6817
		private SystemIPv4InterfaceProperties ipv4Properties;

		// Token: 0x04001AA2 RID: 6818
		private SystemIPv6InterfaceProperties ipv6Properties;

		// Token: 0x04001AA3 RID: 6819
		private IPAddressCollection winsServersAddresses;

		// Token: 0x04001AA4 RID: 6820
		private GatewayIPAddressInformationCollection gatewayAddresses;

		// Token: 0x04001AA5 RID: 6821
		private IPAddressCollection dhcpServers;
	}
}
