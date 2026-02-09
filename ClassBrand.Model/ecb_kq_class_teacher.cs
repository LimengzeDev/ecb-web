using System;

namespace ClassBrand.Model
{
	// Token: 0x02000012 RID: 18
	[Serializable]
	public class ecb_kq_class_teacher
	{
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000119 RID: 281 RVA: 0x0000338C File Offset: 0x0000158C
		// (set) Token: 0x06000118 RID: 280 RVA: 0x00003381 File Offset: 0x00001581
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

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600011B RID: 283 RVA: 0x000033B0 File Offset: 0x000015B0
		// (set) Token: 0x0600011A RID: 282 RVA: 0x000033A4 File Offset: 0x000015A4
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

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600011D RID: 285 RVA: 0x000033D4 File Offset: 0x000015D4
		// (set) Token: 0x0600011C RID: 284 RVA: 0x000033C8 File Offset: 0x000015C8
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

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600011F RID: 287 RVA: 0x000033F8 File Offset: 0x000015F8
		// (set) Token: 0x0600011E RID: 286 RVA: 0x000033EC File Offset: 0x000015EC
		public Guid UserId
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000121 RID: 289 RVA: 0x0000341C File Offset: 0x0000161C
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00003410 File Offset: 0x00001610
		public DateTime? SignTime
		{
			get
			{
				return this._signtime;
			}
			set
			{
				this._signtime = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00003440 File Offset: 0x00001640
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00003434 File Offset: 0x00001634
		public Guid ClassId
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00003464 File Offset: 0x00001664
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00003458 File Offset: 0x00001658
		public string SubjectCode
		{
			get
			{
				return this._subjectcode;
			}
			set
			{
				this._subjectcode = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00003488 File Offset: 0x00001688
		// (set) Token: 0x06000126 RID: 294 RVA: 0x0000347C File Offset: 0x0000167C
		public int Status
		{
			get
			{
				return this._status;
			}
			set
			{
				this._status = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000129 RID: 297 RVA: 0x000034AC File Offset: 0x000016AC
		// (set) Token: 0x06000128 RID: 296 RVA: 0x000034A0 File Offset: 0x000016A0
		public int IsSubstitute
		{
			get
			{
				return this._issubstitute;
			}
			set
			{
				this._issubstitute = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600012A RID: 298 RVA: 0x000034C4 File Offset: 0x000016C4
		// (set) Token: 0x0600012B RID: 299 RVA: 0x000034DC File Offset: 0x000016DC
		public int ClassNum
		{
			get
			{
				return this._classnum;
			}
			set
			{
				this._classnum = value;
			}
		}

		// Token: 0x04000084 RID: 132
		private Guid _id;

		// Token: 0x04000085 RID: 133
		private int _columnid;

		// Token: 0x04000086 RID: 134
		private string _columnpath;

		// Token: 0x04000087 RID: 135
		private Guid _userid;

		// Token: 0x04000088 RID: 136
		private DateTime? _signtime;

		// Token: 0x04000089 RID: 137
		private Guid _classid;

		// Token: 0x0400008A RID: 138
		private string _subjectcode;

		// Token: 0x0400008B RID: 139
		private int _status;

		// Token: 0x0400008C RID: 140
		private int _issubstitute;

		// Token: 0x0400008D RID: 141
		private int _classnum;
	}
}
