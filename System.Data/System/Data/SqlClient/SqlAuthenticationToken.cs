using System;
using System.Text;

namespace System.Data.SqlClient
{
	// Token: 0x020001E0 RID: 480
	public class SqlAuthenticationToken
	{
		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06001E25 RID: 7717 RVA: 0x000D5024 File Offset: 0x000D4424
		public DateTimeOffset ExpiresOn { get; }

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06001E26 RID: 7718 RVA: 0x000D5038 File Offset: 0x000D4438
		public string AccessToken { get; }

		// Token: 0x06001E27 RID: 7719 RVA: 0x000D504C File Offset: 0x000D444C
		public SqlAuthenticationToken(string accessToken, DateTimeOffset expiresOn)
		{
			if (string.IsNullOrEmpty(accessToken))
			{
				throw SQL.ParameterCannotBeEmpty("AccessToken");
			}
			this.AccessToken = accessToken;
			this.ExpiresOn = expiresOn;
		}

		// Token: 0x06001E28 RID: 7720 RVA: 0x000D5080 File Offset: 0x000D4480
		internal SqlAuthenticationToken(byte[] accessToken, DateTimeOffset expiresOn) : this(SqlAuthenticationToken.AccessTokenStringFromBytes(accessToken), expiresOn)
		{
		}

		// Token: 0x06001E29 RID: 7721 RVA: 0x000D509C File Offset: 0x000D449C
		internal SqlFedAuthToken ToSqlFedAuthToken()
		{
			byte[] array = SqlAuthenticationToken.AccessTokenBytesFromString(this.AccessToken);
			return new SqlFedAuthToken
			{
				accessToken = array,
				dataLen = (uint)array.Length,
				expirationFileTime = this.ExpiresOn.ToFileTime()
			};
		}

		// Token: 0x06001E2A RID: 7722 RVA: 0x000D50E0 File Offset: 0x000D44E0
		internal static string AccessTokenStringFromBytes(byte[] bytes)
		{
			return Encoding.Unicode.GetString(bytes);
		}

		// Token: 0x06001E2B RID: 7723 RVA: 0x000D50F8 File Offset: 0x000D44F8
		internal static byte[] AccessTokenBytesFromString(string token)
		{
			return Encoding.Unicode.GetBytes(token);
		}
	}
}
