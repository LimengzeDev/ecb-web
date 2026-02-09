using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Web.Configuration;

namespace System.Web.Security.Cryptography
{
	// Token: 0x0200060C RID: 1548
	internal sealed class MachineKeyMasterKeyProvider : IMasterKeyProvider
	{
		// Token: 0x06004DC6 RID: 19910 RVA: 0x0010DE54 File Offset: 0x0010C054
		internal MachineKeyMasterKeyProvider(MachineKeySection machineKeySection, string applicationId = null, string applicationName = null, CryptographicKey autogenKeys = null, KeyDerivationFunction keyDerivationFunction = null)
		{
			this._machineKeySection = machineKeySection;
			this._applicationId = applicationId;
			this._applicationName = applicationName;
			this._autogenKeys = autogenKeys;
			this._keyDerivationFunction = keyDerivationFunction;
		}

		// Token: 0x170016C5 RID: 5829
		// (get) Token: 0x06004DC7 RID: 19911 RVA: 0x0010DE81 File Offset: 0x0010C081
		internal string ApplicationName
		{
			get
			{
				if (this._applicationName == null)
				{
					this._applicationName = (HttpRuntime.AppDomainAppVirtualPath ?? Process.GetCurrentProcess().MainModule.ModuleName);
				}
				return this._applicationName;
			}
		}

		// Token: 0x170016C6 RID: 5830
		// (get) Token: 0x06004DC8 RID: 19912 RVA: 0x0010DEAF File Offset: 0x0010C0AF
		internal string ApplicationId
		{
			get
			{
				if (this._applicationId == null)
				{
					this._applicationId = HttpRuntime.AppDomainAppId;
				}
				return this._applicationId;
			}
		}

		// Token: 0x170016C7 RID: 5831
		// (get) Token: 0x06004DC9 RID: 19913 RVA: 0x0010DECA File Offset: 0x0010C0CA
		internal CryptographicKey AutogenKeys
		{
			get
			{
				if (this._autogenKeys == null)
				{
					this._autogenKeys = new CryptographicKey(HttpRuntime.s_autogenKeys);
				}
				return this._autogenKeys;
			}
		}

		// Token: 0x170016C8 RID: 5832
		// (get) Token: 0x06004DCA RID: 19914 RVA: 0x0010DEEA File Offset: 0x0010C0EA
		internal KeyDerivationFunction KeyDerivationFunction
		{
			get
			{
				if (this._keyDerivationFunction == null)
				{
					this._keyDerivationFunction = new KeyDerivationFunction(SP800_108.DeriveKey);
				}
				return this._keyDerivationFunction;
			}
		}

		// Token: 0x06004DCB RID: 19915 RVA: 0x0010DF0C File Offset: 0x0010C10C
		private static void AddSpecificPurposeString(IList<string> specificPurposes, string key, string value)
		{
			specificPurposes.Add(key + ": " + value);
		}

		// Token: 0x06004DCC RID: 19916 RVA: 0x0010DF20 File Offset: 0x0010C120
		private CryptographicKey GenerateCryptographicKey(string configAttributeName, string configAttributeValue, int autogenKeyOffset, int autogenKeyCount, string errorResourceString)
		{
			byte[] array = CryptoUtil.HexToBinary(configAttributeValue);
			if (array != null && array.Length != 0)
			{
				return new CryptographicKey(array);
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			if (configAttributeValue != null)
			{
				foreach (string a in configAttributeValue.Split(new char[]
				{
					','
				}))
				{
					if (!(a == "AutoGenerate"))
					{
						if (!(a == "IsolateApps"))
						{
							if (!(a == "IsolateByAppId"))
							{
								throw ConfigUtil.MakeConfigurationErrorsException(SR.GetString(errorResourceString), null, this._machineKeySection.ElementInformation.Properties[configAttributeName]);
							}
							flag3 = true;
						}
						else
						{
							flag2 = true;
						}
					}
					else
					{
						flag = true;
					}
				}
			}
			if (!flag)
			{
				throw ConfigUtil.MakeConfigurationErrorsException(SR.GetString(errorResourceString), null, this._machineKeySection.ElementInformation.Properties[configAttributeName]);
			}
			CryptographicKey keyDerivationKey = this.AutogenKeys.ExtractBits(autogenKeyOffset, autogenKeyCount);
			List<string> list = new List<string>();
			if (flag2)
			{
				MachineKeyMasterKeyProvider.AddSpecificPurposeString(list, "IsolateApps", this.ApplicationName);
			}
			if (flag3)
			{
				MachineKeyMasterKeyProvider.AddSpecificPurposeString(list, "IsolateByAppId", this.ApplicationId);
			}
			Purpose purpose = new Purpose("MachineKeyDerivation", list.ToArray());
			return this.KeyDerivationFunction(keyDerivationKey, purpose);
		}

		// Token: 0x06004DCD RID: 19917 RVA: 0x0010E061 File Offset: 0x0010C261
		public CryptographicKey GetEncryptionKey()
		{
			if (this._encryptionKey == null)
			{
				this._encryptionKey = this.GenerateCryptographicKey("decryptionKey", this._machineKeySection.DecryptionKey, 0, 256, "Invalid_decryption_key");
			}
			return this._encryptionKey;
		}

		// Token: 0x06004DCE RID: 19918 RVA: 0x0010E098 File Offset: 0x0010C298
		public CryptographicKey GetValidationKey()
		{
			if (this._validationKey == null)
			{
				this._validationKey = this.GenerateCryptographicKey("validationKey", this._machineKeySection.ValidationKey, 256, 256, "Invalid_validation_key");
			}
			return this._validationKey;
		}

		// Token: 0x04002970 RID: 10608
		private const int AUTOGEN_ENCRYPTION_OFFSET = 0;

		// Token: 0x04002971 RID: 10609
		private const int AUTOGEN_ENCRYPTION_KEYLENGTH = 256;

		// Token: 0x04002972 RID: 10610
		private const int AUTOGEN_VALIDATION_OFFSET = 256;

		// Token: 0x04002973 RID: 10611
		private const int AUTOGEN_VALIDATION_KEYLENGTH = 256;

		// Token: 0x04002974 RID: 10612
		private const string AUTOGEN_KEYDERIVATION_PRIMARYPURPOSE = "MachineKeyDerivation";

		// Token: 0x04002975 RID: 10613
		private const string AUTOGEN_KEYDERIVATION_ISOLATEAPPS_SPECIFICPURPOSE = "IsolateApps";

		// Token: 0x04002976 RID: 10614
		private const string AUTOGEN_KEYDERIVATION_ISOLATEBYAPPID_SPECIFICPURPOSE = "IsolateByAppId";

		// Token: 0x04002977 RID: 10615
		private string _applicationId;

		// Token: 0x04002978 RID: 10616
		private string _applicationName;

		// Token: 0x04002979 RID: 10617
		private CryptographicKey _autogenKeys;

		// Token: 0x0400297A RID: 10618
		private CryptographicKey _encryptionKey;

		// Token: 0x0400297B RID: 10619
		private KeyDerivationFunction _keyDerivationFunction;

		// Token: 0x0400297C RID: 10620
		private readonly MachineKeySection _machineKeySection;

		// Token: 0x0400297D RID: 10621
		private CryptographicKey _validationKey;
	}
}
