using System;

namespace NXWRZ.Model
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class nxwrz_duty_users
	{
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002320 File Offset: 0x00000520
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00002317 File Offset: 0x00000517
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

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002331 File Offset: 0x00000531
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00002328 File Offset: 0x00000528
		public Guid DutyId
		{
			get
			{
				return this._dutyid;
			}
			set
			{
				this._dutyid = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002342 File Offset: 0x00000542
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00002339 File Offset: 0x00000539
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

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002353 File Offset: 0x00000553
		// (set) Token: 0x0600005B RID: 91 RVA: 0x0000234A File Offset: 0x0000054A
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002364 File Offset: 0x00000564
		// (set) Token: 0x0600005D RID: 93 RVA: 0x0000235B File Offset: 0x0000055B
		public Guid CreateUserId
		{
			get
			{
				return this._createuserid;
			}
			set
			{
				this._createuserid = value;
			}
		}

		// Token: 0x04000028 RID: 40
		private Guid _id;

		// Token: 0x04000029 RID: 41
		private Guid _dutyid;

		// Token: 0x0400002A RID: 42
		private Guid _userid;

		// Token: 0x0400002B RID: 43
		private DateTime? _createtime;

		// Token: 0x0400002C RID: 44
		private Guid _createuserid;
	}
}
