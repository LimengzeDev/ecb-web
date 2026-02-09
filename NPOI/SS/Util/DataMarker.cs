using System;
using NPOI.SS.UserModel;

namespace NPOI.SS.Util
{
	// Token: 0x02000300 RID: 768
	public class DataMarker
	{
		// Token: 0x06001CEC RID: 7404 RVA: 0x00064EA3 File Offset: 0x000630A3
		public DataMarker(ISheet sheet, CellRangeAddress range)
		{
			this.sheet = sheet;
			this.range = range;
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06001CED RID: 7405 RVA: 0x00064EB9 File Offset: 0x000630B9
		// (set) Token: 0x06001CEE RID: 7406 RVA: 0x00064EC1 File Offset: 0x000630C1
		public ISheet Sheet
		{
			get
			{
				return this.sheet;
			}
			set
			{
				this.sheet = value;
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06001CEF RID: 7407 RVA: 0x00064ECA File Offset: 0x000630CA
		// (set) Token: 0x06001CF0 RID: 7408 RVA: 0x00064ED2 File Offset: 0x000630D2
		public CellRangeAddress Range
		{
			get
			{
				return this.range;
			}
			set
			{
				this.range = value;
			}
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x00064EDC File Offset: 0x000630DC
		public string FormatAsString()
		{
			string sheetName = (this.sheet == null) ? null : this.sheet.SheetName;
			if (this.range == null)
			{
				return null;
			}
			return this.range.FormatAsString(sheetName, true);
		}

		// Token: 0x0400107C RID: 4220
		private ISheet sheet;

		// Token: 0x0400107D RID: 4221
		private CellRangeAddress range;
	}
}
