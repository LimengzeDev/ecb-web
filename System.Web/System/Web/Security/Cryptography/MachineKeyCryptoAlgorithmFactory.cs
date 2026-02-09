using System;
using System.Security.Cryptography;
using System.Web.Configuration;

namespace System.Web.Security.Cryptography
{
	// Token: 0x0200060B RID: 1547
	internal sealed class MachineKeyCryptoAlgorithmFactory : ICryptoAlgorithmFactory
	{
		// Token: 0x06004DC0 RID: 19904 RVA: 0x0010DCD7 File Offset: 0x0010BED7
		public MachineKeyCryptoAlgorithmFactory(MachineKeySection machineKeySection)
		{
			this._machineKeySection = machineKeySection;
		}

		// Token: 0x06004DC1 RID: 19905 RVA: 0x0010DCE6 File Offset: 0x0010BEE6
		public SymmetricAlgorithm GetEncryptionAlgorithm()
		{
			if (this._encryptionAlgorithmFactory == null)
			{
				this._encryptionAlgorithmFactory = this.GetEncryptionAlgorithmFactory();
			}
			return this._encryptionAlgorithmFactory();
		}

		// Token: 0x06004DC2 RID: 19906 RVA: 0x0010DD07 File Offset: 0x0010BF07
		private Func<SymmetricAlgorithm> GetEncryptionAlgorithmFactory()
		{
			return this.GetGenericAlgorithmFactory<SymmetricAlgorithm>("decryption", this._machineKeySection.GetDecryptionAttributeSkipValidation(), delegate(string algorithmName)
			{
				if (algorithmName == "AES" || algorithmName == "Auto")
				{
					return new Func<SymmetricAlgorithm>(CryptoAlgorithms.CreateAes);
				}
				if (algorithmName == "DES")
				{
					return new Func<SymmetricAlgorithm>(CryptoAlgorithms.CreateDES);
				}
				if (!(algorithmName == "3DES"))
				{
					return null;
				}
				return new Func<SymmetricAlgorithm>(CryptoAlgorithms.CreateTripleDES);
			}, "Wrong_decryption_enum");
		}

		// Token: 0x06004DC3 RID: 19907 RVA: 0x0010DD43 File Offset: 0x0010BF43
		public KeyedHashAlgorithm GetValidationAlgorithm()
		{
			if (this._validationAlgorithmFactory == null)
			{
				this._validationAlgorithmFactory = this.GetValidationAlgorithmFactory();
			}
			return this._validationAlgorithmFactory();
		}

		// Token: 0x06004DC4 RID: 19908 RVA: 0x0010DD64 File Offset: 0x0010BF64
		private Func<KeyedHashAlgorithm> GetValidationAlgorithmFactory()
		{
			return this.GetGenericAlgorithmFactory<KeyedHashAlgorithm>("validation", this._machineKeySection.GetValidationAttributeSkipValidation(), delegate(string algorithmName)
			{
				if (algorithmName == "SHA1")
				{
					return new Func<KeyedHashAlgorithm>(CryptoAlgorithms.CreateHMACSHA1);
				}
				if (algorithmName == "HMACSHA256")
				{
					return new Func<KeyedHashAlgorithm>(CryptoAlgorithms.CreateHMACSHA256);
				}
				if (algorithmName == "HMACSHA384")
				{
					return new Func<KeyedHashAlgorithm>(CryptoAlgorithms.CreateHMACSHA384);
				}
				if (!(algorithmName == "HMACSHA512"))
				{
					return null;
				}
				return new Func<KeyedHashAlgorithm>(CryptoAlgorithms.CreateHMACSHA512);
			}, "Wrong_validation_enum_FX45");
		}

		// Token: 0x06004DC5 RID: 19909 RVA: 0x0010DDA0 File Offset: 0x0010BFA0
		private Func<TResult> GetGenericAlgorithmFactory<TResult>(string configAttributeName, string configAttributeValue, Func<string, Func<TResult>> switchStatement, string errorResourceString) where TResult : class, IDisposable
		{
			Func<TResult> func;
			if (configAttributeValue != null && configAttributeValue.StartsWith("alg:", StringComparison.Ordinal))
			{
				string algorithmName = configAttributeValue.Substring("alg:".Length);
				func = delegate()
				{
					TResult result;
					using (new ApplicationImpersonationContext())
					{
						result = (TResult)((object)CryptoConfig.CreateFromName(algorithmName));
					}
					return result;
				};
			}
			else
			{
				func = switchStatement(configAttributeValue);
			}
			Exception innerException = null;
			try
			{
				if (func != null)
				{
					TResult tresult = func();
					if (tresult != null)
					{
						tresult.Dispose();
						return func;
					}
				}
			}
			catch (Exception ex)
			{
				innerException = ex;
			}
			throw ConfigUtil.MakeConfigurationErrorsException(SR.GetString(errorResourceString), innerException, this._machineKeySection.ElementInformation.Properties[configAttributeName]);
		}

		// Token: 0x0400296D RID: 10605
		private Func<SymmetricAlgorithm> _encryptionAlgorithmFactory;

		// Token: 0x0400296E RID: 10606
		private readonly MachineKeySection _machineKeySection;

		// Token: 0x0400296F RID: 10607
		private Func<KeyedHashAlgorithm> _validationAlgorithmFactory;
	}
}
