using System;

namespace ZBPK.Model
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class pk_teaching_plan
	{
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00002720 File Offset: 0x00000920
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00002713 File Offset: 0x00000913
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

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00002744 File Offset: 0x00000944
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00002738 File Offset: 0x00000938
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

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00002768 File Offset: 0x00000968
		// (set) Token: 0x06000068 RID: 104 RVA: 0x0000275C File Offset: 0x0000095C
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

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600006B RID: 107 RVA: 0x0000278C File Offset: 0x0000098C
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00002780 File Offset: 0x00000980
		public Guid GradeId
		{
			get
			{
				return this._gradeid;
			}
			set
			{
				this._gradeid = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000027B0 File Offset: 0x000009B0
		// (set) Token: 0x0600006C RID: 108 RVA: 0x000027A4 File Offset: 0x000009A4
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000027D4 File Offset: 0x000009D4
		// (set) Token: 0x0600006E RID: 110 RVA: 0x000027C8 File Offset: 0x000009C8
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

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000071 RID: 113 RVA: 0x000027F8 File Offset: 0x000009F8
		// (set) Token: 0x06000070 RID: 112 RVA: 0x000027EC File Offset: 0x000009EC
		public string SubjectCategory
		{
			get
			{
				return this._subjectcategory;
			}
			set
			{
				this._subjectcategory = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000073 RID: 115 RVA: 0x0000281C File Offset: 0x00000A1C
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00002810 File Offset: 0x00000A10
		public Guid TeacherId
		{
			get
			{
				return this._teacherid;
			}
			set
			{
				this._teacherid = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002840 File Offset: 0x00000A40
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00002834 File Offset: 0x00000A34
		public int SubjectLPNum
		{
			get
			{
				return this._subjectlpnum;
			}
			set
			{
				this._subjectlpnum = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00002864 File Offset: 0x00000A64
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00002858 File Offset: 0x00000A58
		public int NumOfWeek
		{
			get
			{
				return this._numofweek;
			}
			set
			{
				this._numofweek = value;
			}
		}

		// Token: 0x0400002F RID: 47
		private Guid _id;

		// Token: 0x04000030 RID: 48
		private int _columnid;

		// Token: 0x04000031 RID: 49
		private string _columnpath;

		// Token: 0x04000032 RID: 50
		private Guid _gradeid;

		// Token: 0x04000033 RID: 51
		private Guid _classid;

		// Token: 0x04000034 RID: 52
		private string _subjectcode;

		// Token: 0x04000035 RID: 53
		private string _subjectcategory;

		// Token: 0x04000036 RID: 54
		private Guid _teacherid;

		// Token: 0x04000037 RID: 55
		private int _subjectlpnum;

		// Token: 0x04000038 RID: 56
		private int _numofweek;
	}
}
