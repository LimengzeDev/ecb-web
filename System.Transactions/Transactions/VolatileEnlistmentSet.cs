using System;

namespace System.Transactions
{
	// Token: 0x02000062 RID: 98
	internal struct VolatileEnlistmentSet
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000319 RID: 793 RVA: 0x00010BEC File Offset: 0x0000FFEC
		// (set) Token: 0x0600031A RID: 794 RVA: 0x00010C00 File Offset: 0x00010000
		internal VolatileDemultiplexer VolatileDemux
		{
			get
			{
				return this.volatileDemux;
			}
			set
			{
				this.volatileDemux = value;
			}
		}

		// Token: 0x040000C2 RID: 194
		internal InternalEnlistment[] volatileEnlistments;

		// Token: 0x040000C3 RID: 195
		internal int volatileEnlistmentCount;

		// Token: 0x040000C4 RID: 196
		internal int volatileEnlistmentSize;

		// Token: 0x040000C5 RID: 197
		internal int dependentClones;

		// Token: 0x040000C6 RID: 198
		internal int preparedVolatileEnlistments;

		// Token: 0x040000C7 RID: 199
		private VolatileDemultiplexer volatileDemux;
	}
}
