using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002F2 RID: 754
	internal class SystemIcmpV4Statistics : IcmpV4Statistics
	{
		// Token: 0x06001A59 RID: 6745 RVA: 0x0007FB50 File Offset: 0x0007DD50
		internal SystemIcmpV4Statistics()
		{
			uint icmpStatistics = UnsafeNetInfoNativeMethods.GetIcmpStatistics(out this.stats);
			if (icmpStatistics != 0U)
			{
				throw new NetworkInformationException((int)icmpStatistics);
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001A5A RID: 6746 RVA: 0x0007FB79 File Offset: 0x0007DD79
		public override long MessagesSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.messages);
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001A5B RID: 6747 RVA: 0x0007FB8C File Offset: 0x0007DD8C
		public override long MessagesReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.messages);
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001A5C RID: 6748 RVA: 0x0007FB9F File Offset: 0x0007DD9F
		public override long ErrorsSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.errors);
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001A5D RID: 6749 RVA: 0x0007FBB2 File Offset: 0x0007DDB2
		public override long ErrorsReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.errors);
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001A5E RID: 6750 RVA: 0x0007FBC5 File Offset: 0x0007DDC5
		public override long DestinationUnreachableMessagesSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.destinationUnreachables);
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001A5F RID: 6751 RVA: 0x0007FBD8 File Offset: 0x0007DDD8
		public override long DestinationUnreachableMessagesReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.destinationUnreachables);
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001A60 RID: 6752 RVA: 0x0007FBEB File Offset: 0x0007DDEB
		public override long TimeExceededMessagesSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.timeExceeds);
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06001A61 RID: 6753 RVA: 0x0007FBFE File Offset: 0x0007DDFE
		public override long TimeExceededMessagesReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.timeExceeds);
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001A62 RID: 6754 RVA: 0x0007FC11 File Offset: 0x0007DE11
		public override long ParameterProblemsSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.parameterProblems);
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06001A63 RID: 6755 RVA: 0x0007FC24 File Offset: 0x0007DE24
		public override long ParameterProblemsReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.parameterProblems);
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06001A64 RID: 6756 RVA: 0x0007FC37 File Offset: 0x0007DE37
		public override long SourceQuenchesSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.sourceQuenches);
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001A65 RID: 6757 RVA: 0x0007FC4A File Offset: 0x0007DE4A
		public override long SourceQuenchesReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.sourceQuenches);
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001A66 RID: 6758 RVA: 0x0007FC5D File Offset: 0x0007DE5D
		public override long RedirectsSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.redirects);
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06001A67 RID: 6759 RVA: 0x0007FC70 File Offset: 0x0007DE70
		public override long RedirectsReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.redirects);
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06001A68 RID: 6760 RVA: 0x0007FC83 File Offset: 0x0007DE83
		public override long EchoRequestsSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.echoRequests);
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06001A69 RID: 6761 RVA: 0x0007FC96 File Offset: 0x0007DE96
		public override long EchoRequestsReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.echoRequests);
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001A6A RID: 6762 RVA: 0x0007FCA9 File Offset: 0x0007DEA9
		public override long EchoRepliesSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.echoReplies);
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001A6B RID: 6763 RVA: 0x0007FCBC File Offset: 0x0007DEBC
		public override long EchoRepliesReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.echoReplies);
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001A6C RID: 6764 RVA: 0x0007FCCF File Offset: 0x0007DECF
		public override long TimestampRequestsSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.timestampRequests);
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001A6D RID: 6765 RVA: 0x0007FCE2 File Offset: 0x0007DEE2
		public override long TimestampRequestsReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.timestampRequests);
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001A6E RID: 6766 RVA: 0x0007FCF5 File Offset: 0x0007DEF5
		public override long TimestampRepliesSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.timestampReplies);
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001A6F RID: 6767 RVA: 0x0007FD08 File Offset: 0x0007DF08
		public override long TimestampRepliesReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.timestampReplies);
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001A70 RID: 6768 RVA: 0x0007FD1B File Offset: 0x0007DF1B
		public override long AddressMaskRequestsSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.addressMaskRequests);
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001A71 RID: 6769 RVA: 0x0007FD2E File Offset: 0x0007DF2E
		public override long AddressMaskRequestsReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.addressMaskRequests);
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001A72 RID: 6770 RVA: 0x0007FD41 File Offset: 0x0007DF41
		public override long AddressMaskRepliesSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.addressMaskReplies);
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001A73 RID: 6771 RVA: 0x0007FD54 File Offset: 0x0007DF54
		public override long AddressMaskRepliesReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.addressMaskReplies);
			}
		}

		// Token: 0x04001A7F RID: 6783
		private MibIcmpInfo stats;
	}
}
