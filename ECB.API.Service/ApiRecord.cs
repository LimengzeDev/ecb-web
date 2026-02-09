using System;

namespace ECB.API.Service
{
	// Token: 0x0200000A RID: 10
	public class ApiRecord
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00005FEE File Offset: 0x000041EE
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00005FF6 File Offset: 0x000041F6
		public string Cardid { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00005FFF File Offset: 0x000041FF
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00006007 File Offset: 0x00004207
		public string Deviceid { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00006010 File Offset: 0x00004210
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00006028 File Offset: 0x00004228
		public int Flag
		{
			get
			{
				return this.flag;
			}
			set
			{
				bool flag = value == 0;
				if (flag)
				{
					this.flag = 1;
				}
				else
				{
					bool flag2 = value == 1;
					if (flag2)
					{
						this.flag = 2;
					}
					else
					{
						this.flag = value;
					}
				}
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00006068 File Offset: 0x00004268
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00006080 File Offset: 0x00004280
		public int Time
		{
			get
			{
				return this.time;
			}
			set
			{
				this.time = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000059 RID: 89 RVA: 0x0000608C File Offset: 0x0000428C
		public DateTime ReadTime
		{
			get
			{
				return TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)).AddSeconds((double)this.time);
			}
		}

		// Token: 0x04000031 RID: 49
		private int time;

		// Token: 0x04000032 RID: 50
		private int flag;
	}
}
