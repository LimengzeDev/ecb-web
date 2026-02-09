using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004D1 RID: 1233
	public class CT_RevisionRowColumn
	{
		// Token: 0x06003036 RID: 12342 RVA: 0x0007A1A6 File Offset: 0x000783A6
		public CT_RevisionRowColumn()
		{
			this.itemsField = new List<object>();
			this.uaField = false;
			this.raField = false;
			this.eolField = false;
			this.edgeField = false;
		}

		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x06003037 RID: 12343 RVA: 0x0007A1D5 File Offset: 0x000783D5
		// (set) Token: 0x06003038 RID: 12344 RVA: 0x0007A1DD File Offset: 0x000783DD
		public List<object> Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x06003039 RID: 12345 RVA: 0x0007A1E6 File Offset: 0x000783E6
		// (set) Token: 0x0600303A RID: 12346 RVA: 0x0007A1EE File Offset: 0x000783EE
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

		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x0600303B RID: 12347 RVA: 0x0007A1F7 File Offset: 0x000783F7
		// (set) Token: 0x0600303C RID: 12348 RVA: 0x0007A1FF File Offset: 0x000783FF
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

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x0600303D RID: 12349 RVA: 0x0007A208 File Offset: 0x00078408
		// (set) Token: 0x0600303E RID: 12350 RVA: 0x0007A210 File Offset: 0x00078410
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

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x0600303F RID: 12351 RVA: 0x0007A219 File Offset: 0x00078419
		// (set) Token: 0x06003040 RID: 12352 RVA: 0x0007A221 File Offset: 0x00078421
		public uint sId
		{
			get
			{
				return this.sIdField;
			}
			set
			{
				this.sIdField = value;
			}
		}

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x06003041 RID: 12353 RVA: 0x0007A22A File Offset: 0x0007842A
		// (set) Token: 0x06003042 RID: 12354 RVA: 0x0007A232 File Offset: 0x00078432
		[DefaultValue(false)]
		public bool eol
		{
			get
			{
				return this.eolField;
			}
			set
			{
				this.eolField = value;
			}
		}

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x06003043 RID: 12355 RVA: 0x0007A23B File Offset: 0x0007843B
		// (set) Token: 0x06003044 RID: 12356 RVA: 0x0007A243 File Offset: 0x00078443
		public string @ref
		{
			get
			{
				return this.refField;
			}
			set
			{
				this.refField = value;
			}
		}

		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x06003045 RID: 12357 RVA: 0x0007A24C File Offset: 0x0007844C
		// (set) Token: 0x06003046 RID: 12358 RVA: 0x0007A254 File Offset: 0x00078454
		public ST_rwColActionType action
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

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x06003047 RID: 12359 RVA: 0x0007A25D File Offset: 0x0007845D
		// (set) Token: 0x06003048 RID: 12360 RVA: 0x0007A265 File Offset: 0x00078465
		[DefaultValue(false)]
		public bool edge
		{
			get
			{
				return this.edgeField;
			}
			set
			{
				this.edgeField = value;
			}
		}

		// Token: 0x04001F17 RID: 7959
		private List<object> itemsField;

		// Token: 0x04001F18 RID: 7960
		private uint rIdField;

		// Token: 0x04001F19 RID: 7961
		private bool uaField;

		// Token: 0x04001F1A RID: 7962
		private bool raField;

		// Token: 0x04001F1B RID: 7963
		private uint sIdField;

		// Token: 0x04001F1C RID: 7964
		private bool eolField;

		// Token: 0x04001F1D RID: 7965
		private string refField;

		// Token: 0x04001F1E RID: 7966
		private ST_rwColActionType actionField;

		// Token: 0x04001F1F RID: 7967
		private bool edgeField;
	}
}
