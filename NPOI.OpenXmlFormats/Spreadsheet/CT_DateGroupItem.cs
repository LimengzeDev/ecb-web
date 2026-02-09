using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200049E RID: 1182
	public class CT_DateGroupItem
	{
		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x06002E33 RID: 11827 RVA: 0x00077926 File Offset: 0x00075B26
		// (set) Token: 0x06002E34 RID: 11828 RVA: 0x0007792E File Offset: 0x00075B2E
		public ushort year
		{
			get
			{
				return this.yearField;
			}
			set
			{
				this.yearField = value;
			}
		}

		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x06002E35 RID: 11829 RVA: 0x00077937 File Offset: 0x00075B37
		// (set) Token: 0x06002E36 RID: 11830 RVA: 0x0007793F File Offset: 0x00075B3F
		public ushort month
		{
			get
			{
				return this.monthField;
			}
			set
			{
				this.monthField = value;
			}
		}

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x06002E37 RID: 11831 RVA: 0x00077948 File Offset: 0x00075B48
		// (set) Token: 0x06002E38 RID: 11832 RVA: 0x00077950 File Offset: 0x00075B50
		[XmlIgnore]
		public bool monthSpecified
		{
			get
			{
				return this.monthFieldSpecified;
			}
			set
			{
				this.monthFieldSpecified = value;
			}
		}

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x06002E39 RID: 11833 RVA: 0x00077959 File Offset: 0x00075B59
		// (set) Token: 0x06002E3A RID: 11834 RVA: 0x00077961 File Offset: 0x00075B61
		public ushort day
		{
			get
			{
				return this.dayField;
			}
			set
			{
				this.dayField = value;
			}
		}

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x06002E3B RID: 11835 RVA: 0x0007796A File Offset: 0x00075B6A
		// (set) Token: 0x06002E3C RID: 11836 RVA: 0x00077972 File Offset: 0x00075B72
		[XmlIgnore]
		public bool daySpecified
		{
			get
			{
				return this.dayFieldSpecified;
			}
			set
			{
				this.dayFieldSpecified = value;
			}
		}

		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x06002E3D RID: 11837 RVA: 0x0007797B File Offset: 0x00075B7B
		// (set) Token: 0x06002E3E RID: 11838 RVA: 0x00077983 File Offset: 0x00075B83
		public ushort hour
		{
			get
			{
				return this.hourField;
			}
			set
			{
				this.hourField = value;
			}
		}

		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x06002E3F RID: 11839 RVA: 0x0007798C File Offset: 0x00075B8C
		// (set) Token: 0x06002E40 RID: 11840 RVA: 0x00077994 File Offset: 0x00075B94
		[XmlIgnore]
		public bool hourSpecified
		{
			get
			{
				return this.hourFieldSpecified;
			}
			set
			{
				this.hourFieldSpecified = value;
			}
		}

		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x06002E41 RID: 11841 RVA: 0x0007799D File Offset: 0x00075B9D
		// (set) Token: 0x06002E42 RID: 11842 RVA: 0x000779A5 File Offset: 0x00075BA5
		public ushort minute
		{
			get
			{
				return this.minuteField;
			}
			set
			{
				this.minuteField = value;
			}
		}

		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x06002E43 RID: 11843 RVA: 0x000779AE File Offset: 0x00075BAE
		// (set) Token: 0x06002E44 RID: 11844 RVA: 0x000779B6 File Offset: 0x00075BB6
		[XmlIgnore]
		public bool minuteSpecified
		{
			get
			{
				return this.minuteFieldSpecified;
			}
			set
			{
				this.minuteFieldSpecified = value;
			}
		}

		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x06002E45 RID: 11845 RVA: 0x000779BF File Offset: 0x00075BBF
		// (set) Token: 0x06002E46 RID: 11846 RVA: 0x000779C7 File Offset: 0x00075BC7
		public ushort second
		{
			get
			{
				return this.secondField;
			}
			set
			{
				this.secondField = value;
			}
		}

		// Token: 0x170010C2 RID: 4290
		// (get) Token: 0x06002E47 RID: 11847 RVA: 0x000779D0 File Offset: 0x00075BD0
		// (set) Token: 0x06002E48 RID: 11848 RVA: 0x000779D8 File Offset: 0x00075BD8
		[XmlIgnore]
		public bool secondSpecified
		{
			get
			{
				return this.secondFieldSpecified;
			}
			set
			{
				this.secondFieldSpecified = value;
			}
		}

		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x06002E49 RID: 11849 RVA: 0x000779E1 File Offset: 0x00075BE1
		// (set) Token: 0x06002E4A RID: 11850 RVA: 0x000779E9 File Offset: 0x00075BE9
		public ST_DateTimeGrouping dateTimeGrouping
		{
			get
			{
				return this.dateTimeGroupingField;
			}
			set
			{
				this.dateTimeGroupingField = value;
			}
		}

		// Token: 0x04001DCA RID: 7626
		private ushort yearField;

		// Token: 0x04001DCB RID: 7627
		private ushort monthField;

		// Token: 0x04001DCC RID: 7628
		private bool monthFieldSpecified;

		// Token: 0x04001DCD RID: 7629
		private ushort dayField;

		// Token: 0x04001DCE RID: 7630
		private bool dayFieldSpecified;

		// Token: 0x04001DCF RID: 7631
		private ushort hourField;

		// Token: 0x04001DD0 RID: 7632
		private bool hourFieldSpecified;

		// Token: 0x04001DD1 RID: 7633
		private ushort minuteField;

		// Token: 0x04001DD2 RID: 7634
		private bool minuteFieldSpecified;

		// Token: 0x04001DD3 RID: 7635
		private ushort secondField;

		// Token: 0x04001DD4 RID: 7636
		private bool secondFieldSpecified;

		// Token: 0x04001DD5 RID: 7637
		private ST_DateTimeGrouping dateTimeGroupingField;
	}
}
