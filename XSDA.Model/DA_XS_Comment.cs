using System;

namespace XSDA.Model
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class DA_XS_Comment
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002400 File Offset: 0x00000600
		// (set) Token: 0x06000067 RID: 103 RVA: 0x000023F7 File Offset: 0x000005F7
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

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002411 File Offset: 0x00000611
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00002408 File Offset: 0x00000608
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

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00002422 File Offset: 0x00000622
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00002419 File Offset: 0x00000619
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

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00002433 File Offset: 0x00000633
		// (set) Token: 0x0600006D RID: 109 RVA: 0x0000242A File Offset: 0x0000062A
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00002444 File Offset: 0x00000644
		// (set) Token: 0x0600006F RID: 111 RVA: 0x0000243B File Offset: 0x0000063B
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

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00002455 File Offset: 0x00000655
		// (set) Token: 0x06000071 RID: 113 RVA: 0x0000244C File Offset: 0x0000064C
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

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002466 File Offset: 0x00000666
		// (set) Token: 0x06000073 RID: 115 RVA: 0x0000245D File Offset: 0x0000065D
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

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00002477 File Offset: 0x00000677
		// (set) Token: 0x06000075 RID: 117 RVA: 0x0000246E File Offset: 0x0000066E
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

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00002488 File Offset: 0x00000688
		// (set) Token: 0x06000077 RID: 119 RVA: 0x0000247F File Offset: 0x0000067F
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

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00002499 File Offset: 0x00000699
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00002490 File Offset: 0x00000690
		public DateTime? CommentTime
		{
			get
			{
				return this._commenttime;
			}
			set
			{
				this._commenttime = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600007C RID: 124 RVA: 0x000024AA File Offset: 0x000006AA
		// (set) Token: 0x0600007B RID: 123 RVA: 0x000024A1 File Offset: 0x000006A1
		public string Contents
		{
			get
			{
				return this._contents;
			}
			set
			{
				this._contents = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007E RID: 126 RVA: 0x000024BB File Offset: 0x000006BB
		// (set) Token: 0x0600007D RID: 125 RVA: 0x000024B2 File Offset: 0x000006B2
		public string Target
		{
			get
			{
				return this._target;
			}
			set
			{
				this._target = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000080 RID: 128 RVA: 0x000024CC File Offset: 0x000006CC
		// (set) Token: 0x0600007F RID: 127 RVA: 0x000024C3 File Offset: 0x000006C3
		public string Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000082 RID: 130 RVA: 0x000024DD File Offset: 0x000006DD
		// (set) Token: 0x06000081 RID: 129 RVA: 0x000024D4 File Offset: 0x000006D4
		public string CreatorType
		{
			get
			{
				return this._creatortype;
			}
			set
			{
				this._creatortype = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000024EE File Offset: 0x000006EE
		// (set) Token: 0x06000083 RID: 131 RVA: 0x000024E5 File Offset: 0x000006E5
		public bool IsComment
		{
			get
			{
				return this._iscomment;
			}
			set
			{
				this._iscomment = value;
			}
		}

		// Token: 0x04000030 RID: 48
		private Guid _id;

		// Token: 0x04000031 RID: 49
		private int? _schoolcolumnid;

		// Token: 0x04000032 RID: 50
		private string _schoolcolumnpath;

		// Token: 0x04000033 RID: 51
		private string _schoolyear;

		// Token: 0x04000034 RID: 52
		private Guid _termid;

		// Token: 0x04000035 RID: 53
		private Guid _gradeid;

		// Token: 0x04000036 RID: 54
		private Guid _classid;

		// Token: 0x04000037 RID: 55
		private Guid _studentid;

		// Token: 0x04000038 RID: 56
		private Guid _creatoruserid;

		// Token: 0x04000039 RID: 57
		private DateTime? _commenttime;

		// Token: 0x0400003A RID: 58
		private string _contents;

		// Token: 0x0400003B RID: 59
		private string _target;

		// Token: 0x0400003C RID: 60
		private string _type;

		// Token: 0x0400003D RID: 61
		private string _creatortype;

		// Token: 0x0400003E RID: 62
		private bool _iscomment;
	}
}
