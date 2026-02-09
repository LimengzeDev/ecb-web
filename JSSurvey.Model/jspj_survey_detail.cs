using System;

namespace JSSurvey.Model
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class jspj_survey_detail
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000032 RID: 50 RVA: 0x000023A4 File Offset: 0x000005A4
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00002397 File Offset: 0x00000597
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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000023C8 File Offset: 0x000005C8
		// (set) Token: 0x06000033 RID: 51 RVA: 0x000023BC File Offset: 0x000005BC
		public Guid SurveyId
		{
			get
			{
				return this._surveyid;
			}
			set
			{
				this._surveyid = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000023EC File Offset: 0x000005EC
		// (set) Token: 0x06000035 RID: 53 RVA: 0x000023E0 File Offset: 0x000005E0
		public Guid ItemId
		{
			get
			{
				return this._itemid;
			}
			set
			{
				this._itemid = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002410 File Offset: 0x00000610
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002404 File Offset: 0x00000604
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

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002434 File Offset: 0x00000634
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002428 File Offset: 0x00000628
		public Guid LevelId
		{
			get
			{
				return this._levelid;
			}
			set
			{
				this._levelid = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002458 File Offset: 0x00000658
		// (set) Token: 0x0600003B RID: 59 RVA: 0x0000244C File Offset: 0x0000064C
		public int Score
		{
			get
			{
				return this._score;
			}
			set
			{
				this._score = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003E RID: 62 RVA: 0x0000247C File Offset: 0x0000067C
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00002470 File Offset: 0x00000670
		public string InfoText
		{
			get
			{
				return this._infotext;
			}
			set
			{
				this._infotext = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000024A0 File Offset: 0x000006A0
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002494 File Offset: 0x00000694
		public DateTime CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000042 RID: 66 RVA: 0x000024C4 File Offset: 0x000006C4
		// (set) Token: 0x06000041 RID: 65 RVA: 0x000024B8 File Offset: 0x000006B8
		public int SchoolColumnId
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

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000024E8 File Offset: 0x000006E8
		// (set) Token: 0x06000043 RID: 67 RVA: 0x000024DC File Offset: 0x000006DC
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000046 RID: 70 RVA: 0x0000250C File Offset: 0x0000070C
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00002500 File Offset: 0x00000700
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002530 File Offset: 0x00000730
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00002524 File Offset: 0x00000724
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

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002554 File Offset: 0x00000754
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00002548 File Offset: 0x00000748
		public Guid TeacherUserId
		{
			get
			{
				return this._teacheruserid;
			}
			set
			{
				this._teacheruserid = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002578 File Offset: 0x00000778
		// (set) Token: 0x0600004B RID: 75 RVA: 0x0000256C File Offset: 0x0000076C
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

		// Token: 0x04000017 RID: 23
		private Guid _id;

		// Token: 0x04000018 RID: 24
		private Guid _surveyid;

		// Token: 0x04000019 RID: 25
		private Guid _itemid;

		// Token: 0x0400001A RID: 26
		private Guid _userid;

		// Token: 0x0400001B RID: 27
		private Guid _levelid;

		// Token: 0x0400001C RID: 28
		private int _score;

		// Token: 0x0400001D RID: 29
		private string _infotext;

		// Token: 0x0400001E RID: 30
		private DateTime _createdate;

		// Token: 0x0400001F RID: 31
		private int _schoolcolumnid;

		// Token: 0x04000020 RID: 32
		private string _schoolcolumnpath;

		// Token: 0x04000021 RID: 33
		private Guid _gradeid;

		// Token: 0x04000022 RID: 34
		private Guid _classid;

		// Token: 0x04000023 RID: 35
		private Guid _teacheruserid;

		// Token: 0x04000024 RID: 36
		private string _subjectcode;
	}
}
