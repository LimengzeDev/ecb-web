using System;

namespace System.Net.Cache
{
	// Token: 0x02000312 RID: 786
	public class RequestCachePolicy
	{
		// Token: 0x06001C04 RID: 7172 RVA: 0x0008584D File Offset: 0x00083A4D
		public RequestCachePolicy() : this(RequestCacheLevel.Default)
		{
		}

		// Token: 0x06001C05 RID: 7173 RVA: 0x00085856 File Offset: 0x00083A56
		public RequestCachePolicy(RequestCacheLevel level)
		{
			if (level < RequestCacheLevel.Default || level > RequestCacheLevel.NoCacheNoStore)
			{
				throw new ArgumentOutOfRangeException("level");
			}
			this.m_Level = level;
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06001C06 RID: 7174 RVA: 0x00085878 File Offset: 0x00083A78
		public RequestCacheLevel Level
		{
			get
			{
				return this.m_Level;
			}
		}

		// Token: 0x06001C07 RID: 7175 RVA: 0x00085880 File Offset: 0x00083A80
		public override string ToString()
		{
			return "Level:" + this.m_Level.ToString();
		}

		// Token: 0x04001B3E RID: 6974
		private RequestCacheLevel m_Level;
	}
}
