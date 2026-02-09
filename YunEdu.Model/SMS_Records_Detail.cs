using System;

namespace YunEdu.Model
{
	// Token: 0x0200006D RID: 109
	[Serializable]
	public class SMS_Records_Detail
	{
		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06000C20 RID: 3104 RVA: 0x00008752 File Offset: 0x00007752
		// (set) Token: 0x06000C1F RID: 3103 RVA: 0x00008749 File Offset: 0x00007749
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

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06000C22 RID: 3106 RVA: 0x00008763 File Offset: 0x00007763
		// (set) Token: 0x06000C21 RID: 3105 RVA: 0x0000875A File Offset: 0x0000775A
		public Guid RecordId
		{
			get
			{
				return this._recordid;
			}
			set
			{
				this._recordid = value;
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x00008774 File Offset: 0x00007774
		// (set) Token: 0x06000C23 RID: 3107 RVA: 0x0000876B File Offset: 0x0000776B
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

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06000C26 RID: 3110 RVA: 0x00008785 File Offset: 0x00007785
		// (set) Token: 0x06000C25 RID: 3109 RVA: 0x0000877C File Offset: 0x0000777C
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

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06000C28 RID: 3112 RVA: 0x00008796 File Offset: 0x00007796
		// (set) Token: 0x06000C27 RID: 3111 RVA: 0x0000878D File Offset: 0x0000778D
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

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06000C2A RID: 3114 RVA: 0x000087A7 File Offset: 0x000077A7
		// (set) Token: 0x06000C29 RID: 3113 RVA: 0x0000879E File Offset: 0x0000779E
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

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x000087B8 File Offset: 0x000077B8
		// (set) Token: 0x06000C2B RID: 3115 RVA: 0x000087AF File Offset: 0x000077AF
		public string Phone
		{
			get
			{
				return this._phone;
			}
			set
			{
				this._phone = value;
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06000C2E RID: 3118 RVA: 0x000087C9 File Offset: 0x000077C9
		// (set) Token: 0x06000C2D RID: 3117 RVA: 0x000087C0 File Offset: 0x000077C0
		public string SendContent
		{
			get
			{
				return this._sendcontent;
			}
			set
			{
				this._sendcontent = value;
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06000C30 RID: 3120 RVA: 0x000087DA File Offset: 0x000077DA
		// (set) Token: 0x06000C2F RID: 3119 RVA: 0x000087D1 File Offset: 0x000077D1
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

		// Token: 0x040005ED RID: 1517
		private Guid _id;

		// Token: 0x040005EE RID: 1518
		private Guid _recordid;

		// Token: 0x040005EF RID: 1519
		private int? _columnid;

		// Token: 0x040005F0 RID: 1520
		private string _columnpath;

		// Token: 0x040005F1 RID: 1521
		private Guid _userid;

		// Token: 0x040005F2 RID: 1522
		private string _name;

		// Token: 0x040005F3 RID: 1523
		private string _phone;

		// Token: 0x040005F4 RID: 1524
		private string _sendcontent;

		// Token: 0x040005F5 RID: 1525
		private int? _sendstatus;
	}
}
