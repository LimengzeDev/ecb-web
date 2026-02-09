using System;
using log4net.Util;

namespace log4net.Layout
{
	// Token: 0x0200008D RID: 141
	public class DynamicPatternLayout : PatternLayout
	{
		// Token: 0x0600048A RID: 1162 RVA: 0x00012E3B File Offset: 0x00011E3B
		public DynamicPatternLayout()
		{
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00012E66 File Offset: 0x00011E66
		public DynamicPatternLayout(string pattern) : base(pattern)
		{
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x00012E94 File Offset: 0x00011E94
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x00012EB1 File Offset: 0x00011EB1
		public override string Header
		{
			get
			{
				return this.m_headerPatternString.Format();
			}
			set
			{
				base.Header = value;
				this.m_headerPatternString = new PatternString(value);
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00012EC8 File Offset: 0x00011EC8
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x00012EE5 File Offset: 0x00011EE5
		public override string Footer
		{
			get
			{
				return this.m_footerPatternString.Format();
			}
			set
			{
				base.Footer = value;
				this.m_footerPatternString = new PatternString(value);
			}
		}

		// Token: 0x040001FA RID: 506
		private PatternString m_headerPatternString = new PatternString("");

		// Token: 0x040001FB RID: 507
		private PatternString m_footerPatternString = new PatternString("");
	}
}
