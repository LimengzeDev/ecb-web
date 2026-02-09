using System;

namespace System.Data.SqlClient
{
	// Token: 0x02000195 RID: 405
	internal class SqlAes256CbcAlgorithm : SqlAeadAes256CbcHmac256Algorithm
	{
		// Token: 0x06001812 RID: 6162 RVA: 0x000AC7A0 File Offset: 0x000ABBA0
		internal SqlAes256CbcAlgorithm(SqlAeadAes256CbcHmac256EncryptionKey encryptionKey, SqlClientEncryptionType encryptionType, byte algorithmVersion) : base(encryptionKey, encryptionType, algorithmVersion)
		{
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x000AC7B8 File Offset: 0x000ABBB8
		internal override byte[] EncryptData(byte[] plainText)
		{
			return base.EncryptData(plainText, false);
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x000AC7D0 File Offset: 0x000ABBD0
		internal override byte[] DecryptData(byte[] cipherText)
		{
			return base.DecryptData(cipherText, false);
		}

		// Token: 0x04000E90 RID: 3728
		internal new const string AlgorithmName = "AES_256_CBC";
	}
}
