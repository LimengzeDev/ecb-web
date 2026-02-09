using System;
using System.ComponentModel;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000498 RID: 1176
	public class CT_CustomFilter
	{
		// Token: 0x06002E17 RID: 11799 RVA: 0x0007780F File Offset: 0x00075A0F
		public CT_CustomFilter()
		{
			this.operatorField = ST_FilterOperator.equal;
		}

		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x06002E18 RID: 11800 RVA: 0x0007781E File Offset: 0x00075A1E
		// (set) Token: 0x06002E19 RID: 11801 RVA: 0x00077826 File Offset: 0x00075A26
		[DefaultValue(ST_FilterOperator.equal)]
		public ST_FilterOperator @operator
		{
			get
			{
				return this.operatorField;
			}
			set
			{
				this.operatorField = value;
			}
		}

		// Token: 0x170010AD RID: 4269
		// (get) Token: 0x06002E1A RID: 11802 RVA: 0x0007782F File Offset: 0x00075A2F
		// (set) Token: 0x06002E1B RID: 11803 RVA: 0x00077837 File Offset: 0x00075A37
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

		// Token: 0x04001D93 RID: 7571
		private ST_FilterOperator operatorField;

		// Token: 0x04001D94 RID: 7572
		private string valField;
	}
}
