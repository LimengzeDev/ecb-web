using System;
using System.Data.SqlClient;
using System.Globalization;

namespace System.Data.Common
{
	// Token: 0x020002EA RID: 746
	internal static class DbConnectionStringBuilderUtil
	{
		// Token: 0x06002F44 RID: 12100 RVA: 0x0012BB08 File Offset: 0x0012AF08
		internal static bool ConvertToBoolean(object value)
		{
			string text = value as string;
			if (text == null)
			{
				bool result;
				try
				{
					result = ((IConvertible)value).ToBoolean(CultureInfo.InvariantCulture);
				}
				catch (InvalidCastException innerException)
				{
					throw ADP.ConvertFailed(value.GetType(), typeof(bool), innerException);
				}
				return result;
			}
			if (StringComparer.OrdinalIgnoreCase.Equals(text, "true") || StringComparer.OrdinalIgnoreCase.Equals(text, "yes"))
			{
				return true;
			}
			if (StringComparer.OrdinalIgnoreCase.Equals(text, "false") || StringComparer.OrdinalIgnoreCase.Equals(text, "no"))
			{
				return false;
			}
			string x = text.Trim();
			return StringComparer.OrdinalIgnoreCase.Equals(x, "true") || StringComparer.OrdinalIgnoreCase.Equals(x, "yes") || (!StringComparer.OrdinalIgnoreCase.Equals(x, "false") && !StringComparer.OrdinalIgnoreCase.Equals(x, "no") && bool.Parse(text));
		}

		// Token: 0x06002F45 RID: 12101 RVA: 0x0012BC14 File Offset: 0x0012B014
		internal static bool ConvertToIntegratedSecurity(object value)
		{
			string text = value as string;
			if (text == null)
			{
				bool result;
				try
				{
					result = ((IConvertible)value).ToBoolean(CultureInfo.InvariantCulture);
				}
				catch (InvalidCastException innerException)
				{
					throw ADP.ConvertFailed(value.GetType(), typeof(bool), innerException);
				}
				return result;
			}
			if (StringComparer.OrdinalIgnoreCase.Equals(text, "sspi") || StringComparer.OrdinalIgnoreCase.Equals(text, "true") || StringComparer.OrdinalIgnoreCase.Equals(text, "yes"))
			{
				return true;
			}
			if (StringComparer.OrdinalIgnoreCase.Equals(text, "false") || StringComparer.OrdinalIgnoreCase.Equals(text, "no"))
			{
				return false;
			}
			string x = text.Trim();
			return StringComparer.OrdinalIgnoreCase.Equals(x, "sspi") || StringComparer.OrdinalIgnoreCase.Equals(x, "true") || StringComparer.OrdinalIgnoreCase.Equals(x, "yes") || (!StringComparer.OrdinalIgnoreCase.Equals(x, "false") && !StringComparer.OrdinalIgnoreCase.Equals(x, "no") && bool.Parse(text));
		}

		// Token: 0x06002F46 RID: 12102 RVA: 0x0012BD44 File Offset: 0x0012B144
		internal static int ConvertToInt32(object value)
		{
			int result;
			try
			{
				result = ((IConvertible)value).ToInt32(CultureInfo.InvariantCulture);
			}
			catch (InvalidCastException innerException)
			{
				throw ADP.ConvertFailed(value.GetType(), typeof(int), innerException);
			}
			return result;
		}

		// Token: 0x06002F47 RID: 12103 RVA: 0x0012BD9C File Offset: 0x0012B19C
		internal static string ConvertToString(object value)
		{
			string result;
			try
			{
				result = ((IConvertible)value).ToString(CultureInfo.InvariantCulture);
			}
			catch (InvalidCastException innerException)
			{
				throw ADP.ConvertFailed(value.GetType(), typeof(string), innerException);
			}
			return result;
		}

		// Token: 0x06002F48 RID: 12104 RVA: 0x0012BDF4 File Offset: 0x0012B1F4
		internal static bool TryConvertToPoolBlockingPeriod(string value, out PoolBlockingPeriod result)
		{
			if (StringComparer.OrdinalIgnoreCase.Equals(value, "Auto"))
			{
				result = PoolBlockingPeriod.Auto;
				return true;
			}
			if (StringComparer.OrdinalIgnoreCase.Equals(value, "AlwaysBlock"))
			{
				result = PoolBlockingPeriod.AlwaysBlock;
				return true;
			}
			if (StringComparer.OrdinalIgnoreCase.Equals(value, "NeverBlock"))
			{
				result = PoolBlockingPeriod.NeverBlock;
				return true;
			}
			result = PoolBlockingPeriod.Auto;
			return false;
		}

		// Token: 0x06002F49 RID: 12105 RVA: 0x0012BE4C File Offset: 0x0012B24C
		internal static bool IsValidPoolBlockingPeriodValue(PoolBlockingPeriod value)
		{
			return value == PoolBlockingPeriod.Auto || value == PoolBlockingPeriod.AlwaysBlock || value == PoolBlockingPeriod.NeverBlock;
		}

		// Token: 0x06002F4A RID: 12106 RVA: 0x0012BE68 File Offset: 0x0012B268
		internal static string PoolBlockingPeriodToString(PoolBlockingPeriod value)
		{
			if (value == PoolBlockingPeriod.AlwaysBlock)
			{
				return "AlwaysBlock";
			}
			if (value == PoolBlockingPeriod.NeverBlock)
			{
				return "NeverBlock";
			}
			return "Auto";
		}

		// Token: 0x06002F4B RID: 12107 RVA: 0x0012BE90 File Offset: 0x0012B290
		internal static PoolBlockingPeriod ConvertToPoolBlockingPeriod(string keyword, object value)
		{
			string text = value as string;
			if (text != null)
			{
				PoolBlockingPeriod result;
				if (DbConnectionStringBuilderUtil.TryConvertToPoolBlockingPeriod(text, out result))
				{
					return result;
				}
				text = text.Trim();
				if (DbConnectionStringBuilderUtil.TryConvertToPoolBlockingPeriod(text, out result))
				{
					return result;
				}
				throw ADP.InvalidConnectionOptionValue(keyword);
			}
			else
			{
				PoolBlockingPeriod poolBlockingPeriod;
				if (value is PoolBlockingPeriod)
				{
					poolBlockingPeriod = (PoolBlockingPeriod)value;
				}
				else
				{
					if (value.GetType().IsEnum)
					{
						throw ADP.ConvertFailed(value.GetType(), typeof(PoolBlockingPeriod), null);
					}
					try
					{
						poolBlockingPeriod = (PoolBlockingPeriod)Enum.ToObject(typeof(PoolBlockingPeriod), value);
					}
					catch (ArgumentException innerException)
					{
						throw ADP.ConvertFailed(value.GetType(), typeof(PoolBlockingPeriod), innerException);
					}
				}
				if (DbConnectionStringBuilderUtil.IsValidPoolBlockingPeriodValue(poolBlockingPeriod))
				{
					return poolBlockingPeriod;
				}
				throw ADP.InvalidEnumerationValue(typeof(ApplicationIntent), (int)poolBlockingPeriod);
			}
		}

		// Token: 0x06002F4C RID: 12108 RVA: 0x0012BF6C File Offset: 0x0012B36C
		internal static bool TryConvertToApplicationIntent(string value, out ApplicationIntent result)
		{
			if (StringComparer.OrdinalIgnoreCase.Equals(value, "ReadOnly"))
			{
				result = ApplicationIntent.ReadOnly;
				return true;
			}
			if (StringComparer.OrdinalIgnoreCase.Equals(value, "ReadWrite"))
			{
				result = ApplicationIntent.ReadWrite;
				return true;
			}
			result = ApplicationIntent.ReadWrite;
			return false;
		}

		// Token: 0x06002F4D RID: 12109 RVA: 0x0012BFAC File Offset: 0x0012B3AC
		internal static bool IsValidApplicationIntentValue(ApplicationIntent value)
		{
			return value == ApplicationIntent.ReadOnly || value == ApplicationIntent.ReadWrite;
		}

		// Token: 0x06002F4E RID: 12110 RVA: 0x0012BFC4 File Offset: 0x0012B3C4
		internal static string ApplicationIntentToString(ApplicationIntent value)
		{
			if (value == ApplicationIntent.ReadOnly)
			{
				return "ReadOnly";
			}
			return "ReadWrite";
		}

		// Token: 0x06002F4F RID: 12111 RVA: 0x0012BFE0 File Offset: 0x0012B3E0
		internal static ApplicationIntent ConvertToApplicationIntent(string keyword, object value)
		{
			string text = value as string;
			if (text != null)
			{
				ApplicationIntent result;
				if (DbConnectionStringBuilderUtil.TryConvertToApplicationIntent(text, out result))
				{
					return result;
				}
				text = text.Trim();
				if (DbConnectionStringBuilderUtil.TryConvertToApplicationIntent(text, out result))
				{
					return result;
				}
				throw ADP.InvalidConnectionOptionValue(keyword);
			}
			else
			{
				ApplicationIntent applicationIntent;
				if (value is ApplicationIntent)
				{
					applicationIntent = (ApplicationIntent)value;
				}
				else
				{
					if (value.GetType().IsEnum)
					{
						throw ADP.ConvertFailed(value.GetType(), typeof(ApplicationIntent), null);
					}
					try
					{
						applicationIntent = (ApplicationIntent)Enum.ToObject(typeof(ApplicationIntent), value);
					}
					catch (ArgumentException innerException)
					{
						throw ADP.ConvertFailed(value.GetType(), typeof(ApplicationIntent), innerException);
					}
				}
				if (DbConnectionStringBuilderUtil.IsValidApplicationIntentValue(applicationIntent))
				{
					return applicationIntent;
				}
				throw ADP.InvalidEnumerationValue(typeof(ApplicationIntent), (int)applicationIntent);
			}
		}

		// Token: 0x06002F50 RID: 12112 RVA: 0x0012C0BC File Offset: 0x0012B4BC
		internal static bool TryConvertToAuthenticationType(string value, out SqlAuthenticationMethod result)
		{
			bool result2 = false;
			if (StringComparer.InvariantCultureIgnoreCase.Equals(value, "Sql Password"))
			{
				result = SqlAuthenticationMethod.SqlPassword;
				result2 = true;
			}
			else if (StringComparer.InvariantCultureIgnoreCase.Equals(value, "Active Directory Password"))
			{
				result = SqlAuthenticationMethod.ActiveDirectoryPassword;
				result2 = true;
			}
			else if (StringComparer.InvariantCultureIgnoreCase.Equals(value, "Active Directory Integrated"))
			{
				result = SqlAuthenticationMethod.ActiveDirectoryIntegrated;
				result2 = true;
			}
			else if (StringComparer.InvariantCultureIgnoreCase.Equals(value, "Active Directory Interactive"))
			{
				result = SqlAuthenticationMethod.ActiveDirectoryInteractive;
				result2 = true;
			}
			else
			{
				result = DbConnectionStringDefaults.Authentication;
			}
			return result2;
		}

		// Token: 0x06002F51 RID: 12113 RVA: 0x0012C138 File Offset: 0x0012B538
		internal static bool TryConvertToColumnEncryptionSetting(string value, out SqlConnectionColumnEncryptionSetting result)
		{
			bool result2 = false;
			if (StringComparer.InvariantCultureIgnoreCase.Equals(value, "Enabled"))
			{
				result = SqlConnectionColumnEncryptionSetting.Enabled;
				result2 = true;
			}
			else if (StringComparer.InvariantCultureIgnoreCase.Equals(value, "Disabled"))
			{
				result = SqlConnectionColumnEncryptionSetting.Disabled;
				result2 = true;
			}
			else
			{
				result = DbConnectionStringDefaults.ColumnEncryptionSetting;
			}
			return result2;
		}

		// Token: 0x06002F52 RID: 12114 RVA: 0x0012C184 File Offset: 0x0012B584
		internal static bool IsValidColumnEncryptionSetting(SqlConnectionColumnEncryptionSetting value)
		{
			return value == SqlConnectionColumnEncryptionSetting.Enabled || value == SqlConnectionColumnEncryptionSetting.Disabled;
		}

		// Token: 0x06002F53 RID: 12115 RVA: 0x0012C19C File Offset: 0x0012B59C
		internal static string ColumnEncryptionSettingToString(SqlConnectionColumnEncryptionSetting value)
		{
			if (value == SqlConnectionColumnEncryptionSetting.Disabled)
			{
				return "Disabled";
			}
			if (value == SqlConnectionColumnEncryptionSetting.Enabled)
			{
				return "Enabled";
			}
			return null;
		}

		// Token: 0x06002F54 RID: 12116 RVA: 0x0012C1C0 File Offset: 0x0012B5C0
		internal static bool IsValidAuthenticationTypeValue(SqlAuthenticationMethod value)
		{
			return value == SqlAuthenticationMethod.SqlPassword || value == SqlAuthenticationMethod.ActiveDirectoryPassword || value == SqlAuthenticationMethod.ActiveDirectoryIntegrated || value == SqlAuthenticationMethod.ActiveDirectoryInteractive || value == SqlAuthenticationMethod.NotSpecified;
		}

		// Token: 0x06002F55 RID: 12117 RVA: 0x0012C1E4 File Offset: 0x0012B5E4
		internal static string AuthenticationTypeToString(SqlAuthenticationMethod value)
		{
			switch (value)
			{
			case SqlAuthenticationMethod.SqlPassword:
				return "Sql Password";
			case SqlAuthenticationMethod.ActiveDirectoryPassword:
				return "Active Directory Password";
			case SqlAuthenticationMethod.ActiveDirectoryIntegrated:
				return "Active Directory Integrated";
			case SqlAuthenticationMethod.ActiveDirectoryInteractive:
				return "Active Directory Interactive";
			default:
				return null;
			}
		}

		// Token: 0x06002F56 RID: 12118 RVA: 0x0012C224 File Offset: 0x0012B624
		internal static SqlAuthenticationMethod ConvertToAuthenticationType(string keyword, object value)
		{
			if (value == null)
			{
				return DbConnectionStringDefaults.Authentication;
			}
			string text = value as string;
			if (text != null)
			{
				SqlAuthenticationMethod result;
				if (DbConnectionStringBuilderUtil.TryConvertToAuthenticationType(text, out result))
				{
					return result;
				}
				text = text.Trim();
				if (DbConnectionStringBuilderUtil.TryConvertToAuthenticationType(text, out result))
				{
					return result;
				}
				throw ADP.InvalidConnectionOptionValue(keyword);
			}
			else
			{
				SqlAuthenticationMethod sqlAuthenticationMethod;
				if (value is SqlAuthenticationMethod)
				{
					sqlAuthenticationMethod = (SqlAuthenticationMethod)value;
				}
				else
				{
					if (value.GetType().IsEnum)
					{
						throw ADP.ConvertFailed(value.GetType(), typeof(SqlAuthenticationMethod), null);
					}
					try
					{
						sqlAuthenticationMethod = (SqlAuthenticationMethod)Enum.ToObject(typeof(SqlAuthenticationMethod), value);
					}
					catch (ArgumentException innerException)
					{
						throw ADP.ConvertFailed(value.GetType(), typeof(SqlAuthenticationMethod), innerException);
					}
				}
				if (DbConnectionStringBuilderUtil.IsValidAuthenticationTypeValue(sqlAuthenticationMethod))
				{
					return sqlAuthenticationMethod;
				}
				throw ADP.InvalidEnumerationValue(typeof(SqlAuthenticationMethod), (int)sqlAuthenticationMethod);
			}
		}

		// Token: 0x06002F57 RID: 12119 RVA: 0x0012C308 File Offset: 0x0012B708
		internal static SqlConnectionColumnEncryptionSetting ConvertToColumnEncryptionSetting(string keyword, object value)
		{
			if (value == null)
			{
				return DbConnectionStringDefaults.ColumnEncryptionSetting;
			}
			string text = value as string;
			if (text != null)
			{
				SqlConnectionColumnEncryptionSetting result;
				if (DbConnectionStringBuilderUtil.TryConvertToColumnEncryptionSetting(text, out result))
				{
					return result;
				}
				text = text.Trim();
				if (DbConnectionStringBuilderUtil.TryConvertToColumnEncryptionSetting(text, out result))
				{
					return result;
				}
				throw ADP.InvalidConnectionOptionValue(keyword);
			}
			else
			{
				SqlConnectionColumnEncryptionSetting sqlConnectionColumnEncryptionSetting;
				if (value is SqlConnectionColumnEncryptionSetting)
				{
					sqlConnectionColumnEncryptionSetting = (SqlConnectionColumnEncryptionSetting)value;
				}
				else
				{
					if (value.GetType().IsEnum)
					{
						throw ADP.ConvertFailed(value.GetType(), typeof(SqlConnectionColumnEncryptionSetting), null);
					}
					try
					{
						sqlConnectionColumnEncryptionSetting = (SqlConnectionColumnEncryptionSetting)Enum.ToObject(typeof(SqlConnectionColumnEncryptionSetting), value);
					}
					catch (ArgumentException innerException)
					{
						throw ADP.ConvertFailed(value.GetType(), typeof(SqlConnectionColumnEncryptionSetting), innerException);
					}
				}
				if (DbConnectionStringBuilderUtil.IsValidColumnEncryptionSetting(sqlConnectionColumnEncryptionSetting))
				{
					return sqlConnectionColumnEncryptionSetting;
				}
				throw ADP.InvalidEnumerationValue(typeof(SqlConnectionColumnEncryptionSetting), (int)sqlConnectionColumnEncryptionSetting);
			}
		}

		// Token: 0x04001CDC RID: 7388
		private const string PoolBlockingPeriodAutoString = "Auto";

		// Token: 0x04001CDD RID: 7389
		private const string PoolBlockingPeriodAlwaysBlockString = "AlwaysBlock";

		// Token: 0x04001CDE RID: 7390
		private const string PoolBlockingPeriodNeverBlockString = "NeverBlock";

		// Token: 0x04001CDF RID: 7391
		private const string ApplicationIntentReadWriteString = "ReadWrite";

		// Token: 0x04001CE0 RID: 7392
		private const string ApplicationIntentReadOnlyString = "ReadOnly";

		// Token: 0x04001CE1 RID: 7393
		private const string SqlPasswordString = "Sql Password";

		// Token: 0x04001CE2 RID: 7394
		private const string ActiveDirectoryPasswordString = "Active Directory Password";

		// Token: 0x04001CE3 RID: 7395
		private const string ActiveDirectoryIntegratedString = "Active Directory Integrated";

		// Token: 0x04001CE4 RID: 7396
		private const string ActiveDirectoryInteractiveString = "Active Directory Interactive";

		// Token: 0x04001CE5 RID: 7397
		private const string ColumnEncryptionSettingEnabledString = "Enabled";

		// Token: 0x04001CE6 RID: 7398
		private const string ColumnEncryptionSettingDisabledString = "Disabled";
	}
}
