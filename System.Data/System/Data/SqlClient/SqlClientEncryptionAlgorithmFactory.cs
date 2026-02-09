using System;

namespace System.Data.SqlClient
{
	// Token: 0x02000198 RID: 408
	internal abstract class SqlClientEncryptionAlgorithmFactory
	{
		// Token: 0x0600181A RID: 6170
		internal abstract SqlClientEncryptionAlgorithm Create(SqlClientSymmetricKey encryptionKey, SqlClientEncryptionType encryptionType, string encryptionAlgorithm);
	}
}
