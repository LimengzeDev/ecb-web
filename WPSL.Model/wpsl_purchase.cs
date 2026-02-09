using System;
using System.Collections.Generic;

namespace WPSL.Model
{
	// Token: 0x02000012 RID: 18
	[Serializable]
	public class wpsl_purchase
	{
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600011F RID: 287 RVA: 0x000029E8 File Offset: 0x00000BE8
		// (set) Token: 0x0600011E RID: 286 RVA: 0x000029DF File Offset: 0x00000BDF
		public string PurchaseNo
		{
			get
			{
				return this._purchaseno;
			}
			set
			{
				this._purchaseno = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000121 RID: 289 RVA: 0x000029F9 File Offset: 0x00000BF9
		// (set) Token: 0x06000120 RID: 288 RVA: 0x000029F0 File Offset: 0x00000BF0
		public int? ColumnId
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

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00002A0A File Offset: 0x00000C0A
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00002A01 File Offset: 0x00000C01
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

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00002A1B File Offset: 0x00000C1B
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00002A12 File Offset: 0x00000C12
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00002A2C File Offset: 0x00000C2C
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00002A23 File Offset: 0x00000C23
		public string Reason
		{
			get
			{
				return this._reason;
			}
			set
			{
				this._reason = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00002A3D File Offset: 0x00000C3D
		// (set) Token: 0x06000128 RID: 296 RVA: 0x00002A34 File Offset: 0x00000C34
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

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00002A4E File Offset: 0x00000C4E
		// (set) Token: 0x0600012A RID: 298 RVA: 0x00002A45 File Offset: 0x00000C45
		public Guid FlowId
		{
			get
			{
				return this._flowid;
			}
			set
			{
				this._flowid = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00002A5F File Offset: 0x00000C5F
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00002A56 File Offset: 0x00000C56
		public string FlowCode
		{
			get
			{
				return this._flowcode;
			}
			set
			{
				this._flowcode = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00002A70 File Offset: 0x00000C70
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00002A67 File Offset: 0x00000C67
		public string StatusCode
		{
			get
			{
				return this._statuscode;
			}
			set
			{
				this._statuscode = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00002A81 File Offset: 0x00000C81
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00002A78 File Offset: 0x00000C78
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

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00002A92 File Offset: 0x00000C92
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00002A89 File Offset: 0x00000C89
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

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00002AA3 File Offset: 0x00000CA3
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00002A9A File Offset: 0x00000C9A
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

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000137 RID: 311 RVA: 0x00002AB4 File Offset: 0x00000CB4
		// (set) Token: 0x06000136 RID: 310 RVA: 0x00002AAB File Offset: 0x00000CAB
		public Guid Purchaser
		{
			get
			{
				return this._purchaser;
			}
			set
			{
				this._purchaser = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00002ABC File Offset: 0x00000CBC
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00002AC4 File Offset: 0x00000CC4
		public string PurchaserPhone
		{
			get
			{
				return this._purchaserphone;
			}
			set
			{
				this._purchaserphone = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00002ACD File Offset: 0x00000CCD
		// (set) Token: 0x0600013B RID: 315 RVA: 0x00002AD5 File Offset: 0x00000CD5
		public DateTime? PurchaseTime
		{
			get
			{
				return this._purchasetime;
			}
			set
			{
				this._purchasetime = value;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00002ADE File Offset: 0x00000CDE
		// (set) Token: 0x0600013D RID: 317 RVA: 0x00002AE6 File Offset: 0x00000CE6
		public List<wpsl_purchase_detail> GoodsList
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

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00002AF8 File Offset: 0x00000CF8
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00002AEF File Offset: 0x00000CEF
		public decimal? EstimateTotalPrice
		{
			get
			{
				return this._estimatetotalprice;
			}
			set
			{
				this._estimatetotalprice = value;
			}
		}

		// Token: 0x04000087 RID: 135
		private string _purchaseno;

		// Token: 0x04000088 RID: 136
		private int? _columnId;

		// Token: 0x04000089 RID: 137
		private string _columnpath;

		// Token: 0x0400008A RID: 138
		private string _title;

		// Token: 0x0400008B RID: 139
		private string _reason;

		// Token: 0x0400008C RID: 140
		private decimal? _totalprice;

		// Token: 0x0400008D RID: 141
		private Guid _flowid;

		// Token: 0x0400008E RID: 142
		private string _flowcode;

		// Token: 0x0400008F RID: 143
		private string _statuscode;

		// Token: 0x04000090 RID: 144
		private bool _isprint;

		// Token: 0x04000091 RID: 145
		private DateTime? _createtime;

		// Token: 0x04000092 RID: 146
		private Guid _creator;

		// Token: 0x04000093 RID: 147
		private Guid _purchaser;

		// Token: 0x04000094 RID: 148
		private string _purchaserphone;

		// Token: 0x04000095 RID: 149
		private DateTime? _purchasetime;

		// Token: 0x04000096 RID: 150
		private decimal? _estimatetotalprice;

		// Token: 0x04000097 RID: 151
		private List<wpsl_purchase_detail> _goodsList = new List<wpsl_purchase_detail>();
	}
}
