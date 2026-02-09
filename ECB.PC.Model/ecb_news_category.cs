using System;

namespace ECB.PC.Model
{
	// Token: 0x02000020 RID: 32
	[Serializable]
	public class ecb_news_category
	{
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00004A8C File Offset: 0x00002C8C
		// (set) Token: 0x06000282 RID: 642 RVA: 0x00004A80 File Offset: 0x00002C80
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

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000285 RID: 645 RVA: 0x00004AB0 File Offset: 0x00002CB0
		// (set) Token: 0x06000284 RID: 644 RVA: 0x00004AA4 File Offset: 0x00002CA4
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

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000287 RID: 647 RVA: 0x00004AD4 File Offset: 0x00002CD4
		// (set) Token: 0x06000286 RID: 646 RVA: 0x00004AC8 File Offset: 0x00002CC8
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

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000289 RID: 649 RVA: 0x00004AF8 File Offset: 0x00002CF8
		// (set) Token: 0x06000288 RID: 648 RVA: 0x00004AEC File Offset: 0x00002CEC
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

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600028B RID: 651 RVA: 0x00004B1C File Offset: 0x00002D1C
		// (set) Token: 0x0600028A RID: 650 RVA: 0x00004B10 File Offset: 0x00002D10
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

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600028D RID: 653 RVA: 0x00004B40 File Offset: 0x00002D40
		// (set) Token: 0x0600028C RID: 652 RVA: 0x00004B34 File Offset: 0x00002D34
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

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600028F RID: 655 RVA: 0x00004B64 File Offset: 0x00002D64
		// (set) Token: 0x0600028E RID: 654 RVA: 0x00004B58 File Offset: 0x00002D58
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

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000291 RID: 657 RVA: 0x00004B88 File Offset: 0x00002D88
		// (set) Token: 0x06000290 RID: 656 RVA: 0x00004B7C File Offset: 0x00002D7C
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

		// Token: 0x04000138 RID: 312
		private int? _id;

		// Token: 0x04000139 RID: 313
		private int? _columnid;

		// Token: 0x0400013A RID: 314
		private string _columnpath;

		// Token: 0x0400013B RID: 315
		private string _name;

		// Token: 0x0400013C RID: 316
		private int? _parentid;

		// Token: 0x0400013D RID: 317
		private string _categorypath;

		// Token: 0x0400013E RID: 318
		private int? _depth;

		// Token: 0x0400013F RID: 319
		private int _sortid;
	}
}
