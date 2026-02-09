using System;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002BB RID: 699
	internal struct IpSocketAddress
	{
		// Token: 0x060019AB RID: 6571 RVA: 0x0007DD38 File Offset: 0x0007BF38
		internal IPAddress MarshalIPAddress()
		{
			AddressFamily family = (this.addressLength > 16) ? AddressFamily.InterNetworkV6 : AddressFamily.InterNetwork;
			SocketAddress socketAddress = new SocketAddress(family, this.addressLength);
			Marshal.Copy(this.address, socketAddress.m_Buffer, 0, this.addressLength);
			return socketAddress.GetIPAddress();
		}

		// Token: 0x0400192F RID: 6447
		internal IntPtr address;

		// Token: 0x04001930 RID: 6448
		internal int addressLength;
	}
}
