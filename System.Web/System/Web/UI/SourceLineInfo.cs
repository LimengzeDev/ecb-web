using System;

namespace System.Web.UI
{
	// Token: 0x02000313 RID: 787
	internal abstract class SourceLineInfo
	{
		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x060024ED RID: 9453 RVA: 0x0007A2FC File Offset: 0x000784FC
		// (set) Token: 0x060024EE RID: 9454 RVA: 0x0007A304 File Offset: 0x00078504
		internal string VirtualPath
		{
			get
			{
				return this._virtualPath;
			}
			set
			{
				this._virtualPath = value;
			}
		}

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x060024EF RID: 9455 RVA: 0x0007A30D File Offset: 0x0007850D
		// (set) Token: 0x060024F0 RID: 9456 RVA: 0x0007A315 File Offset: 0x00078515
		internal int Line
		{
			get
			{
				return this._line;
			}
			set
			{
				this._line = value;
			}
		}

		// Token: 0x04001D52 RID: 7506
		private string _virtualPath;

		// Token: 0x04001D53 RID: 7507
		private int _line;
	}
}
