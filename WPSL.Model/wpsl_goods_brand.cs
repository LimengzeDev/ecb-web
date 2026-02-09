using System;

namespace WPSL.Model
{
	// Token: 0x0200000E RID: 14
	[Serializable]
	public class wpsl_goods_brand
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00002814 File Offset: 0x00000A14
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x0000280B File Offset: 0x00000A0B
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

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00002825 File Offset: 0x00000A25
		// (set) Token: 0x060000EA RID: 234 RVA: 0x0000281C File Offset: 0x00000A1C
		public string BrandName
		{
			get
			{
				return this._brandname;
			}
			set
			{
				this._brandname = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00002836 File Offset: 0x00000A36
		// (set) Token: 0x060000EC RID: 236 RVA: 0x0000282D File Offset: 0x00000A2D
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

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00002847 File Offset: 0x00000A47
		// (set) Token: 0x060000EE RID: 238 RVA: 0x0000283E File Offset: 0x00000A3E
		public int? BrandDepth
		{
			get
			{
				return this._branddepth;
			}
			set
			{
				this._branddepth = value;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00002858 File Offset: 0x00000A58
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x0000284F File Offset: 0x00000A4F
		public string BrandPath
		{
			get
			{
				return this._brandpath;
			}
			set
			{
				this._brandpath = value;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00002869 File Offset: 0x00000A69
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00002860 File Offset: 0x00000A60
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

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x0000287A File Offset: 0x00000A7A
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00002871 File Offset: 0x00000A71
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

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x0000288B File Offset: 0x00000A8B
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x00002882 File Offset: 0x00000A82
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

		// Token: 0x0400006E RID: 110
		private int _id;

		// Token: 0x0400006F RID: 111
		private string _brandname;

		// Token: 0x04000070 RID: 112
		private int? _parentid;

		// Token: 0x04000071 RID: 113
		private int? _branddepth;

		// Token: 0x04000072 RID: 114
		private string _brandpath;

		// Token: 0x04000073 RID: 115
		private int? _sortid;

		// Token: 0x04000074 RID: 116
		private int? _columnId;

		// Token: 0x04000075 RID: 117
		private string _columnpath;
	}
}
