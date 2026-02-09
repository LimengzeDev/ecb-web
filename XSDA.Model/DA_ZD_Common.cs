using System;

namespace XSDA.Model
{
	// Token: 0x02000017 RID: 23
	[Serializable]
	public class DA_ZD_Common
	{
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000304A File Offset: 0x0000124A
		// (set) Token: 0x060001DA RID: 474 RVA: 0x00003041 File Offset: 0x00001241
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

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00003052 File Offset: 0x00001252
		// (set) Token: 0x060001DD RID: 477 RVA: 0x0000305A File Offset: 0x0000125A
		public Guid CommonTypeId
		{
			get
			{
				return this._commonTypeid;
			}
			set
			{
				this._commonTypeid = value;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000306C File Offset: 0x0000126C
		// (set) Token: 0x060001DE RID: 478 RVA: 0x00003063 File Offset: 0x00001263
		public string ItemText
		{
			get
			{
				return this._itemtext;
			}
			set
			{
				this._itemtext = value;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000307D File Offset: 0x0000127D
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x00003074 File Offset: 0x00001274
		public string ItemValue
		{
			get
			{
				return this._itemvalue;
			}
			set
			{
				this._itemvalue = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000308E File Offset: 0x0000128E
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x00003085 File Offset: 0x00001285
		public int? SchoolColumnId
		{
			get
			{
				return this._schoolcolumnid;
			}
			set
			{
				this._schoolcolumnid = value;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000309F File Offset: 0x0000129F
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x00003096 File Offset: 0x00001296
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

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x000030B0 File Offset: 0x000012B0
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x000030A7 File Offset: 0x000012A7
		public Guid CreatorUserId
		{
			get
			{
				return this._creatoruserid;
			}
			set
			{
				this._creatoruserid = value;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x000030C1 File Offset: 0x000012C1
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x000030B8 File Offset: 0x000012B8
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060001EB RID: 491 RVA: 0x000030D2 File Offset: 0x000012D2
		// (set) Token: 0x060001EA RID: 490 RVA: 0x000030C9 File Offset: 0x000012C9
		public Guid ModifyUserId
		{
			get
			{
				return this._modifyuserid;
			}
			set
			{
				this._modifyuserid = value;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060001ED RID: 493 RVA: 0x000030E3 File Offset: 0x000012E3
		// (set) Token: 0x060001EC RID: 492 RVA: 0x000030DA File Offset: 0x000012DA
		public DateTime? ModifyTime
		{
			get
			{
				return this._modifytime;
			}
			set
			{
				this._modifytime = value;
			}
		}

		// Token: 0x040000E2 RID: 226
		private Guid _id;

		// Token: 0x040000E3 RID: 227
		private Guid _commonTypeid;

		// Token: 0x040000E4 RID: 228
		private string _itemtext;

		// Token: 0x040000E5 RID: 229
		private string _itemvalue;

		// Token: 0x040000E6 RID: 230
		private int? _schoolcolumnid;

		// Token: 0x040000E7 RID: 231
		private int? _orderid;

		// Token: 0x040000E8 RID: 232
		private Guid _creatoruserid;

		// Token: 0x040000E9 RID: 233
		private DateTime? _createtime;

		// Token: 0x040000EA RID: 234
		private Guid _modifyuserid;

		// Token: 0x040000EB RID: 235
		private DateTime? _modifytime;
	}
}
