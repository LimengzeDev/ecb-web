using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004BF RID: 1215
	public class CT_SheetIdMap
	{
		// Token: 0x06002F1A RID: 12058 RVA: 0x00079687 File Offset: 0x00077887
		public CT_SheetIdMap()
		{
			this.sheetIdField = new List<CT_SheetId>();
		}

		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x06002F1B RID: 12059 RVA: 0x0007969A File Offset: 0x0007789A
		// (set) Token: 0x06002F1C RID: 12060 RVA: 0x000796A2 File Offset: 0x000778A2
		public List<CT_SheetId> sheetId
		{
			get
			{
				return this.sheetIdField;
			}
			set
			{
				this.sheetIdField = value;
			}
		}

		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x06002F1D RID: 12061 RVA: 0x000796AB File Offset: 0x000778AB
		// (set) Token: 0x06002F1E RID: 12062 RVA: 0x000796B3 File Offset: 0x000778B3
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

		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x06002F1F RID: 12063 RVA: 0x000796BC File Offset: 0x000778BC
		// (set) Token: 0x06002F20 RID: 12064 RVA: 0x000796C4 File Offset: 0x000778C4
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

		// Token: 0x04001E88 RID: 7816
		private List<CT_SheetId> sheetIdField;

		// Token: 0x04001E89 RID: 7817
		private uint countField;

		// Token: 0x04001E8A RID: 7818
		private bool countFieldSpecified;
	}
}
