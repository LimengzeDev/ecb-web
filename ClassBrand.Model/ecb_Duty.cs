using System;

namespace ClassBrand.Model
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class ecb_Duty
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003E RID: 62 RVA: 0x0000247C File Offset: 0x0000067C
		// (set) Token: 0x0600003D RID: 61 RVA: 0x0000246F File Offset: 0x0000066F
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000024A0 File Offset: 0x000006A0
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002494 File Offset: 0x00000694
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

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000042 RID: 66 RVA: 0x000024C4 File Offset: 0x000006C4
		// (set) Token: 0x06000041 RID: 65 RVA: 0x000024B8 File Offset: 0x000006B8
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

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000024E8 File Offset: 0x000006E8
		// (set) Token: 0x06000043 RID: 67 RVA: 0x000024DC File Offset: 0x000006DC
		public Guid GradeId
		{
			get
			{
				return this._gradeid;
			}
			set
			{
				this._gradeid = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000046 RID: 70 RVA: 0x0000250C File Offset: 0x0000070C
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00002500 File Offset: 0x00000700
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002530 File Offset: 0x00000730
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00002524 File Offset: 0x00000724
		public Guid StudentId
		{
			get
			{
				return this._studentid;
			}
			set
			{
				this._studentid = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002554 File Offset: 0x00000754
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00002548 File Offset: 0x00000748
		public DateTime DutyTime
		{
			get
			{
				return this._dutytime;
			}
			set
			{
				this._dutytime = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002578 File Offset: 0x00000778
		// (set) Token: 0x0600004B RID: 75 RVA: 0x0000256C File Offset: 0x0000076C
		public Guid Arrange
		{
			get
			{
				return this._arrange;
			}
			set
			{
				this._arrange = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004E RID: 78 RVA: 0x0000259C File Offset: 0x0000079C
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00002590 File Offset: 0x00000790
		public DateTime ArrangeTime
		{
			get
			{
				return this._arrangetime;
			}
			set
			{
				this._arrangetime = value;
			}
		}

		// Token: 0x0400001D RID: 29
		private Guid _id;

		// Token: 0x0400001E RID: 30
		private int _columnid;

		// Token: 0x0400001F RID: 31
		private string _columnpath;

		// Token: 0x04000020 RID: 32
		private Guid _gradeid;

		// Token: 0x04000021 RID: 33
		private Guid _classid;

		// Token: 0x04000022 RID: 34
		private Guid _studentid;

		// Token: 0x04000023 RID: 35
		private DateTime _dutytime;

		// Token: 0x04000024 RID: 36
		private Guid _arrange;

		// Token: 0x04000025 RID: 37
		private DateTime _arrangetime;
	}
}
