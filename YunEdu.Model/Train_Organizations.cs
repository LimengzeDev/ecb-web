using System;

namespace YunEdu.Model
{
	// Token: 0x0200008C RID: 140
	[Serializable]
	public class Train_Organizations
	{
		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x0000A622 File Offset: 0x00009622
		// (set) Token: 0x06000FB2 RID: 4018 RVA: 0x0000A619 File Offset: 0x00009619
		public Guid OrganizationID
		{
			get
			{
				return this._organizationid;
			}
			set
			{
				this._organizationid = value;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x0000A633 File Offset: 0x00009633
		// (set) Token: 0x06000FB4 RID: 4020 RVA: 0x0000A62A File Offset: 0x0000962A
		public string OrgName
		{
			get
			{
				return this._orgname;
			}
			set
			{
				this._orgname = value;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06000FB7 RID: 4023 RVA: 0x0000A644 File Offset: 0x00009644
		// (set) Token: 0x06000FB6 RID: 4022 RVA: 0x0000A63B File Offset: 0x0000963B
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

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06000FB9 RID: 4025 RVA: 0x0000A655 File Offset: 0x00009655
		// (set) Token: 0x06000FB8 RID: 4024 RVA: 0x0000A64C File Offset: 0x0000964C
		public string OrgNo
		{
			get
			{
				return this._orgno;
			}
			set
			{
				this._orgno = value;
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06000FBB RID: 4027 RVA: 0x0000A666 File Offset: 0x00009666
		// (set) Token: 0x06000FBA RID: 4026 RVA: 0x0000A65D File Offset: 0x0000965D
		public string OrgPwd
		{
			get
			{
				return this._orgpwd;
			}
			set
			{
				this._orgpwd = value;
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x0000A677 File Offset: 0x00009677
		// (set) Token: 0x06000FBC RID: 4028 RVA: 0x0000A66E File Offset: 0x0000966E
		public Guid ParentUser
		{
			get
			{
				return this._parentuser;
			}
			set
			{
				this._parentuser = value;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06000FBF RID: 4031 RVA: 0x0000A688 File Offset: 0x00009688
		// (set) Token: 0x06000FBE RID: 4030 RVA: 0x0000A67F File Offset: 0x0000967F
		public string OrgDesc
		{
			get
			{
				return this._orgdesc;
			}
			set
			{
				this._orgdesc = value;
			}
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x0000A699 File Offset: 0x00009699
		// (set) Token: 0x06000FC0 RID: 4032 RVA: 0x0000A690 File Offset: 0x00009690
		public string OrgAddress
		{
			get
			{
				return this._orgaddress;
			}
			set
			{
				this._orgaddress = value;
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x0000A6AA File Offset: 0x000096AA
		// (set) Token: 0x06000FC2 RID: 4034 RVA: 0x0000A6A1 File Offset: 0x000096A1
		public string OrgPhone
		{
			get
			{
				return this._orgphone;
			}
			set
			{
				this._orgphone = value;
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06000FC5 RID: 4037 RVA: 0x0000A6BB File Offset: 0x000096BB
		// (set) Token: 0x06000FC4 RID: 4036 RVA: 0x0000A6B2 File Offset: 0x000096B2
		public string OrgPrincipal
		{
			get
			{
				return this._orgprincipal;
			}
			set
			{
				this._orgprincipal = value;
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x0000A6CC File Offset: 0x000096CC
		// (set) Token: 0x06000FC6 RID: 4038 RVA: 0x0000A6C3 File Offset: 0x000096C3
		public string OrgPrincipalPhone
		{
			get
			{
				return this._orgprincipalphone;
			}
			set
			{
				this._orgprincipalphone = value;
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06000FC9 RID: 4041 RVA: 0x0000A6DD File Offset: 0x000096DD
		// (set) Token: 0x06000FC8 RID: 4040 RVA: 0x0000A6D4 File Offset: 0x000096D4
		public string OrgWorker
		{
			get
			{
				return this._orgworker;
			}
			set
			{
				this._orgworker = value;
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06000FCB RID: 4043 RVA: 0x0000A6EE File Offset: 0x000096EE
		// (set) Token: 0x06000FCA RID: 4042 RVA: 0x0000A6E5 File Offset: 0x000096E5
		public string OrgWorkerPhone
		{
			get
			{
				return this._orgworkerphone;
			}
			set
			{
				this._orgworkerphone = value;
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06000FCD RID: 4045 RVA: 0x0000A6FF File Offset: 0x000096FF
		// (set) Token: 0x06000FCC RID: 4044 RVA: 0x0000A6F6 File Offset: 0x000096F6
		public string OrgEmail
		{
			get
			{
				return this._orgemail;
			}
			set
			{
				this._orgemail = value;
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06000FCF RID: 4047 RVA: 0x0000A710 File Offset: 0x00009710
		// (set) Token: 0x06000FCE RID: 4046 RVA: 0x0000A707 File Offset: 0x00009707
		public string OrgZipCode
		{
			get
			{
				return this._orgzipcode;
			}
			set
			{
				this._orgzipcode = value;
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06000FD1 RID: 4049 RVA: 0x0000A721 File Offset: 0x00009721
		// (set) Token: 0x06000FD0 RID: 4048 RVA: 0x0000A718 File Offset: 0x00009718
		public string OrgHardware
		{
			get
			{
				return this._orghardware;
			}
			set
			{
				this._orghardware = value;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06000FD3 RID: 4051 RVA: 0x0000A732 File Offset: 0x00009732
		// (set) Token: 0x06000FD2 RID: 4050 RVA: 0x0000A729 File Offset: 0x00009729
		public string OrgSoftware
		{
			get
			{
				return this._orgsoftware;
			}
			set
			{
				this._orgsoftware = value;
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06000FD5 RID: 4053 RVA: 0x0000A743 File Offset: 0x00009743
		// (set) Token: 0x06000FD4 RID: 4052 RVA: 0x0000A73A File Offset: 0x0000973A
		public string OrgTeacharTeam
		{
			get
			{
				return this._orgteacharteam;
			}
			set
			{
				this._orgteacharteam = value;
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x0000A754 File Offset: 0x00009754
		// (set) Token: 0x06000FD6 RID: 4054 RVA: 0x0000A74B File Offset: 0x0000974B
		public bool IsPassed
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

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x0000A765 File Offset: 0x00009765
		// (set) Token: 0x06000FD8 RID: 4056 RVA: 0x0000A75C File Offset: 0x0000975C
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

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06000FDB RID: 4059 RVA: 0x0000A776 File Offset: 0x00009776
		// (set) Token: 0x06000FDA RID: 4058 RVA: 0x0000A76D File Offset: 0x0000976D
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

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06000FDD RID: 4061 RVA: 0x0000A787 File Offset: 0x00009787
		// (set) Token: 0x06000FDC RID: 4060 RVA: 0x0000A77E File Offset: 0x0000977E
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

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06000FDF RID: 4063 RVA: 0x0000A798 File Offset: 0x00009798
		// (set) Token: 0x06000FDE RID: 4062 RVA: 0x0000A78F File Offset: 0x0000978F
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

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x0000A7A9 File Offset: 0x000097A9
		// (set) Token: 0x06000FE0 RID: 4064 RVA: 0x0000A7A0 File Offset: 0x000097A0
		public string OrgLegal
		{
			get
			{
				return this._orglegal;
			}
			set
			{
				this._orglegal = value;
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x0000A7BA File Offset: 0x000097BA
		// (set) Token: 0x06000FE2 RID: 4066 RVA: 0x0000A7B1 File Offset: 0x000097B1
		public string OrgLegalPhone
		{
			get
			{
				return this._orglegalphone;
			}
			set
			{
				this._orglegalphone = value;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06000FE5 RID: 4069 RVA: 0x0000A7CB File Offset: 0x000097CB
		// (set) Token: 0x06000FE4 RID: 4068 RVA: 0x0000A7C2 File Offset: 0x000097C2
		public string OrgLegalMobile
		{
			get
			{
				return this._orglegalmobile;
			}
			set
			{
				this._orglegalmobile = value;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06000FE7 RID: 4071 RVA: 0x0000A7DC File Offset: 0x000097DC
		// (set) Token: 0x06000FE6 RID: 4070 RVA: 0x0000A7D3 File Offset: 0x000097D3
		public string OrgLegalDoc
		{
			get
			{
				return this._orglegaldoc;
			}
			set
			{
				this._orglegaldoc = value;
			}
		}

		// Token: 0x040007A8 RID: 1960
		private Guid _organizationid;

		// Token: 0x040007A9 RID: 1961
		private string _orgname;

		// Token: 0x040007AA RID: 1962
		private Guid _userid;

		// Token: 0x040007AB RID: 1963
		private string _orgno;

		// Token: 0x040007AC RID: 1964
		private string _orgpwd;

		// Token: 0x040007AD RID: 1965
		private Guid _parentuser;

		// Token: 0x040007AE RID: 1966
		private string _orgdesc;

		// Token: 0x040007AF RID: 1967
		private string _orgaddress;

		// Token: 0x040007B0 RID: 1968
		private string _orgphone;

		// Token: 0x040007B1 RID: 1969
		private string _orgprincipal;

		// Token: 0x040007B2 RID: 1970
		private string _orgprincipalphone;

		// Token: 0x040007B3 RID: 1971
		private string _orgworker;

		// Token: 0x040007B4 RID: 1972
		private string _orgworkerphone;

		// Token: 0x040007B5 RID: 1973
		private string _orgemail;

		// Token: 0x040007B6 RID: 1974
		private string _orgzipcode;

		// Token: 0x040007B7 RID: 1975
		private string _orghardware;

		// Token: 0x040007B8 RID: 1976
		private string _orgsoftware;

		// Token: 0x040007B9 RID: 1977
		private string _orgteacharteam;

		// Token: 0x040007BA RID: 1978
		private bool _ispassed;

		// Token: 0x040007BB RID: 1979
		private DateTime? _passtime;

		// Token: 0x040007BC RID: 1980
		private Guid _passby;

		// Token: 0x040007BD RID: 1981
		private int? _columnid;

		// Token: 0x040007BE RID: 1982
		private string _columnpath;

		// Token: 0x040007BF RID: 1983
		private string _orglegal;

		// Token: 0x040007C0 RID: 1984
		private string _orglegalphone;

		// Token: 0x040007C1 RID: 1985
		private string _orglegalmobile;

		// Token: 0x040007C2 RID: 1986
		private string _orglegaldoc;
	}
}
