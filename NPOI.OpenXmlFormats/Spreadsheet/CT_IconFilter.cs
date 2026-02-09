using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004A0 RID: 1184
	public class CT_IconFilter
	{
		// Token: 0x170010C4 RID: 4292
		// (get) Token: 0x06002E4C RID: 11852 RVA: 0x000779FA File Offset: 0x00075BFA
		// (set) Token: 0x06002E4D RID: 11853 RVA: 0x00077A02 File Offset: 0x00075C02
		public ST_IconSetType iconSet
		{
			get
			{
				return this.iconSetField;
			}
			set
			{
				this.iconSetField = value;
			}
		}

		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x06002E4E RID: 11854 RVA: 0x00077A0B File Offset: 0x00075C0B
		// (set) Token: 0x06002E4F RID: 11855 RVA: 0x00077A13 File Offset: 0x00075C13
		public uint iconId
		{
			get
			{
				return this.iconIdField;
			}
			set
			{
				this.iconIdField = value;
			}
		}

		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x06002E50 RID: 11856 RVA: 0x00077A1C File Offset: 0x00075C1C
		// (set) Token: 0x06002E51 RID: 11857 RVA: 0x00077A24 File Offset: 0x00075C24
		[XmlIgnore]
		public bool iconIdSpecified
		{
			get
			{
				return this.iconIdFieldSpecified;
			}
			set
			{
				this.iconIdFieldSpecified = value;
			}
		}

		// Token: 0x04001DDD RID: 7645
		private ST_IconSetType iconSetField;

		// Token: 0x04001DDE RID: 7646
		private uint iconIdField;

		// Token: 0x04001DDF RID: 7647
		private bool iconIdFieldSpecified;
	}
}
