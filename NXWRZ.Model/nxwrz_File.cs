using System;

namespace NXWRZ.Model
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class nxwrz_File
	{
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000061 RID: 97 RVA: 0x0000237D File Offset: 0x0000057D
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00002374 File Offset: 0x00000574
		public Guid FileId
		{
			get
			{
				return this._fileid;
			}
			set
			{
				this._fileid = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000063 RID: 99 RVA: 0x0000238E File Offset: 0x0000058E
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00002385 File Offset: 0x00000585
		public Guid ClassId
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000065 RID: 101 RVA: 0x0000239F File Offset: 0x0000059F
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00002396 File Offset: 0x00000596
		public int? SchoolGirl
		{
			get
			{
				return this._schoolgirl;
			}
			set
			{
				this._schoolgirl = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000067 RID: 103 RVA: 0x000023B0 File Offset: 0x000005B0
		// (set) Token: 0x06000066 RID: 102 RVA: 0x000023A7 File Offset: 0x000005A7
		public int? Boarders
		{
			get
			{
				return this._boarders;
			}
			set
			{
				this._boarders = value;
			}
		}

		// Token: 0x0400002D RID: 45
		private Guid _fileid;

		// Token: 0x0400002E RID: 46
		private Guid _classid;

		// Token: 0x0400002F RID: 47
		private int? _schoolgirl;

		// Token: 0x04000030 RID: 48
		private int? _boarders;
	}
}
