using System;

namespace YunEdu.Model
{
	// Token: 0x02000079 RID: 121
	[Serializable]
	public class aspnet_PersonalizationAllUsers
	{
		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x00009455 File Offset: 0x00008455
		// (set) Token: 0x06000DA5 RID: 3493 RVA: 0x0000944C File Offset: 0x0000844C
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

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x00009466 File Offset: 0x00008466
		// (set) Token: 0x06000DA7 RID: 3495 RVA: 0x0000945D File Offset: 0x0000845D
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

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x00009477 File Offset: 0x00008477
		// (set) Token: 0x06000DA9 RID: 3497 RVA: 0x0000946E File Offset: 0x0000846E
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

		// Token: 0x040006AB RID: 1707
		private Guid _pathid;

		// Token: 0x040006AC RID: 1708
		private byte[] _pagesettings;

		// Token: 0x040006AD RID: 1709
		private DateTime _lastupdateddate;
	}
}
