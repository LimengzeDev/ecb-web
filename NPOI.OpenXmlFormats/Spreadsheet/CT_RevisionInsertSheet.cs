using System;
using System.ComponentModel;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004CC RID: 1228
	public class CT_RevisionInsertSheet
	{
		// Token: 0x06002FF8 RID: 12280 RVA: 0x00079F48 File Offset: 0x00078148
		public CT_RevisionInsertSheet()
		{
			this.uaField = false;
			this.raField = false;
		}

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x06002FF9 RID: 12281 RVA: 0x00079F5E File Offset: 0x0007815E
		// (set) Token: 0x06002FFA RID: 12282 RVA: 0x00079F66 File Offset: 0x00078166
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

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x06002FFB RID: 12283 RVA: 0x00079F6F File Offset: 0x0007816F
		// (set) Token: 0x06002FFC RID: 12284 RVA: 0x00079F77 File Offset: 0x00078177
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

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x06002FFD RID: 12285 RVA: 0x00079F80 File Offset: 0x00078180
		// (set) Token: 0x06002FFE RID: 12286 RVA: 0x00079F88 File Offset: 0x00078188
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

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x06002FFF RID: 12287 RVA: 0x00079F91 File Offset: 0x00078191
		// (set) Token: 0x06003000 RID: 12288 RVA: 0x00079F99 File Offset: 0x00078199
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

		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x06003001 RID: 12289 RVA: 0x00079FA2 File Offset: 0x000781A2
		// (set) Token: 0x06003002 RID: 12290 RVA: 0x00079FAA File Offset: 0x000781AA
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x06003003 RID: 12291 RVA: 0x00079FB3 File Offset: 0x000781B3
		// (set) Token: 0x06003004 RID: 12292 RVA: 0x00079FBB File Offset: 0x000781BB
		public uint sheetPosition
		{
			get
			{
				return this.sheetPositionField;
			}
			set
			{
				this.sheetPositionField = value;
			}
		}

		// Token: 0x04001EF4 RID: 7924
		private uint rIdField;

		// Token: 0x04001EF5 RID: 7925
		private bool uaField;

		// Token: 0x04001EF6 RID: 7926
		private bool raField;

		// Token: 0x04001EF7 RID: 7927
		private uint sheetIdField;

		// Token: 0x04001EF8 RID: 7928
		private string nameField;

		// Token: 0x04001EF9 RID: 7929
		private uint sheetPositionField;
	}
}
