using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002C3 RID: 707
	internal sealed class DbConnectionPoolAuthenticationContextKey
	{
		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06002AEF RID: 10991 RVA: 0x0011B510 File Offset: 0x0011A910
		internal string StsAuthority
		{
			get
			{
				return this._stsAuthority;
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06002AF0 RID: 10992 RVA: 0x0011B524 File Offset: 0x0011A924
		internal string ServicePrincipalName
		{
			get
			{
				return this._servicePrincipalName;
			}
		}

		// Token: 0x06002AF1 RID: 10993 RVA: 0x0011B538 File Offset: 0x0011A938
		internal DbConnectionPoolAuthenticationContextKey(string stsAuthority, string servicePrincipalName)
		{
			this._stsAuthority = stsAuthority;
			this._servicePrincipalName = servicePrincipalName;
			this._hashCode = this.ComputeHashCode();
		}

		// Token: 0x06002AF2 RID: 10994 RVA: 0x0011B568 File Offset: 0x0011A968
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			DbConnectionPoolAuthenticationContextKey dbConnectionPoolAuthenticationContextKey = obj as DbConnectionPoolAuthenticationContextKey;
			return dbConnectionPoolAuthenticationContextKey != null && string.Equals(this.StsAuthority, dbConnectionPoolAuthenticationContextKey.StsAuthority, StringComparison.InvariantCultureIgnoreCase) && string.Equals(this.ServicePrincipalName, dbConnectionPoolAuthenticationContextKey.ServicePrincipalName, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x06002AF3 RID: 10995 RVA: 0x0011B5B0 File Offset: 0x0011A9B0
		public override int GetHashCode()
		{
			return this._hashCode;
		}

		// Token: 0x06002AF4 RID: 10996 RVA: 0x0011B5C4 File Offset: 0x0011A9C4
		private int ComputeHashCode()
		{
			int num = 33;
			num = num * 17 + this.StsAuthority.GetHashCode();
			return num * 17 + this.ServicePrincipalName.GetHashCode();
		}

		// Token: 0x04001B5B RID: 7003
		private readonly string _stsAuthority;

		// Token: 0x04001B5C RID: 7004
		private readonly string _servicePrincipalName;

		// Token: 0x04001B5D RID: 7005
		private readonly int _hashCode;
	}
}
