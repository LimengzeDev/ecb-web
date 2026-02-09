using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000365 RID: 869
	public class DataSourceSelectResultProcessingOptions
	{
		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06002849 RID: 10313 RVA: 0x000821CD File Offset: 0x000803CD
		// (set) Token: 0x0600284A RID: 10314 RVA: 0x000821D5 File Offset: 0x000803D5
		public bool AutoPage { get; set; }

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x0600284B RID: 10315 RVA: 0x000821DE File Offset: 0x000803DE
		// (set) Token: 0x0600284C RID: 10316 RVA: 0x000821E6 File Offset: 0x000803E6
		public bool AutoSort { get; set; }

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x0600284D RID: 10317 RVA: 0x000821EF File Offset: 0x000803EF
		// (set) Token: 0x0600284E RID: 10318 RVA: 0x000821F7 File Offset: 0x000803F7
		public Type ModelType { get; set; }
	}
}
