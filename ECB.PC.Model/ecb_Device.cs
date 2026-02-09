using System;

namespace ECB.PC.Model
{
	// Token: 0x02000012 RID: 18
	[Serializable]
	public class ecb_Device
	{
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000185 RID: 389 RVA: 0x000039AC File Offset: 0x00001BAC
		// (set) Token: 0x06000184 RID: 388 RVA: 0x000039A0 File Offset: 0x00001BA0
		public Guid ID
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

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000187 RID: 391 RVA: 0x000039D0 File Offset: 0x00001BD0
		// (set) Token: 0x06000186 RID: 390 RVA: 0x000039C4 File Offset: 0x00001BC4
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

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000189 RID: 393 RVA: 0x000039F4 File Offset: 0x00001BF4
		// (set) Token: 0x06000188 RID: 392 RVA: 0x000039E8 File Offset: 0x00001BE8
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

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00003A18 File Offset: 0x00001C18
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00003A0C File Offset: 0x00001C0C
		public string DeviceNo
		{
			get
			{
				return this._deviceno;
			}
			set
			{
				this._deviceno = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00003A3C File Offset: 0x00001C3C
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00003A30 File Offset: 0x00001C30
		public string DeviceName
		{
			get
			{
				return this._devicename;
			}
			set
			{
				this._devicename = value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00003A60 File Offset: 0x00001C60
		// (set) Token: 0x0600018E RID: 398 RVA: 0x00003A54 File Offset: 0x00001C54
		public string Place
		{
			get
			{
				return this._place;
			}
			set
			{
				this._place = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00003A84 File Offset: 0x00001C84
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00003A78 File Offset: 0x00001C78
		public DateTime CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00003AA8 File Offset: 0x00001CA8
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00003A9C File Offset: 0x00001C9C
		public Guid CreateUserId
		{
			get
			{
				return this._createuserid;
			}
			set
			{
				this._createuserid = value;
			}
		}

		// Token: 0x040000C0 RID: 192
		private Guid _id;

		// Token: 0x040000C1 RID: 193
		private int _columnid;

		// Token: 0x040000C2 RID: 194
		private string _columnpath;

		// Token: 0x040000C3 RID: 195
		private string _deviceno;

		// Token: 0x040000C4 RID: 196
		private string _devicename;

		// Token: 0x040000C5 RID: 197
		private string _place;

		// Token: 0x040000C6 RID: 198
		private DateTime _createdate;

		// Token: 0x040000C7 RID: 199
		private Guid _createuserid;
	}
}
