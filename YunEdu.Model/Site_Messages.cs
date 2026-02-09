using System;

namespace YunEdu.Model
{
	// Token: 0x02000068 RID: 104
	[Serializable]
	public class Site_Messages
	{
		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x000083A5 File Offset: 0x000073A5
		// (set) Token: 0x06000BB0 RID: 2992 RVA: 0x0000839C File Offset: 0x0000739C
		public Guid MessageId
		{
			get
			{
				return this._messageid;
			}
			set
			{
				this._messageid = value;
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x000083B6 File Offset: 0x000073B6
		// (set) Token: 0x06000BB2 RID: 2994 RVA: 0x000083AD File Offset: 0x000073AD
		public string MessageTitle
		{
			get
			{
				return this._messagetitle;
			}
			set
			{
				this._messagetitle = value;
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x000083C7 File Offset: 0x000073C7
		// (set) Token: 0x06000BB4 RID: 2996 RVA: 0x000083BE File Offset: 0x000073BE
		public string MessageContent
		{
			get
			{
				return this._messagecontent;
			}
			set
			{
				this._messagecontent = value;
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x000083D8 File Offset: 0x000073D8
		// (set) Token: 0x06000BB6 RID: 2998 RVA: 0x000083CF File Offset: 0x000073CF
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

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x000083E9 File Offset: 0x000073E9
		// (set) Token: 0x06000BB8 RID: 3000 RVA: 0x000083E0 File Offset: 0x000073E0
		public bool IsShow
		{
			get
			{
				return this._isshow;
			}
			set
			{
				this._isshow = value;
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06000BBB RID: 3003 RVA: 0x000083FA File Offset: 0x000073FA
		// (set) Token: 0x06000BBA RID: 3002 RVA: 0x000083F1 File Offset: 0x000073F1
		public bool IsTop
		{
			get
			{
				return this._istop;
			}
			set
			{
				this._istop = value;
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x0000840B File Offset: 0x0000740B
		// (set) Token: 0x06000BBC RID: 3004 RVA: 0x00008402 File Offset: 0x00007402
		public int? MessageColor
		{
			get
			{
				return this._messagecolor;
			}
			set
			{
				this._messagecolor = value;
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x0000841C File Offset: 0x0000741C
		// (set) Token: 0x06000BBE RID: 3006 RVA: 0x00008413 File Offset: 0x00007413
		public int? MessageTypeId
		{
			get
			{
				return this._messagetypeid;
			}
			set
			{
				this._messagetypeid = value;
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x0000842D File Offset: 0x0000742D
		// (set) Token: 0x06000BC0 RID: 3008 RVA: 0x00008424 File Offset: 0x00007424
		public int? MessageModelId
		{
			get
			{
				return this._messagemodelid;
			}
			set
			{
				this._messagemodelid = value;
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x0000843E File Offset: 0x0000743E
		// (set) Token: 0x06000BC2 RID: 3010 RVA: 0x00008435 File Offset: 0x00007435
		public DateTime? MessageAddDate
		{
			get
			{
				return this._messageadddate;
			}
			set
			{
				this._messageadddate = value;
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x0000844F File Offset: 0x0000744F
		// (set) Token: 0x06000BC4 RID: 3012 RVA: 0x00008446 File Offset: 0x00007446
		public bool MessageBold
		{
			get
			{
				return this._messagebold;
			}
			set
			{
				this._messagebold = value;
			}
		}

		// Token: 0x040005B8 RID: 1464
		private Guid _messageid;

		// Token: 0x040005B9 RID: 1465
		private string _messagetitle;

		// Token: 0x040005BA RID: 1466
		private string _messagecontent;

		// Token: 0x040005BB RID: 1467
		private Guid _userid;

		// Token: 0x040005BC RID: 1468
		private bool _isshow;

		// Token: 0x040005BD RID: 1469
		private bool _istop;

		// Token: 0x040005BE RID: 1470
		private int? _messagecolor;

		// Token: 0x040005BF RID: 1471
		private int? _messagetypeid;

		// Token: 0x040005C0 RID: 1472
		private int? _messagemodelid;

		// Token: 0x040005C1 RID: 1473
		private DateTime? _messageadddate;

		// Token: 0x040005C2 RID: 1474
		private bool _messagebold;
	}
}
