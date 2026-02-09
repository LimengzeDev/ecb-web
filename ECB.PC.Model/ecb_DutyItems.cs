using System;

namespace ECB.PC.Model
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class ecb_DutyItems
	{
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00003CA0 File Offset: 0x00001EA0
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x00003C94 File Offset: 0x00001E94
		public Guid id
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

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00003CC4 File Offset: 0x00001EC4
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x00003CB8 File Offset: 0x00001EB8
		public int? ColumnID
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

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00003CE8 File Offset: 0x00001EE8
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x00003CDC File Offset: 0x00001EDC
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

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00003D0C File Offset: 0x00001F0C
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x00003D00 File Offset: 0x00001F00
		public Guid ClassId
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00003D30 File Offset: 0x00001F30
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x00003D24 File Offset: 0x00001F24
		public string ItemName
		{
			get
			{
				return this._itemname;
			}
			set
			{
				this._itemname = value;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00003D54 File Offset: 0x00001F54
		// (set) Token: 0x060001BA RID: 442 RVA: 0x00003D48 File Offset: 0x00001F48
		public int? Num
		{
			get
			{
				return this._num;
			}
			set
			{
				this._num = value;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00003D78 File Offset: 0x00001F78
		// (set) Token: 0x060001BC RID: 444 RVA: 0x00003D6C File Offset: 0x00001F6C
		public int? OrderId
		{
			get
			{
				return this._orderid;
			}
			set
			{
				this._orderid = value;
			}
		}

		// Token: 0x040000D5 RID: 213
		private Guid _id;

		// Token: 0x040000D6 RID: 214
		private int? _columnid;

		// Token: 0x040000D7 RID: 215
		private string _columnpath;

		// Token: 0x040000D8 RID: 216
		private Guid _classid;

		// Token: 0x040000D9 RID: 217
		private string _itemname;

		// Token: 0x040000DA RID: 218
		private int? _num;

		// Token: 0x040000DB RID: 219
		private int? _orderid;
	}
}
