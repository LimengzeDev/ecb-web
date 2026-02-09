using System;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200049D RID: 1181
	public class CT_Filter
	{
		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x06002E30 RID: 11824 RVA: 0x0007790D File Offset: 0x00075B0D
		// (set) Token: 0x06002E31 RID: 11825 RVA: 0x00077915 File Offset: 0x00075B15
		public string val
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

		// Token: 0x04001DC9 RID: 7625
		private string valField;
	}
}
