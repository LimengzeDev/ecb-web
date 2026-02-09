using System;

namespace YunEdu.Model
{
	// Token: 0x02000097 RID: 151
	[Serializable]
	public class UserInfo_ChangeRecords
	{
		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06001142 RID: 4418 RVA: 0x0000B3A7 File Offset: 0x0000A3A7
		// (set) Token: 0x06001141 RID: 4417 RVA: 0x0000B39E File Offset: 0x0000A39E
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

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06001144 RID: 4420 RVA: 0x0000B3B8 File Offset: 0x0000A3B8
		// (set) Token: 0x06001143 RID: 4419 RVA: 0x0000B3AF File Offset: 0x0000A3AF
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

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x0000B3C9 File Offset: 0x0000A3C9
		// (set) Token: 0x06001145 RID: 4421 RVA: 0x0000B3C0 File Offset: 0x0000A3C0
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

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x0000B3DA File Offset: 0x0000A3DA
		// (set) Token: 0x06001147 RID: 4423 RVA: 0x0000B3D1 File Offset: 0x0000A3D1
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

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x0000B3EB File Offset: 0x0000A3EB
		// (set) Token: 0x06001149 RID: 4425 RVA: 0x0000B3E2 File Offset: 0x0000A3E2
		public string DanWei
		{
			get
			{
				return this._danwei;
			}
			set
			{
				this._danwei = value;
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x0600114C RID: 4428 RVA: 0x0000B3FC File Offset: 0x0000A3FC
		// (set) Token: 0x0600114B RID: 4427 RVA: 0x0000B3F3 File Offset: 0x0000A3F3
		public string Comments
		{
			get
			{
				return this._comments;
			}
			set
			{
				this._comments = value;
			}
		}

		// Token: 0x0400086B RID: 2155
		private Guid _id;

		// Token: 0x0400086C RID: 2156
		private Guid _userid;

		// Token: 0x0400086D RID: 2157
		private DateTime? _begintime;

		// Token: 0x0400086E RID: 2158
		private DateTime? _endtime;

		// Token: 0x0400086F RID: 2159
		private string _danwei;

		// Token: 0x04000870 RID: 2160
		private string _comments;
	}
}
