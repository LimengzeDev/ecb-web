using System;

namespace KCAP.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class kcap_room_numbers
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000041 RID: 65 RVA: 0x000024AC File Offset: 0x000006AC
		// (set) Token: 0x06000040 RID: 64 RVA: 0x0000249F File Offset: 0x0000069F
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
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000024D0 File Offset: 0x000006D0
		// (set) Token: 0x06000042 RID: 66 RVA: 0x000024C4 File Offset: 0x000006C4
		public int? ColumnId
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

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000024F4 File Offset: 0x000006F4
		// (set) Token: 0x06000044 RID: 68 RVA: 0x000024E8 File Offset: 0x000006E8
		public string Columnpath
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002518 File Offset: 0x00000718
		// (set) Token: 0x06000046 RID: 70 RVA: 0x0000250C File Offset: 0x0000070C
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000049 RID: 73 RVA: 0x0000253C File Offset: 0x0000073C
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00002530 File Offset: 0x00000730
		public string Number
		{
			get
			{
				return this._number;
			}
			set
			{
				this._number = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00002560 File Offset: 0x00000760
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00002554 File Offset: 0x00000754
		public Guid ExamId
		{
			get
			{
				return this._examid;
			}
			set
			{
				this._examid = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002584 File Offset: 0x00000784
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00002578 File Offset: 0x00000778
		public int? Sort
		{
			get
			{
				return this._sort;
			}
			set
			{
				this._sort = value;
			}
		}

		// Token: 0x0400001E RID: 30
		private Guid _id;

		// Token: 0x0400001F RID: 31
		private int? _columnid;

		// Token: 0x04000020 RID: 32
		private string _columnpath;

		// Token: 0x04000021 RID: 33
		private Guid _roomid;

		// Token: 0x04000022 RID: 34
		private string _number;

		// Token: 0x04000023 RID: 35
		private Guid _examid;

		// Token: 0x04000024 RID: 36
		private int? _sort;
	}
}
