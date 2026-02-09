using System;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004C0 RID: 1216
	public class CT_SheetId
	{
		// Token: 0x1700110B RID: 4363
		// (get) Token: 0x06002F21 RID: 12065 RVA: 0x000796CD File Offset: 0x000778CD
		// (set) Token: 0x06002F22 RID: 12066 RVA: 0x000796D5 File Offset: 0x000778D5
		public uint val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x04001E8B RID: 7819
		private uint valField;
	}
}
