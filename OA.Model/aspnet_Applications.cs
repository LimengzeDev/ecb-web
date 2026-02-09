using System;

namespace OA.Model
{
	// Token: 0x02000002 RID: 2
	[Serializable]
	public class aspnet_Applications
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x0000206C File Offset: 0x0000026C
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002063 File Offset: 0x00000263
		public string ApplicationName
		{
			get
			{
				return this._applicationname;
			}
			set
			{
				this._applicationname = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000207D File Offset: 0x0000027D
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002074 File Offset: 0x00000274
		public string LoweredApplicationName
		{
			get
			{
				return this._loweredapplicationname;
			}
			set
			{
				this._loweredapplicationname = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x0000208E File Offset: 0x0000028E
		// (set) Token: 0x06000006 RID: 6 RVA: 0x00002085 File Offset: 0x00000285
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

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000009 RID: 9 RVA: 0x0000209F File Offset: 0x0000029F
		// (set) Token: 0x06000008 RID: 8 RVA: 0x00002096 File Offset: 0x00000296
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000020B0 File Offset: 0x000002B0
		// (set) Token: 0x0600000A RID: 10 RVA: 0x000020A7 File Offset: 0x000002A7
		public int SortId
		{
			get
			{
				return this._sortId;
			}
			set
			{
				this._sortId = value;
			}
		}

		// Token: 0x04000001 RID: 1
		private string _applicationname;

		// Token: 0x04000002 RID: 2
		private string _loweredapplicationname;

		// Token: 0x04000003 RID: 3
		private Guid _applicationid = Guid.NewGuid();

		// Token: 0x04000004 RID: 4
		private string _description;

		// Token: 0x04000005 RID: 5
		private int _sortId;
	}
}
