using System;

namespace HYKQ.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class HY_Room
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005D RID: 93 RVA: 0x000026A0 File Offset: 0x000008A0
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00002693 File Offset: 0x00000893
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

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600005F RID: 95 RVA: 0x000026C4 File Offset: 0x000008C4
		// (set) Token: 0x0600005E RID: 94 RVA: 0x000026B8 File Offset: 0x000008B8
		public string RoomName
		{
			get
			{
				return this._roomname;
			}
			set
			{
				this._roomname = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000061 RID: 97 RVA: 0x000026E8 File Offset: 0x000008E8
		// (set) Token: 0x06000060 RID: 96 RVA: 0x000026DC File Offset: 0x000008DC
		public string RoomAddr
		{
			get
			{
				return this._roomaddr;
			}
			set
			{
				this._roomaddr = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000063 RID: 99 RVA: 0x0000270C File Offset: 0x0000090C
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00002700 File Offset: 0x00000900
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

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00002730 File Offset: 0x00000930
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00002724 File Offset: 0x00000924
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

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00002754 File Offset: 0x00000954
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00002748 File Offset: 0x00000948
		public Guid Creator
		{
			get
			{
				return this._creator;
			}
			set
			{
				this._creator = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00002778 File Offset: 0x00000978
		// (set) Token: 0x06000068 RID: 104 RVA: 0x0000276C File Offset: 0x0000096C
		public DateTime CreateTime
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

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006B RID: 107 RVA: 0x0000279C File Offset: 0x0000099C
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00002790 File Offset: 0x00000990
		public int OrderId
		{
			get
			{
				return this._orderid;
			}
			set
			{
				this._orderid = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000027C0 File Offset: 0x000009C0
		// (set) Token: 0x0600006C RID: 108 RVA: 0x000027B4 File Offset: 0x000009B4
		public string Desc
		{
			get
			{
				return this._desc;
			}
			set
			{
				this._desc = value;
			}
		}

		// Token: 0x0400002D RID: 45
		private Guid _id;

		// Token: 0x0400002E RID: 46
		private string _roomname;

		// Token: 0x0400002F RID: 47
		private string _roomaddr;

		// Token: 0x04000030 RID: 48
		private int _columnid;

		// Token: 0x04000031 RID: 49
		private string _columnpath;

		// Token: 0x04000032 RID: 50
		private Guid _creator;

		// Token: 0x04000033 RID: 51
		private DateTime _createtime;

		// Token: 0x04000034 RID: 52
		private int _orderid;

		// Token: 0x04000035 RID: 53
		private string _desc;
	}
}
