using System;

namespace YunEdu.Model
{
	// Token: 0x0200007A RID: 122
	[Serializable]
	public class aspnet_PersonalizationPerUser
	{
		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x0000949B File Offset: 0x0000849B
		// (set) Token: 0x06000DAC RID: 3500 RVA: 0x00009492 File Offset: 0x00008492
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

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06000DAF RID: 3503 RVA: 0x000094AC File Offset: 0x000084AC
		// (set) Token: 0x06000DAE RID: 3502 RVA: 0x000094A3 File Offset: 0x000084A3
		public Guid PathId
		{
			get
			{
				return this._pathid;
			}
			set
			{
				this._pathid = value;
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x000094BD File Offset: 0x000084BD
		// (set) Token: 0x06000DB0 RID: 3504 RVA: 0x000094B4 File Offset: 0x000084B4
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

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x000094CE File Offset: 0x000084CE
		// (set) Token: 0x06000DB2 RID: 3506 RVA: 0x000094C5 File Offset: 0x000084C5
		public byte[] PageSettings
		{
			get
			{
				return this._pagesettings;
			}
			set
			{
				this._pagesettings = value;
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06000DB5 RID: 3509 RVA: 0x000094DF File Offset: 0x000084DF
		// (set) Token: 0x06000DB4 RID: 3508 RVA: 0x000094D6 File Offset: 0x000084D6
		public DateTime LastUpdatedDate
		{
			get
			{
				return this._lastupdateddate;
			}
			set
			{
				this._lastupdateddate = value;
			}
		}

		// Token: 0x040006AE RID: 1710
		private Guid _id = Guid.NewGuid();

		// Token: 0x040006AF RID: 1711
		private Guid _pathid;

		// Token: 0x040006B0 RID: 1712
		private Guid _userid;

		// Token: 0x040006B1 RID: 1713
		private byte[] _pagesettings;

		// Token: 0x040006B2 RID: 1714
		private DateTime _lastupdateddate;
	}
}
