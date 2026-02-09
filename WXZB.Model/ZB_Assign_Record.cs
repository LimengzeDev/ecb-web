using System;

namespace WXZB.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class ZB_Assign_Record
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002144 File Offset: 0x00000344
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00002139 File Offset: 0x00000339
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002168 File Offset: 0x00000368
		// (set) Token: 0x06000012 RID: 18 RVA: 0x0000215C File Offset: 0x0000035C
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

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000218C File Offset: 0x0000038C
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002180 File Offset: 0x00000380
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000021B0 File Offset: 0x000003B0
		// (set) Token: 0x06000016 RID: 22 RVA: 0x000021A4 File Offset: 0x000003A4
		public Guid ProjectId
		{
			get
			{
				return this._projectid;
			}
			set
			{
				this._projectid = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000021C8 File Offset: 0x000003C8
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000021E0 File Offset: 0x000003E0
		public int SchoolId
		{
			get
			{
				return this._schoolId;
			}
			set
			{
				this._schoolId = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000021F4 File Offset: 0x000003F4
		// (set) Token: 0x0600001A RID: 26 RVA: 0x000021EA File Offset: 0x000003EA
		public int Counts
		{
			get
			{
				return this._counts;
			}
			set
			{
				this._counts = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002218 File Offset: 0x00000418
		// (set) Token: 0x0600001C RID: 28 RVA: 0x0000220C File Offset: 0x0000040C
		public Guid Creator
		{
			get
			{
				return this._creator;
			}
			set
			{
				this._creator = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001F RID: 31 RVA: 0x0000223C File Offset: 0x0000043C
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00002230 File Offset: 0x00000430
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

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002254 File Offset: 0x00000454
		// (set) Token: 0x06000021 RID: 33 RVA: 0x0000226C File Offset: 0x0000046C
		public string AssignNo
		{
			get
			{
				return this._assignNo;
			}
			set
			{
				this._assignNo = value;
			}
		}

		// Token: 0x04000007 RID: 7
		private Guid _id;

		// Token: 0x04000008 RID: 8
		private int _columnid;

		// Token: 0x04000009 RID: 9
		private string _columnpath;

		// Token: 0x0400000A RID: 10
		private Guid _projectid;

		// Token: 0x0400000B RID: 11
		private int _schoolId;

		// Token: 0x0400000C RID: 12
		private int _counts;

		// Token: 0x0400000D RID: 13
		private Guid _creator;

		// Token: 0x0400000E RID: 14
		private DateTime? _createtime;

		// Token: 0x0400000F RID: 15
		private string _assignNo;
	}
}
