using System;

namespace YunEdu.Model
{
	// Token: 0x0200006F RID: 111
	[Serializable]
	public class SMS_User_Config
	{
		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x00008894 File Offset: 0x00007894
		// (set) Token: 0x06000C45 RID: 3141 RVA: 0x0000888B File Offset: 0x0000788B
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

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06000C48 RID: 3144 RVA: 0x000088A5 File Offset: 0x000078A5
		// (set) Token: 0x06000C47 RID: 3143 RVA: 0x0000889C File Offset: 0x0000789C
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

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x000088B6 File Offset: 0x000078B6
		// (set) Token: 0x06000C49 RID: 3145 RVA: 0x000088AD File Offset: 0x000078AD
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

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x000088C7 File Offset: 0x000078C7
		// (set) Token: 0x06000C4B RID: 3147 RVA: 0x000088BE File Offset: 0x000078BE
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

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06000C4E RID: 3150 RVA: 0x000088D8 File Offset: 0x000078D8
		// (set) Token: 0x06000C4D RID: 3149 RVA: 0x000088CF File Offset: 0x000078CF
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

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x000088E9 File Offset: 0x000078E9
		// (set) Token: 0x06000C4F RID: 3151 RVA: 0x000088E0 File Offset: 0x000078E0
		public int? MaxCount
		{
			get
			{
				return this._maxcount;
			}
			set
			{
				this._maxcount = value;
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06000C52 RID: 3154 RVA: 0x000088FA File Offset: 0x000078FA
		// (set) Token: 0x06000C51 RID: 3153 RVA: 0x000088F1 File Offset: 0x000078F1
		public Guid CreatorUserId
		{
			get
			{
				return this._creatoruserid;
			}
			set
			{
				this._creatoruserid = value;
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06000C54 RID: 3156 RVA: 0x0000890B File Offset: 0x0000790B
		// (set) Token: 0x06000C53 RID: 3155 RVA: 0x00008902 File Offset: 0x00007902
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

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x00008913 File Offset: 0x00007913
		// (set) Token: 0x06000C56 RID: 3158 RVA: 0x0000891B File Offset: 0x0000791B
		public string UserName
		{
			get
			{
				return this._userName;
			}
			set
			{
				this._userName = value;
			}
		}

		// Token: 0x040005FF RID: 1535
		private Guid _id;

		// Token: 0x04000600 RID: 1536
		private int _columnid;

		// Token: 0x04000601 RID: 1537
		private string _columnpath;

		// Token: 0x04000602 RID: 1538
		private Guid _userid;

		// Token: 0x04000603 RID: 1539
		private string _name;

		// Token: 0x04000604 RID: 1540
		private int? _maxcount;

		// Token: 0x04000605 RID: 1541
		private Guid _creatoruserid;

		// Token: 0x04000606 RID: 1542
		private DateTime? _createtime;

		// Token: 0x04000607 RID: 1543
		private string _userName;
	}
}
