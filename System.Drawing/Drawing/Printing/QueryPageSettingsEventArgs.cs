using System;

namespace System.Drawing.Printing
{
	// Token: 0x0200006F RID: 111
	public class QueryPageSettingsEventArgs : PrintEventArgs
	{
		// Token: 0x06000817 RID: 2071 RVA: 0x00020BB3 File Offset: 0x0001EDB3
		public QueryPageSettingsEventArgs(PageSettings pageSettings)
		{
			this.pageSettings = pageSettings;
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x00020BC2 File Offset: 0x0001EDC2
		// (set) Token: 0x06000819 RID: 2073 RVA: 0x00020BD1 File Offset: 0x0001EDD1
		public PageSettings PageSettings
		{
			get
			{
				this.PageSettingsChanged = true;
				return this.pageSettings;
			}
			set
			{
				if (value == null)
				{
					value = new PageSettings();
				}
				this.pageSettings = value;
				this.PageSettingsChanged = true;
			}
		}

		// Token: 0x040006FE RID: 1790
		private PageSettings pageSettings;

		// Token: 0x040006FF RID: 1791
		internal bool PageSettingsChanged;
	}
}
