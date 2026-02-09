using System;

namespace WPSL.Model
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class wpsl_delivery_detail
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000066 RID: 102 RVA: 0x000023B3 File Offset: 0x000005B3
		// (set) Token: 0x06000065 RID: 101 RVA: 0x000023AA File Offset: 0x000005AA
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

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000068 RID: 104 RVA: 0x000023C4 File Offset: 0x000005C4
		// (set) Token: 0x06000067 RID: 103 RVA: 0x000023BB File Offset: 0x000005BB
		public string DeliveryNo
		{
			get
			{
				return this._deliveryno;
			}
			set
			{
				this._deliveryno = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600006A RID: 106 RVA: 0x000023D5 File Offset: 0x000005D5
		// (set) Token: 0x06000069 RID: 105 RVA: 0x000023CC File Offset: 0x000005CC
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

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000023E6 File Offset: 0x000005E6
		// (set) Token: 0x0600006B RID: 107 RVA: 0x000023DD File Offset: 0x000005DD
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000023F7 File Offset: 0x000005F7
		// (set) Token: 0x0600006D RID: 109 RVA: 0x000023EE File Offset: 0x000005EE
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

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00002408 File Offset: 0x00000608
		// (set) Token: 0x0600006F RID: 111 RVA: 0x000023FF File Offset: 0x000005FF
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

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00002419 File Offset: 0x00000619
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00002410 File Offset: 0x00000610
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

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000074 RID: 116 RVA: 0x0000242A File Offset: 0x0000062A
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00002421 File Offset: 0x00000621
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

		// Token: 0x04000030 RID: 48
		private Guid _id;

		// Token: 0x04000031 RID: 49
		private string _deliveryno;

		// Token: 0x04000032 RID: 50
		private string _serialno;

		// Token: 0x04000033 RID: 51
		private int? _num;

		// Token: 0x04000034 RID: 52
		private decimal? _price;

		// Token: 0x04000035 RID: 53
		private decimal? _totalprice;

		// Token: 0x04000036 RID: 54
		private int _columnId;

		// Token: 0x04000037 RID: 55
		private string _columnpath;
	}
}
