using System;

namespace System.Web.Hosting
{
	// Token: 0x02000785 RID: 1925
	public sealed class RecycleLimitInfo
	{
		// Token: 0x06005C4E RID: 23630 RVA: 0x0013F588 File Offset: 0x0013D788
		public RecycleLimitInfo(long currentPrivateBytes, long recycleLimit, RecycleLimitNotificationFrequency recycleLimitNearFrequency)
		{
			this._currentPB = currentPrivateBytes;
			this._recycleLimit = recycleLimit;
			this._recycleLimitNearFrequency = recycleLimitNearFrequency;
			this._requestGC = false;
		}

		// Token: 0x17001B01 RID: 6913
		// (get) Token: 0x06005C4F RID: 23631 RVA: 0x0013F5AC File Offset: 0x0013D7AC
		public long CurrentPrivateBytes
		{
			get
			{
				return this._currentPB;
			}
		}

		// Token: 0x17001B02 RID: 6914
		// (get) Token: 0x06005C50 RID: 23632 RVA: 0x0013F5B4 File Offset: 0x0013D7B4
		public long RecycleLimit
		{
			get
			{
				return this._recycleLimit;
			}
		}

		// Token: 0x17001B03 RID: 6915
		// (get) Token: 0x06005C51 RID: 23633 RVA: 0x0013F5BC File Offset: 0x0013D7BC
		public RecycleLimitNotificationFrequency TrimFrequency
		{
			get
			{
				return this._recycleLimitNearFrequency;
			}
		}

		// Token: 0x17001B04 RID: 6916
		// (get) Token: 0x06005C52 RID: 23634 RVA: 0x0013F5C4 File Offset: 0x0013D7C4
		// (set) Token: 0x06005C53 RID: 23635 RVA: 0x0013F5CC File Offset: 0x0013D7CC
		public bool RequestGC
		{
			get
			{
				return this._requestGC;
			}
			set
			{
				this._requestGC = (this._requestGC || value);
			}
		}

		// Token: 0x04003092 RID: 12434
		private long _currentPB;

		// Token: 0x04003093 RID: 12435
		private long _recycleLimit;

		// Token: 0x04003094 RID: 12436
		private RecycleLimitNotificationFrequency _recycleLimitNearFrequency;

		// Token: 0x04003095 RID: 12437
		private bool _requestGC;
	}
}
