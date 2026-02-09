using System;

namespace YunEdu.Model
{
	// Token: 0x02000036 RID: 54
	[Serializable]
	public class JC_StationSMS_Users
	{
		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00005005 File Offset: 0x00004005
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x00004FFC File Offset: 0x00003FFC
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

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x00005016 File Offset: 0x00004016
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x0000500D File Offset: 0x0000400D
		public Guid StationID
		{
			get
			{
				return this._stationid;
			}
			set
			{
				this._stationid = value;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00005027 File Offset: 0x00004027
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x0000501E File Offset: 0x0000401E
		public string Cname
		{
			get
			{
				return this._cname;
			}
			set
			{
				this._cname = value;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x00005038 File Offset: 0x00004038
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x0000502F File Offset: 0x0000402F
		public string UserName
		{
			get
			{
				return this._username;
			}
			set
			{
				this._username = value;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x00005049 File Offset: 0x00004049
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x00005040 File Offset: 0x00004040
		public bool IsRead
		{
			get
			{
				return this._isread;
			}
			set
			{
				this._isread = value;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0000505A File Offset: 0x0000405A
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x00005051 File Offset: 0x00004051
		public DateTime? ReadTime
		{
			get
			{
				return this._readtime;
			}
			set
			{
				this._readtime = value;
			}
		}

		// Token: 0x040002C6 RID: 710
		private Guid _id;

		// Token: 0x040002C7 RID: 711
		private Guid _stationid;

		// Token: 0x040002C8 RID: 712
		private string _cname;

		// Token: 0x040002C9 RID: 713
		private string _username;

		// Token: 0x040002CA RID: 714
		private bool _isread;

		// Token: 0x040002CB RID: 715
		private DateTime? _readtime;
	}
}
