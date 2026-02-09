using System;
using System.Threading.Tasks;

namespace System.Data.SqlClient
{
	// Token: 0x020001D8 RID: 472
	public abstract class SqlAuthenticationProvider
	{
		// Token: 0x06001DFD RID: 7677 RVA: 0x000D4624 File Offset: 0x000D3A24
		public static SqlAuthenticationProvider GetProvider(SqlAuthenticationMethod authenticationMethod)
		{
			return SqlAuthenticationProviderManager.Instance.GetProvider(authenticationMethod);
		}

		// Token: 0x06001DFE RID: 7678 RVA: 0x000D463C File Offset: 0x000D3A3C
		public static bool SetProvider(SqlAuthenticationMethod authenticationMethod, SqlAuthenticationProvider provider)
		{
			return SqlAuthenticationProviderManager.Instance.SetProvider(authenticationMethod, provider);
		}

		// Token: 0x06001DFF RID: 7679 RVA: 0x000D4658 File Offset: 0x000D3A58
		public virtual void BeforeLoad(SqlAuthenticationMethod authenticationMethod)
		{
		}

		// Token: 0x06001E00 RID: 7680 RVA: 0x000D4668 File Offset: 0x000D3A68
		public virtual void BeforeUnload(SqlAuthenticationMethod authenticationMethod)
		{
		}

		// Token: 0x06001E01 RID: 7681
		public abstract bool IsSupported(SqlAuthenticationMethod authenticationMethod);

		// Token: 0x06001E02 RID: 7682
		public abstract Task<SqlAuthenticationToken> AcquireTokenAsync(SqlAuthenticationParameters parameters);
	}
}
