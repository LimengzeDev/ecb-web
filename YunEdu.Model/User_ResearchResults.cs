using System;

namespace YunEdu.Model
{
	// Token: 0x0200009E RID: 158
	[Serializable]
	public class User_ResearchResults
	{
		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x060011CD RID: 4557 RVA: 0x0000B86D File Offset: 0x0000A86D
		// (set) Token: 0x060011CC RID: 4556 RVA: 0x0000B864 File Offset: 0x0000A864
		public Guid ResearchID
		{
			get
			{
				return this._researchid;
			}
			set
			{
				this._researchid = value;
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x060011CF RID: 4559 RVA: 0x0000B87E File Offset: 0x0000A87E
		// (set) Token: 0x060011CE RID: 4558 RVA: 0x0000B875 File Offset: 0x0000A875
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

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x060011D1 RID: 4561 RVA: 0x0000B88F File Offset: 0x0000A88F
		// (set) Token: 0x060011D0 RID: 4560 RVA: 0x0000B886 File Offset: 0x0000A886
		public DateTime Time
		{
			get
			{
				return this._time;
			}
			set
			{
				this._time = value;
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x060011D3 RID: 4563 RVA: 0x0000B8A0 File Offset: 0x0000A8A0
		// (set) Token: 0x060011D2 RID: 4562 RVA: 0x0000B897 File Offset: 0x0000A897
		public string Subject
		{
			get
			{
				return this._subject;
			}
			set
			{
				this._subject = value;
			}
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x060011D5 RID: 4565 RVA: 0x0000B8B1 File Offset: 0x0000A8B1
		// (set) Token: 0x060011D4 RID: 4564 RVA: 0x0000B8A8 File Offset: 0x0000A8A8
		public string NewspapersORpress
		{
			get
			{
				return this._newspapersorpress;
			}
			set
			{
				this._newspapersorpress = value;
			}
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x060011D7 RID: 4567 RVA: 0x0000B8C2 File Offset: 0x0000A8C2
		// (set) Token: 0x060011D6 RID: 4566 RVA: 0x0000B8B9 File Offset: 0x0000A8B9
		public int Ranking
		{
			get
			{
				return this._ranking;
			}
			set
			{
				this._ranking = value;
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x060011D9 RID: 4569 RVA: 0x0000B8D3 File Offset: 0x0000A8D3
		// (set) Token: 0x060011D8 RID: 4568 RVA: 0x0000B8CA File Offset: 0x0000A8CA
		public bool IsDelete
		{
			get
			{
				return this._isdelete;
			}
			set
			{
				this._isdelete = value;
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x060011DB RID: 4571 RVA: 0x0000B8E4 File Offset: 0x0000A8E4
		// (set) Token: 0x060011DA RID: 4570 RVA: 0x0000B8DB File Offset: 0x0000A8DB
		public Guid LastEditBy
		{
			get
			{
				return this._lasteditby;
			}
			set
			{
				this._lasteditby = value;
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x060011DD RID: 4573 RVA: 0x0000B8F5 File Offset: 0x0000A8F5
		// (set) Token: 0x060011DC RID: 4572 RVA: 0x0000B8EC File Offset: 0x0000A8EC
		public DateTime LastEditDate
		{
			get
			{
				return this._lasteditdate;
			}
			set
			{
				this._lasteditdate = value;
			}
		}

		// Token: 0x040008AF RID: 2223
		private Guid _researchid;

		// Token: 0x040008B0 RID: 2224
		private Guid _userid;

		// Token: 0x040008B1 RID: 2225
		private DateTime _time;

		// Token: 0x040008B2 RID: 2226
		private string _subject;

		// Token: 0x040008B3 RID: 2227
		private string _newspapersorpress;

		// Token: 0x040008B4 RID: 2228
		private int _ranking;

		// Token: 0x040008B5 RID: 2229
		private bool _isdelete;

		// Token: 0x040008B6 RID: 2230
		private Guid _lasteditby;

		// Token: 0x040008B7 RID: 2231
		private DateTime _lasteditdate = DateTime.Now;
	}
}
