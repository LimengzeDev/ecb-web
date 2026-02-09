using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002F9 RID: 761
	internal class SystemIPInterfaceStatistics : IPInterfaceStatistics
	{
		// Token: 0x06001AC8 RID: 6856 RVA: 0x00080D74 File Offset: 0x0007EF74
		internal SystemIPInterfaceStatistics(long index)
		{
			this.ifRow = SystemIPInterfaceStatistics.GetIfEntry2(index);
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001AC9 RID: 6857 RVA: 0x00080D88 File Offset: 0x0007EF88
		public override long OutputQueueLength
		{
			get
			{
				return (long)this.ifRow.outQLen;
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06001ACA RID: 6858 RVA: 0x00080D95 File Offset: 0x0007EF95
		public override long BytesSent
		{
			get
			{
				return (long)this.ifRow.outOctets;
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06001ACB RID: 6859 RVA: 0x00080DA2 File Offset: 0x0007EFA2
		public override long BytesReceived
		{
			get
			{
				return (long)this.ifRow.inOctets;
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06001ACC RID: 6860 RVA: 0x00080DAF File Offset: 0x0007EFAF
		public override long UnicastPacketsSent
		{
			get
			{
				return (long)this.ifRow.outUcastPkts;
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001ACD RID: 6861 RVA: 0x00080DBC File Offset: 0x0007EFBC
		public override long UnicastPacketsReceived
		{
			get
			{
				return (long)this.ifRow.inUcastPkts;
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001ACE RID: 6862 RVA: 0x00080DC9 File Offset: 0x0007EFC9
		public override long NonUnicastPacketsSent
		{
			get
			{
				return (long)this.ifRow.outNUcastPkts;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001ACF RID: 6863 RVA: 0x00080DD6 File Offset: 0x0007EFD6
		public override long NonUnicastPacketsReceived
		{
			get
			{
				return (long)this.ifRow.inNUcastPkts;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001AD0 RID: 6864 RVA: 0x00080DE3 File Offset: 0x0007EFE3
		public override long IncomingPacketsDiscarded
		{
			get
			{
				return (long)this.ifRow.inDiscards;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001AD1 RID: 6865 RVA: 0x00080DF0 File Offset: 0x0007EFF0
		public override long OutgoingPacketsDiscarded
		{
			get
			{
				return (long)this.ifRow.outDiscards;
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001AD2 RID: 6866 RVA: 0x00080DFD File Offset: 0x0007EFFD
		public override long IncomingPacketsWithErrors
		{
			get
			{
				return (long)this.ifRow.inErrors;
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001AD3 RID: 6867 RVA: 0x00080E0A File Offset: 0x0007F00A
		public override long OutgoingPacketsWithErrors
		{
			get
			{
				return (long)this.ifRow.outErrors;
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001AD4 RID: 6868 RVA: 0x00080E17 File Offset: 0x0007F017
		public override long IncomingUnknownProtocolPackets
		{
			get
			{
				return (long)this.ifRow.inUnknownProtos;
			}
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x00080E24 File Offset: 0x0007F024
		internal static MibIfRow2 GetIfEntry2(long index)
		{
			MibIfRow2 result = default(MibIfRow2);
			if (index == 0L)
			{
				return result;
			}
			result.interfaceIndex = (uint)index;
			uint ifEntry = UnsafeNetInfoNativeMethods.GetIfEntry2(ref result);
			if (ifEntry != 0U)
			{
				throw new NetworkInformationException((int)ifEntry);
			}
			return result;
		}

		// Token: 0x04001AA6 RID: 6822
		private MibIfRow2 ifRow;
	}
}
