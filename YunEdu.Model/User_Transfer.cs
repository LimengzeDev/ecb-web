using System;

namespace YunEdu.Model
{
	// Token: 0x020000A1 RID: 161
	[Serializable]
	public class User_Transfer
	{
		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x060012A2 RID: 4770 RVA: 0x0000BFA0 File Offset: 0x0000AFA0
		// (set) Token: 0x060012A1 RID: 4769 RVA: 0x0000BF97 File Offset: 0x0000AF97
		public Guid TransferID
		{
			get
			{
				return this._transferid;
			}
			set
			{
				this._transferid = value;
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x060012A4 RID: 4772 RVA: 0x0000BFB1 File Offset: 0x0000AFB1
		// (set) Token: 0x060012A3 RID: 4771 RVA: 0x0000BFA8 File Offset: 0x0000AFA8
		public Guid UserID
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

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x060012A6 RID: 4774 RVA: 0x0000BFC2 File Offset: 0x0000AFC2
		// (set) Token: 0x060012A5 RID: 4773 RVA: 0x0000BFB9 File Offset: 0x0000AFB9
		public string OldColumnPath
		{
			get
			{
				return this._oldcolumnpath;
			}
			set
			{
				this._oldcolumnpath = value;
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x060012A8 RID: 4776 RVA: 0x0000BFD3 File Offset: 0x0000AFD3
		// (set) Token: 0x060012A7 RID: 4775 RVA: 0x0000BFCA File Offset: 0x0000AFCA
		public string NewColumnPath
		{
			get
			{
				return this._newcolumnpath;
			}
			set
			{
				this._newcolumnpath = value;
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x060012AA RID: 4778 RVA: 0x0000BFE4 File Offset: 0x0000AFE4
		// (set) Token: 0x060012A9 RID: 4777 RVA: 0x0000BFDB File Offset: 0x0000AFDB
		public bool? IsSubmit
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

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x060012AC RID: 4780 RVA: 0x0000BFF5 File Offset: 0x0000AFF5
		// (set) Token: 0x060012AB RID: 4779 RVA: 0x0000BFEC File Offset: 0x0000AFEC
		public Guid CountySubmitBy
		{
			get
			{
				return this._countysubmitby;
			}
			set
			{
				this._countysubmitby = value;
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x060012AE RID: 4782 RVA: 0x0000C006 File Offset: 0x0000B006
		// (set) Token: 0x060012AD RID: 4781 RVA: 0x0000BFFD File Offset: 0x0000AFFD
		public DateTime? CountySubmitTime
		{
			get
			{
				return this._countysubmittime;
			}
			set
			{
				this._countysubmittime = value;
			}
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x060012B0 RID: 4784 RVA: 0x0000C017 File Offset: 0x0000B017
		// (set) Token: 0x060012AF RID: 4783 RVA: 0x0000C00E File Offset: 0x0000B00E
		public bool? IsPassed
		{
			get
			{
				return this._ispassed;
			}
			set
			{
				this._ispassed = value;
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x060012B2 RID: 4786 RVA: 0x0000C028 File Offset: 0x0000B028
		// (set) Token: 0x060012B1 RID: 4785 RVA: 0x0000C01F File Offset: 0x0000B01F
		public Guid PassBy
		{
			get
			{
				return this._passby;
			}
			set
			{
				this._passby = value;
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x060012B4 RID: 4788 RVA: 0x0000C039 File Offset: 0x0000B039
		// (set) Token: 0x060012B3 RID: 4787 RVA: 0x0000C030 File Offset: 0x0000B030
		public DateTime? PassTime
		{
			get
			{
				return this._passtime;
			}
			set
			{
				this._passtime = value;
			}
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x060012B6 RID: 4790 RVA: 0x0000C04A File Offset: 0x0000B04A
		// (set) Token: 0x060012B5 RID: 4789 RVA: 0x0000C041 File Offset: 0x0000B041
		public string PassComments
		{
			get
			{
				return this._passcomments;
			}
			set
			{
				this._passcomments = value;
			}
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x060012B8 RID: 4792 RVA: 0x0000C05B File Offset: 0x0000B05B
		// (set) Token: 0x060012B7 RID: 4791 RVA: 0x0000C052 File Offset: 0x0000B052
		public bool? IsCountyConfirm
		{
			get
			{
				return this._iscountyconfirm;
			}
			set
			{
				this._iscountyconfirm = value;
			}
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x060012BA RID: 4794 RVA: 0x0000C06C File Offset: 0x0000B06C
		// (set) Token: 0x060012B9 RID: 4793 RVA: 0x0000C063 File Offset: 0x0000B063
		public Guid CountyConfirmBy
		{
			get
			{
				return this._countyconfirmby;
			}
			set
			{
				this._countyconfirmby = value;
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x060012BC RID: 4796 RVA: 0x0000C07D File Offset: 0x0000B07D
		// (set) Token: 0x060012BB RID: 4795 RVA: 0x0000C074 File Offset: 0x0000B074
		public DateTime? CountyConfirmTime
		{
			get
			{
				return this._countyconfirmtime;
			}
			set
			{
				this._countyconfirmtime = value;
			}
		}

		// Token: 0x04000918 RID: 2328
		private Guid _transferid;

		// Token: 0x04000919 RID: 2329
		private Guid _userid;

		// Token: 0x0400091A RID: 2330
		private string _oldcolumnpath;

		// Token: 0x0400091B RID: 2331
		private string _newcolumnpath;

		// Token: 0x0400091C RID: 2332
		private bool? _issubmit;

		// Token: 0x0400091D RID: 2333
		private Guid _countysubmitby;

		// Token: 0x0400091E RID: 2334
		private DateTime? _countysubmittime;

		// Token: 0x0400091F RID: 2335
		private bool? _ispassed;

		// Token: 0x04000920 RID: 2336
		private Guid _passby;

		// Token: 0x04000921 RID: 2337
		private DateTime? _passtime;

		// Token: 0x04000922 RID: 2338
		private string _passcomments;

		// Token: 0x04000923 RID: 2339
		private bool? _iscountyconfirm;

		// Token: 0x04000924 RID: 2340
		private Guid _countyconfirmby;

		// Token: 0x04000925 RID: 2341
		private DateTime? _countyconfirmtime;
	}
}
