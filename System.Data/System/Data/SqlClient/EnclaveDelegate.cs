using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace System.Data.SqlClient
{
	// Token: 0x02000239 RID: 569
	internal class EnclaveDelegate
	{
		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x0600232C RID: 9004 RVA: 0x000F4554 File Offset: 0x000F3954
		public static EnclaveDelegate Instance
		{
			get
			{
				return EnclaveDelegate._EnclaveDelegate;
			}
		}

		// Token: 0x0600232D RID: 9005 RVA: 0x000F4568 File Offset: 0x000F3968
		private EnclaveDelegate()
		{
		}

		// Token: 0x0600232E RID: 9006 RVA: 0x000F4588 File Offset: 0x000F3988
		internal EnclaveDelegate.EnclavePackage GenerateEnclavePackage(Dictionary<int, SqlTceCipherInfoEntry> keysTobeSentToEnclave, string queryText, string enclaveType, string serverName, string enclaveAttestationUrl)
		{
			SqlEnclaveSession sqlEnclaveSession = null;
			long enclaveSessionCounter;
			try
			{
				this.GetEnclaveSession(enclaveType, serverName, enclaveAttestationUrl, out sqlEnclaveSession, out enclaveSessionCounter, true);
			}
			catch (Exception ex)
			{
				throw new EnclaveDelegate.RetriableEnclaveQueryExecutionException(ex.Message, ex);
			}
			List<ColumnEncryptionKeyInfo> decryptedKeysToBeSentToEnclave = this.GetDecryptedKeysToBeSentToEnclave(keysTobeSentToEnclave, serverName);
			byte[] queryStringHashBytes = this.ComputeQueryStringHash(queryText);
			byte[] bytePackage = this.GenerateBytePackageForKeys(enclaveSessionCounter, queryStringHashBytes, decryptedKeysToBeSentToEnclave);
			byte[] sessionKey = sqlEnclaveSession.GetSessionKey();
			byte[] array = this.EncryptBytePackage(bytePackage, sessionKey, serverName);
			byte[] bytes = BitConverter.GetBytes(sqlEnclaveSession.SessionId);
			byte[] enclavePackageBytes = this.CombineByteArrays(new byte[][]
			{
				bytes,
				array
			});
			return new EnclaveDelegate.EnclavePackage(enclavePackageBytes, sqlEnclaveSession);
		}

		// Token: 0x0600232F RID: 9007 RVA: 0x000F4638 File Offset: 0x000F3A38
		internal void InvalidateEnclaveSession(string enclaveType, string serverName, string EnclaveAttestationUrl, SqlEnclaveSession enclaveSession)
		{
			SqlColumnEncryptionEnclaveProvider enclaveProvider = this.GetEnclaveProvider(enclaveType);
			enclaveProvider.InvalidateEnclaveSession(serverName, EnclaveAttestationUrl, enclaveSession);
		}

		// Token: 0x06002330 RID: 9008 RVA: 0x000F4658 File Offset: 0x000F3A58
		internal void GetEnclaveSession(string enclaveType, string serverName, string enclaveAttestationUrl, out SqlEnclaveSession sqlEnclaveSession)
		{
			long num;
			this.GetEnclaveSession(enclaveType, serverName, enclaveAttestationUrl, out sqlEnclaveSession, out num, false);
		}

		// Token: 0x06002331 RID: 9009 RVA: 0x000F4674 File Offset: 0x000F3A74
		private void GetEnclaveSession(string enclaveType, string serverName, string enclaveAttestationUrl, out SqlEnclaveSession sqlEnclaveSession, out long counter, bool throwIfNull)
		{
			SqlColumnEncryptionEnclaveProvider enclaveProvider = this.GetEnclaveProvider(enclaveType);
			enclaveProvider.GetEnclaveSession(serverName, enclaveAttestationUrl, out sqlEnclaveSession, out counter);
			if (throwIfNull && sqlEnclaveSession == null)
			{
				throw SQL.NullEnclaveSessionDuringQueryExecution(enclaveType, enclaveAttestationUrl);
			}
		}

		// Token: 0x06002332 RID: 9010 RVA: 0x000F46A8 File Offset: 0x000F3AA8
		internal SqlEnclaveAttestationParameters GetAttestationParameters(string enclaveType, string serverName, string enclaveAttestationUrl)
		{
			SqlColumnEncryptionEnclaveProvider enclaveProvider = this.GetEnclaveProvider(enclaveType);
			return enclaveProvider.GetAttestationParameters();
		}

		// Token: 0x06002333 RID: 9011 RVA: 0x000F46C4 File Offset: 0x000F3AC4
		internal byte[] GetSerializedAttestationParameters(SqlEnclaveAttestationParameters sqlEnclaveAttestationParameters, string enclaveType)
		{
			int protocol = sqlEnclaveAttestationParameters.Protocol;
			byte[] uintBytes = this.GetUintBytes(enclaveType, protocol, "attestationProtocol");
			if (uintBytes == null)
			{
				throw SQL.NullArgumentInternal("attestationProtocolBytes", EnclaveDelegate.ClassName, EnclaveDelegate.GetSerializedAttestationParametersName);
			}
			byte[] input = sqlEnclaveAttestationParameters.GetInput();
			byte[] uintBytes2 = this.GetUintBytes(enclaveType, input.Length, "attestationProtocolInputLength");
			if (uintBytes2 == null)
			{
				throw SQL.NullArgumentInternal("attestationProtocolInputLengthBytes", EnclaveDelegate.ClassName, EnclaveDelegate.GetSerializedAttestationParametersName);
			}
			byte[] array = sqlEnclaveAttestationParameters.ClientDiffieHellmanKey.Key.Export(CngKeyBlobFormat.EccPublicBlob);
			byte[] uintBytes3 = this.GetUintBytes(enclaveType, array.Length, "clientDHPublicKeyLength");
			if (uintBytes3 == null)
			{
				throw SQL.NullArgumentInternal("clientDHPublicKeyLengthBytes", EnclaveDelegate.ClassName, EnclaveDelegate.GetSerializedAttestationParametersName);
			}
			return this.CombineByteArrays(new byte[][]
			{
				uintBytes,
				uintBytes2,
				input,
				uintBytes3,
				array
			});
		}

		// Token: 0x06002334 RID: 9012 RVA: 0x000F4798 File Offset: 0x000F3B98
		private byte[] GetUintBytes(string enclaveType, int intValue, string variableName)
		{
			byte[] bytes;
			try
			{
				uint value = Convert.ToUInt32(intValue);
				bytes = BitConverter.GetBytes(value);
			}
			catch (Exception innerException)
			{
				throw SQL.InvalidAttestationParameterUnableToConvertToUnsignedInt(variableName, intValue, enclaveType, innerException);
			}
			return bytes;
		}

		// Token: 0x06002335 RID: 9013 RVA: 0x000F47E0 File Offset: 0x000F3BE0
		internal void CreateEnclaveSession(string enclaveType, string serverName, string attestationUrl, byte[] attestationInfo, SqlEnclaveAttestationParameters attestationParameters)
		{
			object @lock = this._lock;
			lock (@lock)
			{
				SqlColumnEncryptionEnclaveProvider enclaveProvider = this.GetEnclaveProvider(enclaveType);
				SqlEnclaveSession sqlEnclaveSession = null;
				long num;
				enclaveProvider.GetEnclaveSession(serverName, attestationUrl, out sqlEnclaveSession, out num);
				if (sqlEnclaveSession == null)
				{
					enclaveProvider.CreateEnclaveSession(attestationInfo, attestationParameters.ClientDiffieHellmanKey, attestationUrl, serverName, out sqlEnclaveSession, out num);
					if (sqlEnclaveSession == null)
					{
						throw SQL.NullEnclaveSessionReturnedFromProvider(enclaveType, attestationUrl);
					}
				}
			}
		}

		// Token: 0x06002336 RID: 9014 RVA: 0x000F4864 File Offset: 0x000F3C64
		private SqlColumnEncryptionEnclaveProvider GetEnclaveProvider(string enclaveType)
		{
			if (SqlConnection.sqlColumnEncryptionEnclaveProviderConfigurationManager == null)
			{
				throw SQL.EnclaveProvidersNotConfiguredForEnclaveBasedQuery();
			}
			SqlColumnEncryptionEnclaveProvider sqlColumnEncryptionEnclaveProvider = SqlConnection.sqlColumnEncryptionEnclaveProviderConfigurationManager.GetSqlColumnEncryptionEnclaveProvider(enclaveType);
			if (sqlColumnEncryptionEnclaveProvider == null)
			{
				throw SQL.EnclaveProviderNotFound(enclaveType);
			}
			return sqlColumnEncryptionEnclaveProvider;
		}

		// Token: 0x06002337 RID: 9015 RVA: 0x000F4898 File Offset: 0x000F3C98
		private List<ColumnEncryptionKeyInfo> GetDecryptedKeysToBeSentToEnclave(Dictionary<int, SqlTceCipherInfoEntry> keysTobeSentToEnclave, string serverName)
		{
			List<ColumnEncryptionKeyInfo> list = new List<ColumnEncryptionKeyInfo>();
			foreach (SqlTceCipherInfoEntry value in keysTobeSentToEnclave.Values)
			{
				SqlClientSymmetricKey sqlClientSymmetricKey = null;
				SqlEncryptionKeyInfo? sqlEncryptionKeyInfo = null;
				SqlSecurityUtility.DecryptSymmetricKey(new SqlTceCipherInfoEntry?(value), serverName, out sqlClientSymmetricKey, out sqlEncryptionKeyInfo);
				if (sqlClientSymmetricKey == null)
				{
					throw SQL.NullArgumentInternal("sqlClientSymmetricKey", EnclaveDelegate.ClassName, EnclaveDelegate.GetDecryptedKeysToBeSentToEnclaveName);
				}
				if (value.ColumnEncryptionKeyValues == null)
				{
					throw SQL.NullArgumentInternal("ColumnEncryptionKeyValues", EnclaveDelegate.ClassName, EnclaveDelegate.GetDecryptedKeysToBeSentToEnclaveName);
				}
				if (value.ColumnEncryptionKeyValues.Count <= 0)
				{
					throw SQL.ColumnEncryptionKeysNotFound();
				}
				list.Add(new ColumnEncryptionKeyInfo(sqlClientSymmetricKey.RootKey, value.ColumnEncryptionKeyValues[0].databaseId, value.ColumnEncryptionKeyValues[0].cekMdVersion, value.ColumnEncryptionKeyValues[0].cekId));
			}
			return list;
		}

		// Token: 0x06002338 RID: 9016 RVA: 0x000F49AC File Offset: 0x000F3DAC
		private byte[] GenerateBytePackageForKeys(long enclaveSessionCounter, byte[] queryStringHashBytes, List<ColumnEncryptionKeyInfo> keys)
		{
			byte[] array = Guid.NewGuid().ToByteArray();
			byte[] bytes = BitConverter.GetBytes(enclaveSessionCounter);
			int num = array.Length;
			num += bytes.Length;
			num += queryStringHashBytes.Length;
			foreach (ColumnEncryptionKeyInfo columnEncryptionKeyInfo in keys)
			{
				num += columnEncryptionKeyInfo.GetLengthForSerialization();
			}
			byte[] array2 = new byte[num];
			int num2 = 0;
			Buffer.BlockCopy(array, 0, array2, num2, array.Length);
			num2 += array.Length;
			Buffer.BlockCopy(bytes, 0, array2, num2, bytes.Length);
			num2 += bytes.Length;
			Buffer.BlockCopy(queryStringHashBytes, 0, array2, num2, queryStringHashBytes.Length);
			num2 += queryStringHashBytes.Length;
			foreach (ColumnEncryptionKeyInfo columnEncryptionKeyInfo2 in keys)
			{
				num2 = columnEncryptionKeyInfo2.SerializeToBuffer(array2, num2);
			}
			return array2;
		}

		// Token: 0x06002339 RID: 9017 RVA: 0x000F4AC4 File Offset: 0x000F3EC4
		private byte[] EncryptBytePackage(byte[] bytePackage, byte[] sessionKey, string serverName)
		{
			if (sessionKey == null)
			{
				throw SQL.NullArgumentInternal("sessionKey", EnclaveDelegate.ClassName, "EncryptBytePackage");
			}
			if (sessionKey.Length == 0)
			{
				throw SQL.EmptyArgumentInternal("sessionKey", EnclaveDelegate.ClassName, "EncryptBytePackage");
			}
			byte[] result;
			try
			{
				SqlClientSymmetricKey encryptionKey = new SqlClientSymmetricKey(sessionKey);
				SqlClientEncryptionAlgorithm sqlClientEncryptionAlgorithm = EnclaveDelegate.SqlAeadAes256CbcHmac256Factory.Create(encryptionKey, SqlClientEncryptionType.Randomized, "AEAD_AES_256_CBC_HMAC_SHA256");
				result = sqlClientEncryptionAlgorithm.EncryptData(bytePackage);
			}
			catch (Exception innerExeption)
			{
				throw SQL.FailedToEncryptRegisterRulesBytePackage(innerExeption);
			}
			return result;
		}

		// Token: 0x0600233A RID: 9018 RVA: 0x000F4B50 File Offset: 0x000F3F50
		private byte[] CombineByteArrays(byte[][] byteArraysToCombine)
		{
			byte[] array = new byte[byteArraysToCombine.Sum((byte[] ba) => ba.Length)];
			int num = 0;
			foreach (byte[] array2 in byteArraysToCombine)
			{
				Buffer.BlockCopy(array2, 0, array, num, array2.Length);
				num += array2.Length;
			}
			return array;
		}

		// Token: 0x0600233B RID: 9019 RVA: 0x000F4BB4 File Offset: 0x000F3FB4
		private byte[] ComputeQueryStringHash(string queryString)
		{
			if (!string.IsNullOrWhiteSpace(queryString))
			{
				byte[] bytes = Encoding.Unicode.GetBytes(queryString);
				byte[] hash;
				using (SHA256Cng sha256Cng = new SHA256Cng())
				{
					sha256Cng.TransformFinalBlock(bytes, 0, bytes.Length);
					hash = sha256Cng.Hash;
				}
				return hash;
			}
			string argumentName = "queryString";
			if (queryString == null)
			{
				throw SQL.NullArgumentInternal(argumentName, EnclaveDelegate.ClassName, EnclaveDelegate.ComputeQueryStringHashName);
			}
			throw SQL.EmptyArgumentInternal(argumentName, EnclaveDelegate.ClassName, EnclaveDelegate.ComputeQueryStringHashName);
		}

		// Token: 0x0400154A RID: 5450
		private static readonly SqlAeadAes256CbcHmac256Factory SqlAeadAes256CbcHmac256Factory = new SqlAeadAes256CbcHmac256Factory();

		// Token: 0x0400154B RID: 5451
		private static readonly string GetAttestationInfoQueryString = string.Format("Select GetTrustedModuleIdentityAndAttestationInfo({0}) as attestationInfo", 0);

		// Token: 0x0400154C RID: 5452
		private static readonly EnclaveDelegate _EnclaveDelegate = new EnclaveDelegate();

		// Token: 0x0400154D RID: 5453
		private static readonly string ClassName = "EnclaveDelegate";

		// Token: 0x0400154E RID: 5454
		private static readonly string GetDecryptedKeysToBeSentToEnclaveName = "GetDecryptedKeysToBeSentToEnclave";

		// Token: 0x0400154F RID: 5455
		private static readonly string GetSerializedAttestationParametersName = "GetSerializedAttestationParameters";

		// Token: 0x04001550 RID: 5456
		private static readonly string ComputeQueryStringHashName = "ComputeQueryStringHash";

		// Token: 0x04001551 RID: 5457
		private readonly object _lock = new object();

		// Token: 0x02000404 RID: 1028
		internal class RetriableEnclaveQueryExecutionException : Exception
		{
			// Token: 0x060035C3 RID: 13763 RVA: 0x001480EC File Offset: 0x001474EC
			internal RetriableEnclaveQueryExecutionException(string message, Exception innerException) : base(message, innerException)
			{
			}
		}

		// Token: 0x02000405 RID: 1029
		internal class EnclavePackage
		{
			// Token: 0x1700085F RID: 2143
			// (get) Token: 0x060035C4 RID: 13764 RVA: 0x00148104 File Offset: 0x00147504
			public SqlEnclaveSession EnclaveSession { get; }

			// Token: 0x17000860 RID: 2144
			// (get) Token: 0x060035C5 RID: 13765 RVA: 0x00148118 File Offset: 0x00147518
			public byte[] EnclavePackageBytes { get; }

			// Token: 0x060035C6 RID: 13766 RVA: 0x0014812C File Offset: 0x0014752C
			internal EnclavePackage(byte[] enclavePackageBytes, SqlEnclaveSession enclaveSession)
			{
				this.EnclavePackageBytes = enclavePackageBytes;
				this.EnclaveSession = enclaveSession;
			}
		}
	}
}
