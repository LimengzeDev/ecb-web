using System;

namespace OA.Model
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class aspnet_Paths
	{
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000062 RID: 98 RVA: 0x0000239D File Offset: 0x0000059D
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00002394 File Offset: 0x00000594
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

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000064 RID: 100 RVA: 0x000023AE File Offset: 0x000005AE
		// (set) Token: 0x06000063 RID: 99 RVA: 0x000023A5 File Offset: 0x000005A5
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

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000066 RID: 102 RVA: 0x000023BF File Offset: 0x000005BF
		// (set) Token: 0x06000065 RID: 101 RVA: 0x000023B6 File Offset: 0x000005B6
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

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000068 RID: 104 RVA: 0x000023D0 File Offset: 0x000005D0
		// (set) Token: 0x06000067 RID: 103 RVA: 0x000023C7 File Offset: 0x000005C7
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

		// Token: 0x0400002F RID: 47
		private Guid _applicationid;

		// Token: 0x04000030 RID: 48
		private Guid _pathid = Guid.NewGuid();

		// Token: 0x04000031 RID: 49
		private string _path;

		// Token: 0x04000032 RID: 50
		private string _loweredpath;
	}
}
