using System;
using System.Globalization;
using System.Net.Sockets;

namespace System.Net
{
	// Token: 0x0200014C RID: 332
	[__DynamicallyInvokable]
	[Serializable]
	public class IPEndPoint : EndPoint
	{
		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x0003F29B File Offset: 0x0003D49B
		[__DynamicallyInvokable]
		public override AddressFamily AddressFamily
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_Address.AddressFamily;
			}
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x0003F2A8 File Offset: 0x0003D4A8
		[__DynamicallyInvokable]
		public IPEndPoint(long address, int port)
		{
			if (!ValidationHelper.ValidateTcpPort(port))
			{
				throw new ArgumentOutOfRangeException("port");
			}
			this.m_Port = port;
			this.m_Address = new IPAddress(address);
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x0003F2D6 File Offset: 0x0003D4D6
		[__DynamicallyInvokable]
		public IPEndPoint(IPAddress address, int port)
		{
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			if (!ValidationHelper.ValidateTcpPort(port))
			{
				throw new ArgumentOutOfRangeException("port");
			}
			this.m_Port = port;
			this.m_Address = address;
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x0003F30D File Offset: 0x0003D50D
		// (set) Token: 0x06000B93 RID: 2963 RVA: 0x0003F315 File Offset: 0x0003D515
		[__DynamicallyInvokable]
		public IPAddress Address
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_Address;
			}
			[__DynamicallyInvokable]
			set
			{
				this.m_Address = value;
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000B94 RID: 2964 RVA: 0x0003F31E File Offset: 0x0003D51E
		// (set) Token: 0x06000B95 RID: 2965 RVA: 0x0003F326 File Offset: 0x0003D526
		[__DynamicallyInvokable]
		public int Port
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_Port;
			}
			[__DynamicallyInvokable]
			set
			{
				if (!ValidationHelper.ValidateTcpPort(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_Port = value;
			}
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x0003F344 File Offset: 0x0003D544
		[__DynamicallyInvokable]
		public override string ToString()
		{
			string format;
			if (this.m_Address.AddressFamily == AddressFamily.InterNetworkV6)
			{
				format = "[{0}]:{1}";
			}
			else
			{
				format = "{0}:{1}";
			}
			return string.Format(format, this.m_Address.ToString(), this.Port.ToString(NumberFormatInfo.InvariantInfo));
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x0003F392 File Offset: 0x0003D592
		[__DynamicallyInvokable]
		public override SocketAddress Serialize()
		{
			return new SocketAddress(this.Address, this.Port);
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x0003F3A8 File Offset: 0x0003D5A8
		[__DynamicallyInvokable]
		public override EndPoint Create(SocketAddress socketAddress)
		{
			if (socketAddress.Family != this.AddressFamily)
			{
				throw new ArgumentException(SR.GetString("net_InvalidAddressFamily", new object[]
				{
					socketAddress.Family.ToString(),
					base.GetType().FullName,
					this.AddressFamily.ToString()
				}), "socketAddress");
			}
			if (socketAddress.Size < 8)
			{
				throw new ArgumentException(SR.GetString("net_InvalidSocketAddressSize", new object[]
				{
					socketAddress.GetType().FullName,
					base.GetType().FullName
				}), "socketAddress");
			}
			return socketAddress.GetIPEndPoint();
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x0003F460 File Offset: 0x0003D660
		[__DynamicallyInvokable]
		public override bool Equals(object comparand)
		{
			return comparand is IPEndPoint && ((IPEndPoint)comparand).m_Address.Equals(this.m_Address) && ((IPEndPoint)comparand).m_Port == this.m_Port;
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x0003F499 File Offset: 0x0003D699
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return this.m_Address.GetHashCode() ^ this.m_Port;
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x0003F4AD File Offset: 0x0003D6AD
		internal IPEndPoint Snapshot()
		{
			return new IPEndPoint(this.Address.Snapshot(), this.Port);
		}

		// Token: 0x040010FB RID: 4347
		[__DynamicallyInvokable]
		public const int MinPort = 0;

		// Token: 0x040010FC RID: 4348
		[__DynamicallyInvokable]
		public const int MaxPort = 65535;

		// Token: 0x040010FD RID: 4349
		private IPAddress m_Address;

		// Token: 0x040010FE RID: 4350
		private int m_Port;

		// Token: 0x040010FF RID: 4351
		internal const int AnyPort = 0;

		// Token: 0x04001100 RID: 4352
		internal static IPEndPoint Any = new IPEndPoint(IPAddress.Any, 0);

		// Token: 0x04001101 RID: 4353
		internal static IPEndPoint IPv6Any = new IPEndPoint(IPAddress.IPv6Any, 0);
	}
}
