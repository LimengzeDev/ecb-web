using System;

namespace ECB.PC.Model
{
	// Token: 0x0200003D RID: 61
	[Serializable]
	public class ecb_kq_exam
	{
		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x00006EA8 File Offset: 0x000050A8
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x00006E9C File Offset: 0x0000509C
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

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x00006ECC File Offset: 0x000050CC
		// (set) Token: 0x060004A3 RID: 1187 RVA: 0x00006EC0 File Offset: 0x000050C0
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

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00006EF0 File Offset: 0x000050F0
		// (set) Token: 0x060004A5 RID: 1189 RVA: 0x00006EE4 File Offset: 0x000050E4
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

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x00006F14 File Offset: 0x00005114
		// (set) Token: 0x060004A7 RID: 1191 RVA: 0x00006F08 File Offset: 0x00005108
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

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x00006F38 File Offset: 0x00005138
		// (set) Token: 0x060004A9 RID: 1193 RVA: 0x00006F2C File Offset: 0x0000512C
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

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x00006F5C File Offset: 0x0000515C
		// (set) Token: 0x060004AB RID: 1195 RVA: 0x00006F50 File Offset: 0x00005150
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

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x00006F80 File Offset: 0x00005180
		// (set) Token: 0x060004AD RID: 1197 RVA: 0x00006F74 File Offset: 0x00005174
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

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x00006FA4 File Offset: 0x000051A4
		// (set) Token: 0x060004AF RID: 1199 RVA: 0x00006F98 File Offset: 0x00005198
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

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x00006FC8 File Offset: 0x000051C8
		// (set) Token: 0x060004B1 RID: 1201 RVA: 0x00006FBC File Offset: 0x000051BC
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

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x00006FEC File Offset: 0x000051EC
		// (set) Token: 0x060004B3 RID: 1203 RVA: 0x00006FE0 File Offset: 0x000051E0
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

		// Token: 0x0400023D RID: 573
		private Guid _id;

		// Token: 0x0400023E RID: 574
		private int _columnid;

		// Token: 0x0400023F RID: 575
		private string _columnpath;

		// Token: 0x04000240 RID: 576
		private Guid _testid;

		// Token: 0x04000241 RID: 577
		private Guid _placeid;

		// Token: 0x04000242 RID: 578
		private string _subjectcode;

		// Token: 0x04000243 RID: 579
		private Guid _userid;

		// Token: 0x04000244 RID: 580
		private DateTime? _signintime;

		// Token: 0x04000245 RID: 581
		private DateTime? _signouttime;

		// Token: 0x04000246 RID: 582
		private int _status;
	}
}
