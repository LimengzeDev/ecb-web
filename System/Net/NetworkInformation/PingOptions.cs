using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002EC RID: 748
	public class PingOptions
	{
		// Token: 0x06001A43 RID: 6723 RVA: 0x0007F7F6 File Offset: 0x0007D9F6
		internal PingOptions(IPOptions options)
		{
			this.ttl = (int)options.ttl;
			this.dontFragment = ((options.flags & 2) > 0);
		}

		// Token: 0x06001A44 RID: 6724 RVA: 0x0007F82A File Offset: 0x0007DA2A
		public PingOptions(int ttl, bool dontFragment)
		{
			if (ttl <= 0)
			{
				throw new ArgumentOutOfRangeException("ttl");
			}
			this.ttl = ttl;
			this.dontFragment = dontFragment;
		}

		// Token: 0x06001A45 RID: 6725 RVA: 0x0007F85A File Offset: 0x0007DA5A
		public PingOptions()
		{
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06001A46 RID: 6726 RVA: 0x0007F86D File Offset: 0x0007DA6D
		// (set) Token: 0x06001A47 RID: 6727 RVA: 0x0007F875 File Offset: 0x0007DA75
		public int Ttl
		{
			get
			{
				return this.ttl;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ttl = value;
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001A48 RID: 6728 RVA: 0x0007F88D File Offset: 0x0007DA8D
		// (set) Token: 0x06001A49 RID: 6729 RVA: 0x0007F895 File Offset: 0x0007DA95
		public bool DontFragment
		{
			get
			{
				return this.dontFragment;
			}
			set
			{
				this.dontFragment = value;
			}
		}

		// Token: 0x04001A6A RID: 6762
		private const int DontFragmentFlag = 2;

		// Token: 0x04001A6B RID: 6763
		private int ttl = 128;

		// Token: 0x04001A6C RID: 6764
		private bool dontFragment;
	}
}
