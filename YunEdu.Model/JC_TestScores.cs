using System;

namespace YunEdu.Model
{
	// Token: 0x0200004C RID: 76
	[Serializable]
	public class JC_TestScores
	{
		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x000069F9 File Offset: 0x000059F9
		// (set) Token: 0x060008AF RID: 2223 RVA: 0x00006A01 File Offset: 0x00005A01
		public string SchoolYear
		{
			get
			{
				return this._schoolYear;
			}
			set
			{
				this._schoolYear = value;
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x00006A0A File Offset: 0x00005A0A
		// (set) Token: 0x060008B1 RID: 2225 RVA: 0x00006A12 File Offset: 0x00005A12
		public string StudentCode
		{
			get
			{
				return this._studentCode;
			}
			set
			{
				this._studentCode = value;
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x00006A1B File Offset: 0x00005A1B
		// (set) Token: 0x060008B3 RID: 2227 RVA: 0x00006A23 File Offset: 0x00005A23
		public string Evaluate
		{
			get
			{
				return this._evaluate;
			}
			set
			{
				this._evaluate = value;
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x00006A2C File Offset: 0x00005A2C
		// (set) Token: 0x060008B5 RID: 2229 RVA: 0x00006A34 File Offset: 0x00005A34
		public bool IsAbsent
		{
			get
			{
				return this._isabsent;
			}
			set
			{
				this._isabsent = value;
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x060008B6 RID: 2230 RVA: 0x00006A3D File Offset: 0x00005A3D
		// (set) Token: 0x060008B7 RID: 2231 RVA: 0x00006A45 File Offset: 0x00005A45
		public Guid ClassID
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

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x060008B8 RID: 2232 RVA: 0x00006A4E File Offset: 0x00005A4E
		// (set) Token: 0x060008B9 RID: 2233 RVA: 0x00006A56 File Offset: 0x00005A56
		public string ScoreType
		{
			get
			{
				return this._scoreType;
			}
			set
			{
				this._scoreType = value;
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x00006A5F File Offset: 0x00005A5F
		// (set) Token: 0x060008BB RID: 2235 RVA: 0x00006A67 File Offset: 0x00005A67
		public string Score3
		{
			get
			{
				return this._score3;
			}
			set
			{
				this._score3 = value;
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x060008BC RID: 2236 RVA: 0x00006A70 File Offset: 0x00005A70
		// (set) Token: 0x060008BD RID: 2237 RVA: 0x00006A78 File Offset: 0x00005A78
		public DateTime? CreateDate
		{
			get
			{
				return this._createDate;
			}
			set
			{
				this._createDate = value;
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x00006A8A File Offset: 0x00005A8A
		// (set) Token: 0x060008BE RID: 2238 RVA: 0x00006A81 File Offset: 0x00005A81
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

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x00006A9B File Offset: 0x00005A9B
		// (set) Token: 0x060008C0 RID: 2240 RVA: 0x00006A92 File Offset: 0x00005A92
		public Guid TestID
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

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x00006AAC File Offset: 0x00005AAC
		// (set) Token: 0x060008C2 RID: 2242 RVA: 0x00006AA3 File Offset: 0x00005AA3
		public Guid UserID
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

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x00006ABD File Offset: 0x00005ABD
		// (set) Token: 0x060008C4 RID: 2244 RVA: 0x00006AB4 File Offset: 0x00005AB4
		public string StuInClassNo
		{
			get
			{
				return this._stuinclassno;
			}
			set
			{
				this._stuinclassno = value;
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x00006ACE File Offset: 0x00005ACE
		// (set) Token: 0x060008C6 RID: 2246 RVA: 0x00006AC5 File Offset: 0x00005AC5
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

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x00006ADF File Offset: 0x00005ADF
		// (set) Token: 0x060008C8 RID: 2248 RVA: 0x00006AD6 File Offset: 0x00005AD6
		public decimal? Score1
		{
			get
			{
				return this._score1;
			}
			set
			{
				this._score1 = value;
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x060008CB RID: 2251 RVA: 0x00006AF0 File Offset: 0x00005AF0
		// (set) Token: 0x060008CA RID: 2250 RVA: 0x00006AE7 File Offset: 0x00005AE7
		public decimal? Score2
		{
			get
			{
				return this._score2;
			}
			set
			{
				this._score2 = value;
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x00006B01 File Offset: 0x00005B01
		// (set) Token: 0x060008CC RID: 2252 RVA: 0x00006AF8 File Offset: 0x00005AF8
		public decimal? ScoreTotal
		{
			get
			{
				return this._scoretotal;
			}
			set
			{
				this._scoretotal = value;
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x00006B12 File Offset: 0x00005B12
		// (set) Token: 0x060008CE RID: 2254 RVA: 0x00006B09 File Offset: 0x00005B09
		public bool IsCheat
		{
			get
			{
				return this._ischeat;
			}
			set
			{
				this._ischeat = value;
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x060008D1 RID: 2257 RVA: 0x00006B23 File Offset: 0x00005B23
		// (set) Token: 0x060008D0 RID: 2256 RVA: 0x00006B1A File Offset: 0x00005B1A
		public string Remark
		{
			get
			{
				return this._remark;
			}
			set
			{
				this._remark = value;
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x00006B2B File Offset: 0x00005B2B
		// (set) Token: 0x060008D3 RID: 2259 RVA: 0x00006B33 File Offset: 0x00005B33
		public int? SchoolColumnID
		{
			get
			{
				return this._schoolColumnID;
			}
			set
			{
				this._schoolColumnID = value;
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x00006B3C File Offset: 0x00005B3C
		// (set) Token: 0x060008D5 RID: 2261 RVA: 0x00006B44 File Offset: 0x00005B44
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolColumnPath;
			}
			set
			{
				this._schoolColumnPath = value;
			}
		}

		// Token: 0x04000445 RID: 1093
		private Guid _id;

		// Token: 0x04000446 RID: 1094
		private Guid _testid;

		// Token: 0x04000447 RID: 1095
		private Guid _userid;

		// Token: 0x04000448 RID: 1096
		private Guid _classid;

		// Token: 0x04000449 RID: 1097
		private string _stuinclassno;

		// Token: 0x0400044A RID: 1098
		private string _subjectcode;

		// Token: 0x0400044B RID: 1099
		private decimal? _score1;

		// Token: 0x0400044C RID: 1100
		private decimal? _score2;

		// Token: 0x0400044D RID: 1101
		private decimal? _scoretotal;

		// Token: 0x0400044E RID: 1102
		private bool _ischeat;

		// Token: 0x0400044F RID: 1103
		private bool _isabsent;

		// Token: 0x04000450 RID: 1104
		private string _remark;

		// Token: 0x04000451 RID: 1105
		private DateTime? _createDate;

		// Token: 0x04000452 RID: 1106
		private string _score3;

		// Token: 0x04000453 RID: 1107
		private string _scoreType;

		// Token: 0x04000454 RID: 1108
		private string _evaluate;

		// Token: 0x04000455 RID: 1109
		private string _studentCode;

		// Token: 0x04000456 RID: 1110
		private int? _schoolColumnID;

		// Token: 0x04000457 RID: 1111
		private string _schoolColumnPath;

		// Token: 0x04000458 RID: 1112
		private string _schoolYear;
	}
}
