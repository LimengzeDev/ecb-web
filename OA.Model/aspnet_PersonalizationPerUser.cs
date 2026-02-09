using System;

namespace OA.Model
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class aspnet_PersonalizationPerUser
	{
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000072 RID: 114 RVA: 0x0000242F File Offset: 0x0000062F
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00002426 File Offset: 0x00000626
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

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002440 File Offset: 0x00000640
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00002437 File Offset: 0x00000637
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

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00002451 File Offset: 0x00000651
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00002448 File Offset: 0x00000648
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

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00002462 File Offset: 0x00000662
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00002459 File Offset: 0x00000659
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

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00002473 File Offset: 0x00000673
		// (set) Token: 0x06000079 RID: 121 RVA: 0x0000246A File Offset: 0x0000066A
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

		// Token: 0x04000036 RID: 54
		private Guid _id = Guid.NewGuid();

		// Token: 0x04000037 RID: 55
		private Guid _pathid;

		// Token: 0x04000038 RID: 56
		private Guid _userid;

		// Token: 0x04000039 RID: 57
		private byte[] _pagesettings;

		// Token: 0x0400003A RID: 58
		private DateTime _lastupdateddate;
	}
}
