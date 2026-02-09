using System;
using System.Collections.Generic;

namespace WPSL.Model
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class wpsl_entry
	{
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000077 RID: 119 RVA: 0x0000244E File Offset: 0x0000064E
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00002445 File Offset: 0x00000645
		public string EntryNo
		{
			get
			{
				return this._entryno;
			}
			set
			{
				this._entryno = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000079 RID: 121 RVA: 0x0000245F File Offset: 0x0000065F
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00002456 File Offset: 0x00000656
		public string PurchaseNos
		{
			get
			{
				return this._purchasenos;
			}
			set
			{
				this._purchasenos = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00002470 File Offset: 0x00000670
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00002467 File Offset: 0x00000667
		public decimal? TotalPrice
		{
			get
			{
				return this._totalprice;
			}
			set
			{
				this._totalprice = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00002481 File Offset: 0x00000681
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00002478 File Offset: 0x00000678
		public DateTime? EntryTime
		{
			get
			{
				return this._entrytime;
			}
			set
			{
				this._entrytime = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00002492 File Offset: 0x00000692
		// (set) Token: 0x0600007E RID: 126 RVA: 0x00002489 File Offset: 0x00000689
		public Guid EntryUser
		{
			get
			{
				return this._entryuser;
			}
			set
			{
				this._entryuser = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000081 RID: 129 RVA: 0x000024A3 File Offset: 0x000006A3
		// (set) Token: 0x06000080 RID: 128 RVA: 0x0000249A File Offset: 0x0000069A
		public bool IsPrint
		{
			get
			{
				return this._isprint;
			}
			set
			{
				this._isprint = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000083 RID: 131 RVA: 0x000024B4 File Offset: 0x000006B4
		// (set) Token: 0x06000082 RID: 130 RVA: 0x000024AB File Offset: 0x000006AB
		public int ColumnId
		{
			get
			{
				return this._columnId;
			}
			set
			{
				this._columnId = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000024C5 File Offset: 0x000006C5
		// (set) Token: 0x06000084 RID: 132 RVA: 0x000024BC File Offset: 0x000006BC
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000086 RID: 134 RVA: 0x000024CD File Offset: 0x000006CD
		// (set) Token: 0x06000087 RID: 135 RVA: 0x000024D5 File Offset: 0x000006D5
		public List<wpsl_entry_detail> GoodsList
		{
			get
			{
				return this._goodsList;
			}
			set
			{
				this._goodsList = value;
			}
		}

		// Token: 0x04000038 RID: 56
		private string _entryno;

		// Token: 0x04000039 RID: 57
		private string _purchasenos;

		// Token: 0x0400003A RID: 58
		private decimal? _totalprice;

		// Token: 0x0400003B RID: 59
		private DateTime? _entrytime;

		// Token: 0x0400003C RID: 60
		private Guid _entryuser;

		// Token: 0x0400003D RID: 61
		private bool _isprint;

		// Token: 0x0400003E RID: 62
		private int _columnId;

		// Token: 0x0400003F RID: 63
		private string _columnpath;

		// Token: 0x04000040 RID: 64
		private List<wpsl_entry_detail> _goodsList = new List<wpsl_entry_detail>();
	}
}
