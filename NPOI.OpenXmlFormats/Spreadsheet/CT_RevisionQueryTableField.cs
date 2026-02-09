using System;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004D0 RID: 1232
	public class CT_RevisionQueryTableField
	{
		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x0600302F RID: 12335 RVA: 0x0007A16B File Offset: 0x0007836B
		// (set) Token: 0x06003030 RID: 12336 RVA: 0x0007A173 File Offset: 0x00078373
		public uint sheetId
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

		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x06003031 RID: 12337 RVA: 0x0007A17C File Offset: 0x0007837C
		// (set) Token: 0x06003032 RID: 12338 RVA: 0x0007A184 File Offset: 0x00078384
		public string @ref
		{
			get
			{
				return this.refField;
			}
			set
			{
				this.refField = value;
			}
		}

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x06003033 RID: 12339 RVA: 0x0007A18D File Offset: 0x0007838D
		// (set) Token: 0x06003034 RID: 12340 RVA: 0x0007A195 File Offset: 0x00078395
		public uint fieldId
		{
			get
			{
				return this.fieldIdField;
			}
			set
			{
				this.fieldIdField = value;
			}
		}

		// Token: 0x04001F14 RID: 7956
		private uint sheetIdField;

		// Token: 0x04001F15 RID: 7957
		private string refField;

		// Token: 0x04001F16 RID: 7958
		private uint fieldIdField;
	}
}
