using System;
using System.Collections.Generic;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004C3 RID: 1219
	public class CT_Revisions
	{
		// Token: 0x06002F2E RID: 12078 RVA: 0x00079745 File Offset: 0x00077945
		public CT_Revisions()
		{
			this.itemsField = new List<object>();
		}

		// Token: 0x17001110 RID: 4368
		// (get) Token: 0x06002F2F RID: 12079 RVA: 0x00079758 File Offset: 0x00077958
		// (set) Token: 0x06002F30 RID: 12080 RVA: 0x00079760 File Offset: 0x00077960
		public List<object> Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x04001E90 RID: 7824
		private List<object> itemsField;
	}
}
