using System;

namespace YunEdu.Model
{
	// Token: 0x02000044 RID: 68
	[Serializable]
	public class JC_TeacherLeaves
	{
		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x00006186 File Offset: 0x00005186
		// (set) Token: 0x060007AE RID: 1966 RVA: 0x0000617D File Offset: 0x0000517D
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

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x00006197 File Offset: 0x00005197
		// (set) Token: 0x060007B0 RID: 1968 RVA: 0x0000618E File Offset: 0x0000518E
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

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x000061A8 File Offset: 0x000051A8
		// (set) Token: 0x060007B2 RID: 1970 RVA: 0x0000619F File Offset: 0x0000519F
		public string SubjectId
		{
			get
			{
				return this._subjectid;
			}
			set
			{
				this._subjectid = value;
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x000061B9 File Offset: 0x000051B9
		// (set) Token: 0x060007B4 RID: 1972 RVA: 0x000061B0 File Offset: 0x000051B0
		public string LeaveReason
		{
			get
			{
				return this._leavereason;
			}
			set
			{
				this._leavereason = value;
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x000061CA File Offset: 0x000051CA
		// (set) Token: 0x060007B6 RID: 1974 RVA: 0x000061C1 File Offset: 0x000051C1
		public DateTime? BeginTime
		{
			get
			{
				return this._begintime;
			}
			set
			{
				this._begintime = value;
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x000061DB File Offset: 0x000051DB
		// (set) Token: 0x060007B8 RID: 1976 RVA: 0x000061D2 File Offset: 0x000051D2
		public DateTime? EndTime
		{
			get
			{
				return this._endtime;
			}
			set
			{
				this._endtime = value;
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x000061EC File Offset: 0x000051EC
		// (set) Token: 0x060007BA RID: 1978 RVA: 0x000061E3 File Offset: 0x000051E3
		public Guid ReplaceUserId
		{
			get
			{
				return this._replaceuserid;
			}
			set
			{
				this._replaceuserid = value;
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x000061FD File Offset: 0x000051FD
		// (set) Token: 0x060007BC RID: 1980 RVA: 0x000061F4 File Offset: 0x000051F4
		public int? CourseNum
		{
			get
			{
				return this._coursenum;
			}
			set
			{
				this._coursenum = value;
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x0000620E File Offset: 0x0000520E
		// (set) Token: 0x060007BE RID: 1982 RVA: 0x00006205 File Offset: 0x00005205
		public string Status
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

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x0000621F File Offset: 0x0000521F
		// (set) Token: 0x060007C0 RID: 1984 RVA: 0x00006216 File Offset: 0x00005216
		public Guid GroupPassBy
		{
			get
			{
				return this._grouppassby;
			}
			set
			{
				this._grouppassby = value;
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00006230 File Offset: 0x00005230
		// (set) Token: 0x060007C2 RID: 1986 RVA: 0x00006227 File Offset: 0x00005227
		public DateTime? GroupPassTime
		{
			get
			{
				return this._grouppasstime;
			}
			set
			{
				this._grouppasstime = value;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x00006241 File Offset: 0x00005241
		// (set) Token: 0x060007C4 RID: 1988 RVA: 0x00006238 File Offset: 0x00005238
		public Guid HeadPassBy
		{
			get
			{
				return this._headpassby;
			}
			set
			{
				this._headpassby = value;
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x00006252 File Offset: 0x00005252
		// (set) Token: 0x060007C6 RID: 1990 RVA: 0x00006249 File Offset: 0x00005249
		public DateTime? HeadPassTime
		{
			get
			{
				return this._headpasstime;
			}
			set
			{
				this._headpasstime = value;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x00006263 File Offset: 0x00005263
		// (set) Token: 0x060007C8 RID: 1992 RVA: 0x0000625A File Offset: 0x0000525A
		public Guid MasterPassBy
		{
			get
			{
				return this._masterpassby;
			}
			set
			{
				this._masterpassby = value;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x00006274 File Offset: 0x00005274
		// (set) Token: 0x060007CA RID: 1994 RVA: 0x0000626B File Offset: 0x0000526B
		public DateTime? MasterPassTime
		{
			get
			{
				return this._masterpasstime;
			}
			set
			{
				this._masterpasstime = value;
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x00006285 File Offset: 0x00005285
		// (set) Token: 0x060007CC RID: 1996 RVA: 0x0000627C File Offset: 0x0000527C
		public DateTime? BackTime
		{
			get
			{
				return this._backtime;
			}
			set
			{
				this._backtime = value;
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x060007CF RID: 1999 RVA: 0x00006296 File Offset: 0x00005296
		// (set) Token: 0x060007CE RID: 1998 RVA: 0x0000628D File Offset: 0x0000528D
		public DateTime? MarkTime
		{
			get
			{
				return this._marktime;
			}
			set
			{
				this._marktime = value;
			}
		}

		// Token: 0x040003C9 RID: 969
		private Guid _id;

		// Token: 0x040003CA RID: 970
		private Guid _userid;

		// Token: 0x040003CB RID: 971
		private string _subjectid;

		// Token: 0x040003CC RID: 972
		private string _leavereason;

		// Token: 0x040003CD RID: 973
		private DateTime? _begintime;

		// Token: 0x040003CE RID: 974
		private DateTime? _endtime;

		// Token: 0x040003CF RID: 975
		private Guid _replaceuserid;

		// Token: 0x040003D0 RID: 976
		private int? _coursenum;

		// Token: 0x040003D1 RID: 977
		private string _status;

		// Token: 0x040003D2 RID: 978
		private Guid _grouppassby;

		// Token: 0x040003D3 RID: 979
		private DateTime? _grouppasstime;

		// Token: 0x040003D4 RID: 980
		private Guid _headpassby;

		// Token: 0x040003D5 RID: 981
		private DateTime? _headpasstime;

		// Token: 0x040003D6 RID: 982
		private Guid _masterpassby;

		// Token: 0x040003D7 RID: 983
		private DateTime? _masterpasstime;

		// Token: 0x040003D8 RID: 984
		private DateTime? _backtime;

		// Token: 0x040003D9 RID: 985
		private DateTime? _marktime;
	}
}
