using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000497 RID: 1175
	public class CT_CustomFilters
	{
		// Token: 0x06002E12 RID: 11794 RVA: 0x000777D3 File Offset: 0x000759D3
		public CT_CustomFilters()
		{
			this.customFilterField = new List<CT_CustomFilter>();
			this.andField = false;
		}

		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x06002E13 RID: 11795 RVA: 0x000777ED File Offset: 0x000759ED
		// (set) Token: 0x06002E14 RID: 11796 RVA: 0x000777F5 File Offset: 0x000759F5
		public List<CT_CustomFilter> customFilter
		{
			get
			{
				return this.customFilterField;
			}
			set
			{
				this.customFilterField = value;
			}
		}

		// Token: 0x170010AB RID: 4267
		// (get) Token: 0x06002E15 RID: 11797 RVA: 0x000777FE File Offset: 0x000759FE
		// (set) Token: 0x06002E16 RID: 11798 RVA: 0x00077806 File Offset: 0x00075A06
		[DefaultValue(false)]
		public bool and
		{
			get
			{
				return this.andField;
			}
			set
			{
				this.andField = value;
			}
		}

		// Token: 0x04001D91 RID: 7569
		private List<CT_CustomFilter> customFilterField;

		// Token: 0x04001D92 RID: 7570
		private bool andField;
	}
}
