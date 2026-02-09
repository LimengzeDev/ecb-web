using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002FE RID: 766
	internal class SystemIPv4InterfaceProperties : IPv4InterfaceProperties
	{
		// Token: 0x06001B15 RID: 6933 RVA: 0x000812E0 File Offset: 0x0007F4E0
		internal SystemIPv4InterfaceProperties(FixedInfo fixedInfo, IpAdapterAddresses ipAdapterAddresses)
		{
			this.index = ipAdapterAddresses.index;
			this.routingEnabled = fixedInfo.EnableRouting;
			this.dhcpEnabled = ((ipAdapterAddresses.flags & AdapterFlags.DhcpEnabled) > (AdapterFlags)0);
			this.haveWins = (ipAdapterAddresses.firstWinsServerAddress != IntPtr.Zero);
			this.mtu = ipAdapterAddresses.mtu;
			this.GetPerAdapterInfo(ipAdapterAddresses.index);
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06001B16 RID: 6934 RVA: 0x0008134B File Offset: 0x0007F54B
		public override bool UsesWins
		{
			get
			{
				return this.haveWins;
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001B17 RID: 6935 RVA: 0x00081353 File Offset: 0x0007F553
		public override bool IsDhcpEnabled
		{
			get
			{
				return this.dhcpEnabled;
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001B18 RID: 6936 RVA: 0x0008135B File Offset: 0x0007F55B
		public override bool IsForwardingEnabled
		{
			get
			{
				return this.routingEnabled;
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001B19 RID: 6937 RVA: 0x00081363 File Offset: 0x0007F563
		public override bool IsAutomaticPrivateAddressingEnabled
		{
			get
			{
				return this.autoConfigEnabled;
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06001B1A RID: 6938 RVA: 0x0008136B File Offset: 0x0007F56B
		public override bool IsAutomaticPrivateAddressingActive
		{
			get
			{
				return this.autoConfigActive;
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06001B1B RID: 6939 RVA: 0x00081373 File Offset: 0x0007F573
		public override int Mtu
		{
			get
			{
				return (int)this.mtu;
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06001B1C RID: 6940 RVA: 0x0008137B File Offset: 0x0007F57B
		public override int Index
		{
			get
			{
				return (int)this.index;
			}
		}

		// Token: 0x06001B1D RID: 6941 RVA: 0x00081384 File Offset: 0x0007F584
		private void GetPerAdapterInfo(uint index)
		{
			if (index != 0U)
			{
				uint cb = 0U;
				SafeLocalFree safeLocalFree = null;
				uint perAdapterInfo = UnsafeNetInfoNativeMethods.GetPerAdapterInfo(index, SafeLocalFree.Zero, ref cb);
				while (perAdapterInfo == 111U)
				{
					try
					{
						safeLocalFree = SafeLocalFree.LocalAlloc((int)cb);
						perAdapterInfo = UnsafeNetInfoNativeMethods.GetPerAdapterInfo(index, safeLocalFree, ref cb);
						if (perAdapterInfo == 0U)
						{
							IpPerAdapterInfo ipPerAdapterInfo = (IpPerAdapterInfo)Marshal.PtrToStructure(safeLocalFree.DangerousGetHandle(), typeof(IpPerAdapterInfo));
							this.autoConfigEnabled = ipPerAdapterInfo.autoconfigEnabled;
							this.autoConfigActive = ipPerAdapterInfo.autoconfigActive;
						}
					}
					finally
					{
						if (safeLocalFree != null)
						{
							safeLocalFree.Close();
						}
					}
				}
				if (perAdapterInfo != 0U)
				{
					throw new NetworkInformationException((int)perAdapterInfo);
				}
			}
		}

		// Token: 0x04001AB3 RID: 6835
		private bool haveWins;

		// Token: 0x04001AB4 RID: 6836
		private bool dhcpEnabled;

		// Token: 0x04001AB5 RID: 6837
		private bool routingEnabled;

		// Token: 0x04001AB6 RID: 6838
		private bool autoConfigEnabled;

		// Token: 0x04001AB7 RID: 6839
		private bool autoConfigActive;

		// Token: 0x04001AB8 RID: 6840
		private uint index;

		// Token: 0x04001AB9 RID: 6841
		private uint mtu;
	}
}
