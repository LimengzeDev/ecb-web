using System;

namespace WPSL.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class wpsl_delivery
	{
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002334 File Offset: 0x00000534
		// (set) Token: 0x06000056 RID: 86 RVA: 0x0000232B File Offset: 0x0000052B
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

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00002345 File Offset: 0x00000545
		// (set) Token: 0x06000058 RID: 88 RVA: 0x0000233C File Offset: 0x0000053C
		public string ApplyNo
		{
			get
			{
				return this._applyno;
			}
			set
			{
				this._applyno = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002356 File Offset: 0x00000556
		// (set) Token: 0x0600005A RID: 90 RVA: 0x0000234D File Offset: 0x0000054D
		public DateTime? DeliverTime
		{
			get
			{
				return this._delivertime;
			}
			set
			{
				this._delivertime = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00002367 File Offset: 0x00000567
		// (set) Token: 0x0600005C RID: 92 RVA: 0x0000235E File Offset: 0x0000055E
		public Guid Deliverer
		{
			get
			{
				return this._deliverer;
			}
			set
			{
				this._deliverer = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00002378 File Offset: 0x00000578
		// (set) Token: 0x0600005E RID: 94 RVA: 0x0000236F File Offset: 0x0000056F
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

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00002389 File Offset: 0x00000589
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00002380 File Offset: 0x00000580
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

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000063 RID: 99 RVA: 0x0000239A File Offset: 0x0000059A
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00002391 File Offset: 0x00000591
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

		// Token: 0x04000029 RID: 41
		private string _deliveryno;

		// Token: 0x0400002A RID: 42
		private string _applyno;

		// Token: 0x0400002B RID: 43
		private DateTime? _delivertime;

		// Token: 0x0400002C RID: 44
		private Guid _deliverer;

		// Token: 0x0400002D RID: 45
		private bool _isprint;

		// Token: 0x0400002E RID: 46
		private int _columnId;

		// Token: 0x0400002F RID: 47
		private string _columnpath;
	}
}
