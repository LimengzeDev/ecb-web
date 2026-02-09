using System;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004C9 RID: 1225
	public class CT_RevisionCustomView
	{
		// Token: 0x17001145 RID: 4421
		// (get) Token: 0x06002F9D RID: 12189 RVA: 0x00079BCE File Offset: 0x00077DCE
		// (set) Token: 0x06002F9E RID: 12190 RVA: 0x00079BD6 File Offset: 0x00077DD6
		public string guid
		{
			get
			{
				return this.guidField;
			}
			set
			{
				this.guidField = value;
			}
		}

		// Token: 0x17001146 RID: 4422
		// (get) Token: 0x06002F9F RID: 12191 RVA: 0x00079BDF File Offset: 0x00077DDF
		// (set) Token: 0x06002FA0 RID: 12192 RVA: 0x00079BE7 File Offset: 0x00077DE7
		public ST_RevisionAction action
		{
			get
			{
				return this.actionField;
			}
			set
			{
				this.actionField = value;
			}
		}

		// Token: 0x04001EC8 RID: 7880
		private string guidField;

		// Token: 0x04001EC9 RID: 7881
		private ST_RevisionAction actionField;
	}
}
