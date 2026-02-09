using System;
using System.Security.Cryptography;

namespace System.Data.SqlClient
{
	// Token: 0x0200023B RID: 571
	public abstract class SqlColumnEncryptionEnclaveProvider
	{
		// Token: 0x06002342 RID: 9026
		public abstract void GetEnclaveSession(string serverName, string attestationUrl, out SqlEnclaveSession sqlEnclaveSession, out long counter);

		// Token: 0x06002343 RID: 9027
		public abstract SqlEnclaveAttestationParameters GetAttestationParameters();

		// Token: 0x06002344 RID: 9028
		public abstract void CreateEnclaveSession(byte[] enclaveAttestationInfo, ECDiffieHellmanCng clientDiffieHellmanKey, string attestationUrl, string servername, out SqlEnclaveSession sqlEnclaveSession, out long counter);

		// Token: 0x06002345 RID: 9029
		public abstract void InvalidateEnclaveSession(string serverName, string enclaveAttestationUrl, SqlEnclaveSession enclaveSession);
	}
}
