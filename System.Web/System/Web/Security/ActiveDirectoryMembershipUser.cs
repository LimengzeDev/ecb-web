using System;
using System.Security.Principal;

namespace System.Web.Security
{
	// Token: 0x020005CC RID: 1484
	[Serializable]
	public class ActiveDirectoryMembershipUser : MembershipUser
	{
		// Token: 0x17001627 RID: 5671
		// (get) Token: 0x06004B3D RID: 19261 RVA: 0x000FF03D File Offset: 0x000FD23D
		// (set) Token: 0x06004B3E RID: 19262 RVA: 0x000FF03D File Offset: 0x000FD23D
		public override DateTime LastLoginDate
		{
			get
			{
				throw new NotSupportedException(SR.GetString("ADMembership_UserProperty_not_supported", new object[]
				{
					"LastLoginDate"
				}));
			}
			set
			{
				throw new NotSupportedException(SR.GetString("ADMembership_UserProperty_not_supported", new object[]
				{
					"LastLoginDate"
				}));
			}
		}

		// Token: 0x17001628 RID: 5672
		// (get) Token: 0x06004B3F RID: 19263 RVA: 0x000FF05C File Offset: 0x000FD25C
		// (set) Token: 0x06004B40 RID: 19264 RVA: 0x000FF05C File Offset: 0x000FD25C
		public override DateTime LastActivityDate
		{
			get
			{
				throw new NotSupportedException(SR.GetString("ADMembership_UserProperty_not_supported", new object[]
				{
					"LastActivityDate"
				}));
			}
			set
			{
				throw new NotSupportedException(SR.GetString("ADMembership_UserProperty_not_supported", new object[]
				{
					"LastActivityDate"
				}));
			}
		}

		// Token: 0x17001629 RID: 5673
		// (get) Token: 0x06004B41 RID: 19265 RVA: 0x000FF07B File Offset: 0x000FD27B
		// (set) Token: 0x06004B42 RID: 19266 RVA: 0x000FF083 File Offset: 0x000FD283
		public override string Email
		{
			get
			{
				return base.Email;
			}
			set
			{
				base.Email = value;
				this.emailModified = true;
			}
		}

		// Token: 0x1700162A RID: 5674
		// (get) Token: 0x06004B43 RID: 19267 RVA: 0x000FF093 File Offset: 0x000FD293
		// (set) Token: 0x06004B44 RID: 19268 RVA: 0x000FF09B File Offset: 0x000FD29B
		public override string Comment
		{
			get
			{
				return base.Comment;
			}
			set
			{
				base.Comment = value;
				this.commentModified = true;
			}
		}

		// Token: 0x1700162B RID: 5675
		// (get) Token: 0x06004B45 RID: 19269 RVA: 0x000FF0AB File Offset: 0x000FD2AB
		// (set) Token: 0x06004B46 RID: 19270 RVA: 0x000FF0B3 File Offset: 0x000FD2B3
		public override bool IsApproved
		{
			get
			{
				return base.IsApproved;
			}
			set
			{
				base.IsApproved = value;
				this.isApprovedModified = true;
			}
		}

		// Token: 0x1700162C RID: 5676
		// (get) Token: 0x06004B47 RID: 19271 RVA: 0x000FF0C3 File Offset: 0x000FD2C3
		public override object ProviderUserKey
		{
			get
			{
				if (this.sid == null && this.sidBinaryForm != null)
				{
					this.sid = new SecurityIdentifier(this.sidBinaryForm, 0);
				}
				return this.sid;
			}
		}

		// Token: 0x06004B48 RID: 19272 RVA: 0x000FF0F4 File Offset: 0x000FD2F4
		public ActiveDirectoryMembershipUser(string providerName, string name, object providerUserKey, string email, string passwordQuestion, string comment, bool isApproved, bool isLockedOut, DateTime creationDate, DateTime lastLoginDate, DateTime lastActivityDate, DateTime lastPasswordChangedDate, DateTime lastLockoutDate) : base(providerName, name, null, email, passwordQuestion, comment, isApproved, isLockedOut, creationDate, lastLoginDate, lastActivityDate, lastPasswordChangedDate, lastLockoutDate)
		{
			if (providerUserKey != null && !(providerUserKey is SecurityIdentifier))
			{
				throw new ArgumentException(SR.GetString("ADMembership_InvalidProviderUserKey"), "providerUserKey");
			}
			this.sid = (SecurityIdentifier)providerUserKey;
			if (this.sid != null)
			{
				this.sidBinaryForm = new byte[this.sid.BinaryLength];
				this.sid.GetBinaryForm(this.sidBinaryForm, 0);
			}
		}

		// Token: 0x06004B49 RID: 19273 RVA: 0x000FF198 File Offset: 0x000FD398
		internal ActiveDirectoryMembershipUser(string providerName, string name, byte[] sidBinaryForm, object providerUserKey, string email, string passwordQuestion, string comment, bool isApproved, bool isLockedOut, DateTime creationDate, DateTime lastLoginDate, DateTime lastActivityDate, DateTime lastPasswordChangedDate, DateTime lastLockoutDate, bool valuesAreUpdated) : base(providerName, name, null, email, passwordQuestion, comment, isApproved, isLockedOut, creationDate, lastLoginDate, lastActivityDate, lastPasswordChangedDate, lastLockoutDate)
		{
			if (valuesAreUpdated)
			{
				this.emailModified = false;
				this.commentModified = false;
				this.isApprovedModified = false;
			}
			this.sidBinaryForm = sidBinaryForm;
			this.sid = (SecurityIdentifier)providerUserKey;
		}

		// Token: 0x06004B4A RID: 19274 RVA: 0x000FF204 File Offset: 0x000FD404
		protected ActiveDirectoryMembershipUser()
		{
		}

		// Token: 0x0400288C RID: 10380
		internal bool emailModified = true;

		// Token: 0x0400288D RID: 10381
		internal bool commentModified = true;

		// Token: 0x0400288E RID: 10382
		internal bool isApprovedModified = true;

		// Token: 0x0400288F RID: 10383
		private byte[] sidBinaryForm;

		// Token: 0x04002890 RID: 10384
		[NonSerialized]
		private SecurityIdentifier sid;
	}
}
