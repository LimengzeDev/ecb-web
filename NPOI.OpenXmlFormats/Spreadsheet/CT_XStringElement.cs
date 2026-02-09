using System;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004AB RID: 1195
	public class CT_XStringElement
	{
		// Token: 0x170010E3 RID: 4323
		// (get) Token: 0x06002E9A RID: 11930 RVA: 0x0007844C File Offset: 0x0007664C
		// (set) Token: 0x06002E9B RID: 11931 RVA: 0x00078454 File Offset: 0x00076654
		public string v
		{
			get
			{
				return this.vField;
			}
			set
			{
				this.vField = value;
			}
		}

		// Token: 0x04001E1D RID: 7709
		private string vField;
	}
}
