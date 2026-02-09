using System;

namespace XSDA.Model
{
	// Token: 0x02000016 RID: 22
	[Serializable]
	public class DA_ZD_CommentItems
	{
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00002FBA File Offset: 0x000011BA
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x00002FB1 File Offset: 0x000011B1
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

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00002FCB File Offset: 0x000011CB
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00002FC2 File Offset: 0x000011C2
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

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00002FDC File Offset: 0x000011DC
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00002FD3 File Offset: 0x000011D3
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

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00002FED File Offset: 0x000011ED
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00002FE4 File Offset: 0x000011E4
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

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00002FFE File Offset: 0x000011FE
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x00002FF5 File Offset: 0x000011F5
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

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000300F File Offset: 0x0000120F
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x00003006 File Offset: 0x00001206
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

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00003020 File Offset: 0x00001220
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x00003017 File Offset: 0x00001217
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

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00003031 File Offset: 0x00001231
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x00003028 File Offset: 0x00001228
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

		// Token: 0x040000DA RID: 218
		private Guid _id;

		// Token: 0x040000DB RID: 219
		private string _name;

		// Token: 0x040000DC RID: 220
		private int? _schoolcolumnid;

		// Token: 0x040000DD RID: 221
		private int? _orderid;

		// Token: 0x040000DE RID: 222
		private Guid _creatoruserid;

		// Token: 0x040000DF RID: 223
		private DateTime? _createtime;

		// Token: 0x040000E0 RID: 224
		private Guid _modifyuserid;

		// Token: 0x040000E1 RID: 225
		private DateTime? _modifytime;
	}
}
