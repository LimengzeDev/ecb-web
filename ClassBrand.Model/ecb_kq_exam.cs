using System;

namespace ClassBrand.Model
{
	// Token: 0x02000013 RID: 19
	[Serializable]
	public class ecb_kq_exam
	{
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600012E RID: 302 RVA: 0x000034FC File Offset: 0x000016FC
		// (set) Token: 0x0600012D RID: 301 RVA: 0x000034F1 File Offset: 0x000016F1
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

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00003520 File Offset: 0x00001720
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00003514 File Offset: 0x00001714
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

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00003544 File Offset: 0x00001744
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00003538 File Offset: 0x00001738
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

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00003568 File Offset: 0x00001768
		// (set) Token: 0x06000133 RID: 307 RVA: 0x0000355C File Offset: 0x0000175C
		public Guid TestId
		{
			get
			{
				return this._testid;
			}
			set
			{
				this._testid = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000136 RID: 310 RVA: 0x0000358C File Offset: 0x0000178C
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00003580 File Offset: 0x00001780
		public Guid PlaceId
		{
			get
			{
				return this._placeid;
			}
			set
			{
				this._placeid = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000138 RID: 312 RVA: 0x000035B0 File Offset: 0x000017B0
		// (set) Token: 0x06000137 RID: 311 RVA: 0x000035A4 File Offset: 0x000017A4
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

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600013A RID: 314 RVA: 0x000035D4 File Offset: 0x000017D4
		// (set) Token: 0x06000139 RID: 313 RVA: 0x000035C8 File Offset: 0x000017C8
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

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600013C RID: 316 RVA: 0x000035F8 File Offset: 0x000017F8
		// (set) Token: 0x0600013B RID: 315 RVA: 0x000035EC File Offset: 0x000017EC
		public DateTime? SignInTime
		{
			get
			{
				return this._signintime;
			}
			set
			{
				this._signintime = value;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600013E RID: 318 RVA: 0x0000361C File Offset: 0x0000181C
		// (set) Token: 0x0600013D RID: 317 RVA: 0x00003610 File Offset: 0x00001810
		public DateTime? SignOutTime
		{
			get
			{
				return this._signouttime;
			}
			set
			{
				this._signouttime = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00003640 File Offset: 0x00001840
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00003634 File Offset: 0x00001834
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

		// Token: 0x0400008E RID: 142
		private Guid _id;

		// Token: 0x0400008F RID: 143
		private int _columnid;

		// Token: 0x04000090 RID: 144
		private string _columnpath;

		// Token: 0x04000091 RID: 145
		private Guid _testid;

		// Token: 0x04000092 RID: 146
		private Guid _placeid;

		// Token: 0x04000093 RID: 147
		private string _subjectcode;

		// Token: 0x04000094 RID: 148
		private Guid _userid;

		// Token: 0x04000095 RID: 149
		private DateTime? _signintime;

		// Token: 0x04000096 RID: 150
		private DateTime? _signouttime;

		// Token: 0x04000097 RID: 151
		private int _status;
	}
}
