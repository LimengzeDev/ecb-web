using System;

namespace YunEdu.Model
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class ecb_place
	{
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600023B RID: 571 RVA: 0x00003344 File Offset: 0x00002344
		// (set) Token: 0x0600023A RID: 570 RVA: 0x0000333B File Offset: 0x0000233B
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

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600023D RID: 573 RVA: 0x00003355 File Offset: 0x00002355
		// (set) Token: 0x0600023C RID: 572 RVA: 0x0000334C File Offset: 0x0000234C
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

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600023F RID: 575 RVA: 0x00003366 File Offset: 0x00002366
		// (set) Token: 0x0600023E RID: 574 RVA: 0x0000335D File Offset: 0x0000235D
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

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000241 RID: 577 RVA: 0x00003377 File Offset: 0x00002377
		// (set) Token: 0x06000240 RID: 576 RVA: 0x0000336E File Offset: 0x0000236E
		public string Code
		{
			get
			{
				return this._code;
			}
			set
			{
				this._code = value;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000243 RID: 579 RVA: 0x00003388 File Offset: 0x00002388
		// (set) Token: 0x06000242 RID: 578 RVA: 0x0000337F File Offset: 0x0000237F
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

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000245 RID: 581 RVA: 0x00003399 File Offset: 0x00002399
		// (set) Token: 0x06000244 RID: 580 RVA: 0x00003390 File Offset: 0x00002390
		public string ShortName
		{
			get
			{
				return this._shortname;
			}
			set
			{
				this._shortname = value;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000247 RID: 583 RVA: 0x000033AA File Offset: 0x000023AA
		// (set) Token: 0x06000246 RID: 582 RVA: 0x000033A1 File Offset: 0x000023A1
		public string Location
		{
			get
			{
				return this._location;
			}
			set
			{
				this._location = value;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000249 RID: 585 RVA: 0x000033BB File Offset: 0x000023BB
		// (set) Token: 0x06000248 RID: 584 RVA: 0x000033B2 File Offset: 0x000023B2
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

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600024B RID: 587 RVA: 0x000033CC File Offset: 0x000023CC
		// (set) Token: 0x0600024A RID: 586 RVA: 0x000033C3 File Offset: 0x000023C3
		public int? MaxNum
		{
			get
			{
				return this._maxnum;
			}
			set
			{
				this._maxnum = value;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600024D RID: 589 RVA: 0x000033DD File Offset: 0x000023DD
		// (set) Token: 0x0600024C RID: 588 RVA: 0x000033D4 File Offset: 0x000023D4
		public int SortID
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

		// Token: 0x04000114 RID: 276
		private Guid _id;

		// Token: 0x04000115 RID: 277
		private int? _columnid;

		// Token: 0x04000116 RID: 278
		private string _columnpath;

		// Token: 0x04000117 RID: 279
		private string _code;

		// Token: 0x04000118 RID: 280
		private string _name;

		// Token: 0x04000119 RID: 281
		private string _shortname;

		// Token: 0x0400011A RID: 282
		private string _location;

		// Token: 0x0400011B RID: 283
		private string _categorycode;

		// Token: 0x0400011C RID: 284
		private int? _maxnum;

		// Token: 0x0400011D RID: 285
		private int _sortid;
	}
}
