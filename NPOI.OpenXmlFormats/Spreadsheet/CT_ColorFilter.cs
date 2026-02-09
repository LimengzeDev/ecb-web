using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000496 RID: 1174
	public class CT_ColorFilter
	{
		// Token: 0x06002E0B RID: 11787 RVA: 0x00077791 File Offset: 0x00075991
		public CT_ColorFilter()
		{
			this.cellColorField = true;
		}

		// Token: 0x170010A7 RID: 4263
		// (get) Token: 0x06002E0C RID: 11788 RVA: 0x000777A0 File Offset: 0x000759A0
		// (set) Token: 0x06002E0D RID: 11789 RVA: 0x000777A8 File Offset: 0x000759A8
		public uint dxfId
		{
			get
			{
				return this.dxfIdField;
			}
			set
			{
				this.dxfIdField = value;
			}
		}

		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x06002E0E RID: 11790 RVA: 0x000777B1 File Offset: 0x000759B1
		// (set) Token: 0x06002E0F RID: 11791 RVA: 0x000777B9 File Offset: 0x000759B9
		[XmlIgnore]
		public bool dxfIdSpecified
		{
			get
			{
				return this.dxfIdFieldSpecified;
			}
			set
			{
				this.dxfIdFieldSpecified = value;
			}
		}

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x06002E10 RID: 11792 RVA: 0x000777C2 File Offset: 0x000759C2
		// (set) Token: 0x06002E11 RID: 11793 RVA: 0x000777CA File Offset: 0x000759CA
		[DefaultValue(true)]
		public bool cellColor
		{
			get
			{
				return this.cellColorField;
			}
			set
			{
				this.cellColorField = value;
			}
		}

		// Token: 0x04001D8E RID: 7566
		private uint dxfIdField;

		// Token: 0x04001D8F RID: 7567
		private bool dxfIdFieldSpecified;

		// Token: 0x04001D90 RID: 7568
		private bool cellColorField;
	}
}
