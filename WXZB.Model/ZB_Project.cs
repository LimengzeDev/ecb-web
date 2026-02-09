using System;

namespace WXZB.Model
{
	// Token: 0x02000012 RID: 18
	[Serializable]
	public class ZB_Project
	{
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00003B70 File Offset: 0x00001D70
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00003B63 File Offset: 0x00001D63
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

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00003B94 File Offset: 0x00001D94
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00003B88 File Offset: 0x00001D88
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

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00003BB8 File Offset: 0x00001DB8
		// (set) Token: 0x0600018E RID: 398 RVA: 0x00003BAC File Offset: 0x00001DAC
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

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00003BDC File Offset: 0x00001DDC
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00003BD0 File Offset: 0x00001DD0
		public Guid ApplyCompanyId
		{
			get
			{
				return this._applycompanyid;
			}
			set
			{
				this._applycompanyid = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00003C00 File Offset: 0x00001E00
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00003BF4 File Offset: 0x00001DF4
		public DateTime? ApplyTime
		{
			get
			{
				return this._applytime;
			}
			set
			{
				this._applytime = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00003C24 File Offset: 0x00001E24
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00003C18 File Offset: 0x00001E18
		public string ProjectNo
		{
			get
			{
				return this._projectno;
			}
			set
			{
				this._projectno = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00003C48 File Offset: 0x00001E48
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00003C3C File Offset: 0x00001E3C
		public string ProjectName
		{
			get
			{
				return this._projectname;
			}
			set
			{
				this._projectname = value;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00003C6C File Offset: 0x00001E6C
		// (set) Token: 0x06000198 RID: 408 RVA: 0x00003C60 File Offset: 0x00001E60
		public DateTime? BidDate
		{
			get
			{
				return this._biddate;
			}
			set
			{
				this._biddate = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00003C90 File Offset: 0x00001E90
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00003C84 File Offset: 0x00001E84
		public decimal? BidMoney
		{
			get
			{
				return this._bidmoney;
			}
			set
			{
				this._bidmoney = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00003CB4 File Offset: 0x00001EB4
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00003CA8 File Offset: 0x00001EA8
		public string TenderManner
		{
			get
			{
				return this._tendermanner;
			}
			set
			{
				this._tendermanner = value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00003CD8 File Offset: 0x00001ED8
		// (set) Token: 0x0600019E RID: 414 RVA: 0x00003CCC File Offset: 0x00001ECC
		public string Supplier
		{
			get
			{
				return this._supplier;
			}
			set
			{
				this._supplier = value;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00003CFC File Offset: 0x00001EFC
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00003CF0 File Offset: 0x00001EF0
		public string DeliveryMethod
		{
			get
			{
				return this._deliverymethod;
			}
			set
			{
				this._deliverymethod = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00003D20 File Offset: 0x00001F20
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x00003D14 File Offset: 0x00001F14
		public string FundingSourceId
		{
			get
			{
				return this._fundingsourceid;
			}
			set
			{
				this._fundingsourceid = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00003D44 File Offset: 0x00001F44
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00003D38 File Offset: 0x00001F38
		public string FundingInfo
		{
			get
			{
				return this._fundinginfo;
			}
			set
			{
				this._fundinginfo = value;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00003D68 File Offset: 0x00001F68
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00003D5C File Offset: 0x00001F5C
		public DateTime? PledgePeriodBegin
		{
			get
			{
				return this._pledgeperiodbegin;
			}
			set
			{
				this._pledgeperiodbegin = value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00003D8C File Offset: 0x00001F8C
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00003D80 File Offset: 0x00001F80
		public DateTime? PledgePeriodEnd
		{
			get
			{
				return this._pledgeperiodend;
			}
			set
			{
				this._pledgeperiodend = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00003DB0 File Offset: 0x00001FB0
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00003DA4 File Offset: 0x00001FA4
		public decimal? GuaranteeMoney
		{
			get
			{
				return this._guaranteemoney;
			}
			set
			{
				this._guaranteemoney = value;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00003DD4 File Offset: 0x00001FD4
		// (set) Token: 0x060001AC RID: 428 RVA: 0x00003DC8 File Offset: 0x00001FC8
		public decimal? DownPayment
		{
			get
			{
				return this._downpayment;
			}
			set
			{
				this._downpayment = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00003DF8 File Offset: 0x00001FF8
		// (set) Token: 0x060001AE RID: 430 RVA: 0x00003DEC File Offset: 0x00001FEC
		public DateTime? DownPaymentDay
		{
			get
			{
				return this._downpaymentday;
			}
			set
			{
				this._downpaymentday = value;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00003E1C File Offset: 0x0000201C
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x00003E10 File Offset: 0x00002010
		public string DownPaymentDesc
		{
			get
			{
				return this._downpaymentdesc;
			}
			set
			{
				this._downpaymentdesc = value;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00003E40 File Offset: 0x00002040
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x00003E34 File Offset: 0x00002034
		public decimal? StagingRatio
		{
			get
			{
				return this._stagingratio;
			}
			set
			{
				this._stagingratio = value;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00003E64 File Offset: 0x00002064
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x00003E58 File Offset: 0x00002058
		public string StagingDesc
		{
			get
			{
				return this._stagingdesc;
			}
			set
			{
				this._stagingdesc = value;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00003E88 File Offset: 0x00002088
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x00003E7C File Offset: 0x0000207C
		public string CheckStatus
		{
			get
			{
				return this._checkstatus;
			}
			set
			{
				this._checkstatus = value;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00003EAC File Offset: 0x000020AC
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x00003EA0 File Offset: 0x000020A0
		public Guid CheckUserId
		{
			get
			{
				return this._checkuserid;
			}
			set
			{
				this._checkuserid = value;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00003ED0 File Offset: 0x000020D0
		// (set) Token: 0x060001BA RID: 442 RVA: 0x00003EC4 File Offset: 0x000020C4
		public DateTime? CheckTime
		{
			get
			{
				return this._checktime;
			}
			set
			{
				this._checktime = value;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00003EF4 File Offset: 0x000020F4
		// (set) Token: 0x060001BC RID: 444 RVA: 0x00003EE8 File Offset: 0x000020E8
		public string CheckComment
		{
			get
			{
				return this._checkcomment;
			}
			set
			{
				this._checkcomment = value;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060001BF RID: 447 RVA: 0x00003F18 File Offset: 0x00002118
		// (set) Token: 0x060001BE RID: 446 RVA: 0x00003F0C File Offset: 0x0000210C
		public bool IsSubmit
		{
			get
			{
				return this._issubmit;
			}
			set
			{
				this._issubmit = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x00003F3C File Offset: 0x0000213C
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x00003F30 File Offset: 0x00002130
		public string GovernmentNo
		{
			get
			{
				return this._governmentno;
			}
			set
			{
				this._governmentno = value;
			}
		}

		// Token: 0x040000C0 RID: 192
		private Guid _id;

		// Token: 0x040000C1 RID: 193
		private int _columnid;

		// Token: 0x040000C2 RID: 194
		private string _columnpath;

		// Token: 0x040000C3 RID: 195
		private Guid _applycompanyid;

		// Token: 0x040000C4 RID: 196
		private DateTime? _applytime;

		// Token: 0x040000C5 RID: 197
		private string _projectno;

		// Token: 0x040000C6 RID: 198
		private string _projectname;

		// Token: 0x040000C7 RID: 199
		private DateTime? _biddate;

		// Token: 0x040000C8 RID: 200
		private decimal? _bidmoney;

		// Token: 0x040000C9 RID: 201
		private string _tendermanner;

		// Token: 0x040000CA RID: 202
		private string _supplier;

		// Token: 0x040000CB RID: 203
		private string _deliverymethod;

		// Token: 0x040000CC RID: 204
		private string _fundingsourceid;

		// Token: 0x040000CD RID: 205
		private string _fundinginfo;

		// Token: 0x040000CE RID: 206
		private DateTime? _pledgeperiodbegin;

		// Token: 0x040000CF RID: 207
		private DateTime? _pledgeperiodend;

		// Token: 0x040000D0 RID: 208
		private decimal? _guaranteemoney;

		// Token: 0x040000D1 RID: 209
		private decimal? _downpayment;

		// Token: 0x040000D2 RID: 210
		private DateTime? _downpaymentday;

		// Token: 0x040000D3 RID: 211
		private string _downpaymentdesc;

		// Token: 0x040000D4 RID: 212
		private decimal? _stagingratio;

		// Token: 0x040000D5 RID: 213
		private string _stagingdesc;

		// Token: 0x040000D6 RID: 214
		private string _checkstatus;

		// Token: 0x040000D7 RID: 215
		private Guid _checkuserid;

		// Token: 0x040000D8 RID: 216
		private DateTime? _checktime;

		// Token: 0x040000D9 RID: 217
		private string _checkcomment;

		// Token: 0x040000DA RID: 218
		private bool _issubmit;

		// Token: 0x040000DB RID: 219
		private string _governmentno;
	}
}
