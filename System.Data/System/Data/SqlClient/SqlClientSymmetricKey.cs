using System;

namespace System.Data.SqlClient
{
	// Token: 0x0200019A RID: 410
	internal class SqlClientSymmetricKey
	{
		// Token: 0x0600181C RID: 6172 RVA: 0x000AC8F0 File Offset: 0x000ABCF0
		internal SqlClientSymmetricKey(byte[] rootKey)
		{
			if (rootKey == null || rootKey.Length == 0)
			{
				throw SQL.NullColumnEncryptionKeySysErr();
			}
			this._rootKey = rootKey;
		}

		// Token: 0x0600181D RID: 6173 RVA: 0x000AC918 File Offset: 0x000ABD18
		~SqlClientSymmetricKey()
		{
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x0600181E RID: 6174 RVA: 0x000AC94C File Offset: 0x000ABD4C
		internal virtual byte[] RootKey
		{
			get
			{
				return this._rootKey;
			}
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x000AC960 File Offset: 0x000ABD60
		internal virtual string GetKeyHash()
		{
			return SqlSecurityUtility.GetSHA256Hash(this.RootKey);
		}

		// Token: 0x06001820 RID: 6176 RVA: 0x000AC978 File Offset: 0x000ABD78
		internal virtual int Length()
		{
			return this._rootKey.Length;
		}

		// Token: 0x04000E96 RID: 3734
		protected readonly byte[] _rootKey;
	}
}
