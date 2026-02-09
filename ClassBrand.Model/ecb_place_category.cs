using System;

namespace ClassBrand.Model
{
	// Token: 0x0200000B RID: 11
	[Serializable]
	public class ecb_place_category
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00002C7C File Offset: 0x00000E7C
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00002C6F File Offset: 0x00000E6F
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

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00002CA0 File Offset: 0x00000EA0
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00002C94 File Offset: 0x00000E94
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

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00002CC4 File Offset: 0x00000EC4
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00002CB8 File Offset: 0x00000EB8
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

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00002CE8 File Offset: 0x00000EE8
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00002CDC File Offset: 0x00000EDC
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

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00002D0C File Offset: 0x00000F0C
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00002D00 File Offset: 0x00000F00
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

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00002D30 File Offset: 0x00000F30
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00002D24 File Offset: 0x00000F24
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

		// Token: 0x04000054 RID: 84
		private Guid _id;

		// Token: 0x04000055 RID: 85
		private int? _columnid;

		// Token: 0x04000056 RID: 86
		private string _columnpath;

		// Token: 0x04000057 RID: 87
		private string _categorycode;

		// Token: 0x04000058 RID: 88
		private string _categoryname;

		// Token: 0x04000059 RID: 89
		private int? _sortid;
	}
}
