using System;

namespace ECB.PC.Model
{
	// Token: 0x0200001C RID: 28
	[Serializable]
	public class ecb_loupai_info
	{
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000235 RID: 565 RVA: 0x00004558 File Offset: 0x00002758
		// (set) Token: 0x06000234 RID: 564 RVA: 0x0000454C File Offset: 0x0000274C
		public Guid ID
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000237 RID: 567 RVA: 0x0000457C File Offset: 0x0000277C
		// (set) Token: 0x06000236 RID: 566 RVA: 0x00004570 File Offset: 0x00002770
		public int? ColumnId
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000239 RID: 569 RVA: 0x000045A0 File Offset: 0x000027A0
		// (set) Token: 0x06000238 RID: 568 RVA: 0x00004594 File Offset: 0x00002794
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600023B RID: 571 RVA: 0x000045C4 File Offset: 0x000027C4
		// (set) Token: 0x0600023A RID: 570 RVA: 0x000045B8 File Offset: 0x000027B8
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600023D RID: 573 RVA: 0x000045E8 File Offset: 0x000027E8
		// (set) Token: 0x0600023C RID: 572 RVA: 0x000045DC File Offset: 0x000027DC
		public string Address
		{
			get
			{
				return this._address;
			}
			set
			{
				this._address = value;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600023F RID: 575 RVA: 0x0000460C File Offset: 0x0000280C
		// (set) Token: 0x0600023E RID: 574 RVA: 0x00004600 File Offset: 0x00002800
		public Guid PlaceId
		{
			get
			{
				return this._placeid;
			}
			set
			{
				this._placeid = value;
			}
		}

		// Token: 0x04000113 RID: 275
		private Guid _id;

		// Token: 0x04000114 RID: 276
		private int? _columnid;

		// Token: 0x04000115 RID: 277
		private string _columnpath;

		// Token: 0x04000116 RID: 278
		private string _name;

		// Token: 0x04000117 RID: 279
		private string _address;

		// Token: 0x04000118 RID: 280
		private Guid _placeid;
	}
}
