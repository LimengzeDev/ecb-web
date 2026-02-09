using System;
using System.ComponentModel;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004C7 RID: 1223
	public class CT_RevisionComment
	{
		// Token: 0x06002F86 RID: 12166 RVA: 0x00079ADA File Offset: 0x00077CDA
		public CT_RevisionComment()
		{
			this.actionField = ST_RevisionAction.add;
			this.alwaysShowField = false;
			this.oldField = false;
			this.hiddenRowField = false;
			this.hiddenColumnField = false;
			this.oldLengthField = 0U;
			this.newLengthField = 0U;
		}

		// Token: 0x1700113A RID: 4410
		// (get) Token: 0x06002F87 RID: 12167 RVA: 0x00079B13 File Offset: 0x00077D13
		// (set) Token: 0x06002F88 RID: 12168 RVA: 0x00079B1B File Offset: 0x00077D1B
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

		// Token: 0x1700113B RID: 4411
		// (get) Token: 0x06002F89 RID: 12169 RVA: 0x00079B24 File Offset: 0x00077D24
		// (set) Token: 0x06002F8A RID: 12170 RVA: 0x00079B2C File Offset: 0x00077D2C
		public string cell
		{
			get
			{
				return this.cellField;
			}
			set
			{
				this.cellField = value;
			}
		}

		// Token: 0x1700113C RID: 4412
		// (get) Token: 0x06002F8B RID: 12171 RVA: 0x00079B35 File Offset: 0x00077D35
		// (set) Token: 0x06002F8C RID: 12172 RVA: 0x00079B3D File Offset: 0x00077D3D
		public string guid
		{
			get
			{
				return this.guidField;
			}
			set
			{
				this.guidField = value;
			}
		}

		// Token: 0x1700113D RID: 4413
		// (get) Token: 0x06002F8D RID: 12173 RVA: 0x00079B46 File Offset: 0x00077D46
		// (set) Token: 0x06002F8E RID: 12174 RVA: 0x00079B4E File Offset: 0x00077D4E
		[DefaultValue(ST_RevisionAction.add)]
		public ST_RevisionAction action
		{
			get
			{
				return this.actionField;
			}
			set
			{
				this.actionField = value;
			}
		}

		// Token: 0x1700113E RID: 4414
		// (get) Token: 0x06002F8F RID: 12175 RVA: 0x00079B57 File Offset: 0x00077D57
		// (set) Token: 0x06002F90 RID: 12176 RVA: 0x00079B5F File Offset: 0x00077D5F
		[DefaultValue(false)]
		public bool alwaysShow
		{
			get
			{
				return this.alwaysShowField;
			}
			set
			{
				this.alwaysShowField = value;
			}
		}

		// Token: 0x1700113F RID: 4415
		// (get) Token: 0x06002F91 RID: 12177 RVA: 0x00079B68 File Offset: 0x00077D68
		// (set) Token: 0x06002F92 RID: 12178 RVA: 0x00079B70 File Offset: 0x00077D70
		[DefaultValue(false)]
		public bool old
		{
			get
			{
				return this.oldField;
			}
			set
			{
				this.oldField = value;
			}
		}

		// Token: 0x17001140 RID: 4416
		// (get) Token: 0x06002F93 RID: 12179 RVA: 0x00079B79 File Offset: 0x00077D79
		// (set) Token: 0x06002F94 RID: 12180 RVA: 0x00079B81 File Offset: 0x00077D81
		[DefaultValue(false)]
		public bool hiddenRow
		{
			get
			{
				return this.hiddenRowField;
			}
			set
			{
				this.hiddenRowField = value;
			}
		}

		// Token: 0x17001141 RID: 4417
		// (get) Token: 0x06002F95 RID: 12181 RVA: 0x00079B8A File Offset: 0x00077D8A
		// (set) Token: 0x06002F96 RID: 12182 RVA: 0x00079B92 File Offset: 0x00077D92
		[DefaultValue(false)]
		public bool hiddenColumn
		{
			get
			{
				return this.hiddenColumnField;
			}
			set
			{
				this.hiddenColumnField = value;
			}
		}

		// Token: 0x17001142 RID: 4418
		// (get) Token: 0x06002F97 RID: 12183 RVA: 0x00079B9B File Offset: 0x00077D9B
		// (set) Token: 0x06002F98 RID: 12184 RVA: 0x00079BA3 File Offset: 0x00077DA3
		public string author
		{
			get
			{
				return this.authorField;
			}
			set
			{
				this.authorField = value;
			}
		}

		// Token: 0x17001143 RID: 4419
		// (get) Token: 0x06002F99 RID: 12185 RVA: 0x00079BAC File Offset: 0x00077DAC
		// (set) Token: 0x06002F9A RID: 12186 RVA: 0x00079BB4 File Offset: 0x00077DB4
		[DefaultValue(typeof(uint), "0")]
		public uint oldLength
		{
			get
			{
				return this.oldLengthField;
			}
			set
			{
				this.oldLengthField = value;
			}
		}

		// Token: 0x17001144 RID: 4420
		// (get) Token: 0x06002F9B RID: 12187 RVA: 0x00079BBD File Offset: 0x00077DBD
		// (set) Token: 0x06002F9C RID: 12188 RVA: 0x00079BC5 File Offset: 0x00077DC5
		[DefaultValue(typeof(uint), "0")]
		public uint newLength
		{
			get
			{
				return this.newLengthField;
			}
			set
			{
				this.newLengthField = value;
			}
		}

		// Token: 0x04001EBA RID: 7866
		private uint sheetIdField;

		// Token: 0x04001EBB RID: 7867
		private string cellField;

		// Token: 0x04001EBC RID: 7868
		private string guidField;

		// Token: 0x04001EBD RID: 7869
		private ST_RevisionAction actionField;

		// Token: 0x04001EBE RID: 7870
		private bool alwaysShowField;

		// Token: 0x04001EBF RID: 7871
		private bool oldField;

		// Token: 0x04001EC0 RID: 7872
		private bool hiddenRowField;

		// Token: 0x04001EC1 RID: 7873
		private bool hiddenColumnField;

		// Token: 0x04001EC2 RID: 7874
		private string authorField;

		// Token: 0x04001EC3 RID: 7875
		private uint oldLengthField;

		// Token: 0x04001EC4 RID: 7876
		private uint newLengthField;
	}
}
