using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000300 RID: 768
	internal class SystemNetworkInterface : NetworkInterface
	{
		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06001B22 RID: 6946 RVA: 0x0008146E File Offset: 0x0007F66E
		internal static int InternalLoopbackInterfaceIndex
		{
			get
			{
				return SystemNetworkInterface.GetBestInterfaceForAddress(IPAddress.Loopback);
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06001B23 RID: 6947 RVA: 0x0008147A File Offset: 0x0007F67A
		internal static int InternalIPv6LoopbackInterfaceIndex
		{
			get
			{
				return SystemNetworkInterface.GetBestInterfaceForAddress(IPAddress.IPv6Loopback);
			}
		}

		// Token: 0x06001B24 RID: 6948 RVA: 0x00081488 File Offset: 0x0007F688
		private static int GetBestInterfaceForAddress(IPAddress addr)
		{
			SocketAddress socketAddress = new SocketAddress(addr);
			int result;
			int bestInterfaceEx = (int)UnsafeNetInfoNativeMethods.GetBestInterfaceEx(socketAddress.m_Buffer, out result);
			if (bestInterfaceEx != 0)
			{
				throw new NetworkInformationException(bestInterfaceEx);
			}
			return result;
		}

		// Token: 0x06001B25 RID: 6949 RVA: 0x000814B8 File Offset: 0x0007F6B8
		internal static bool InternalGetIsNetworkAvailable()
		{
			try
			{
				NetworkInterface[] networkInterfaces = SystemNetworkInterface.GetNetworkInterfaces();
				foreach (NetworkInterface networkInterface in networkInterfaces)
				{
					if (networkInterface.OperationalStatus == OperationalStatus.Up && networkInterface.NetworkInterfaceType != NetworkInterfaceType.Tunnel && networkInterface.NetworkInterfaceType != NetworkInterfaceType.Loopback)
					{
						return true;
					}
				}
			}
			catch (NetworkInformationException e)
			{
				if (Logging.On)
				{
					Logging.Exception(Logging.Web, "SystemNetworkInterface", "InternalGetIsNetworkAvailable", e);
				}
			}
			return false;
		}

		// Token: 0x06001B26 RID: 6950 RVA: 0x0008153C File Offset: 0x0007F73C
		internal static NetworkInterface[] GetNetworkInterfaces()
		{
			AddressFamily family = AddressFamily.Unspecified;
			uint cb = 0U;
			SafeLocalFree safeLocalFree = null;
			FixedInfo fixedInfo = SystemIPGlobalProperties.GetFixedInfo();
			List<SystemNetworkInterface> list = new List<SystemNetworkInterface>();
			GetAdaptersAddressesFlags flags = GetAdaptersAddressesFlags.IncludeWins | GetAdaptersAddressesFlags.IncludeGateways;
			uint adaptersAddresses = UnsafeNetInfoNativeMethods.GetAdaptersAddresses(family, (uint)flags, IntPtr.Zero, SafeLocalFree.Zero, ref cb);
			while (adaptersAddresses == 111U)
			{
				try
				{
					safeLocalFree = SafeLocalFree.LocalAlloc((int)cb);
					adaptersAddresses = UnsafeNetInfoNativeMethods.GetAdaptersAddresses(family, (uint)flags, IntPtr.Zero, safeLocalFree, ref cb);
					if (adaptersAddresses == 0U)
					{
						IntPtr intPtr = safeLocalFree.DangerousGetHandle();
						while (intPtr != IntPtr.Zero)
						{
							IpAdapterAddresses ipAdapterAddresses = (IpAdapterAddresses)Marshal.PtrToStructure(intPtr, typeof(IpAdapterAddresses));
							list.Add(new SystemNetworkInterface(fixedInfo, ipAdapterAddresses));
							intPtr = ipAdapterAddresses.next;
						}
					}
				}
				finally
				{
					if (safeLocalFree != null)
					{
						safeLocalFree.Close();
					}
					safeLocalFree = null;
				}
			}
			if (adaptersAddresses == 232U || adaptersAddresses == 87U)
			{
				return new SystemNetworkInterface[0];
			}
			if (adaptersAddresses != 0U)
			{
				throw new NetworkInformationException((int)adaptersAddresses);
			}
			return list.ToArray();
		}

		// Token: 0x06001B27 RID: 6951 RVA: 0x00081630 File Offset: 0x0007F830
		internal SystemNetworkInterface(FixedInfo fixedInfo, IpAdapterAddresses ipAdapterAddresses)
		{
			this.id = ipAdapterAddresses.AdapterName;
			this.name = ipAdapterAddresses.friendlyName;
			this.description = ipAdapterAddresses.description;
			this.index = ipAdapterAddresses.index;
			this.physicalAddress = ipAdapterAddresses.address;
			this.addressLength = ipAdapterAddresses.addressLength;
			this.type = ipAdapterAddresses.type;
			this.operStatus = ipAdapterAddresses.operStatus;
			this.speed = (long)ipAdapterAddresses.receiveLinkSpeed;
			this.ipv6Index = ipAdapterAddresses.ipv6Index;
			this.adapterFlags = ipAdapterAddresses.flags;
			this.interfaceProperties = new SystemIPInterfaceProperties(fixedInfo, ipAdapterAddresses);
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06001B28 RID: 6952 RVA: 0x000816D4 File Offset: 0x0007F8D4
		public override string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06001B29 RID: 6953 RVA: 0x000816DC File Offset: 0x0007F8DC
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06001B2A RID: 6954 RVA: 0x000816E4 File Offset: 0x0007F8E4
		public override string Description
		{
			get
			{
				return this.description;
			}
		}

		// Token: 0x06001B2B RID: 6955 RVA: 0x000816EC File Offset: 0x0007F8EC
		public override PhysicalAddress GetPhysicalAddress()
		{
			byte[] array = new byte[this.addressLength];
			Array.Copy(this.physicalAddress, array, (long)((ulong)this.addressLength));
			return new PhysicalAddress(array);
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06001B2C RID: 6956 RVA: 0x0008171E File Offset: 0x0007F91E
		public override NetworkInterfaceType NetworkInterfaceType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x06001B2D RID: 6957 RVA: 0x00081726 File Offset: 0x0007F926
		public override IPInterfaceProperties GetIPProperties()
		{
			return this.interfaceProperties;
		}

		// Token: 0x06001B2E RID: 6958 RVA: 0x0008172E File Offset: 0x0007F92E
		public override IPv4InterfaceStatistics GetIPv4Statistics()
		{
			return new SystemIPv4InterfaceStatistics((long)((ulong)this.index));
		}

		// Token: 0x06001B2F RID: 6959 RVA: 0x0008173C File Offset: 0x0007F93C
		public override IPInterfaceStatistics GetIPStatistics()
		{
			return new SystemIPInterfaceStatistics((long)((ulong)this.index));
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x0008174A File Offset: 0x0007F94A
		public override bool Supports(NetworkInterfaceComponent networkInterfaceComponent)
		{
			return (networkInterfaceComponent == NetworkInterfaceComponent.IPv6 && (this.adapterFlags & AdapterFlags.IPv6Enabled) != (AdapterFlags)0) || (networkInterfaceComponent == NetworkInterfaceComponent.IPv4 && (this.adapterFlags & AdapterFlags.IPv4Enabled) != (AdapterFlags)0);
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06001B31 RID: 6961 RVA: 0x00081774 File Offset: 0x0007F974
		public override OperationalStatus OperationalStatus
		{
			get
			{
				return this.operStatus;
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06001B32 RID: 6962 RVA: 0x0008177C File Offset: 0x0007F97C
		public override long Speed
		{
			get
			{
				return this.speed;
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06001B33 RID: 6963 RVA: 0x00081784 File Offset: 0x0007F984
		public override bool IsReceiveOnly
		{
			get
			{
				return (this.adapterFlags & AdapterFlags.ReceiveOnly) > (AdapterFlags)0;
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06001B34 RID: 6964 RVA: 0x00081791 File Offset: 0x0007F991
		public override bool SupportsMulticast
		{
			get
			{
				return (this.adapterFlags & AdapterFlags.NoMulticast) == (AdapterFlags)0;
			}
		}

		// Token: 0x04001ABD RID: 6845
		private string name;

		// Token: 0x04001ABE RID: 6846
		private string id;

		// Token: 0x04001ABF RID: 6847
		private string description;

		// Token: 0x04001AC0 RID: 6848
		private byte[] physicalAddress;

		// Token: 0x04001AC1 RID: 6849
		private uint addressLength;

		// Token: 0x04001AC2 RID: 6850
		private NetworkInterfaceType type;

		// Token: 0x04001AC3 RID: 6851
		private OperationalStatus operStatus;

		// Token: 0x04001AC4 RID: 6852
		private long speed;

		// Token: 0x04001AC5 RID: 6853
		private uint index;

		// Token: 0x04001AC6 RID: 6854
		private uint ipv6Index;

		// Token: 0x04001AC7 RID: 6855
		private AdapterFlags adapterFlags;

		// Token: 0x04001AC8 RID: 6856
		private SystemIPInterfaceProperties interfaceProperties;
	}
}
