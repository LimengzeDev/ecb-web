using System;

namespace System.Web.Hosting
{
	// Token: 0x02000786 RID: 1926
	public sealed class LowPhysicalMemoryInfo
	{
		// Token: 0x06005C54 RID: 23636 RVA: 0x0013F5DC File Offset: 0x0013D7DC
		public LowPhysicalMemoryInfo(int currentPercentUsed, int percentLimit)
		{
			this._currentPercent = currentPercentUsed;
			this._limit = percentLimit;
			this._requestGC = false;
		}

		// Token: 0x17001B05 RID: 6917
		// (get) Token: 0x06005C55 RID: 23637 RVA: 0x0013F5F9 File Offset: 0x0013D7F9
		public int CurrentPercentUsed
		{
			get
			{
				return this._currentPercent;
			}
		}

		// Token: 0x17001B06 RID: 6918
		// (get) Token: 0x06005C56 RID: 23638 RVA: 0x0013F601 File Offset: 0x0013D801
		public int PercentLimit
		{
			get
			{
				return this._limit;
			}
		}

		// Token: 0x17001B07 RID: 6919
		// (get) Token: 0x06005C57 RID: 23639 RVA: 0x0013F609 File Offset: 0x0013D809
		// (set) Token: 0x06005C58 RID: 23640 RVA: 0x0013F611 File Offset: 0x0013D811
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

		// Token: 0x04003096 RID: 12438
		private int _currentPercent;

		// Token: 0x04003097 RID: 12439
		private int _limit;

		// Token: 0x04003098 RID: 12440
		private bool _requestGC;
	}
}
