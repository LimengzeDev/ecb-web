using System;

namespace YunEdu.Model
{
	// Token: 0x0200004D RID: 77
	[Serializable]
	public class JC_TimetableConfig
	{
		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x060008D8 RID: 2264 RVA: 0x00006B5E File Offset: 0x00005B5E
		// (set) Token: 0x060008D7 RID: 2263 RVA: 0x00006B55 File Offset: 0x00005B55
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

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x060008DA RID: 2266 RVA: 0x00006B6F File Offset: 0x00005B6F
		// (set) Token: 0x060008D9 RID: 2265 RVA: 0x00006B66 File Offset: 0x00005B66
		public int SchoolColumnID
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

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x060008DC RID: 2268 RVA: 0x00006B80 File Offset: 0x00005B80
		// (set) Token: 0x060008DB RID: 2267 RVA: 0x00006B77 File Offset: 0x00005B77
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

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x060008DE RID: 2270 RVA: 0x00006B91 File Offset: 0x00005B91
		// (set) Token: 0x060008DD RID: 2269 RVA: 0x00006B88 File Offset: 0x00005B88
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

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x060008E0 RID: 2272 RVA: 0x00006BA2 File Offset: 0x00005BA2
		// (set) Token: 0x060008DF RID: 2271 RVA: 0x00006B99 File Offset: 0x00005B99
		public Guid TermID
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

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x060008E2 RID: 2274 RVA: 0x00006BB3 File Offset: 0x00005BB3
		// (set) Token: 0x060008E1 RID: 2273 RVA: 0x00006BAA File Offset: 0x00005BAA
		public string Weekday
		{
			get
			{
				return this._weekday;
			}
			set
			{
				this._weekday = value;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x00006BC4 File Offset: 0x00005BC4
		// (set) Token: 0x060008E3 RID: 2275 RVA: 0x00006BBB File Offset: 0x00005BBB
		public int Number
		{
			get
			{
				return this._number;
			}
			set
			{
				this._number = value;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x060008E6 RID: 2278 RVA: 0x00006BD5 File Offset: 0x00005BD5
		// (set) Token: 0x060008E5 RID: 2277 RVA: 0x00006BCC File Offset: 0x00005BCC
		public DateTime StartTime
		{
			get
			{
				return this._starttime;
			}
			set
			{
				this._starttime = value;
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x00006BE6 File Offset: 0x00005BE6
		// (set) Token: 0x060008E7 RID: 2279 RVA: 0x00006BDD File Offset: 0x00005BDD
		public DateTime EndTime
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

		// Token: 0x04000459 RID: 1113
		private Guid _id;

		// Token: 0x0400045A RID: 1114
		private int _schoolcolumnid;

		// Token: 0x0400045B RID: 1115
		private string _schoolcolumnpath;

		// Token: 0x0400045C RID: 1116
		private Guid _gradeid;

		// Token: 0x0400045D RID: 1117
		private Guid _termid;

		// Token: 0x0400045E RID: 1118
		private string _weekday;

		// Token: 0x0400045F RID: 1119
		private int _number;

		// Token: 0x04000460 RID: 1120
		private DateTime _starttime;

		// Token: 0x04000461 RID: 1121
		private DateTime _endtime;
	}
}
