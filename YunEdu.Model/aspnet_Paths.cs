using System;

namespace YunEdu.Model
{
	// Token: 0x02000078 RID: 120
	[Serializable]
	public class aspnet_Paths
	{
		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06000D9D RID: 3485 RVA: 0x00009409 File Offset: 0x00008409
		// (set) Token: 0x06000D9C RID: 3484 RVA: 0x00009400 File Offset: 0x00008400
		public Guid ApplicationId
		{
			get
			{
				return this._applicationid;
			}
			set
			{
				this._applicationid = value;
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06000D9F RID: 3487 RVA: 0x0000941A File Offset: 0x0000841A
		// (set) Token: 0x06000D9E RID: 3486 RVA: 0x00009411 File Offset: 0x00008411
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

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06000DA1 RID: 3489 RVA: 0x0000942B File Offset: 0x0000842B
		// (set) Token: 0x06000DA0 RID: 3488 RVA: 0x00009422 File Offset: 0x00008422
		public string Path
		{
			get
			{
				return this._path;
			}
			set
			{
				this._path = value;
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x0000943C File Offset: 0x0000843C
		// (set) Token: 0x06000DA2 RID: 3490 RVA: 0x00009433 File Offset: 0x00008433
		public string LoweredPath
		{
			get
			{
				return this._loweredpath;
			}
			set
			{
				this._loweredpath = value;
			}
		}

		// Token: 0x040006A7 RID: 1703
		private Guid _applicationid;

		// Token: 0x040006A8 RID: 1704
		private Guid _pathid = Guid.NewGuid();

		// Token: 0x040006A9 RID: 1705
		private string _path;

		// Token: 0x040006AA RID: 1706
		private string _loweredpath;
	}
}
