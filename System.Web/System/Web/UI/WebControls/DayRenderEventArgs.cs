using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003D3 RID: 979
	public sealed class DayRenderEventArgs
	{
		// Token: 0x06002F35 RID: 12085 RVA: 0x0009A1C8 File Offset: 0x000983C8
		public DayRenderEventArgs(TableCell cell, CalendarDay day)
		{
			this.day = day;
			this.cell = cell;
		}

		// Token: 0x06002F36 RID: 12086 RVA: 0x0009A1DE File Offset: 0x000983DE
		public DayRenderEventArgs(TableCell cell, CalendarDay day, string selectUrl)
		{
			this.day = day;
			this.cell = cell;
			this.selectUrl = selectUrl;
		}

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06002F37 RID: 12087 RVA: 0x0009A1FB File Offset: 0x000983FB
		public TableCell Cell
		{
			get
			{
				return this.cell;
			}
		}

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06002F38 RID: 12088 RVA: 0x0009A203 File Offset: 0x00098403
		public CalendarDay Day
		{
			get
			{
				return this.day;
			}
		}

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06002F39 RID: 12089 RVA: 0x0009A20B File Offset: 0x0009840B
		public string SelectUrl
		{
			get
			{
				return this.selectUrl;
			}
		}

		// Token: 0x0400202D RID: 8237
		private CalendarDay day;

		// Token: 0x0400202E RID: 8238
		private TableCell cell;

		// Token: 0x0400202F RID: 8239
		private string selectUrl;
	}
}
