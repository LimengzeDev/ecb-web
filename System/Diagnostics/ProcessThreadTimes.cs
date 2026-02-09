using System;

namespace System.Diagnostics
{
	// Token: 0x020004F3 RID: 1267
	internal class ProcessThreadTimes
	{
		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06003015 RID: 12309 RVA: 0x000D9136 File Offset: 0x000D7336
		public DateTime StartTime
		{
			get
			{
				return DateTime.FromFileTime(this.create);
			}
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06003016 RID: 12310 RVA: 0x000D9143 File Offset: 0x000D7343
		public DateTime ExitTime
		{
			get
			{
				return DateTime.FromFileTime(this.exit);
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06003017 RID: 12311 RVA: 0x000D9150 File Offset: 0x000D7350
		public TimeSpan PrivilegedProcessorTime
		{
			get
			{
				return new TimeSpan(this.kernel);
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x06003018 RID: 12312 RVA: 0x000D915D File Offset: 0x000D735D
		public TimeSpan UserProcessorTime
		{
			get
			{
				return new TimeSpan(this.user);
			}
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06003019 RID: 12313 RVA: 0x000D916A File Offset: 0x000D736A
		public TimeSpan TotalProcessorTime
		{
			get
			{
				return new TimeSpan(this.user + this.kernel);
			}
		}

		// Token: 0x04002862 RID: 10338
		internal long create;

		// Token: 0x04002863 RID: 10339
		internal long exit;

		// Token: 0x04002864 RID: 10340
		internal long kernel;

		// Token: 0x04002865 RID: 10341
		internal long user;
	}
}
