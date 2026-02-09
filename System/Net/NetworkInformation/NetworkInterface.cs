using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002E3 RID: 739
	[__DynamicallyInvokable]
	public abstract class NetworkInterface
	{
		// Token: 0x060019F2 RID: 6642 RVA: 0x0007E3BF File Offset: 0x0007C5BF
		[__DynamicallyInvokable]
		public static NetworkInterface[] GetAllNetworkInterfaces()
		{
			new NetworkInformationPermission(NetworkInformationAccess.Read).Demand();
			return SystemNetworkInterface.GetNetworkInterfaces();
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x0007E3D1 File Offset: 0x0007C5D1
		[__DynamicallyInvokable]
		public static bool GetIsNetworkAvailable()
		{
			return SystemNetworkInterface.InternalGetIsNetworkAvailable();
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x060019F4 RID: 6644 RVA: 0x0007E3D8 File Offset: 0x0007C5D8
		[__DynamicallyInvokable]
		public static int LoopbackInterfaceIndex
		{
			[__DynamicallyInvokable]
			get
			{
				return SystemNetworkInterface.InternalLoopbackInterfaceIndex;
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x060019F5 RID: 6645 RVA: 0x0007E3DF File Offset: 0x0007C5DF
		[__DynamicallyInvokable]
		public static int IPv6LoopbackInterfaceIndex
		{
			[__DynamicallyInvokable]
			get
			{
				return SystemNetworkInterface.InternalIPv6LoopbackInterfaceIndex;
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x060019F6 RID: 6646 RVA: 0x0007E3E6 File Offset: 0x0007C5E6
		[__DynamicallyInvokable]
		public virtual string Id
		{
			[__DynamicallyInvokable]
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x060019F7 RID: 6647 RVA: 0x0007E3ED File Offset: 0x0007C5ED
		[__DynamicallyInvokable]
		public virtual string Name
		{
			[__DynamicallyInvokable]
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x060019F8 RID: 6648 RVA: 0x0007E3F4 File Offset: 0x0007C5F4
		[__DynamicallyInvokable]
		public virtual string Description
		{
			[__DynamicallyInvokable]
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060019F9 RID: 6649 RVA: 0x0007E3FB File Offset: 0x0007C5FB
		[__DynamicallyInvokable]
		public virtual IPInterfaceProperties GetIPProperties()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060019FA RID: 6650 RVA: 0x0007E402 File Offset: 0x0007C602
		[__DynamicallyInvokable]
		public virtual IPv4InterfaceStatistics GetIPv4Statistics()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060019FB RID: 6651 RVA: 0x0007E409 File Offset: 0x0007C609
		[__DynamicallyInvokable]
		public virtual IPInterfaceStatistics GetIPStatistics()
		{
			throw new NotImplementedException();
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x060019FC RID: 6652 RVA: 0x0007E410 File Offset: 0x0007C610
		[__DynamicallyInvokable]
		public virtual OperationalStatus OperationalStatus
		{
			[__DynamicallyInvokable]
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x060019FD RID: 6653 RVA: 0x0007E417 File Offset: 0x0007C617
		[__DynamicallyInvokable]
		public virtual long Speed
		{
			[__DynamicallyInvokable]
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x060019FE RID: 6654 RVA: 0x0007E41E File Offset: 0x0007C61E
		[__DynamicallyInvokable]
		public virtual bool IsReceiveOnly
		{
			[__DynamicallyInvokable]
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x060019FF RID: 6655 RVA: 0x0007E425 File Offset: 0x0007C625
		[__DynamicallyInvokable]
		public virtual bool SupportsMulticast
		{
			[__DynamicallyInvokable]
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x0007E42C File Offset: 0x0007C62C
		[__DynamicallyInvokable]
		public virtual PhysicalAddress GetPhysicalAddress()
		{
			throw new NotImplementedException();
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06001A01 RID: 6657 RVA: 0x0007E433 File Offset: 0x0007C633
		[__DynamicallyInvokable]
		public virtual NetworkInterfaceType NetworkInterfaceType
		{
			[__DynamicallyInvokable]
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06001A02 RID: 6658 RVA: 0x0007E43A File Offset: 0x0007C63A
		[__DynamicallyInvokable]
		public virtual bool Supports(NetworkInterfaceComponent networkInterfaceComponent)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001A03 RID: 6659 RVA: 0x0007E441 File Offset: 0x0007C641
		[__DynamicallyInvokable]
		protected NetworkInterface()
		{
		}
	}
}
