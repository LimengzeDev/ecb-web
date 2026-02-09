using System;
using System.Collections;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Security;
using System.Threading;

namespace log4net.Util
{
	// Token: 0x0200010B RID: 267
	public sealed class SystemInfo
	{
		// Token: 0x060007F4 RID: 2036 RVA: 0x0001F1A7 File Offset: 0x0001E1A7
		private SystemInfo()
		{
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0001F1B4 File Offset: 0x0001E1B4
		static SystemInfo()
		{
			string text = "(null)";
			string text2 = "NOT AVAILABLE";
			string appSetting = SystemInfo.GetAppSetting("log4net.NullText");
			if (appSetting != null && appSetting.Length > 0)
			{
				LogLog.Debug(SystemInfo.declaringType, "Initializing NullText value to [" + appSetting + "].");
				text = appSetting;
			}
			string appSetting2 = SystemInfo.GetAppSetting("log4net.NotAvailableText");
			if (appSetting2 != null && appSetting2.Length > 0)
			{
				LogLog.Debug(SystemInfo.declaringType, "Initializing NotAvailableText value to [" + appSetting2 + "].");
				text2 = appSetting2;
			}
			SystemInfo.s_notAvailableText = text2;
			SystemInfo.s_nullText = text;
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x0001F288 File Offset: 0x0001E288
		public static string NewLine
		{
			get
			{
				return Environment.NewLine;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x0001F2A0 File Offset: 0x0001E2A0
		public static string ApplicationBaseDirectory
		{
			get
			{
				return AppDomain.CurrentDomain.BaseDirectory;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x0001F2BC File Offset: 0x0001E2BC
		public static string ConfigurationFileLocation
		{
			get
			{
				return AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x0001F2E0 File Offset: 0x0001E2E0
		public static string EntryAssemblyLocation
		{
			get
			{
				return Assembly.GetEntryAssembly().Location;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x0001F2FC File Offset: 0x0001E2FC
		public static int CurrentThreadId
		{
			get
			{
				return Thread.CurrentThread.ManagedThreadId;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x0001F318 File Offset: 0x0001E318
		public static string HostName
		{
			get
			{
				if (SystemInfo.s_hostName == null)
				{
					try
					{
						SystemInfo.s_hostName = Dns.GetHostName();
					}
					catch (SocketException)
					{
						LogLog.Debug(SystemInfo.declaringType, "Socket exception occurred while getting the dns hostname. Error Ignored.");
					}
					catch (SecurityException)
					{
						LogLog.Debug(SystemInfo.declaringType, "Security exception occurred while getting the dns hostname. Error Ignored.");
					}
					catch (Exception exception)
					{
						LogLog.Debug(SystemInfo.declaringType, "Some other exception occurred while getting the dns hostname. Error Ignored.", exception);
					}
					if (SystemInfo.s_hostName == null || SystemInfo.s_hostName.Length == 0)
					{
						try
						{
							SystemInfo.s_hostName = Environment.MachineName;
						}
						catch (InvalidOperationException)
						{
						}
						catch (SecurityException)
						{
						}
					}
					if (SystemInfo.s_hostName == null || SystemInfo.s_hostName.Length == 0)
					{
						SystemInfo.s_hostName = SystemInfo.s_notAvailableText;
						LogLog.Debug(SystemInfo.declaringType, "Could not determine the hostname. Error Ignored. Empty host name will be used");
					}
				}
				return SystemInfo.s_hostName;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x0001F448 File Offset: 0x0001E448
		public static string ApplicationFriendlyName
		{
			get
			{
				if (SystemInfo.s_appFriendlyName == null)
				{
					try
					{
						SystemInfo.s_appFriendlyName = AppDomain.CurrentDomain.FriendlyName;
					}
					catch (SecurityException)
					{
						LogLog.Debug(SystemInfo.declaringType, "Security exception while trying to get current domain friendly name. Error Ignored.");
					}
					if (SystemInfo.s_appFriendlyName == null || SystemInfo.s_appFriendlyName.Length == 0)
					{
						try
						{
							string entryAssemblyLocation = SystemInfo.EntryAssemblyLocation;
							SystemInfo.s_appFriendlyName = Path.GetFileName(entryAssemblyLocation);
						}
						catch (SecurityException)
						{
						}
					}
					if (SystemInfo.s_appFriendlyName == null || SystemInfo.s_appFriendlyName.Length == 0)
					{
						SystemInfo.s_appFriendlyName = SystemInfo.s_notAvailableText;
					}
				}
				return SystemInfo.s_appFriendlyName;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x0001F520 File Offset: 0x0001E520
		public static DateTime ProcessStartTime
		{
			get
			{
				return SystemInfo.s_processStartTime;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060007FE RID: 2046 RVA: 0x0001F538 File Offset: 0x0001E538
		// (set) Token: 0x060007FF RID: 2047 RVA: 0x0001F54F File Offset: 0x0001E54F
		public static string NullText
		{
			get
			{
				return SystemInfo.s_nullText;
			}
			set
			{
				SystemInfo.s_nullText = value;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000800 RID: 2048 RVA: 0x0001F558 File Offset: 0x0001E558
		// (set) Token: 0x06000801 RID: 2049 RVA: 0x0001F56F File Offset: 0x0001E56F
		public static string NotAvailableText
		{
			get
			{
				return SystemInfo.s_notAvailableText;
			}
			set
			{
				SystemInfo.s_notAvailableText = value;
			}
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x0001F578 File Offset: 0x0001E578
		public static string AssemblyLocationInfo(Assembly myAssembly)
		{
			string result;
			if (myAssembly.GlobalAssemblyCache)
			{
				result = "Global Assembly Cache";
			}
			else
			{
				try
				{
					if (myAssembly.IsDynamic)
					{
						result = "Dynamic Assembly";
					}
					else
					{
						result = myAssembly.Location;
					}
				}
				catch (NotSupportedException)
				{
					result = "Dynamic Assembly";
				}
				catch (TargetInvocationException ex)
				{
					result = "Location Detect Failed (" + ex.Message + ")";
				}
				catch (ArgumentException ex2)
				{
					result = "Location Detect Failed (" + ex2.Message + ")";
				}
				catch (SecurityException)
				{
					result = "Location Permission Denied";
				}
			}
			return result;
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0001F63C File Offset: 0x0001E63C
		public static string AssemblyQualifiedName(Type type)
		{
			return type.FullName + ", " + type.Assembly.FullName;
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x0001F66C File Offset: 0x0001E66C
		public static string AssemblyShortName(Assembly myAssembly)
		{
			string text = myAssembly.FullName;
			int num = text.IndexOf(',');
			if (num > 0)
			{
				text = text.Substring(0, num);
			}
			return text.Trim();
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x0001F6AC File Offset: 0x0001E6AC
		public static string AssemblyFileName(Assembly myAssembly)
		{
			return Path.GetFileName(myAssembly.Location);
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x0001F6CC File Offset: 0x0001E6CC
		public static Type GetTypeFromString(Type relativeType, string typeName, bool throwOnError, bool ignoreCase)
		{
			return SystemInfo.GetTypeFromString(relativeType.Assembly, typeName, throwOnError, ignoreCase);
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0001F6EC File Offset: 0x0001E6EC
		public static Type GetTypeFromString(string typeName, bool throwOnError, bool ignoreCase)
		{
			return SystemInfo.GetTypeFromString(Assembly.GetCallingAssembly(), typeName, throwOnError, ignoreCase);
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x0001F70C File Offset: 0x0001E70C
		public static Type GetTypeFromString(Assembly relativeAssembly, string typeName, bool throwOnError, bool ignoreCase)
		{
			Type result;
			if (typeName.IndexOf(',') == -1)
			{
				Type type = relativeAssembly.GetType(typeName, false, ignoreCase);
				if (type != null)
				{
					result = type;
				}
				else
				{
					Assembly[] array = null;
					try
					{
						array = AppDomain.CurrentDomain.GetAssemblies();
					}
					catch (SecurityException)
					{
					}
					if (array != null)
					{
						foreach (Assembly assembly in array)
						{
							type = assembly.GetType(typeName, false, ignoreCase);
							if (type != null)
							{
								LogLog.Debug(SystemInfo.declaringType, string.Concat(new string[]
								{
									"Loaded type [",
									typeName,
									"] from assembly [",
									assembly.FullName,
									"] by searching loaded assemblies."
								}));
								return type;
							}
						}
					}
					if (throwOnError)
					{
						throw new TypeLoadException(string.Concat(new string[]
						{
							"Could not load type [",
							typeName,
							"]. Tried assembly [",
							relativeAssembly.FullName,
							"] and all loaded assemblies"
						}));
					}
					result = null;
				}
			}
			else
			{
				result = Type.GetType(typeName, throwOnError, ignoreCase);
			}
			return result;
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x0001F870 File Offset: 0x0001E870
		public static Guid NewGuid()
		{
			return Guid.NewGuid();
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x0001F888 File Offset: 0x0001E888
		public static ArgumentOutOfRangeException CreateArgumentOutOfRangeException(string parameterName, object actualValue, string message)
		{
			return new ArgumentOutOfRangeException(parameterName, actualValue, message);
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x0001F8A4 File Offset: 0x0001E8A4
		public static bool TryParse(string s, out int val)
		{
			val = 0;
			try
			{
				double value;
				if (double.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
				{
					val = Convert.ToInt32(value);
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x0001F8F8 File Offset: 0x0001E8F8
		public static bool TryParse(string s, out long val)
		{
			val = 0L;
			try
			{
				double value;
				if (double.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
				{
					val = Convert.ToInt64(value);
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0001F94C File Offset: 0x0001E94C
		public static bool TryParse(string s, out short val)
		{
			val = 0;
			try
			{
				double value;
				if (double.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
				{
					val = Convert.ToInt16(value);
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x0001F9A0 File Offset: 0x0001E9A0
		public static string GetAppSetting(string key)
		{
			try
			{
				return ConfigurationManager.AppSettings[key];
			}
			catch (Exception exception)
			{
				LogLog.Error(SystemInfo.declaringType, "Exception while reading ConfigurationSettings. Check your .config file is well formed XML.", exception);
			}
			return null;
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0001F9EC File Offset: 0x0001E9EC
		public static string ConvertToFullPath(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			string text = "";
			try
			{
				string applicationBaseDirectory = SystemInfo.ApplicationBaseDirectory;
				if (applicationBaseDirectory != null)
				{
					Uri uri = new Uri(applicationBaseDirectory);
					if (uri.IsFile)
					{
						text = uri.LocalPath;
					}
				}
			}
			catch
			{
			}
			string fullPath;
			if (text != null && text.Length > 0)
			{
				fullPath = Path.GetFullPath(Path.Combine(text, path));
			}
			else
			{
				fullPath = Path.GetFullPath(path);
			}
			return fullPath;
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0001FA98 File Offset: 0x0001EA98
		public static Hashtable CreateCaseInsensitiveHashtable()
		{
			return new Hashtable(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x040002E5 RID: 741
		private const string DEFAULT_NULL_TEXT = "(null)";

		// Token: 0x040002E6 RID: 742
		private const string DEFAULT_NOT_AVAILABLE_TEXT = "NOT AVAILABLE";

		// Token: 0x040002E7 RID: 743
		public static readonly Type[] EmptyTypes = new Type[0];

		// Token: 0x040002E8 RID: 744
		private static readonly Type declaringType = typeof(SystemInfo);

		// Token: 0x040002E9 RID: 745
		private static string s_hostName;

		// Token: 0x040002EA RID: 746
		private static string s_appFriendlyName;

		// Token: 0x040002EB RID: 747
		private static string s_nullText;

		// Token: 0x040002EC RID: 748
		private static string s_notAvailableText;

		// Token: 0x040002ED RID: 749
		private static DateTime s_processStartTime = DateTime.Now;
	}
}
