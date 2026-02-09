using System;

namespace ECB.PC.Model
{
	// Token: 0x02000016 RID: 22
	[Serializable]
	public class ecb_FunctionRoom
	{
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00003F04 File Offset: 0x00002104
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x00003EF8 File Offset: 0x000020F8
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

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x00003F28 File Offset: 0x00002128
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x00003F1C File Offset: 0x0000211C
		public int ColumnId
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

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x00003F4C File Offset: 0x0000214C
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x00003F40 File Offset: 0x00002140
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

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060001DB RID: 475 RVA: 0x00003F70 File Offset: 0x00002170
		// (set) Token: 0x060001DA RID: 474 RVA: 0x00003F64 File Offset: 0x00002164
		public string RoomName
		{
			get
			{
				return this._roomname;
			}
			set
			{
				this._roomname = value;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060001DD RID: 477 RVA: 0x00003F94 File Offset: 0x00002194
		// (set) Token: 0x060001DC RID: 476 RVA: 0x00003F88 File Offset: 0x00002188
		public string RoomAddress
		{
			get
			{
				return this._roomaddress;
			}
			set
			{
				this._roomaddress = value;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060001DF RID: 479 RVA: 0x00003FB8 File Offset: 0x000021B8
		// (set) Token: 0x060001DE RID: 478 RVA: 0x00003FAC File Offset: 0x000021AC
		public string ImgUrl
		{
			get
			{
				return this._imgurl;
			}
			set
			{
				this._imgurl = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x00003FDC File Offset: 0x000021DC
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x00003FD0 File Offset: 0x000021D0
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

		// Token: 0x040000E6 RID: 230
		private Guid _id;

		// Token: 0x040000E7 RID: 231
		private int _columnid;

		// Token: 0x040000E8 RID: 232
		private string _columnpath;

		// Token: 0x040000E9 RID: 233
		private string _roomname;

		// Token: 0x040000EA RID: 234
		private string _roomaddress;

		// Token: 0x040000EB RID: 235
		private string _imgurl;

		// Token: 0x040000EC RID: 236
		private Guid _placeid;
	}
}
