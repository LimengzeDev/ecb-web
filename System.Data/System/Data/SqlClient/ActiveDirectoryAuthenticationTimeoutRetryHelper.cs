using System;
using System.ComponentModel;
using System.Security.Cryptography;
using System.Text;

namespace System.Data.SqlClient
{
	// Token: 0x020001DB RID: 475
	internal class ActiveDirectoryAuthenticationTimeoutRetryHelper
	{
		// Token: 0x06001E0D RID: 7693 RVA: 0x000D477C File Offset: 0x000D3B7C
		public ActiveDirectoryAuthenticationTimeoutRetryHelper()
		{
			this._typeName = base.GetType().Name;
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06001E0E RID: 7694 RVA: 0x000D47AC File Offset: 0x000D3BAC
		// (set) Token: 0x06001E0F RID: 7695 RVA: 0x000D47C0 File Offset: 0x000D3BC0
		public ActiveDirectoryAuthenticationTimeoutRetryState State
		{
			get
			{
				return this._state;
			}
			set
			{
				switch (this._state)
				{
				case ActiveDirectoryAuthenticationTimeoutRetryState.NotStarted:
					if (value != ActiveDirectoryAuthenticationTimeoutRetryState.Retrying && value != ActiveDirectoryAuthenticationTimeoutRetryState.HasLoggedIn)
					{
						throw new InvalidOperationException(string.Format("Cannot transit from {0} to {1}.", this._state, value));
					}
					break;
				case ActiveDirectoryAuthenticationTimeoutRetryState.Retrying:
					if (value != ActiveDirectoryAuthenticationTimeoutRetryState.HasLoggedIn)
					{
						throw new InvalidOperationException(string.Format("Cannot transit from {0} to {1}.", this._state, value));
					}
					break;
				case ActiveDirectoryAuthenticationTimeoutRetryState.HasLoggedIn:
					throw new InvalidOperationException(string.Format("Cannot transit from {0} to {1}.", this._state, value));
				default:
					throw new InvalidOperationException(string.Format("Unsupported state: {0}.", value));
				}
				this._sqlAuthLogger.LogInfo(this._typeName, "SetState", string.Format("State changed from {0} to {1}.", this._state, value));
				this._state = value;
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06001E10 RID: 7696 RVA: 0x000D48AC File Offset: 0x000D3CAC
		// (set) Token: 0x06001E11 RID: 7697 RVA: 0x000D48F8 File Offset: 0x000D3CF8
		public SqlFedAuthToken CachedToken
		{
			get
			{
				if (this._sqlAuthLogger.IsLoggingEnabled)
				{
					this._sqlAuthLogger.LogInfo(this._typeName, "GetCachedToken", string.Format("Retrieved cached token {0}.", ActiveDirectoryAuthenticationTimeoutRetryHelper.GetTokenHash(this._token)));
				}
				return this._token;
			}
			set
			{
				if (this._sqlAuthLogger.IsLoggingEnabled)
				{
					this._sqlAuthLogger.LogInfo(this._typeName, "SetCachedToken", string.Format("CachedToken changed from {0} to {1}.", ActiveDirectoryAuthenticationTimeoutRetryHelper.GetTokenHash(this._token), ActiveDirectoryAuthenticationTimeoutRetryHelper.GetTokenHash(value)));
				}
				this._token = value;
			}
		}

		// Token: 0x06001E12 RID: 7698 RVA: 0x000D494C File Offset: 0x000D3D4C
		public bool CanRetryWithSqlException(SqlException sqlex)
		{
			string method = "CheckCanRetry";
			if (this._sqlAuthLogger.LogAssert(this._state == ActiveDirectoryAuthenticationTimeoutRetryState.NotStarted, this._typeName, method, string.Format("Cannot retry due to state == {0}.", this._state)) && this._sqlAuthLogger.LogAssert(this.CachedToken != null, this._typeName, method, "Cannot retry when cached token is null.") && this._sqlAuthLogger.LogAssert(ActiveDirectoryAuthenticationTimeoutRetryHelper.IsConnectTimeoutError(sqlex), this._typeName, method, "Cannot retry when exception is not timeout."))
			{
				this._sqlAuthLogger.LogInfo(this._typeName, method, "All checks passed.");
				return true;
			}
			return false;
		}

		// Token: 0x06001E13 RID: 7699 RVA: 0x000D49EC File Offset: 0x000D3DEC
		private static bool IsConnectTimeoutError(SqlException sqlex)
		{
			Win32Exception ex = sqlex.InnerException as Win32Exception;
			return ex != null && (ex.NativeErrorCode == 10054 || ex.NativeErrorCode == 258);
		}

		// Token: 0x06001E14 RID: 7700 RVA: 0x000D4A28 File Offset: 0x000D3E28
		private static string GetTokenHash(SqlFedAuthToken token)
		{
			if (token == null)
			{
				return "null";
			}
			string s = SqlAuthenticationToken.AccessTokenStringFromBytes(token.accessToken);
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			string result;
			using (SHA256 sha = SHA256.Create())
			{
				byte[] inArray = sha.ComputeHash(bytes);
				result = Convert.ToBase64String(inArray);
			}
			return result;
		}

		// Token: 0x0400111D RID: 4381
		private ActiveDirectoryAuthenticationTimeoutRetryState _state;

		// Token: 0x0400111E RID: 4382
		private SqlFedAuthToken _token;

		// Token: 0x0400111F RID: 4383
		private readonly string _typeName;

		// Token: 0x04001120 RID: 4384
		private readonly SqlClientLogger _sqlAuthLogger = new SqlClientLogger();
	}
}
