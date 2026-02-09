using System;

namespace WXZB.Model
{
	// Token: 0x02000016 RID: 22
	[Serializable]
	public class ZB_QY_Info
	{
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000208 RID: 520 RVA: 0x00004428 File Offset: 0x00002628
		// (set) Token: 0x06000209 RID: 521 RVA: 0x00004440 File Offset: 0x00002640
		public Guid UserId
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

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00004454 File Offset: 0x00002654
		// (set) Token: 0x0600020A RID: 522 RVA: 0x0000444A File Offset: 0x0000264A
		public int CompanyId
		{
			get
			{
				return this._companyid;
			}
			set
			{
				this._companyid = value;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600020D RID: 525 RVA: 0x00004478 File Offset: 0x00002678
		// (set) Token: 0x0600020C RID: 524 RVA: 0x0000446C File Offset: 0x0000266C
		public string CompanyName
		{
			get
			{
				return this._companyname;
			}
			set
			{
				this._companyname = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600020F RID: 527 RVA: 0x0000449C File Offset: 0x0000269C
		// (set) Token: 0x0600020E RID: 526 RVA: 0x00004490 File Offset: 0x00002690
		public string UserName
		{
			get
			{
				return this._username;
			}
			set
			{
				this._username = value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000211 RID: 529 RVA: 0x000044C0 File Offset: 0x000026C0
		// (set) Token: 0x06000210 RID: 528 RVA: 0x000044B4 File Offset: 0x000026B4
		public string CompanyIntro
		{
			get
			{
				return this._companyintro;
			}
			set
			{
				this._companyintro = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000213 RID: 531 RVA: 0x000044E4 File Offset: 0x000026E4
		// (set) Token: 0x06000212 RID: 530 RVA: 0x000044D8 File Offset: 0x000026D8
		public string CompanyAddress
		{
			get
			{
				return this._companyaddress;
			}
			set
			{
				this._companyaddress = value;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000215 RID: 533 RVA: 0x00004508 File Offset: 0x00002708
		// (set) Token: 0x06000214 RID: 532 RVA: 0x000044FC File Offset: 0x000026FC
		public string CompanyPhone
		{
			get
			{
				return this._companyphone;
			}
			set
			{
				this._companyphone = value;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000217 RID: 535 RVA: 0x0000452C File Offset: 0x0000272C
		// (set) Token: 0x06000216 RID: 534 RVA: 0x00004520 File Offset: 0x00002720
		public string CompanyManager
		{
			get
			{
				return this._companymanager;
			}
			set
			{
				this._companymanager = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000219 RID: 537 RVA: 0x00004550 File Offset: 0x00002750
		// (set) Token: 0x06000218 RID: 536 RVA: 0x00004544 File Offset: 0x00002744
		public string CompanyType
		{
			get
			{
				return this._companytype;
			}
			set
			{
				this._companytype = value;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600021B RID: 539 RVA: 0x00004574 File Offset: 0x00002774
		// (set) Token: 0x0600021A RID: 538 RVA: 0x00004568 File Offset: 0x00002768
		public DateTime? SetupTime
		{
			get
			{
				return this._setuptime;
			}
			set
			{
				this._setuptime = value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600021D RID: 541 RVA: 0x00004598 File Offset: 0x00002798
		// (set) Token: 0x0600021C RID: 540 RVA: 0x0000458C File Offset: 0x0000278C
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

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600021F RID: 543 RVA: 0x000045BC File Offset: 0x000027BC
		// (set) Token: 0x0600021E RID: 542 RVA: 0x000045B0 File Offset: 0x000027B0
		public int? ColumnId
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

		// Token: 0x040000FD RID: 253
		private int _companyid;

		// Token: 0x040000FE RID: 254
		private string _companyname;

		// Token: 0x040000FF RID: 255
		private string _username;

		// Token: 0x04000100 RID: 256
		private string _companyintro;

		// Token: 0x04000101 RID: 257
		private string _companyaddress;

		// Token: 0x04000102 RID: 258
		private string _companyphone;

		// Token: 0x04000103 RID: 259
		private string _companymanager;

		// Token: 0x04000104 RID: 260
		private string _companytype;

		// Token: 0x04000105 RID: 261
		private DateTime? _setuptime;

		// Token: 0x04000106 RID: 262
		private string _columnpath;

		// Token: 0x04000107 RID: 263
		private int? _columnid;

		// Token: 0x04000108 RID: 264
		private Guid _userid;
	}
}
