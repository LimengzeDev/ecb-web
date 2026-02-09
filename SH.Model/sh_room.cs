using System;

namespace SH.Model
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class sh_room
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000026B4 File Offset: 0x000008B4
		// (set) Token: 0x0600005D RID: 93 RVA: 0x000026A9 File Offset: 0x000008A9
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
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000026D8 File Offset: 0x000008D8
		// (set) Token: 0x0600005F RID: 95 RVA: 0x000026CC File Offset: 0x000008CC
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

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000026FC File Offset: 0x000008FC
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000026F0 File Offset: 0x000008F0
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

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002720 File Offset: 0x00000920
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00002714 File Offset: 0x00000914
		public Guid BuildingId
		{
			get
			{
				return this._buildingid;
			}
			set
			{
				this._buildingid = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00002744 File Offset: 0x00000944
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00002738 File Offset: 0x00000938
		public Guid FloorId
		{
			get
			{
				return this._floorid;
			}
			set
			{
				this._floorid = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002768 File Offset: 0x00000968
		// (set) Token: 0x06000067 RID: 103 RVA: 0x0000275C File Offset: 0x0000095C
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

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600006A RID: 106 RVA: 0x0000278C File Offset: 0x0000098C
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00002780 File Offset: 0x00000980
		public string Chatacter
		{
			get
			{
				return this._chatacter;
			}
			set
			{
				this._chatacter = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000027B0 File Offset: 0x000009B0
		// (set) Token: 0x0600006B RID: 107 RVA: 0x000027A4 File Offset: 0x000009A4
		public int BedCount
		{
			get
			{
				return this._bedcount;
			}
			set
			{
				this._bedcount = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000027D4 File Offset: 0x000009D4
		// (set) Token: 0x0600006D RID: 109 RVA: 0x000027C8 File Offset: 0x000009C8
		public int HaveLivedCount
		{
			get
			{
				return this._havelivedcount;
			}
			set
			{
				this._havelivedcount = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000027EC File Offset: 0x000009EC
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00002804 File Offset: 0x00000A04
		public int? OrderId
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

		// Token: 0x0400002C RID: 44
		private Guid _id;

		// Token: 0x0400002D RID: 45
		private int _columnid;

		// Token: 0x0400002E RID: 46
		private string _columnpath;

		// Token: 0x0400002F RID: 47
		private Guid _buildingid;

		// Token: 0x04000030 RID: 48
		private Guid _floorid;

		// Token: 0x04000031 RID: 49
		private string _name;

		// Token: 0x04000032 RID: 50
		private string _chatacter;

		// Token: 0x04000033 RID: 51
		private int _bedcount;

		// Token: 0x04000034 RID: 52
		private int _havelivedcount;

		// Token: 0x04000035 RID: 53
		private int? _orderid;
	}
}
