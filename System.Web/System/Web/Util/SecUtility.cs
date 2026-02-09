using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration.Provider;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Web.DataAccess;
using System.Web.Hosting;

namespace System.Web.Util
{
	// Token: 0x0200021D RID: 541
	internal static class SecUtility
	{
		// Token: 0x06001A05 RID: 6661 RVA: 0x00051490 File Offset: 0x0004F690
		internal static string GetDefaultAppName()
		{
			string result;
			try
			{
				string text = HostingEnvironment.ApplicationVirtualPath;
				if (string.IsNullOrEmpty(text))
				{
					text = Process.GetCurrentProcess().MainModule.ModuleName;
					int num = text.IndexOf('.');
					if (num != -1)
					{
						text = text.Remove(num);
					}
				}
				if (string.IsNullOrEmpty(text))
				{
					result = "/";
				}
				else
				{
					result = text;
				}
			}
			catch
			{
				result = "/";
			}
			return result;
		}

		// Token: 0x06001A06 RID: 6662 RVA: 0x00051500 File Offset: 0x0004F700
		internal static string GetConnectionString(NameValueCollection config)
		{
			string text = config["connectionString"];
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			string text2 = config["connectionStringName"];
			if (string.IsNullOrEmpty(text2))
			{
				throw new ProviderException(SR.GetString("Connection_name_not_specified"));
			}
			text = SqlConnectionHelper.GetConnectionString(text2, true, true);
			if (string.IsNullOrEmpty(text))
			{
				throw new ProviderException(SR.GetString("Connection_string_not_found", new object[]
				{
					text2
				}));
			}
			return text;
		}

		// Token: 0x06001A07 RID: 6663 RVA: 0x00051573 File Offset: 0x0004F773
		internal static bool ValidatePasswordParameter(ref string param, int maxSize)
		{
			return param != null && param.Length >= 1 && (maxSize <= 0 || param.Length <= maxSize);
		}

		// Token: 0x06001A08 RID: 6664 RVA: 0x00051598 File Offset: 0x0004F798
		internal static bool ValidateParameter(ref string param, bool checkForNull, bool checkIfEmpty, bool checkForCommas, int maxSize)
		{
			if (param == null)
			{
				return !checkForNull;
			}
			param = param.Trim();
			return (!checkIfEmpty || param.Length >= 1) && (maxSize <= 0 || param.Length <= maxSize) && (!checkForCommas || !param.Contains(","));
		}

		// Token: 0x06001A09 RID: 6665 RVA: 0x000515E8 File Offset: 0x0004F7E8
		internal static void CheckPasswordParameter(ref string param, int maxSize, string paramName)
		{
			if (param == null)
			{
				throw new ArgumentNullException(paramName);
			}
			if (param.Length < 1)
			{
				throw new ArgumentException(SR.GetString("Parameter_can_not_be_empty", new object[]
				{
					paramName
				}), paramName);
			}
			if (maxSize > 0 && param.Length > maxSize)
			{
				throw new ArgumentException(SR.GetString("Parameter_too_long", new object[]
				{
					paramName,
					maxSize.ToString(CultureInfo.InvariantCulture)
				}), paramName);
			}
		}

		// Token: 0x06001A0A RID: 6666 RVA: 0x00051660 File Offset: 0x0004F860
		internal static void CheckParameter(ref string param, bool checkForNull, bool checkIfEmpty, bool checkForCommas, int maxSize, string paramName)
		{
			if (param == null)
			{
				if (checkForNull)
				{
					throw new ArgumentNullException(paramName);
				}
				return;
			}
			else
			{
				param = param.Trim();
				if (checkIfEmpty && param.Length < 1)
				{
					throw new ArgumentException(SR.GetString("Parameter_can_not_be_empty", new object[]
					{
						paramName
					}), paramName);
				}
				if (maxSize > 0 && param.Length > maxSize)
				{
					throw new ArgumentException(SR.GetString("Parameter_too_long", new object[]
					{
						paramName,
						maxSize.ToString(CultureInfo.InvariantCulture)
					}), paramName);
				}
				if (checkForCommas && param.Contains(","))
				{
					throw new ArgumentException(SR.GetString("Parameter_can_not_contain_comma", new object[]
					{
						paramName
					}), paramName);
				}
				return;
			}
		}

		// Token: 0x06001A0B RID: 6667 RVA: 0x0005171C File Offset: 0x0004F91C
		internal static void CheckArrayParameter(ref string[] param, bool checkForNull, bool checkIfEmpty, bool checkForCommas, int maxSize, string paramName)
		{
			if (param == null)
			{
				throw new ArgumentNullException(paramName);
			}
			if (param.Length < 1)
			{
				throw new ArgumentException(SR.GetString("Parameter_array_empty", new object[]
				{
					paramName
				}), paramName);
			}
			Hashtable hashtable = new Hashtable(param.Length);
			for (int i = param.Length - 1; i >= 0; i--)
			{
				SecUtility.CheckParameter(ref param[i], checkForNull, checkIfEmpty, checkForCommas, maxSize, paramName + "[ " + i.ToString(CultureInfo.InvariantCulture) + " ]");
				if (hashtable.Contains(param[i]))
				{
					throw new ArgumentException(SR.GetString("Parameter_duplicate_array_element", new object[]
					{
						paramName
					}), paramName);
				}
				hashtable.Add(param[i], param[i]);
			}
		}

		// Token: 0x06001A0C RID: 6668 RVA: 0x000517DC File Offset: 0x0004F9DC
		internal static bool GetBooleanValue(NameValueCollection config, string valueName, bool defaultValue)
		{
			string text = config[valueName];
			if (text == null)
			{
				return defaultValue;
			}
			bool result;
			if (bool.TryParse(text, out result))
			{
				return result;
			}
			throw new ProviderException(SR.GetString("Value_must_be_boolean", new object[]
			{
				valueName
			}));
		}

		// Token: 0x06001A0D RID: 6669 RVA: 0x0005181C File Offset: 0x0004FA1C
		internal static int GetIntValue(NameValueCollection config, string valueName, int defaultValue, bool zeroAllowed, int maxValueAllowed)
		{
			string text = config[valueName];
			if (text == null)
			{
				return defaultValue;
			}
			int num;
			if (!int.TryParse(text, out num))
			{
				if (zeroAllowed)
				{
					throw new ProviderException(SR.GetString("Value_must_be_non_negative_integer", new object[]
					{
						valueName
					}));
				}
				throw new ProviderException(SR.GetString("Value_must_be_positive_integer", new object[]
				{
					valueName
				}));
			}
			else
			{
				if (zeroAllowed && num < 0)
				{
					throw new ProviderException(SR.GetString("Value_must_be_non_negative_integer", new object[]
					{
						valueName
					}));
				}
				if (!zeroAllowed && num <= 0)
				{
					throw new ProviderException(SR.GetString("Value_must_be_positive_integer", new object[]
					{
						valueName
					}));
				}
				if (maxValueAllowed > 0 && num > maxValueAllowed)
				{
					throw new ProviderException(SR.GetString("Value_too_big", new object[]
					{
						valueName,
						maxValueAllowed.ToString(CultureInfo.InvariantCulture)
					}));
				}
				return num;
			}
		}

		// Token: 0x06001A0E RID: 6670 RVA: 0x000518F0 File Offset: 0x0004FAF0
		internal static TimeUnit GetTimeoutUnit(NameValueCollection config, string valueName, TimeUnit defaultValue)
		{
			string text = config[valueName];
			TimeUnit result;
			if (text == null || !Enum.TryParse<TimeUnit>(text, out result))
			{
				return defaultValue;
			}
			return result;
		}

		// Token: 0x06001A0F RID: 6671 RVA: 0x00051918 File Offset: 0x0004FB18
		internal static int? GetNullableIntValue(NameValueCollection config, string valueName)
		{
			string text = config[valueName];
			int value;
			if (text == null || !int.TryParse(text, out value))
			{
				return null;
			}
			return new int?(value);
		}

		// Token: 0x06001A10 RID: 6672 RVA: 0x0005194C File Offset: 0x0004FB4C
		internal static void CheckSchemaVersion(ProviderBase provider, SqlConnection connection, string[] features, string version, ref int schemaVersionCheck)
		{
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			if (features == null)
			{
				throw new ArgumentNullException("features");
			}
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			if (schemaVersionCheck == -1)
			{
				throw new ProviderException(SR.GetString("Provider_Schema_Version_Not_Match", new object[]
				{
					provider.ToString(),
					version
				}));
			}
			if (schemaVersionCheck == 0)
			{
				lock (provider)
				{
					if (schemaVersionCheck == -1)
					{
						throw new ProviderException(SR.GetString("Provider_Schema_Version_Not_Match", new object[]
						{
							provider.ToString(),
							version
						}));
					}
					if (schemaVersionCheck == 0)
					{
						foreach (string value in features)
						{
							SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_CheckSchemaVersion", connection);
							sqlCommand.CommandType = CommandType.StoredProcedure;
							SqlParameter sqlParameter = new SqlParameter("@Feature", value);
							sqlCommand.Parameters.Add(sqlParameter);
							sqlParameter = new SqlParameter("@CompatibleSchemaVersion", version);
							sqlCommand.Parameters.Add(sqlParameter);
							sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
							sqlParameter.Direction = ParameterDirection.ReturnValue;
							sqlCommand.Parameters.Add(sqlParameter);
							sqlCommand.ExecuteNonQuery();
							int num = (sqlParameter.Value != null) ? ((int)sqlParameter.Value) : -1;
							if (num != 0)
							{
								schemaVersionCheck = -1;
								throw new ProviderException(SR.GetString("Provider_Schema_Version_Not_Match", new object[]
								{
									provider.ToString(),
									version
								}));
							}
						}
						schemaVersionCheck = 1;
					}
				}
			}
		}
	}
}
