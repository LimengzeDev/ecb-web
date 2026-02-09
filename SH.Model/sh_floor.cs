using System;
using System.Collections.Generic;

namespace SH.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class sh_floor
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004D RID: 77 RVA: 0x0000258C File Offset: 0x0000078C
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00002582 File Offset: 0x00000782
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

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000025B0 File Offset: 0x000007B0
		// (set) Token: 0x0600004E RID: 78 RVA: 0x000025A4 File Offset: 0x000007A4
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

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000025D4 File Offset: 0x000007D4
		// (set) Token: 0x06000050 RID: 80 RVA: 0x000025C8 File Offset: 0x000007C8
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

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000025F8 File Offset: 0x000007F8
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000025EC File Offset: 0x000007EC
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000055 RID: 85 RVA: 0x0000261C File Offset: 0x0000081C
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002610 File Offset: 0x00000810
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

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002640 File Offset: 0x00000840
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00002634 File Offset: 0x00000834
		public int RoomCount
		{
			get
			{
				return this._roomcount;
			}
			set
			{
				this._roomcount = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00002664 File Offset: 0x00000864
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00002658 File Offset: 0x00000858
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

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005A RID: 90 RVA: 0x0000267C File Offset: 0x0000087C
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00002694 File Offset: 0x00000894
		public List<sh_room> RoomList
		{
			get
			{
				return this._roomlist;
			}
			set
			{
				this._roomlist = value;
			}
		}

		// Token: 0x04000024 RID: 36
		private Guid _id;

		// Token: 0x04000025 RID: 37
		private int _columnid;

		// Token: 0x04000026 RID: 38
		private string _columnpath;

		// Token: 0x04000027 RID: 39
		private Guid _buildingid;

		// Token: 0x04000028 RID: 40
		private string _name;

		// Token: 0x04000029 RID: 41
		private int _roomcount;

		// Token: 0x0400002A RID: 42
		private int _orderid;

		// Token: 0x0400002B RID: 43
		private List<sh_room> _roomlist = new List<sh_room>();
	}
}
