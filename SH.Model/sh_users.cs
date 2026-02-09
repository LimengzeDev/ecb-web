using System;

namespace SH.Model
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class sh_users
	{
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002824 File Offset: 0x00000A24
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00002819 File Offset: 0x00000A19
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
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002848 File Offset: 0x00000A48
		// (set) Token: 0x06000074 RID: 116 RVA: 0x0000283C File Offset: 0x00000A3C
		public int ColumnId
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000077 RID: 119 RVA: 0x0000286C File Offset: 0x00000A6C
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00002860 File Offset: 0x00000A60
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00002890 File Offset: 0x00000A90
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00002884 File Offset: 0x00000A84
		public Guid RoomId
		{
			get
			{
				return this._roomid;
			}
			set
			{
				this._roomid = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000028B4 File Offset: 0x00000AB4
		// (set) Token: 0x0600007A RID: 122 RVA: 0x000028A8 File Offset: 0x00000AA8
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

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000028D8 File Offset: 0x00000AD8
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000028CC File Offset: 0x00000ACC
		public bool IsLeader
		{
			get
			{
				return this._isleader;
			}
			set
			{
				this._isleader = value;
			}
		}

		// Token: 0x04000036 RID: 54
		private Guid _id;

		// Token: 0x04000037 RID: 55
		private int _columnid;

		// Token: 0x04000038 RID: 56
		private string _columnpath;

		// Token: 0x04000039 RID: 57
		private Guid _roomid;

		// Token: 0x0400003A RID: 58
		private Guid _userid;

		// Token: 0x0400003B RID: 59
		private bool _isleader;
	}
}
