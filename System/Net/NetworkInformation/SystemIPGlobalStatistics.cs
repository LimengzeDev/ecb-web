using System;
using System.Net.Sockets;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002FB RID: 763
	internal class SystemIPGlobalStatistics : IPGlobalStatistics
	{
		// Token: 0x06001AE3 RID: 6883 RVA: 0x00080F0A File Offset: 0x0007F10A
		private SystemIPGlobalStatistics()
		{
		}

		// Token: 0x06001AE4 RID: 6884 RVA: 0x00080F14 File Offset: 0x0007F114
		internal SystemIPGlobalStatistics(AddressFamily family)
		{
			uint ipStatisticsEx = UnsafeNetInfoNativeMethods.GetIpStatisticsEx(out this.stats, family);
			if (ipStatisticsEx != 0U)
			{
				throw new NetworkInformationException((int)ipStatisticsEx);
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001AE5 RID: 6885 RVA: 0x00080F3E File Offset: 0x0007F13E
		public override bool ForwardingEnabled
		{
			get
			{
				return this.stats.forwardingEnabled;
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06001AE6 RID: 6886 RVA: 0x00080F4B File Offset: 0x0007F14B
		public override int DefaultTtl
		{
			get
			{
				return (int)this.stats.defaultTtl;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06001AE7 RID: 6887 RVA: 0x00080F58 File Offset: 0x0007F158
		public override long ReceivedPackets
		{
			get
			{
				return (long)((ulong)this.stats.packetsReceived);
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06001AE8 RID: 6888 RVA: 0x00080F66 File Offset: 0x0007F166
		public override long ReceivedPacketsWithHeadersErrors
		{
			get
			{
				return (long)((ulong)this.stats.receivedPacketsWithHeaderErrors);
			}
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06001AE9 RID: 6889 RVA: 0x00080F74 File Offset: 0x0007F174
		public override long ReceivedPacketsWithAddressErrors
		{
			get
			{
				return (long)((ulong)this.stats.receivedPacketsWithAddressErrors);
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06001AEA RID: 6890 RVA: 0x00080F82 File Offset: 0x0007F182
		public override long ReceivedPacketsForwarded
		{
			get
			{
				return (long)((ulong)this.stats.packetsForwarded);
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06001AEB RID: 6891 RVA: 0x00080F90 File Offset: 0x0007F190
		public override long ReceivedPacketsWithUnknownProtocol
		{
			get
			{
				return (long)((ulong)this.stats.receivedPacketsWithUnknownProtocols);
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06001AEC RID: 6892 RVA: 0x00080F9E File Offset: 0x0007F19E
		public override long ReceivedPacketsDiscarded
		{
			get
			{
				return (long)((ulong)this.stats.receivedPacketsDiscarded);
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06001AED RID: 6893 RVA: 0x00080FAC File Offset: 0x0007F1AC
		public override long ReceivedPacketsDelivered
		{
			get
			{
				return (long)((ulong)this.stats.receivedPacketsDelivered);
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06001AEE RID: 6894 RVA: 0x00080FBA File Offset: 0x0007F1BA
		public override long OutputPacketRequests
		{
			get
			{
				return (long)((ulong)this.stats.packetOutputRequests);
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06001AEF RID: 6895 RVA: 0x00080FC8 File Offset: 0x0007F1C8
		public override long OutputPacketRoutingDiscards
		{
			get
			{
				return (long)((ulong)this.stats.outputPacketRoutingDiscards);
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06001AF0 RID: 6896 RVA: 0x00080FD6 File Offset: 0x0007F1D6
		public override long OutputPacketsDiscarded
		{
			get
			{
				return (long)((ulong)this.stats.outputPacketsDiscarded);
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06001AF1 RID: 6897 RVA: 0x00080FE4 File Offset: 0x0007F1E4
		public override long OutputPacketsWithNoRoute
		{
			get
			{
				return (long)((ulong)this.stats.outputPacketsWithNoRoute);
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06001AF2 RID: 6898 RVA: 0x00080FF2 File Offset: 0x0007F1F2
		public override long PacketReassemblyTimeout
		{
			get
			{
				return (long)((ulong)this.stats.packetReassemblyTimeout);
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06001AF3 RID: 6899 RVA: 0x00081000 File Offset: 0x0007F200
		public override long PacketReassembliesRequired
		{
			get
			{
				return (long)((ulong)this.stats.packetsReassemblyRequired);
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06001AF4 RID: 6900 RVA: 0x0008100E File Offset: 0x0007F20E
		public override long PacketsReassembled
		{
			get
			{
				return (long)((ulong)this.stats.packetsReassembled);
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06001AF5 RID: 6901 RVA: 0x0008101C File Offset: 0x0007F21C
		public override long PacketReassemblyFailures
		{
			get
			{
				return (long)((ulong)this.stats.packetsReassemblyFailed);
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06001AF6 RID: 6902 RVA: 0x0008102A File Offset: 0x0007F22A
		public override long PacketsFragmented
		{
			get
			{
				return (long)((ulong)this.stats.packetsFragmented);
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06001AF7 RID: 6903 RVA: 0x00081038 File Offset: 0x0007F238
		public override long PacketFragmentFailures
		{
			get
			{
				return (long)((ulong)this.stats.packetsFragmentFailed);
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06001AF8 RID: 6904 RVA: 0x00081046 File Offset: 0x0007F246
		public override int NumberOfInterfaces
		{
			get
			{
				return (int)this.stats.interfaces;
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06001AF9 RID: 6905 RVA: 0x00081053 File Offset: 0x0007F253
		public override int NumberOfIPAddresses
		{
			get
			{
				return (int)this.stats.ipAddresses;
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06001AFA RID: 6906 RVA: 0x00081060 File Offset: 0x0007F260
		public override int NumberOfRoutes
		{
			get
			{
				return (int)this.stats.routes;
			}
		}

		// Token: 0x04001AA8 RID: 6824
		private MibIpStats stats;
	}
}
