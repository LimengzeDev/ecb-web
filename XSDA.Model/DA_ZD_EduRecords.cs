using System;

namespace XSDA.Model
{
	// Token: 0x02000019 RID: 25
	[Serializable]
	public class DA_ZD_EduRecords
	{
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000319D File Offset: 0x0000139D
		// (set) Token: 0x06000202 RID: 514 RVA: 0x00003194 File Offset: 0x00001394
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

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000205 RID: 517 RVA: 0x000031AE File Offset: 0x000013AE
		// (set) Token: 0x06000204 RID: 516 RVA: 0x000031A5 File Offset: 0x000013A5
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

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000207 RID: 519 RVA: 0x000031BF File Offset: 0x000013BF
		// (set) Token: 0x06000206 RID: 518 RVA: 0x000031B6 File Offset: 0x000013B6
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

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000209 RID: 521 RVA: 0x000031D0 File Offset: 0x000013D0
		// (set) Token: 0x06000208 RID: 520 RVA: 0x000031C7 File Offset: 0x000013C7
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

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600020B RID: 523 RVA: 0x000031E1 File Offset: 0x000013E1
		// (set) Token: 0x0600020A RID: 522 RVA: 0x000031D8 File Offset: 0x000013D8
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

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600020D RID: 525 RVA: 0x000031F2 File Offset: 0x000013F2
		// (set) Token: 0x0600020C RID: 524 RVA: 0x000031E9 File Offset: 0x000013E9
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

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600020F RID: 527 RVA: 0x00003203 File Offset: 0x00001403
		// (set) Token: 0x0600020E RID: 526 RVA: 0x000031FA File Offset: 0x000013FA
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

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000211 RID: 529 RVA: 0x00003214 File Offset: 0x00001414
		// (set) Token: 0x06000210 RID: 528 RVA: 0x0000320B File Offset: 0x0000140B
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

		// Token: 0x040000F5 RID: 245
		private Guid _id;

		// Token: 0x040000F6 RID: 246
		private string _name;

		// Token: 0x040000F7 RID: 247
		private int? _schoolcolumnid;

		// Token: 0x040000F8 RID: 248
		private int? _orderid;

		// Token: 0x040000F9 RID: 249
		private Guid _creatoruserid;

		// Token: 0x040000FA RID: 250
		private DateTime? _createtime;

		// Token: 0x040000FB RID: 251
		private Guid _modifyuserid;

		// Token: 0x040000FC RID: 252
		private DateTime? _modifytime;
	}
}
