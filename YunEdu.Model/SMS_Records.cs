using System;

namespace YunEdu.Model
{
	// Token: 0x0200006C RID: 108
	[Serializable]
	public class SMS_Records
	{
		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06000C06 RID: 3078 RVA: 0x00008675 File Offset: 0x00007675
		// (set) Token: 0x06000C07 RID: 3079 RVA: 0x0000867D File Offset: 0x0000767D
		public string Module
		{
			get
			{
				return this._module;
			}
			set
			{
				this._module = value;
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06000C09 RID: 3081 RVA: 0x0000868F File Offset: 0x0000768F
		// (set) Token: 0x06000C08 RID: 3080 RVA: 0x00008686 File Offset: 0x00007686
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

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06000C0B RID: 3083 RVA: 0x000086A0 File Offset: 0x000076A0
		// (set) Token: 0x06000C0A RID: 3082 RVA: 0x00008697 File Offset: 0x00007697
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

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06000C0D RID: 3085 RVA: 0x000086B1 File Offset: 0x000076B1
		// (set) Token: 0x06000C0C RID: 3084 RVA: 0x000086A8 File Offset: 0x000076A8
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

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06000C0F RID: 3087 RVA: 0x000086C2 File Offset: 0x000076C2
		// (set) Token: 0x06000C0E RID: 3086 RVA: 0x000086B9 File Offset: 0x000076B9
		public DateTime? SendTime
		{
			get
			{
				return this._sendtime;
			}
			set
			{
				this._sendtime = value;
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06000C11 RID: 3089 RVA: 0x000086D3 File Offset: 0x000076D3
		// (set) Token: 0x06000C10 RID: 3088 RVA: 0x000086CA File Offset: 0x000076CA
		public Guid SendUserId
		{
			get
			{
				return this._senduserid;
			}
			set
			{
				this._senduserid = value;
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06000C13 RID: 3091 RVA: 0x000086E4 File Offset: 0x000076E4
		// (set) Token: 0x06000C12 RID: 3090 RVA: 0x000086DB File Offset: 0x000076DB
		public string SendUserName
		{
			get
			{
				return this._sendusername;
			}
			set
			{
				this._sendusername = value;
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06000C15 RID: 3093 RVA: 0x000086F5 File Offset: 0x000076F5
		// (set) Token: 0x06000C14 RID: 3092 RVA: 0x000086EC File Offset: 0x000076EC
		public int? SendStatus
		{
			get
			{
				return this._sendstatus;
			}
			set
			{
				this._sendstatus = value;
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06000C17 RID: 3095 RVA: 0x00008706 File Offset: 0x00007706
		// (set) Token: 0x06000C16 RID: 3094 RVA: 0x000086FD File Offset: 0x000076FD
		public bool IsGroupSend
		{
			get
			{
				return this._isgroupsend;
			}
			set
			{
				this._isgroupsend = value;
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06000C19 RID: 3097 RVA: 0x00008717 File Offset: 0x00007717
		// (set) Token: 0x06000C18 RID: 3096 RVA: 0x0000870E File Offset: 0x0000770E
		public int? SuccessCount
		{
			get
			{
				return this._successcount;
			}
			set
			{
				this._successcount = value;
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x00008728 File Offset: 0x00007728
		// (set) Token: 0x06000C1A RID: 3098 RVA: 0x0000871F File Offset: 0x0000771F
		public int? FailCount
		{
			get
			{
				return this._failcount;
			}
			set
			{
				this._failcount = value;
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x00008739 File Offset: 0x00007739
		// (set) Token: 0x06000C1C RID: 3100 RVA: 0x00008730 File Offset: 0x00007730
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

		// Token: 0x040005E1 RID: 1505
		private Guid _id;

		// Token: 0x040005E2 RID: 1506
		private int? _columnid;

		// Token: 0x040005E3 RID: 1507
		private string _columnpath;

		// Token: 0x040005E4 RID: 1508
		private DateTime? _sendtime;

		// Token: 0x040005E5 RID: 1509
		private Guid _senduserid;

		// Token: 0x040005E6 RID: 1510
		private string _sendusername;

		// Token: 0x040005E7 RID: 1511
		private int? _sendstatus;

		// Token: 0x040005E8 RID: 1512
		private bool _isgroupsend;

		// Token: 0x040005E9 RID: 1513
		private int? _successcount;

		// Token: 0x040005EA RID: 1514
		private int? _failcount;

		// Token: 0x040005EB RID: 1515
		private string _description;

		// Token: 0x040005EC RID: 1516
		private string _module;
	}
}
