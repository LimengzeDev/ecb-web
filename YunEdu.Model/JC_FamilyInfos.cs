using System;

namespace YunEdu.Model
{
	// Token: 0x02000020 RID: 32
	[Serializable]
	public class JC_FamilyInfos
	{
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00003DA2 File Offset: 0x00002DA2
		// (set) Token: 0x06000375 RID: 885 RVA: 0x00003DAA File Offset: 0x00002DAA
		public Guid StudentId
		{
			get
			{
				return this._studentid;
			}
			set
			{
				this._studentid = value;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00003DB3 File Offset: 0x00002DB3
		// (set) Token: 0x06000377 RID: 887 RVA: 0x00003DBB File Offset: 0x00002DBB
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

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00003DCD File Offset: 0x00002DCD
		// (set) Token: 0x06000378 RID: 888 RVA: 0x00003DC4 File Offset: 0x00002DC4
		public Guid ID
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

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x0600037B RID: 891 RVA: 0x00003DDE File Offset: 0x00002DDE
		// (set) Token: 0x0600037A RID: 890 RVA: 0x00003DD5 File Offset: 0x00002DD5
		public string StudentCode
		{
			get
			{
				return this._studentcode;
			}
			set
			{
				this._studentcode = value;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00003DEF File Offset: 0x00002DEF
		// (set) Token: 0x0600037C RID: 892 RVA: 0x00003DE6 File Offset: 0x00002DE6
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

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00003E00 File Offset: 0x00002E00
		// (set) Token: 0x0600037E RID: 894 RVA: 0x00003DF7 File Offset: 0x00002DF7
		public int? ColumnID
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

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00003E11 File Offset: 0x00002E11
		// (set) Token: 0x06000380 RID: 896 RVA: 0x00003E08 File Offset: 0x00002E08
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

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000383 RID: 899 RVA: 0x00003E22 File Offset: 0x00002E22
		// (set) Token: 0x06000382 RID: 898 RVA: 0x00003E19 File Offset: 0x00002E19
		public string RelationCode
		{
			get
			{
				return this._relationcode;
			}
			set
			{
				this._relationcode = value;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00003E33 File Offset: 0x00002E33
		// (set) Token: 0x06000384 RID: 900 RVA: 0x00003E2A File Offset: 0x00002E2A
		public string RelationInfo
		{
			get
			{
				return this._relationinfo;
			}
			set
			{
				this._relationinfo = value;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00003E44 File Offset: 0x00002E44
		// (set) Token: 0x06000386 RID: 902 RVA: 0x00003E3B File Offset: 0x00002E3B
		public string NationCode
		{
			get
			{
				return this._nationcode;
			}
			set
			{
				this._nationcode = value;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00003E55 File Offset: 0x00002E55
		// (set) Token: 0x06000388 RID: 904 RVA: 0x00003E4C File Offset: 0x00002E4C
		public string WorkUnit
		{
			get
			{
				return this._workunit;
			}
			set
			{
				this._workunit = value;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00003E66 File Offset: 0x00002E66
		// (set) Token: 0x0600038A RID: 906 RVA: 0x00003E5D File Offset: 0x00002E5D
		public string CurrentAddress
		{
			get
			{
				return this._currentaddress;
			}
			set
			{
				this._currentaddress = value;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00003E77 File Offset: 0x00002E77
		// (set) Token: 0x0600038C RID: 908 RVA: 0x00003E6E File Offset: 0x00002E6E
		public string RegisterPlace
		{
			get
			{
				return this._registerplace;
			}
			set
			{
				this._registerplace = value;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00003E88 File Offset: 0x00002E88
		// (set) Token: 0x0600038E RID: 910 RVA: 0x00003E7F File Offset: 0x00002E7F
		public string TelPhone
		{
			get
			{
				return this._telphone;
			}
			set
			{
				this._telphone = value;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00003E99 File Offset: 0x00002E99
		// (set) Token: 0x06000390 RID: 912 RVA: 0x00003E90 File Offset: 0x00002E90
		public bool IsGuardian
		{
			get
			{
				return this._isguardian;
			}
			set
			{
				this._isguardian = value;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00003EAA File Offset: 0x00002EAA
		// (set) Token: 0x06000392 RID: 914 RVA: 0x00003EA1 File Offset: 0x00002EA1
		public string CardTypeCode
		{
			get
			{
				return this._cardtypecode;
			}
			set
			{
				this._cardtypecode = value;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00003EBB File Offset: 0x00002EBB
		// (set) Token: 0x06000394 RID: 916 RVA: 0x00003EB2 File Offset: 0x00002EB2
		public string IdCardNo
		{
			get
			{
				return this._idcardno;
			}
			set
			{
				this._idcardno = value;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00003ECC File Offset: 0x00002ECC
		// (set) Token: 0x06000396 RID: 918 RVA: 0x00003EC3 File Offset: 0x00002EC3
		public string Duty
		{
			get
			{
				return this._duty;
			}
			set
			{
				this._duty = value;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00003EDD File Offset: 0x00002EDD
		// (set) Token: 0x06000398 RID: 920 RVA: 0x00003ED4 File Offset: 0x00002ED4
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

		// Token: 0x040001AF RID: 431
		private Guid _id;

		// Token: 0x040001B0 RID: 432
		private string _studentcode;

		// Token: 0x040001B1 RID: 433
		private string _name;

		// Token: 0x040001B2 RID: 434
		private int? _columnid;

		// Token: 0x040001B3 RID: 435
		private string _columnpath;

		// Token: 0x040001B4 RID: 436
		private string _relationcode;

		// Token: 0x040001B5 RID: 437
		private string _relationinfo;

		// Token: 0x040001B6 RID: 438
		private string _nationcode;

		// Token: 0x040001B7 RID: 439
		private string _workunit;

		// Token: 0x040001B8 RID: 440
		private string _currentaddress;

		// Token: 0x040001B9 RID: 441
		private string _registerplace;

		// Token: 0x040001BA RID: 442
		private string _telphone;

		// Token: 0x040001BB RID: 443
		private bool _isguardian;

		// Token: 0x040001BC RID: 444
		private string _cardtypecode;

		// Token: 0x040001BD RID: 445
		private string _idcardno;

		// Token: 0x040001BE RID: 446
		private string _duty;

		// Token: 0x040001BF RID: 447
		private string _username;

		// Token: 0x040001C0 RID: 448
		private Guid _studentid;

		// Token: 0x040001C1 RID: 449
		private Guid _userid;
	}
}
