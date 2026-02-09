using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x0200029C RID: 668
	[__DynamicallyInvokable]
	public abstract class IcmpV4Statistics
	{
		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x060018B8 RID: 6328
		[__DynamicallyInvokable]
		public abstract long AddressMaskRepliesReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x060018B9 RID: 6329
		[__DynamicallyInvokable]
		public abstract long AddressMaskRepliesSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x060018BA RID: 6330
		[__DynamicallyInvokable]
		public abstract long AddressMaskRequestsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x060018BB RID: 6331
		[__DynamicallyInvokable]
		public abstract long AddressMaskRequestsSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x060018BC RID: 6332
		[__DynamicallyInvokable]
		public abstract long DestinationUnreachableMessagesReceived { [__DynamicallyInvokable] get; }

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x060018BD RID: 6333
		[__DynamicallyInvokable]
		public abstract long DestinationUnreachableMessagesSent { [__DynamicallyInvokable] get; }

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x060018BE RID: 6334
		[__DynamicallyInvokable]
		public abstract long EchoRepliesReceived { [__DynamicallyInvokable] get; }

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x060018BF RID: 6335
		[__DynamicallyInvokable]
		public abstract long EchoRepliesSent { [__DynamicallyInvokable] get; }

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x060018C0 RID: 6336
		[__DynamicallyInvokable]
		public abstract long EchoRequestsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x060018C1 RID: 6337
		[__DynamicallyInvokable]
		public abstract long EchoRequestsSent { [__DynamicallyInvokable] get; }

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x060018C2 RID: 6338
		[__DynamicallyInvokable]
		public abstract long ErrorsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x060018C3 RID: 6339
		[__DynamicallyInvokable]
		public abstract long ErrorsSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x060018C4 RID: 6340
		[__DynamicallyInvokable]
		public abstract long MessagesReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x060018C5 RID: 6341
		[__DynamicallyInvokable]
		public abstract long MessagesSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x060018C6 RID: 6342
		[__DynamicallyInvokable]
		public abstract long ParameterProblemsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x060018C7 RID: 6343
		[__DynamicallyInvokable]
		public abstract long ParameterProblemsSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x060018C8 RID: 6344
		[__DynamicallyInvokable]
		public abstract long RedirectsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x060018C9 RID: 6345
		[__DynamicallyInvokable]
		public abstract long RedirectsSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x060018CA RID: 6346
		[__DynamicallyInvokable]
		public abstract long SourceQuenchesReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x060018CB RID: 6347
		[__DynamicallyInvokable]
		public abstract long SourceQuenchesSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x060018CC RID: 6348
		[__DynamicallyInvokable]
		public abstract long TimeExceededMessagesReceived { [__DynamicallyInvokable] get; }

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x060018CD RID: 6349
		[__DynamicallyInvokable]
		public abstract long TimeExceededMessagesSent { [__DynamicallyInvokable] get; }

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x060018CE RID: 6350
		[__DynamicallyInvokable]
		public abstract long TimestampRepliesReceived { [__DynamicallyInvokable] get; }

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x060018CF RID: 6351
		[__DynamicallyInvokable]
		public abstract long TimestampRepliesSent { [__DynamicallyInvokable] get; }

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x060018D0 RID: 6352
		[__DynamicallyInvokable]
		public abstract long TimestampRequestsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x060018D1 RID: 6353
		[__DynamicallyInvokable]
		public abstract long TimestampRequestsSent { [__DynamicallyInvokable] get; }

		// Token: 0x060018D2 RID: 6354 RVA: 0x0007D8C5 File Offset: 0x0007BAC5
		[__DynamicallyInvokable]
		protected IcmpV4Statistics()
		{
		}
	}
}
