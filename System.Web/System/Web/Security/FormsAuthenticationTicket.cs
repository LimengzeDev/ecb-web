using System;
using System.Runtime.Serialization;

namespace System.Web.Security
{
	// Token: 0x020005E0 RID: 1504
	[Serializable]
	public sealed class FormsAuthenticationTicket
	{
		// Token: 0x1700165B RID: 5723
		// (get) Token: 0x06004C04 RID: 19460 RVA: 0x00103AAC File Offset: 0x00101CAC
		public int Version
		{
			get
			{
				return this._Version;
			}
		}

		// Token: 0x1700165C RID: 5724
		// (get) Token: 0x06004C05 RID: 19461 RVA: 0x00103AB4 File Offset: 0x00101CB4
		public string Name
		{
			get
			{
				return this._Name;
			}
		}

		// Token: 0x1700165D RID: 5725
		// (get) Token: 0x06004C06 RID: 19462 RVA: 0x00103ABC File Offset: 0x00101CBC
		public DateTime Expiration
		{
			get
			{
				return this._Expiration;
			}
		}

		// Token: 0x1700165E RID: 5726
		// (get) Token: 0x06004C07 RID: 19463 RVA: 0x00103AC4 File Offset: 0x00101CC4
		public DateTime IssueDate
		{
			get
			{
				return this._IssueDate;
			}
		}

		// Token: 0x1700165F RID: 5727
		// (get) Token: 0x06004C08 RID: 19464 RVA: 0x00103ACC File Offset: 0x00101CCC
		public bool IsPersistent
		{
			get
			{
				return this._IsPersistent;
			}
		}

		// Token: 0x17001660 RID: 5728
		// (get) Token: 0x06004C09 RID: 19465 RVA: 0x00103AD4 File Offset: 0x00101CD4
		public bool Expired
		{
			get
			{
				return this.ExpirationUtc < DateTime.UtcNow;
			}
		}

		// Token: 0x17001661 RID: 5729
		// (get) Token: 0x06004C0A RID: 19466 RVA: 0x00103AE6 File Offset: 0x00101CE6
		public string UserData
		{
			get
			{
				return this._UserData;
			}
		}

		// Token: 0x17001662 RID: 5730
		// (get) Token: 0x06004C0B RID: 19467 RVA: 0x00103AEE File Offset: 0x00101CEE
		public string CookiePath
		{
			get
			{
				return this._CookiePath;
			}
		}

		// Token: 0x17001663 RID: 5731
		// (get) Token: 0x06004C0C RID: 19468 RVA: 0x00103AF8 File Offset: 0x00101CF8
		internal DateTime ExpirationUtc
		{
			get
			{
				if (!this._ExpirationUtcHasValue)
				{
					return this.Expiration.ToUniversalTime();
				}
				return this._ExpirationUtc;
			}
		}

		// Token: 0x17001664 RID: 5732
		// (get) Token: 0x06004C0D RID: 19469 RVA: 0x00103B24 File Offset: 0x00101D24
		internal DateTime IssueDateUtc
		{
			get
			{
				if (!this._IssueDateUtcHasValue)
				{
					return this.IssueDate.ToUniversalTime();
				}
				return this._IssueDateUtc;
			}
		}

		// Token: 0x06004C0E RID: 19470 RVA: 0x00103B4E File Offset: 0x00101D4E
		public FormsAuthenticationTicket(int version, string name, DateTime issueDate, DateTime expiration, bool isPersistent, string userData)
		{
			this._Version = version;
			this._Name = name;
			this._Expiration = expiration;
			this._IssueDate = issueDate;
			this._IsPersistent = isPersistent;
			this._UserData = userData;
			this._CookiePath = FormsAuthentication.FormsCookiePath;
		}

		// Token: 0x06004C0F RID: 19471 RVA: 0x00103B8E File Offset: 0x00101D8E
		public FormsAuthenticationTicket(int version, string name, DateTime issueDate, DateTime expiration, bool isPersistent, string userData, string cookiePath)
		{
			this._Version = version;
			this._Name = name;
			this._Expiration = expiration;
			this._IssueDate = issueDate;
			this._IsPersistent = isPersistent;
			this._UserData = userData;
			this._CookiePath = cookiePath;
		}

		// Token: 0x06004C10 RID: 19472 RVA: 0x00103BCC File Offset: 0x00101DCC
		public FormsAuthenticationTicket(string name, bool isPersistent, int timeout)
		{
			this._Version = 2;
			this._Name = name;
			this._IssueDateUtcHasValue = true;
			this._IssueDateUtc = DateTime.UtcNow;
			this._IssueDate = DateTime.Now;
			this._IsPersistent = isPersistent;
			this._UserData = "";
			this._ExpirationUtcHasValue = true;
			this._ExpirationUtc = this._IssueDateUtc.AddMinutes((double)timeout);
			this._Expiration = this._IssueDate.AddMinutes((double)timeout);
			this._CookiePath = FormsAuthentication.FormsCookiePath;
		}

		// Token: 0x06004C11 RID: 19473 RVA: 0x00103C54 File Offset: 0x00101E54
		internal static FormsAuthenticationTicket FromUtc(int version, string name, DateTime issueDateUtc, DateTime expirationUtc, bool isPersistent, string userData, string cookiePath)
		{
			return new FormsAuthenticationTicket(version, name, issueDateUtc.ToLocalTime(), expirationUtc.ToLocalTime(), isPersistent, userData, cookiePath)
			{
				_IssueDateUtcHasValue = true,
				_IssueDateUtc = issueDateUtc,
				_ExpirationUtcHasValue = true,
				_ExpirationUtc = expirationUtc
			};
		}

		// Token: 0x040028E4 RID: 10468
		private int _Version;

		// Token: 0x040028E5 RID: 10469
		private string _Name;

		// Token: 0x040028E6 RID: 10470
		private DateTime _Expiration;

		// Token: 0x040028E7 RID: 10471
		private DateTime _IssueDate;

		// Token: 0x040028E8 RID: 10472
		private bool _IsPersistent;

		// Token: 0x040028E9 RID: 10473
		private string _UserData;

		// Token: 0x040028EA RID: 10474
		private string _CookiePath;

		// Token: 0x040028EB RID: 10475
		[OptionalField(VersionAdded = 2)]
		private int _InternalVersion;

		// Token: 0x040028EC RID: 10476
		[OptionalField(VersionAdded = 2)]
		private byte[] _InternalData;

		// Token: 0x040028ED RID: 10477
		[NonSerialized]
		private bool _ExpirationUtcHasValue;

		// Token: 0x040028EE RID: 10478
		[NonSerialized]
		private DateTime _ExpirationUtc;

		// Token: 0x040028EF RID: 10479
		[NonSerialized]
		private bool _IssueDateUtcHasValue;

		// Token: 0x040028F0 RID: 10480
		[NonSerialized]
		private DateTime _IssueDateUtc;
	}
}
