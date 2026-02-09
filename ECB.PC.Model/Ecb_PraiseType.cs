using System;

namespace ECB.PC.Model
{
	// Token: 0x02000025 RID: 37
	[Serializable]
	public class Ecb_PraiseType
	{
		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060002EE RID: 750 RVA: 0x000051B8 File Offset: 0x000033B8
		// (set) Token: 0x060002ED RID: 749 RVA: 0x000051AC File Offset: 0x000033AC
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

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x000051DC File Offset: 0x000033DC
		// (set) Token: 0x060002EF RID: 751 RVA: 0x000051D0 File Offset: 0x000033D0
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

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x00005200 File Offset: 0x00003400
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x000051F4 File Offset: 0x000033F4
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

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x00005224 File Offset: 0x00003424
		// (set) Token: 0x060002F3 RID: 755 RVA: 0x00005218 File Offset: 0x00003418
		public Guid ParentId
		{
			get
			{
				return this._parentid;
			}
			set
			{
				this._parentid = value;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x00005248 File Offset: 0x00003448
		// (set) Token: 0x060002F5 RID: 757 RVA: 0x0000523C File Offset: 0x0000343C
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

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x0000526C File Offset: 0x0000346C
		// (set) Token: 0x060002F7 RID: 759 RVA: 0x00005260 File Offset: 0x00003460
		public string ImgPath
		{
			get
			{
				return this._imgpath;
			}
			set
			{
				this._imgpath = value;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060002FA RID: 762 RVA: 0x00005290 File Offset: 0x00003490
		// (set) Token: 0x060002F9 RID: 761 RVA: 0x00005284 File Offset: 0x00003484
		public int OrderId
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

		// Token: 0x0400016B RID: 363
		private Guid _id;

		// Token: 0x0400016C RID: 364
		private int _columnid;

		// Token: 0x0400016D RID: 365
		private string _columnpath;

		// Token: 0x0400016E RID: 366
		private Guid _parentid;

		// Token: 0x0400016F RID: 367
		private string _name;

		// Token: 0x04000170 RID: 368
		private string _imgpath;

		// Token: 0x04000171 RID: 369
		private int _orderid;
	}
}
