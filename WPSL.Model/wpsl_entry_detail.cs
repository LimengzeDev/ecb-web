using System;

namespace WPSL.Model
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	public class wpsl_entry_detail
	{
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000024EF File Offset: 0x000006EF
		// (set) Token: 0x06000089 RID: 137 RVA: 0x000024E6 File Offset: 0x000006E6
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

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00002500 File Offset: 0x00000700
		// (set) Token: 0x0600008B RID: 139 RVA: 0x000024F7 File Offset: 0x000006F7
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00002511 File Offset: 0x00000711
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00002508 File Offset: 0x00000708
		public string SerialNo
		{
			get
			{
				return this._serialno;
			}
			set
			{
				this._serialno = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00002522 File Offset: 0x00000722
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002519 File Offset: 0x00000719
		public int? Num
		{
			get
			{
				return this._num;
			}
			set
			{
				this._num = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00002533 File Offset: 0x00000733
		// (set) Token: 0x06000091 RID: 145 RVA: 0x0000252A File Offset: 0x0000072A
		public decimal? Price
		{
			get
			{
				return this._price;
			}
			set
			{
				this._price = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00002544 File Offset: 0x00000744
		// (set) Token: 0x06000093 RID: 147 RVA: 0x0000253B File Offset: 0x0000073B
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

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00002555 File Offset: 0x00000755
		// (set) Token: 0x06000095 RID: 149 RVA: 0x0000254C File Offset: 0x0000074C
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

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00002566 File Offset: 0x00000766
		// (set) Token: 0x06000097 RID: 151 RVA: 0x0000255D File Offset: 0x0000075D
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

		// Token: 0x04000041 RID: 65
		private Guid _id;

		// Token: 0x04000042 RID: 66
		private string _entryno;

		// Token: 0x04000043 RID: 67
		private string _serialno;

		// Token: 0x04000044 RID: 68
		private int? _num;

		// Token: 0x04000045 RID: 69
		private decimal? _price;

		// Token: 0x04000046 RID: 70
		private decimal? _totalprice;

		// Token: 0x04000047 RID: 71
		private int _columnId;

		// Token: 0x04000048 RID: 72
		private string _columnpath;
	}
}
