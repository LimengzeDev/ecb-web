using System;

namespace XSDA.Model
{
	// Token: 0x0200001A RID: 26
	[Serializable]
	public class DA_ZD_Eval
	{
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000214 RID: 532 RVA: 0x0000322D File Offset: 0x0000142D
		// (set) Token: 0x06000213 RID: 531 RVA: 0x00003224 File Offset: 0x00001424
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

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000216 RID: 534 RVA: 0x0000323E File Offset: 0x0000143E
		// (set) Token: 0x06000215 RID: 533 RVA: 0x00003235 File Offset: 0x00001435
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

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000324F File Offset: 0x0000144F
		// (set) Token: 0x06000217 RID: 535 RVA: 0x00003246 File Offset: 0x00001446
		public int SchoolColumnId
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

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600021A RID: 538 RVA: 0x00003260 File Offset: 0x00001460
		// (set) Token: 0x06000219 RID: 537 RVA: 0x00003257 File Offset: 0x00001457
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

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600021C RID: 540 RVA: 0x00003271 File Offset: 0x00001471
		// (set) Token: 0x0600021B RID: 539 RVA: 0x00003268 File Offset: 0x00001468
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

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600021E RID: 542 RVA: 0x00003282 File Offset: 0x00001482
		// (set) Token: 0x0600021D RID: 541 RVA: 0x00003279 File Offset: 0x00001479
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

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000220 RID: 544 RVA: 0x00003293 File Offset: 0x00001493
		// (set) Token: 0x0600021F RID: 543 RVA: 0x0000328A File Offset: 0x0000148A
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

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000222 RID: 546 RVA: 0x000032A4 File Offset: 0x000014A4
		// (set) Token: 0x06000221 RID: 545 RVA: 0x0000329B File Offset: 0x0000149B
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

		// Token: 0x040000FD RID: 253
		private Guid _id;

		// Token: 0x040000FE RID: 254
		private string _name;

		// Token: 0x040000FF RID: 255
		private int _schoolcolumnid;

		// Token: 0x04000100 RID: 256
		private int? _orderid;

		// Token: 0x04000101 RID: 257
		private Guid _creatoruserid;

		// Token: 0x04000102 RID: 258
		private DateTime? _createtime;

		// Token: 0x04000103 RID: 259
		private Guid _modifyuserid;

		// Token: 0x04000104 RID: 260
		private DateTime? _modifytime;
	}
}
