using System;
using System.Runtime.ConstrainedExecution;
using System.Threading;

namespace System.Data.ProviderBase
{
	// Token: 0x020002C2 RID: 706
	internal sealed class DbConnectionPoolAuthenticationContext
	{
		// Token: 0x06002AE9 RID: 10985 RVA: 0x0011B460 File Offset: 0x0011A860
		internal DbConnectionPoolAuthenticationContext(byte[] accessToken, DateTime expirationTime)
		{
			this._accessToken = accessToken;
			this._expirationTime = expirationTime;
			this._isUpdateInProgress = 0;
		}

		// Token: 0x06002AEA RID: 10986 RVA: 0x0011B488 File Offset: 0x0011A888
		internal static DbConnectionPoolAuthenticationContext ChooseAuthenticationContextToUpdate(DbConnectionPoolAuthenticationContext context1, DbConnectionPoolAuthenticationContext context2)
		{
			if (!(context1.ExpirationTime > context2.ExpirationTime))
			{
				return context2;
			}
			return context1;
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06002AEB RID: 10987 RVA: 0x0011B4AC File Offset: 0x0011A8AC
		internal byte[] AccessToken
		{
			get
			{
				return this._accessToken;
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06002AEC RID: 10988 RVA: 0x0011B4C0 File Offset: 0x0011A8C0
		internal DateTime ExpirationTime
		{
			get
			{
				return this._expirationTime;
			}
		}

		// Token: 0x06002AED RID: 10989 RVA: 0x0011B4D4 File Offset: 0x0011A8D4
		internal bool LockToUpdate()
		{
			int num = Interlocked.CompareExchange(ref this._isUpdateInProgress, 1, 0);
			return num == 0;
		}

		// Token: 0x06002AEE RID: 10990 RVA: 0x0011B4F4 File Offset: 0x0011A8F4
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		internal void ReleaseLockToUpdate()
		{
			int num = Interlocked.CompareExchange(ref this._isUpdateInProgress, 0, 1);
		}

		// Token: 0x04001B56 RID: 6998
		private const int STATUS_LOCKED = 1;

		// Token: 0x04001B57 RID: 6999
		private const int STATUS_UNLOCKED = 0;

		// Token: 0x04001B58 RID: 7000
		private readonly byte[] _accessToken;

		// Token: 0x04001B59 RID: 7001
		private readonly DateTime _expirationTime;

		// Token: 0x04001B5A RID: 7002
		private int _isUpdateInProgress;
	}
}
