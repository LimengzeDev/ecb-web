using System;

namespace XSDA.Model
{
	// Token: 0x02000010 RID: 16
	[Serializable]
	public class DA_XS_EvalTeacher
	{
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00002A7E File Offset: 0x00000C7E
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00002A75 File Offset: 0x00000C75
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

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00002A8F File Offset: 0x00000C8F
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00002A86 File Offset: 0x00000C86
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

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00002AA0 File Offset: 0x00000CA0
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00002A97 File Offset: 0x00000C97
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

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00002AB1 File Offset: 0x00000CB1
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00002AA8 File Offset: 0x00000CA8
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

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00002AC2 File Offset: 0x00000CC2
		// (set) Token: 0x06000133 RID: 307 RVA: 0x00002AB9 File Offset: 0x00000CB9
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

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00002AD3 File Offset: 0x00000CD3
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00002ACA File Offset: 0x00000CCA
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

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00002AE4 File Offset: 0x00000CE4
		// (set) Token: 0x06000137 RID: 311 RVA: 0x00002ADB File Offset: 0x00000CDB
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

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00002AF5 File Offset: 0x00000CF5
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00002AEC File Offset: 0x00000CEC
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

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00002B06 File Offset: 0x00000D06
		// (set) Token: 0x0600013B RID: 315 RVA: 0x00002AFD File Offset: 0x00000CFD
		public string SubjectName
		{
			get
			{
				return this._subjectname;
			}
			set
			{
				this._subjectname = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00002B17 File Offset: 0x00000D17
		// (set) Token: 0x0600013D RID: 317 RVA: 0x00002B0E File Offset: 0x00000D0E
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

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00002B28 File Offset: 0x00000D28
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00002B1F File Offset: 0x00000D1F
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

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00002B39 File Offset: 0x00000D39
		// (set) Token: 0x06000141 RID: 321 RVA: 0x00002B30 File Offset: 0x00000D30
		public decimal? UsualScore
		{
			get
			{
				return this._usualscore;
			}
			set
			{
				this._usualscore = value;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00002B4A File Offset: 0x00000D4A
		// (set) Token: 0x06000143 RID: 323 RVA: 0x00002B41 File Offset: 0x00000D41
		public decimal? MidtermScore
		{
			get
			{
				return this._midtermscore;
			}
			set
			{
				this._midtermscore = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00002B5B File Offset: 0x00000D5B
		// (set) Token: 0x06000145 RID: 325 RVA: 0x00002B52 File Offset: 0x00000D52
		public decimal? FinalScore
		{
			get
			{
				return this._finalscore;
			}
			set
			{
				this._finalscore = value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00002B6C File Offset: 0x00000D6C
		// (set) Token: 0x06000147 RID: 327 RVA: 0x00002B63 File Offset: 0x00000D63
		public decimal? TotalScore
		{
			get
			{
				return this._totalscore;
			}
			set
			{
				this._totalscore = value;
			}
		}

		// Token: 0x0400008E RID: 142
		private Guid _id;

		// Token: 0x0400008F RID: 143
		private int? _schoolcolumnid;

		// Token: 0x04000090 RID: 144
		private string _schoolcolumnpath;

		// Token: 0x04000091 RID: 145
		private string _schoolyear;

		// Token: 0x04000092 RID: 146
		private Guid _termid;

		// Token: 0x04000093 RID: 147
		private Guid _evalid;

		// Token: 0x04000094 RID: 148
		private Guid _creatoruserid;

		// Token: 0x04000095 RID: 149
		private Guid _studentid;

		// Token: 0x04000096 RID: 150
		private string _subjectname;

		// Token: 0x04000097 RID: 151
		private string _subjectcode;

		// Token: 0x04000098 RID: 152
		private DateTime? _createtime;

		// Token: 0x04000099 RID: 153
		private decimal? _usualscore;

		// Token: 0x0400009A RID: 154
		private decimal? _midtermscore;

		// Token: 0x0400009B RID: 155
		private decimal? _finalscore;

		// Token: 0x0400009C RID: 156
		private decimal? _totalscore;
	}
}
