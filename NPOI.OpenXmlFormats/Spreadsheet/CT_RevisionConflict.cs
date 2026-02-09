using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004C6 RID: 1222
	public class CT_RevisionConflict
	{
		// Token: 0x06002F7B RID: 12155 RVA: 0x00079A6F File Offset: 0x00077C6F
		public CT_RevisionConflict()
		{
			this.uaField = false;
			this.raField = false;
		}

		// Token: 0x17001135 RID: 4405
		// (get) Token: 0x06002F7C RID: 12156 RVA: 0x00079A85 File Offset: 0x00077C85
		// (set) Token: 0x06002F7D RID: 12157 RVA: 0x00079A8D File Offset: 0x00077C8D
		public uint rId
		{
			get
			{
				return this.rIdField;
			}
			set
			{
				this.rIdField = value;
			}
		}

		// Token: 0x17001136 RID: 4406
		// (get) Token: 0x06002F7E RID: 12158 RVA: 0x00079A96 File Offset: 0x00077C96
		// (set) Token: 0x06002F7F RID: 12159 RVA: 0x00079A9E File Offset: 0x00077C9E
		[DefaultValue(false)]
		public bool ua
		{
			get
			{
				return this.uaField;
			}
			set
			{
				this.uaField = value;
			}
		}

		// Token: 0x17001137 RID: 4407
		// (get) Token: 0x06002F80 RID: 12160 RVA: 0x00079AA7 File Offset: 0x00077CA7
		// (set) Token: 0x06002F81 RID: 12161 RVA: 0x00079AAF File Offset: 0x00077CAF
		[DefaultValue(false)]
		public bool ra
		{
			get
			{
				return this.raField;
			}
			set
			{
				this.raField = value;
			}
		}

		// Token: 0x17001138 RID: 4408
		// (get) Token: 0x06002F82 RID: 12162 RVA: 0x00079AB8 File Offset: 0x00077CB8
		// (set) Token: 0x06002F83 RID: 12163 RVA: 0x00079AC0 File Offset: 0x00077CC0
		public uint sheetId
		{
			get
			{
				return this.sheetIdField;
			}
			set
			{
				this.sheetIdField = value;
			}
		}

		// Token: 0x17001139 RID: 4409
		// (get) Token: 0x06002F84 RID: 12164 RVA: 0x00079AC9 File Offset: 0x00077CC9
		// (set) Token: 0x06002F85 RID: 12165 RVA: 0x00079AD1 File Offset: 0x00077CD1
		[XmlIgnore]
		public bool sheetIdSpecified
		{
			get
			{
				return this.sheetIdFieldSpecified;
			}
			set
			{
				this.sheetIdFieldSpecified = value;
			}
		}

		// Token: 0x04001EB5 RID: 7861
		private uint rIdField;

		// Token: 0x04001EB6 RID: 7862
		private bool uaField;

		// Token: 0x04001EB7 RID: 7863
		private bool raField;

		// Token: 0x04001EB8 RID: 7864
		private uint sheetIdField;

		// Token: 0x04001EB9 RID: 7865
		private bool sheetIdFieldSpecified;
	}
}
