using System;

namespace WPSL.Model
{
	// Token: 0x02000010 RID: 16
	[Serializable]
	public class wpsl_goods_type
	{
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00002912 File Offset: 0x00000B12
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00002909 File Offset: 0x00000B09
		public int Id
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

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00002923 File Offset: 0x00000B23
		// (set) Token: 0x06000108 RID: 264 RVA: 0x0000291A File Offset: 0x00000B1A
		public string TypeName
		{
			get
			{
				return this._typename;
			}
			set
			{
				this._typename = value;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00002934 File Offset: 0x00000B34
		// (set) Token: 0x0600010A RID: 266 RVA: 0x0000292B File Offset: 0x00000B2B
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

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00002945 File Offset: 0x00000B45
		// (set) Token: 0x0600010C RID: 268 RVA: 0x0000293C File Offset: 0x00000B3C
		public int? TypeDepth
		{
			get
			{
				return this._typedepth;
			}
			set
			{
				this._typedepth = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00002956 File Offset: 0x00000B56
		// (set) Token: 0x0600010E RID: 270 RVA: 0x0000294D File Offset: 0x00000B4D
		public string TypePath
		{
			get
			{
				return this._typepath;
			}
			set
			{
				this._typepath = value;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00002967 File Offset: 0x00000B67
		// (set) Token: 0x06000110 RID: 272 RVA: 0x0000295E File Offset: 0x00000B5E
		public int? SortId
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

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00002978 File Offset: 0x00000B78
		// (set) Token: 0x06000112 RID: 274 RVA: 0x0000296F File Offset: 0x00000B6F
		public int? ColumnId
		{
			get
			{
				return this._columnId;
			}
			set
			{
				this._columnId = value;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00002989 File Offset: 0x00000B89
		// (set) Token: 0x06000114 RID: 276 RVA: 0x00002980 File Offset: 0x00000B80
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

		// Token: 0x0400007C RID: 124
		private int _id;

		// Token: 0x0400007D RID: 125
		private string _typename;

		// Token: 0x0400007E RID: 126
		private int? _parentid;

		// Token: 0x0400007F RID: 127
		private int? _typedepth;

		// Token: 0x04000080 RID: 128
		private string _typepath;

		// Token: 0x04000081 RID: 129
		private int? _sortid;

		// Token: 0x04000082 RID: 130
		private int? _columnId;

		// Token: 0x04000083 RID: 131
		private string _columnpath;
	}
}
