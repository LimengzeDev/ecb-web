using System;

namespace log4net.Util
{
	// Token: 0x020000E7 RID: 231
	public class FormattingInfo
	{
		// Token: 0x060006DA RID: 1754 RVA: 0x0001B313 File Offset: 0x0001A313
		public FormattingInfo()
		{
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0001B337 File Offset: 0x0001A337
		public FormattingInfo(int min, int max, bool leftAlign)
		{
			this.m_min = min;
			this.m_max = max;
			this.m_leftAlign = leftAlign;
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x0001B370 File Offset: 0x0001A370
		// (set) Token: 0x060006DD RID: 1757 RVA: 0x0001B388 File Offset: 0x0001A388
		public int Min
		{
			get
			{
				return this.m_min;
			}
			set
			{
				this.m_min = value;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x0001B394 File Offset: 0x0001A394
		// (set) Token: 0x060006DF RID: 1759 RVA: 0x0001B3AC File Offset: 0x0001A3AC
		public int Max
		{
			get
			{
				return this.m_max;
			}
			set
			{
				this.m_max = value;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x0001B3B8 File Offset: 0x0001A3B8
		// (set) Token: 0x060006E1 RID: 1761 RVA: 0x0001B3D0 File Offset: 0x0001A3D0
		public bool LeftAlign
		{
			get
			{
				return this.m_leftAlign;
			}
			set
			{
				this.m_leftAlign = value;
			}
		}

		// Token: 0x040002A0 RID: 672
		private int m_min = -1;

		// Token: 0x040002A1 RID: 673
		private int m_max = int.MaxValue;

		// Token: 0x040002A2 RID: 674
		private bool m_leftAlign = false;
	}
}
