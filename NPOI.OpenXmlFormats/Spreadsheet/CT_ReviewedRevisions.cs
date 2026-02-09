using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004C1 RID: 1217
	public class CT_ReviewedRevisions
	{
		// Token: 0x06002F24 RID: 12068 RVA: 0x000796E6 File Offset: 0x000778E6
		public CT_ReviewedRevisions()
		{
			this.reviewedField = new List<CT_Reviewed>();
		}

		// Token: 0x1700110C RID: 4364
		// (get) Token: 0x06002F25 RID: 12069 RVA: 0x000796F9 File Offset: 0x000778F9
		// (set) Token: 0x06002F26 RID: 12070 RVA: 0x00079701 File Offset: 0x00077901
		public List<CT_Reviewed> reviewed
		{
			get
			{
				return this.reviewedField;
			}
			set
			{
				this.reviewedField = value;
			}
		}

		// Token: 0x1700110D RID: 4365
		// (get) Token: 0x06002F27 RID: 12071 RVA: 0x0007970A File Offset: 0x0007790A
		// (set) Token: 0x06002F28 RID: 12072 RVA: 0x00079712 File Offset: 0x00077912
		public uint count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x1700110E RID: 4366
		// (get) Token: 0x06002F29 RID: 12073 RVA: 0x0007971B File Offset: 0x0007791B
		// (set) Token: 0x06002F2A RID: 12074 RVA: 0x00079723 File Offset: 0x00077923
		[XmlIgnore]
		public bool countSpecified
		{
			get
			{
				return this.countFieldSpecified;
			}
			set
			{
				this.countFieldSpecified = value;
			}
		}

		// Token: 0x04001E8C RID: 7820
		private List<CT_Reviewed> reviewedField;

		// Token: 0x04001E8D RID: 7821
		private uint countField;

		// Token: 0x04001E8E RID: 7822
		private bool countFieldSpecified;
	}
}
