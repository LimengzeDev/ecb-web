using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004A2 RID: 1186
	public class CT_Top10
	{
		// Token: 0x06002E53 RID: 11859 RVA: 0x00077A35 File Offset: 0x00075C35
		public CT_Top10()
		{
			this.topField = true;
			this.percentField = false;
		}

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x06002E54 RID: 11860 RVA: 0x00077A4B File Offset: 0x00075C4B
		// (set) Token: 0x06002E55 RID: 11861 RVA: 0x00077A53 File Offset: 0x00075C53
		[DefaultValue(true)]
		public bool top
		{
			get
			{
				return this.topField;
			}
			set
			{
				this.topField = value;
			}
		}

		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x06002E56 RID: 11862 RVA: 0x00077A5C File Offset: 0x00075C5C
		// (set) Token: 0x06002E57 RID: 11863 RVA: 0x00077A64 File Offset: 0x00075C64
		[DefaultValue(false)]
		public bool percent
		{
			get
			{
				return this.percentField;
			}
			set
			{
				this.percentField = value;
			}
		}

		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x06002E58 RID: 11864 RVA: 0x00077A6D File Offset: 0x00075C6D
		// (set) Token: 0x06002E59 RID: 11865 RVA: 0x00077A75 File Offset: 0x00075C75
		public double val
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

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x06002E5A RID: 11866 RVA: 0x00077A7E File Offset: 0x00075C7E
		// (set) Token: 0x06002E5B RID: 11867 RVA: 0x00077A86 File Offset: 0x00075C86
		public double filterVal
		{
			get
			{
				return this.filterValField;
			}
			set
			{
				this.filterValField = value;
			}
		}

		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x06002E5C RID: 11868 RVA: 0x00077A8F File Offset: 0x00075C8F
		// (set) Token: 0x06002E5D RID: 11869 RVA: 0x00077A97 File Offset: 0x00075C97
		[XmlIgnore]
		public bool filterValSpecified
		{
			get
			{
				return this.filterValFieldSpecified;
			}
			set
			{
				this.filterValFieldSpecified = value;
			}
		}

		// Token: 0x04001DF2 RID: 7666
		private bool topField;

		// Token: 0x04001DF3 RID: 7667
		private bool percentField;

		// Token: 0x04001DF4 RID: 7668
		private double valField;

		// Token: 0x04001DF5 RID: 7669
		private double filterValField;

		// Token: 0x04001DF6 RID: 7670
		private bool filterValFieldSpecified;
	}
}
