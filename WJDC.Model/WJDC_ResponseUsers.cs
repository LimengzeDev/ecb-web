using System;

namespace WJDC.Model
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class WJDC_ResponseUsers
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000026AC File Offset: 0x000008AC
		// (set) Token: 0x0600005D RID: 93 RVA: 0x000026A1 File Offset: 0x000008A1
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

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000026D0 File Offset: 0x000008D0
		// (set) Token: 0x0600005F RID: 95 RVA: 0x000026C4 File Offset: 0x000008C4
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

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000026F4 File Offset: 0x000008F4
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000026E8 File Offset: 0x000008E8
		public Guid SuerveryId
		{
			get
			{
				return this._suerveryid;
			}
			set
			{
				this._suerveryid = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002718 File Offset: 0x00000918
		// (set) Token: 0x06000063 RID: 99 RVA: 0x0000270C File Offset: 0x0000090C
		public string FromIP
		{
			get
			{
				return this._fromip;
			}
			set
			{
				this._fromip = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000066 RID: 102 RVA: 0x0000273C File Offset: 0x0000093C
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00002730 File Offset: 0x00000930
		public DateTime? StartTime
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

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002760 File Offset: 0x00000960
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00002754 File Offset: 0x00000954
		public DateTime? PostTime
		{
			get
			{
				return this._posttime;
			}
			set
			{
				this._posttime = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002784 File Offset: 0x00000984
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00002778 File Offset: 0x00000978
		public int? ColumnId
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

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000027A8 File Offset: 0x000009A8
		// (set) Token: 0x0600006B RID: 107 RVA: 0x0000279C File Offset: 0x0000099C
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000027CC File Offset: 0x000009CC
		// (set) Token: 0x0600006D RID: 109 RVA: 0x000027C0 File Offset: 0x000009C0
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
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000027F0 File Offset: 0x000009F0
		// (set) Token: 0x0600006F RID: 111 RVA: 0x000027E4 File Offset: 0x000009E4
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

		// Token: 0x0400002C RID: 44
		private Guid _id;

		// Token: 0x0400002D RID: 45
		private Guid _userid;

		// Token: 0x0400002E RID: 46
		private Guid _suerveryid;

		// Token: 0x0400002F RID: 47
		private string _fromip;

		// Token: 0x04000030 RID: 48
		private DateTime? _starttime;

		// Token: 0x04000031 RID: 49
		private DateTime? _posttime;

		// Token: 0x04000032 RID: 50
		private int? _columnid;

		// Token: 0x04000033 RID: 51
		private string _columnpath;

		// Token: 0x04000034 RID: 52
		private Guid _termid;

		// Token: 0x04000035 RID: 53
		private string _schoolyear;
	}
}
