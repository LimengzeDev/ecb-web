using System;
using System.Collections.Generic;
using System.Configuration;

namespace System.Data.SqlClient
{
	// Token: 0x0200023D RID: 573
	internal class SqlColumnEncryptionEnclaveProviderConfigurationManager
	{
		// Token: 0x06002349 RID: 9033 RVA: 0x000F4DB4 File Offset: 0x000F41B4
		public SqlColumnEncryptionEnclaveProviderConfigurationManager(SqlColumnEncryptionEnclaveProviderConfigurationSection configSection)
		{
			if (configSection != null && configSection.Providers != null && configSection.Providers.Count > 0)
			{
				foreach (object obj in configSection.Providers)
				{
					ProviderSettings providerSettings = (ProviderSettings)obj;
					string text = providerSettings.Name.ToLowerInvariant();
					SqlColumnEncryptionEnclaveProvider value;
					try
					{
						Type type = Type.GetType(providerSettings.Type, true);
						value = (SqlColumnEncryptionEnclaveProvider)Activator.CreateInstance(type);
					}
					catch (Exception innerException)
					{
						throw SQL.CannotCreateSqlColumnEncryptionEnclaveProvider(text, providerSettings.Type, innerException);
					}
					this._enclaveProviders[text] = value;
				}
			}
		}

		// Token: 0x0600234A RID: 9034 RVA: 0x000F4EA8 File Offset: 0x000F42A8
		public SqlColumnEncryptionEnclaveProvider GetSqlColumnEncryptionEnclaveProvider(string SqlColumnEncryptionEnclaveProviderName)
		{
			if (string.IsNullOrEmpty(SqlColumnEncryptionEnclaveProviderName))
			{
				throw SQL.SqlColumnEncryptionEnclaveProviderNameCannotBeEmpty();
			}
			SqlColumnEncryptionEnclaveProviderName = SqlColumnEncryptionEnclaveProviderName.ToLowerInvariant();
			SqlColumnEncryptionEnclaveProvider result = null;
			this._enclaveProviders.TryGetValue(SqlColumnEncryptionEnclaveProviderName, out result);
			return result;
		}

		// Token: 0x04001556 RID: 5462
		private readonly Dictionary<string, SqlColumnEncryptionEnclaveProvider> _enclaveProviders = new Dictionary<string, SqlColumnEncryptionEnclaveProvider>();
	}
}
