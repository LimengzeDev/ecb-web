using System;

namespace ECB.PC.Model
{
	// Token: 0x0200002B RID: 43
	[Serializable]
	public class ecb_reboot_time
	{
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000350 RID: 848 RVA: 0x00005830 File Offset: 0x00003A30
		// (set) Token: 0x0600034F RID: 847 RVA: 0x00005824 File Offset: 0x00003A24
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

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00005854 File Offset: 0x00003A54
		// (set) Token: 0x06000351 RID: 849 RVA: 0x00005848 File Offset: 0x00003A48
		public Guid RuleId
		{
			get
			{
				return this._ruleid;
			}
			set
			{
				this._ruleid = value;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00005878 File Offset: 0x00003A78
		// (set) Token: 0x06000353 RID: 851 RVA: 0x0000586C File Offset: 0x00003A6C
		public int? WeekId
		{
			get
			{
				return this._weekid;
			}
			set
			{
				this._weekid = value;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000356 RID: 854 RVA: 0x0000589C File Offset: 0x00003A9C
		// (set) Token: 0x06000355 RID: 853 RVA: 0x00005890 File Offset: 0x00003A90
		public DateTime? BootTime
		{
			get
			{
				return this._boottime;
			}
			set
			{
				this._boottime = value;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000358 RID: 856 RVA: 0x000058C0 File Offset: 0x00003AC0
		// (set) Token: 0x06000357 RID: 855 RVA: 0x000058B4 File Offset: 0x00003AB4
		public DateTime? OffTime
		{
			get
			{
				return this._offtime;
			}
			set
			{
				this._offtime = value;
			}
		}

		// Token: 0x0400019A RID: 410
		private Guid _id;

		// Token: 0x0400019B RID: 411
		private Guid _ruleid;

		// Token: 0x0400019C RID: 412
		private int? _weekid;

		// Token: 0x0400019D RID: 413
		private DateTime? _boottime;

		// Token: 0x0400019E RID: 414
		private DateTime? _offtime;

		// Token: 0x0400019F RID: 415
		public bool IsUpdate;
	}
}
