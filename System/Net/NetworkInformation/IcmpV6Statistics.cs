using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x0200029D RID: 669
	[__DynamicallyInvokable]
	public abstract class IcmpV6Statistics
	{
		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x060018D3 RID: 6355
		[__DynamicallyInvokable]
		public abstract long DestinationUnreachableMessagesReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x060018D4 RID: 6356
		[__DynamicallyInvokable]
		public abstract long DestinationUnreachableMessagesSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x060018D5 RID: 6357
		[__DynamicallyInvokable]
		public abstract long EchoRepliesReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x060018D6 RID: 6358
		[__DynamicallyInvokable]
		public abstract long EchoRepliesSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x060018D7 RID: 6359
		[__DynamicallyInvokable]
		public abstract long EchoRequestsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x060018D8 RID: 6360
		[__DynamicallyInvokable]
		public abstract long EchoRequestsSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x060018D9 RID: 6361
		[__DynamicallyInvokable]
		public abstract long ErrorsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x060018DA RID: 6362
		[__DynamicallyInvokable]
		public abstract long ErrorsSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x060018DB RID: 6363
		[__DynamicallyInvokable]
		public abstract long MembershipQueriesReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x060018DC RID: 6364
		[__DynamicallyInvokable]
		public abstract long MembershipQueriesSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x060018DD RID: 6365
		[__DynamicallyInvokable]
		public abstract long MembershipReductionsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x060018DE RID: 6366
		[__DynamicallyInvokable]
		public abstract long MembershipReductionsSent { [__DynamicallyInvokable] get; }

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x060018DF RID: 6367
		[__DynamicallyInvokable]
		public abstract long MembershipReportsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x060018E0 RID: 6368
		[__DynamicallyInvokable]
		public abstract long MembershipReportsSent { [__DynamicallyInvokable] get; }

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x060018E1 RID: 6369
		[__DynamicallyInvokable]
		public abstract long MessagesReceived { [__DynamicallyInvokable] get; }

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x060018E2 RID: 6370
		[__DynamicallyInvokable]
		public abstract long MessagesSent { [__DynamicallyInvokable] get; }

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x060018E3 RID: 6371
		[__DynamicallyInvokable]
		public abstract long NeighborAdvertisementsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x060018E4 RID: 6372
		[__DynamicallyInvokable]
		public abstract long NeighborAdvertisementsSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x060018E5 RID: 6373
		[__DynamicallyInvokable]
		public abstract long NeighborSolicitsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x060018E6 RID: 6374
		[__DynamicallyInvokable]
		public abstract long NeighborSolicitsSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x060018E7 RID: 6375
		[__DynamicallyInvokable]
		public abstract long PacketTooBigMessagesReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x060018E8 RID: 6376
		[__DynamicallyInvokable]
		public abstract long PacketTooBigMessagesSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x060018E9 RID: 6377
		[__DynamicallyInvokable]
		public abstract long ParameterProblemsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x060018EA RID: 6378
		[__DynamicallyInvokable]
		public abstract long ParameterProblemsSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x060018EB RID: 6379
		[__DynamicallyInvokable]
		public abstract long RedirectsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x060018EC RID: 6380
		[__DynamicallyInvokable]
		public abstract long RedirectsSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x060018ED RID: 6381
		[__DynamicallyInvokable]
		public abstract long RouterAdvertisementsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x060018EE RID: 6382
		[__DynamicallyInvokable]
		public abstract long RouterAdvertisementsSent { [__DynamicallyInvokable] get; }

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060018EF RID: 6383
		[__DynamicallyInvokable]
		public abstract long RouterSolicitsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x060018F0 RID: 6384
		[__DynamicallyInvokable]
		public abstract long RouterSolicitsSent { [__DynamicallyInvokable] get; }

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x060018F1 RID: 6385
		[__DynamicallyInvokable]
		public abstract long TimeExceededMessagesReceived { [__DynamicallyInvokable] get; }

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x060018F2 RID: 6386
		[__DynamicallyInvokable]
		public abstract long TimeExceededMessagesSent { [__DynamicallyInvokable] get; }

		// Token: 0x060018F3 RID: 6387 RVA: 0x0007D8CD File Offset: 0x0007BACD
		[__DynamicallyInvokable]
		protected IcmpV6Statistics()
		{
		}
	}
}
