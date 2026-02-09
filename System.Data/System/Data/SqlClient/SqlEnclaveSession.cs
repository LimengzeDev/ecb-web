using System;

namespace System.Data.SqlClient
{
	// Token: 0x0200023A RID: 570
	public class SqlEnclaveSession
	{
		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x0600233D RID: 9021 RVA: 0x000F4CA4 File Offset: 0x000F40A4
		public long SessionId { get; }

		// Token: 0x0600233E RID: 9022 RVA: 0x000F4CB8 File Offset: 0x000F40B8
		public byte[] GetSessionKey()
		{
			return this.Clone(this._sessionKey);
		}

		// Token: 0x0600233F RID: 9023 RVA: 0x000F4CD4 File Offset: 0x000F40D4
		private byte[] Clone(byte[] arrayToClone)
		{
			byte[] array = new byte[arrayToClone.Length];
			for (int i = 0; i < arrayToClone.Length; i++)
			{
				array[i] = arrayToClone[i];
			}
			return array;
		}

		// Token: 0x06002340 RID: 9024 RVA: 0x000F4D00 File Offset: 0x000F4100
		public SqlEnclaveSession(byte[] sessionKey, long sessionId)
		{
			if (sessionKey == null)
			{
				throw SQL.NullArgumentInConstructorInternal(SqlEnclaveSession._sessionKeyName, SqlEnclaveSession._className);
			}
			if (sessionKey.Length == 0)
			{
				throw SQL.EmptyArgumentInConstructorInternal(SqlEnclaveSession._sessionKeyName, SqlEnclaveSession._className);
			}
			this._sessionKey = sessionKey;
			this.SessionId = sessionId;
		}

		// Token: 0x04001552 RID: 5458
		private static readonly string _sessionKeyName = "SessionKey";

		// Token: 0x04001553 RID: 5459
		private static readonly string _className = "EnclaveSession";

		// Token: 0x04001554 RID: 5460
		private readonly byte[] _sessionKey;
	}
}
