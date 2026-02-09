using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002BC RID: 700
	internal struct IpAdapterAddress
	{
		// Token: 0x060019AC RID: 6572 RVA: 0x0007DD80 File Offset: 0x0007BF80
		internal static IPAddressCollection MarshalIpAddressCollection(IntPtr ptr)
		{
			IPAddressCollection ipaddressCollection = new IPAddressCollection();
			while (ptr != IntPtr.Zero)
			{
				IpAdapterAddress ipAdapterAddress = (IpAdapterAddress)Marshal.PtrToStructure(ptr, typeof(IpAdapterAddress));
				IPAddress ipaddress = ipAdapterAddress.address.MarshalIPAddress();
				ipaddressCollection.InternalAdd(ipaddress);
				ptr = ipAdapterAddress.next;
			}
			return ipaddressCollection;
		}

		// Token: 0x060019AD RID: 6573 RVA: 0x0007DDD8 File Offset: 0x0007BFD8
		internal static IPAddressInformationCollection MarshalIpAddressInformationCollection(IntPtr ptr)
		{
			IPAddressInformationCollection ipaddressInformationCollection = new IPAddressInformationCollection();
			while (ptr != IntPtr.Zero)
			{
				IpAdapterAddress ipAdapterAddress = (IpAdapterAddress)Marshal.PtrToStructure(ptr, typeof(IpAdapterAddress));
				IPAddress ipaddress = ipAdapterAddress.address.MarshalIPAddress();
				ipaddressInformationCollection.InternalAdd(new SystemIPAddressInformation(ipaddress, ipAdapterAddress.flags));
				ptr = ipAdapterAddress.next;
			}
			return ipaddressInformationCollection;
		}

		// Token: 0x04001931 RID: 6449
		internal uint length;

		// Token: 0x04001932 RID: 6450
		internal AdapterAddressFlags flags;

		// Token: 0x04001933 RID: 6451
		internal IntPtr next;

		// Token: 0x04001934 RID: 6452
		internal IpSocketAddress address;
	}
}
