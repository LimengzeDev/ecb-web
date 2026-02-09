using System;

namespace XSDA.Model
{
	// Token: 0x0200000C RID: 12
	[Serializable]
	public class DA_XS_EduCommentTeacher
	{
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000CA RID: 202 RVA: 0x0000273F File Offset: 0x0000093F
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00002736 File Offset: 0x00000936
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

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00002750 File Offset: 0x00000950
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00002747 File Offset: 0x00000947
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

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00002761 File Offset: 0x00000961
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00002758 File Offset: 0x00000958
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

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00002772 File Offset: 0x00000972
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00002769 File Offset: 0x00000969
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

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00002783 File Offset: 0x00000983
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x0000277A File Offset: 0x0000097A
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

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00002794 File Offset: 0x00000994
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x0000278B File Offset: 0x0000098B
		public Guid EduRecordId
		{
			get
			{
				return this._edurecordid;
			}
			set
			{
				this._edurecordid = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x000027A5 File Offset: 0x000009A5
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x0000279C File Offset: 0x0000099C
		public Guid CreateUserId
		{
			get
			{
				return this._createuserid;
			}
			set
			{
				this._createuserid = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x000027B6 File Offset: 0x000009B6
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x000027AD File Offset: 0x000009AD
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

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000DA RID: 218 RVA: 0x000027C7 File Offset: 0x000009C7
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x000027BE File Offset: 0x000009BE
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

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000DC RID: 220 RVA: 0x000027D8 File Offset: 0x000009D8
		// (set) Token: 0x060000DB RID: 219 RVA: 0x000027CF File Offset: 0x000009CF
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

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000027E9 File Offset: 0x000009E9
		// (set) Token: 0x060000DD RID: 221 RVA: 0x000027E0 File Offset: 0x000009E0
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

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x000027FA File Offset: 0x000009FA
		// (set) Token: 0x060000DF RID: 223 RVA: 0x000027F1 File Offset: 0x000009F1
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

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x0000280B File Offset: 0x00000A0B
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00002802 File Offset: 0x00000A02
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

		// Token: 0x0400005F RID: 95
		private Guid _id;

		// Token: 0x04000060 RID: 96
		private int? _schoolcolumnid;

		// Token: 0x04000061 RID: 97
		private string _schoolcolumnpath;

		// Token: 0x04000062 RID: 98
		private string _schoolyear;

		// Token: 0x04000063 RID: 99
		private Guid _termid;

		// Token: 0x04000064 RID: 100
		private Guid _edurecordid;

		// Token: 0x04000065 RID: 101
		private Guid _createuserid;

		// Token: 0x04000066 RID: 102
		private Guid _studentid;

		// Token: 0x04000067 RID: 103
		private DateTime? _createtime;

		// Token: 0x04000068 RID: 104
		private Guid _itemcode;

		// Token: 0x04000069 RID: 105
		private string _itemname;

		// Token: 0x0400006A RID: 106
		private decimal? _itemvalue;

		// Token: 0x0400006B RID: 107
		private string _subjectcode;
	}
}
