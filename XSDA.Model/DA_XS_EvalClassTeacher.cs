using System;

namespace XSDA.Model
{
	// Token: 0x0200000F RID: 15
	[Serializable]
	public class DA_XS_EvalClassTeacher
	{
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000113 RID: 275 RVA: 0x000029AA File Offset: 0x00000BAA
		// (set) Token: 0x06000112 RID: 274 RVA: 0x000029A1 File Offset: 0x00000BA1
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

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000115 RID: 277 RVA: 0x000029BB File Offset: 0x00000BBB
		// (set) Token: 0x06000114 RID: 276 RVA: 0x000029B2 File Offset: 0x00000BB2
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

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000117 RID: 279 RVA: 0x000029CC File Offset: 0x00000BCC
		// (set) Token: 0x06000116 RID: 278 RVA: 0x000029C3 File Offset: 0x00000BC3
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolcolumnpath;
			}
			set
			{
				this._schoolcolumnpath = value;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000119 RID: 281 RVA: 0x000029DD File Offset: 0x00000BDD
		// (set) Token: 0x06000118 RID: 280 RVA: 0x000029D4 File Offset: 0x00000BD4
		public string SchoolYear
		{
			get
			{
				return this._schoolyear;
			}
			set
			{
				this._schoolyear = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600011B RID: 283 RVA: 0x000029EE File Offset: 0x00000BEE
		// (set) Token: 0x0600011A RID: 282 RVA: 0x000029E5 File Offset: 0x00000BE5
		public Guid TermId
		{
			get
			{
				return this._termid;
			}
			set
			{
				this._termid = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600011D RID: 285 RVA: 0x000029FF File Offset: 0x00000BFF
		// (set) Token: 0x0600011C RID: 284 RVA: 0x000029F6 File Offset: 0x00000BF6
		public Guid EvalId
		{
			get
			{
				return this._evalid;
			}
			set
			{
				this._evalid = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00002A10 File Offset: 0x00000C10
		// (set) Token: 0x0600011E RID: 286 RVA: 0x00002A07 File Offset: 0x00000C07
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

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00002A21 File Offset: 0x00000C21
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00002A18 File Offset: 0x00000C18
		public Guid StudentId
		{
			get
			{
				return this._studentid;
			}
			set
			{
				this._studentid = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00002A32 File Offset: 0x00000C32
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00002A29 File Offset: 0x00000C29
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

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00002A43 File Offset: 0x00000C43
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00002A3A File Offset: 0x00000C3A
		public Guid ItemCode
		{
			get
			{
				return this._itemcode;
			}
			set
			{
				this._itemcode = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00002A54 File Offset: 0x00000C54
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00002A4B File Offset: 0x00000C4B
		public string ItemName
		{
			get
			{
				return this._itemname;
			}
			set
			{
				this._itemname = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00002A65 File Offset: 0x00000C65
		// (set) Token: 0x06000128 RID: 296 RVA: 0x00002A5C File Offset: 0x00000C5C
		public decimal? ItemValue
		{
			get
			{
				return this._itemvalue;
			}
			set
			{
				this._itemvalue = value;
			}
		}

		// Token: 0x04000082 RID: 130
		private Guid _id;

		// Token: 0x04000083 RID: 131
		private int? _schoolcolumnid;

		// Token: 0x04000084 RID: 132
		private string _schoolcolumnpath;

		// Token: 0x04000085 RID: 133
		private string _schoolyear;

		// Token: 0x04000086 RID: 134
		private Guid _termid;

		// Token: 0x04000087 RID: 135
		private Guid _evalid;

		// Token: 0x04000088 RID: 136
		private Guid _creatoruserid;

		// Token: 0x04000089 RID: 137
		private Guid _studentid;

		// Token: 0x0400008A RID: 138
		private DateTime? _createtime;

		// Token: 0x0400008B RID: 139
		private Guid _itemcode;

		// Token: 0x0400008C RID: 140
		private string _itemname;

		// Token: 0x0400008D RID: 141
		private decimal? _itemvalue;
	}
}
