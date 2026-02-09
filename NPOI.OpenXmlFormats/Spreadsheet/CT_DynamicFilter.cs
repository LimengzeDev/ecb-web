using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200049A RID: 1178
	public class CT_DynamicFilter
	{
		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x06002E1C RID: 11804 RVA: 0x00077840 File Offset: 0x00075A40
		// (set) Token: 0x06002E1D RID: 11805 RVA: 0x00077848 File Offset: 0x00075A48
		public ST_DynamicFilterType type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x06002E1E RID: 11806 RVA: 0x00077851 File Offset: 0x00075A51
		// (set) Token: 0x06002E1F RID: 11807 RVA: 0x00077859 File Offset: 0x00075A59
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

		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x06002E20 RID: 11808 RVA: 0x00077862 File Offset: 0x00075A62
		// (set) Token: 0x06002E21 RID: 11809 RVA: 0x0007786A File Offset: 0x00075A6A
		[XmlIgnore]
		public bool valSpecified
		{
			get
			{
				return this.valFieldSpecified;
			}
			set
			{
				this.valFieldSpecified = value;
			}
		}

		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x06002E22 RID: 11810 RVA: 0x00077873 File Offset: 0x00075A73
		// (set) Token: 0x06002E23 RID: 11811 RVA: 0x0007787B File Offset: 0x00075A7B
		public double maxVal
		{
			get
			{
				return this.maxValField;
			}
			set
			{
				this.maxValField = value;
			}
		}

		// Token: 0x170010B2 RID: 4274
		// (get) Token: 0x06002E24 RID: 11812 RVA: 0x00077884 File Offset: 0x00075A84
		// (set) Token: 0x06002E25 RID: 11813 RVA: 0x0007788C File Offset: 0x00075A8C
		[XmlIgnore]
		public bool maxValSpecified
		{
			get
			{
				return this.maxValFieldSpecified;
			}
			set
			{
				this.maxValFieldSpecified = value;
			}
		}

		// Token: 0x04001D9C RID: 7580
		private ST_DynamicFilterType typeField;

		// Token: 0x04001D9D RID: 7581
		private double valField;

		// Token: 0x04001D9E RID: 7582
		private bool valFieldSpecified;

		// Token: 0x04001D9F RID: 7583
		private double maxValField;

		// Token: 0x04001DA0 RID: 7584
		private bool maxValFieldSpecified;
	}
}
