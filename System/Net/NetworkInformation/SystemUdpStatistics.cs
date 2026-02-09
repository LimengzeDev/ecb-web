using System;
using System.Net.Sockets;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000303 RID: 771
	internal class SystemUdpStatistics : UdpStatistics
	{
		// Token: 0x06001B4A RID: 6986 RVA: 0x000819AA File Offset: 0x0007FBAA
		private SystemUdpStatistics()
		{
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x000819B4 File Offset: 0x0007FBB4
		internal SystemUdpStatistics(AddressFamily family)
		{
			uint udpStatisticsEx = UnsafeNetInfoNativeMethods.GetUdpStatisticsEx(out this.stats, family);
			if (udpStatisticsEx != 0U)
			{
				throw new NetworkInformationException((int)udpStatisticsEx);
			}
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06001B4C RID: 6988 RVA: 0x000819DE File Offset: 0x0007FBDE
		public override long DatagramsReceived
		{
			get
			{
				return (long)((ulong)this.stats.datagramsReceived);
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06001B4D RID: 6989 RVA: 0x000819EC File Offset: 0x0007FBEC
		public override long IncomingDatagramsDiscarded
		{
			get
			{
				return (long)((ulong)this.stats.incomingDatagramsDiscarded);
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06001B4E RID: 6990 RVA: 0x000819FA File Offset: 0x0007FBFA
		public override long IncomingDatagramsWithErrors
		{
			get
			{
				return (long)((ulong)this.stats.incomingDatagramsWithErrors);
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06001B4F RID: 6991 RVA: 0x00081A08 File Offset: 0x0007FC08
		public override long DatagramsSent
		{
			get
			{
				return (long)((ulong)this.stats.datagramsSent);
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06001B50 RID: 6992 RVA: 0x00081A16 File Offset: 0x0007FC16
		public override int UdpListeners
		{
			get
			{
				return (int)this.stats.udpListeners;
			}
		}

		// Token: 0x04001ACD RID: 6861
		private MibUdpStats stats;
	}
}
