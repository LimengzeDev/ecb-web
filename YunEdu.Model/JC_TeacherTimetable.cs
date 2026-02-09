using System;

namespace YunEdu.Model
{
	// Token: 0x02000046 RID: 70
	[Serializable]
	public class JC_TeacherTimetable
	{
		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x000064B5 File Offset: 0x000054B5
		// (set) Token: 0x0600080E RID: 2062 RVA: 0x000064AC File Offset: 0x000054AC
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

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x000064C6 File Offset: 0x000054C6
		// (set) Token: 0x06000810 RID: 2064 RVA: 0x000064BD File Offset: 0x000054BD
		public int? ColumnID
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

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x000064D7 File Offset: 0x000054D7
		// (set) Token: 0x06000812 RID: 2066 RVA: 0x000064CE File Offset: 0x000054CE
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

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x000064E8 File Offset: 0x000054E8
		// (set) Token: 0x06000814 RID: 2068 RVA: 0x000064DF File Offset: 0x000054DF
		public string TeacherNo
		{
			get
			{
				return this._teacherno;
			}
			set
			{
				this._teacherno = value;
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x000064F9 File Offset: 0x000054F9
		// (set) Token: 0x06000816 RID: 2070 RVA: 0x000064F0 File Offset: 0x000054F0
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

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x0000650A File Offset: 0x0000550A
		// (set) Token: 0x06000818 RID: 2072 RVA: 0x00006501 File Offset: 0x00005501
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

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x0000651B File Offset: 0x0000551B
		// (set) Token: 0x0600081A RID: 2074 RVA: 0x00006512 File Offset: 0x00005512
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

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x0000652C File Offset: 0x0000552C
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x00006523 File Offset: 0x00005523
		public int? Weekday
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

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x0600081F RID: 2079 RVA: 0x0000653D File Offset: 0x0000553D
		// (set) Token: 0x0600081E RID: 2078 RVA: 0x00006534 File Offset: 0x00005534
		public int? Class
		{
			get
			{
				return this._class;
			}
			set
			{
				this._class = value;
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x0000654E File Offset: 0x0000554E
		// (set) Token: 0x06000820 RID: 2080 RVA: 0x00006545 File Offset: 0x00005545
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

		// Token: 0x040003F8 RID: 1016
		private Guid _id;

		// Token: 0x040003F9 RID: 1017
		private int? _columnid;

		// Token: 0x040003FA RID: 1018
		private string _columnpath;

		// Token: 0x040003FB RID: 1019
		private string _teacherno;

		// Token: 0x040003FC RID: 1020
		private Guid _classid;

		// Token: 0x040003FD RID: 1021
		private string _schoolyear;

		// Token: 0x040003FE RID: 1022
		private Guid _termid;

		// Token: 0x040003FF RID: 1023
		private int? _weekday;

		// Token: 0x04000400 RID: 1024
		private int? _class;

		// Token: 0x04000401 RID: 1025
		private string _subjectcode;
	}
}
