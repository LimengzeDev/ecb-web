using System;

namespace ClassBrand.Model
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	public class ecb_news_category
	{
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600008C RID: 140 RVA: 0x000029DC File Offset: 0x00000BDC
		// (set) Token: 0x0600008B RID: 139 RVA: 0x000029CF File Offset: 0x00000BCF
		public int? Id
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00002A00 File Offset: 0x00000C00
		// (set) Token: 0x0600008D RID: 141 RVA: 0x000029F4 File Offset: 0x00000BF4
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00002A24 File Offset: 0x00000C24
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002A18 File Offset: 0x00000C18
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

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00002A48 File Offset: 0x00000C48
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00002A3C File Offset: 0x00000C3C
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

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00002A6C File Offset: 0x00000C6C
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00002A60 File Offset: 0x00000C60
		public int? ParentId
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

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00002A90 File Offset: 0x00000C90
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00002A84 File Offset: 0x00000C84
		public string CategoryPath
		{
			get
			{
				return this._categorypath;
			}
			set
			{
				this._categorypath = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00002AB4 File Offset: 0x00000CB4
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00002AA8 File Offset: 0x00000CA8
		public int? Depth
		{
			get
			{
				return this._depth;
			}
			set
			{
				this._depth = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00002AD8 File Offset: 0x00000CD8
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00002ACC File Offset: 0x00000CCC
		public int SortId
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

		// Token: 0x04000042 RID: 66
		private int? _id;

		// Token: 0x04000043 RID: 67
		private int? _columnid;

		// Token: 0x04000044 RID: 68
		private string _columnpath;

		// Token: 0x04000045 RID: 69
		private string _name;

		// Token: 0x04000046 RID: 70
		private int? _parentid;

		// Token: 0x04000047 RID: 71
		private string _categorypath;

		// Token: 0x04000048 RID: 72
		private int? _depth;

		// Token: 0x04000049 RID: 73
		private int _sortid;
	}
}
