using System;

namespace HYKQ.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class HY_PeopleAttend
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002494 File Offset: 0x00000694
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002487 File Offset: 0x00000687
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

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000041 RID: 65 RVA: 0x000024B8 File Offset: 0x000006B8
		// (set) Token: 0x06000040 RID: 64 RVA: 0x000024AC File Offset: 0x000006AC
		public Guid MeetingId
		{
			get
			{
				return this._meetingid;
			}
			set
			{
				this._meetingid = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000024DC File Offset: 0x000006DC
		// (set) Token: 0x06000042 RID: 66 RVA: 0x000024D0 File Offset: 0x000006D0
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002500 File Offset: 0x00000700
		// (set) Token: 0x06000044 RID: 68 RVA: 0x000024F4 File Offset: 0x000006F4
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00002518 File Offset: 0x00000718
		// (set) Token: 0x06000047 RID: 71 RVA: 0x0000252F File Offset: 0x0000072F
		public int Type { get; set; }

		// Token: 0x0400001F RID: 31
		private Guid _id;

		// Token: 0x04000020 RID: 32
		private Guid _meetingid;

		// Token: 0x04000021 RID: 33
		private Guid _userid;

		// Token: 0x04000022 RID: 34
		private string _name;
	}
}
