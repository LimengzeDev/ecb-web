using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200049C RID: 1180
	public class CT_Filters
	{
		// Token: 0x06002E27 RID: 11815 RVA: 0x0007789D File Offset: 0x00075A9D
		public CT_Filters()
		{
			this.dateGroupItemField = new List<CT_DateGroupItem>();
			this.filterField = new List<CT_Filter>();
			this.blankField = false;
			this.calendarTypeField = ST_CalendarType.none;
		}

		// Token: 0x170010B3 RID: 4275
		// (get) Token: 0x06002E28 RID: 11816 RVA: 0x000778C9 File Offset: 0x00075AC9
		// (set) Token: 0x06002E29 RID: 11817 RVA: 0x000778D1 File Offset: 0x00075AD1
		public List<CT_Filter> filter
		{
			get
			{
				return this.filterField;
			}
			set
			{
				this.filterField = value;
			}
		}

		// Token: 0x170010B4 RID: 4276
		// (get) Token: 0x06002E2A RID: 11818 RVA: 0x000778DA File Offset: 0x00075ADA
		// (set) Token: 0x06002E2B RID: 11819 RVA: 0x000778E2 File Offset: 0x00075AE2
		public List<CT_DateGroupItem> dateGroupItem
		{
			get
			{
				return this.dateGroupItemField;
			}
			set
			{
				this.dateGroupItemField = value;
			}
		}

		// Token: 0x170010B5 RID: 4277
		// (get) Token: 0x06002E2C RID: 11820 RVA: 0x000778EB File Offset: 0x00075AEB
		// (set) Token: 0x06002E2D RID: 11821 RVA: 0x000778F3 File Offset: 0x00075AF3
		[DefaultValue(false)]
		public bool blank
		{
			get
			{
				return this.blankField;
			}
			set
			{
				this.blankField = value;
			}
		}

		// Token: 0x170010B6 RID: 4278
		// (get) Token: 0x06002E2E RID: 11822 RVA: 0x000778FC File Offset: 0x00075AFC
		// (set) Token: 0x06002E2F RID: 11823 RVA: 0x00077904 File Offset: 0x00075B04
		[DefaultValue(ST_CalendarType.none)]
		public ST_CalendarType calendarType
		{
			get
			{
				return this.calendarTypeField;
			}
			set
			{
				this.calendarTypeField = value;
			}
		}

		// Token: 0x04001DC5 RID: 7621
		private List<CT_Filter> filterField;

		// Token: 0x04001DC6 RID: 7622
		private List<CT_DateGroupItem> dateGroupItemField;

		// Token: 0x04001DC7 RID: 7623
		private bool blankField;

		// Token: 0x04001DC8 RID: 7624
		private ST_CalendarType calendarTypeField;
	}
}
