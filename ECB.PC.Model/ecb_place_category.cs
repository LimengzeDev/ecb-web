using System;

namespace ECB.PC.Model
{
	// Token: 0x02000023 RID: 35
	[Serializable]
	public class ecb_place_category
	{
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x00004F0C File Offset: 0x0000310C
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x00004F00 File Offset: 0x00003100
		public Guid Id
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

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x00004F30 File Offset: 0x00003130
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x00004F24 File Offset: 0x00003124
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

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060002CA RID: 714 RVA: 0x00004F54 File Offset: 0x00003154
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x00004F48 File Offset: 0x00003148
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

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060002CC RID: 716 RVA: 0x00004F78 File Offset: 0x00003178
		// (set) Token: 0x060002CB RID: 715 RVA: 0x00004F6C File Offset: 0x0000316C
		public string CategoryCode
		{
			get
			{
				return this._categorycode;
			}
			set
			{
				this._categorycode = value;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060002CE RID: 718 RVA: 0x00004F9C File Offset: 0x0000319C
		// (set) Token: 0x060002CD RID: 717 RVA: 0x00004F90 File Offset: 0x00003190
		public string CategoryName
		{
			get
			{
				return this._categoryname;
			}
			set
			{
				this._categoryname = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x00004FC0 File Offset: 0x000031C0
		// (set) Token: 0x060002CF RID: 719 RVA: 0x00004FB4 File Offset: 0x000031B4
		public int? SortID
		{
			get
			{
				return this._sortid;
			}
			set
			{
				this._sortid = value;
			}
		}

		// Token: 0x04000158 RID: 344
		private Guid _id;

		// Token: 0x04000159 RID: 345
		private int? _columnid;

		// Token: 0x0400015A RID: 346
		private string _columnpath;

		// Token: 0x0400015B RID: 347
		private string _categorycode;

		// Token: 0x0400015C RID: 348
		private string _categoryname;

		// Token: 0x0400015D RID: 349
		private int? _sortid;
	}
}
