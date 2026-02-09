using System;
using System.Security.Cryptography;

namespace System.Data.SqlClient
{
	// Token: 0x02000238 RID: 568
	public class SqlEnclaveAttestationParameters
	{
		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06002326 RID: 8998 RVA: 0x000F4464 File Offset: 0x000F3864
		public int Protocol { get; }

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06002327 RID: 8999 RVA: 0x000F4478 File Offset: 0x000F3878
		public ECDiffieHellmanCng ClientDiffieHellmanKey { get; }

		// Token: 0x06002328 RID: 9000 RVA: 0x000F448C File Offset: 0x000F388C
		public byte[] GetInput()
		{
			return this.Clone(this._input);
		}

		// Token: 0x06002329 RID: 9001 RVA: 0x000F44A8 File Offset: 0x000F38A8
		private byte[] Clone(byte[] arrayToClone)
		{
			if (arrayToClone == null)
			{
				return null;
			}
			byte[] array = new byte[arrayToClone.Length];
			for (int i = 0; i < arrayToClone.Length; i++)
			{
				array[i] = arrayToClone[i];
			}
			return array;
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x000F44D8 File Offset: 0x000F38D8
		public SqlEnclaveAttestationParameters(int protocol, byte[] input, ECDiffieHellmanCng clientDiffieHellmanKey)
		{
			if (clientDiffieHellmanKey == null)
			{
				throw SQL.NullArgumentInConstructorInternal(SqlEnclaveAttestationParameters._clientDiffieHellmanKeyName, SqlEnclaveAttestationParameters._className);
			}
			if (input == null)
			{
				throw SQL.NullArgumentInConstructorInternal(SqlEnclaveAttestationParameters._inputName, SqlEnclaveAttestationParameters._className);
			}
			this._input = input;
			this.Protocol = protocol;
			this.ClientDiffieHellmanKey = clientDiffieHellmanKey;
		}

		// Token: 0x04001544 RID: 5444
		private static readonly string _clientDiffieHellmanKeyName = "ClientDiffieHellmanKey";

		// Token: 0x04001545 RID: 5445
		private static readonly string _inputName = "input";

		// Token: 0x04001546 RID: 5446
		private static readonly string _className = "EnclaveAttestationParameters";

		// Token: 0x04001547 RID: 5447
		private readonly byte[] _input;
	}
}
