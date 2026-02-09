using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading;

namespace System.Net
{
	// Token: 0x02000052 RID: 82
	internal class Logging
	{
		// Token: 0x0600043A RID: 1082 RVA: 0x00010C3E File Offset: 0x0000EE3E
		private Logging()
		{
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00010C48 File Offset: 0x0000EE48
		private static object InternalSyncObject
		{
			get
			{
				if (Logging.s_InternalSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref Logging.s_InternalSyncObject, value, null);
				}
				return Logging.s_InternalSyncObject;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00010C74 File Offset: 0x0000EE74
		internal static bool On
		{
			get
			{
				if (!Logging.s_LoggingInitialized)
				{
					Logging.InitializeLogging();
				}
				return Logging.s_LoggingEnabled;
			}
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00010C8B File Offset: 0x0000EE8B
		internal static bool IsVerbose(TraceSource traceSource)
		{
			return Logging.ValidateSettings(traceSource, TraceEventType.Verbose);
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x00010C95 File Offset: 0x0000EE95
		internal static TraceSource Web
		{
			get
			{
				if (!Logging.s_LoggingInitialized)
				{
					Logging.InitializeLogging();
				}
				if (!Logging.s_LoggingEnabled)
				{
					return null;
				}
				return Logging.s_WebTraceSource;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x00010CB5 File Offset: 0x0000EEB5
		internal static TraceSource Http
		{
			get
			{
				if (!Logging.s_LoggingInitialized)
				{
					Logging.InitializeLogging();
				}
				if (!Logging.s_LoggingEnabled)
				{
					return null;
				}
				return Logging.s_TraceSourceHttpName;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00010CD5 File Offset: 0x0000EED5
		internal static TraceSource HttpListener
		{
			get
			{
				if (!Logging.s_LoggingInitialized)
				{
					Logging.InitializeLogging();
				}
				if (!Logging.s_LoggingEnabled)
				{
					return null;
				}
				return Logging.s_HttpListenerTraceSource;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x00010CF5 File Offset: 0x0000EEF5
		internal static TraceSource Sockets
		{
			get
			{
				if (!Logging.s_LoggingInitialized)
				{
					Logging.InitializeLogging();
				}
				if (!Logging.s_LoggingEnabled)
				{
					return null;
				}
				return Logging.s_SocketsTraceSource;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x00010D15 File Offset: 0x0000EF15
		internal static TraceSource RequestCache
		{
			get
			{
				if (!Logging.s_LoggingInitialized)
				{
					Logging.InitializeLogging();
				}
				if (!Logging.s_LoggingEnabled)
				{
					return null;
				}
				return Logging.s_CacheTraceSource;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x00010D35 File Offset: 0x0000EF35
		internal static TraceSource WebSockets
		{
			get
			{
				if (!Logging.s_LoggingInitialized)
				{
					Logging.InitializeLogging();
				}
				if (!Logging.s_LoggingEnabled)
				{
					return null;
				}
				return Logging.s_WebSocketsTraceSource;
			}
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00010D58 File Offset: 0x0000EF58
		private static bool GetUseProtocolTextSetting(TraceSource traceSource)
		{
			bool result = false;
			if (traceSource.Attributes["tracemode"] == "protocolonly")
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00010D88 File Offset: 0x0000EF88
		private static int GetMaxDumpSizeSetting(TraceSource traceSource)
		{
			int result = 1024;
			if (traceSource.Attributes.ContainsKey("maxdatasize"))
			{
				try
				{
					result = int.Parse(traceSource.Attributes["maxdatasize"], NumberFormatInfo.InvariantInfo);
				}
				catch (Exception ex)
				{
					if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
					{
						throw;
					}
					traceSource.Attributes["maxdatasize"] = result.ToString(NumberFormatInfo.InvariantInfo);
				}
			}
			return result;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00010E14 File Offset: 0x0000F014
		[SecuritySafeCritical]
		private static void InitializeLogging()
		{
			lock (Logging.InternalSyncObject)
			{
				if (!Logging.s_LoggingInitialized)
				{
					bool flag2 = false;
					if (typeof(Logging).Assembly.IsFullyTrusted)
					{
						Logging.s_WebTraceSource = new Logging.NclTraceSource("System.Net");
						Logging.s_HttpListenerTraceSource = new Logging.NclTraceSource("System.Net.HttpListener");
						Logging.s_SocketsTraceSource = new Logging.NclTraceSource("System.Net.Sockets");
						Logging.s_WebSocketsTraceSource = new Logging.NclTraceSource("System.Net.WebSockets");
						Logging.s_CacheTraceSource = new Logging.NclTraceSource("System.Net.Cache");
						Logging.s_TraceSourceHttpName = new Logging.NclTraceSource("System.Net.Http");
						try
						{
							flag2 = (Logging.s_WebTraceSource.Switch.ShouldTrace(TraceEventType.Critical) || Logging.s_HttpListenerTraceSource.Switch.ShouldTrace(TraceEventType.Critical) || Logging.s_SocketsTraceSource.Switch.ShouldTrace(TraceEventType.Critical) || Logging.s_WebSocketsTraceSource.Switch.ShouldTrace(TraceEventType.Critical) || Logging.s_CacheTraceSource.Switch.ShouldTrace(TraceEventType.Critical) || Logging.s_TraceSourceHttpName.Switch.ShouldTrace(TraceEventType.Critical));
						}
						catch (SecurityException)
						{
							Logging.Close();
							flag2 = false;
						}
					}
					if (flag2)
					{
						AppDomain currentDomain = AppDomain.CurrentDomain;
						currentDomain.UnhandledException += Logging.UnhandledExceptionHandler;
						currentDomain.DomainUnload += Logging.AppDomainUnloadEvent;
						currentDomain.ProcessExit += Logging.ProcessExitEvent;
					}
					Logging.s_LoggingEnabled = flag2;
					Logging.s_LoggingInitialized = true;
				}
			}
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00010FBC File Offset: 0x0000F1BC
		[SecurityCritical]
		private static void Close()
		{
			if (Logging.s_WebTraceSource != null)
			{
				Logging.s_WebTraceSource.Close();
			}
			if (Logging.s_HttpListenerTraceSource != null)
			{
				Logging.s_HttpListenerTraceSource.Close();
			}
			if (Logging.s_SocketsTraceSource != null)
			{
				Logging.s_SocketsTraceSource.Close();
			}
			if (Logging.s_WebSocketsTraceSource != null)
			{
				Logging.s_WebSocketsTraceSource.Close();
			}
			if (Logging.s_CacheTraceSource != null)
			{
				Logging.s_CacheTraceSource.Close();
			}
			if (Logging.s_TraceSourceHttpName != null)
			{
				Logging.s_TraceSourceHttpName.Close();
			}
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x00011030 File Offset: 0x0000F230
		private static void UnhandledExceptionHandler(object sender, UnhandledExceptionEventArgs args)
		{
			Exception e = (Exception)args.ExceptionObject;
			Logging.Exception(Logging.Web, sender, "UnhandledExceptionHandler", e);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0001105A File Offset: 0x0000F25A
		[SecurityCritical]
		private static void ProcessExitEvent(object sender, EventArgs e)
		{
			Logging.Close();
			Logging.s_AppDomainShutdown = true;
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00011069 File Offset: 0x0000F269
		[SecurityCritical]
		private static void AppDomainUnloadEvent(object sender, EventArgs e)
		{
			Logging.Close();
			Logging.s_AppDomainShutdown = true;
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00011078 File Offset: 0x0000F278
		private static bool ValidateSettings(TraceSource traceSource, TraceEventType traceLevel)
		{
			if (!Logging.s_LoggingEnabled)
			{
				return false;
			}
			if (!Logging.s_LoggingInitialized)
			{
				Logging.InitializeLogging();
			}
			return traceSource != null && traceSource.Switch.ShouldTrace(traceLevel) && !Logging.s_AppDomainShutdown;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x000110B2 File Offset: 0x0000F2B2
		private static string GetObjectName(object obj)
		{
			if (obj is Uri || obj is IPAddress || obj is IPEndPoint)
			{
				return obj.ToString();
			}
			return obj.GetType().Name;
		}

		// Token: 0x0600044D RID: 1101
		[DllImport("kernel32.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true, SetLastError = true)]
		internal static extern uint GetCurrentThreadId();

		// Token: 0x0600044E RID: 1102 RVA: 0x000110E0 File Offset: 0x0000F2E0
		[SecurityCritical]
		internal static uint GetThreadId()
		{
			uint num = Logging.GetCurrentThreadId();
			if (num == 0U)
			{
				num = (uint)Thread.CurrentThread.GetHashCode();
			}
			return num;
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00011104 File Offset: 0x0000F304
		[SecuritySafeCritical]
		internal static void PrintLine(TraceSource traceSource, TraceEventType eventType, int id, string msg)
		{
			string str = "[" + Logging.GetThreadId().ToString("d4", CultureInfo.InvariantCulture) + "] ";
			traceSource.TraceEvent(eventType, id, str + msg);
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00011148 File Offset: 0x0000F348
		internal static void Associate(TraceSource traceSource, object objA, object objB)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Information))
			{
				return;
			}
			string str = Logging.GetObjectName(objA) + "#" + ValidationHelper.HashString(objA);
			string str2 = Logging.GetObjectName(objB) + "#" + ValidationHelper.HashString(objB);
			Logging.PrintLine(traceSource, TraceEventType.Information, 0, "Associating " + str + " with " + str2);
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x000111A6 File Offset: 0x0000F3A6
		internal static void Enter(TraceSource traceSource, object obj, string method, string param)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Information))
			{
				return;
			}
			Logging.Enter(traceSource, Logging.GetObjectName(obj) + "#" + ValidationHelper.HashString(obj), method, param);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x000111D0 File Offset: 0x0000F3D0
		internal static void Enter(TraceSource traceSource, object obj, string method, object paramObject)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Information))
			{
				return;
			}
			Logging.Enter(traceSource, Logging.GetObjectName(obj) + "#" + ValidationHelper.HashString(obj), method, paramObject);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x000111FC File Offset: 0x0000F3FC
		internal static void Enter(TraceSource traceSource, string obj, string method, string param)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Information))
			{
				return;
			}
			Logging.Enter(traceSource, string.Concat(new string[]
			{
				obj,
				"::",
				method,
				"(",
				param,
				")"
			}));
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0001124C File Offset: 0x0000F44C
		internal static void Enter(TraceSource traceSource, string obj, string method, object paramObject)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Information))
			{
				return;
			}
			string text = "";
			if (paramObject != null)
			{
				text = Logging.GetObjectName(paramObject) + "#" + ValidationHelper.HashString(paramObject);
			}
			Logging.Enter(traceSource, string.Concat(new string[]
			{
				obj,
				"::",
				method,
				"(",
				text,
				")"
			}));
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x000112BA File Offset: 0x0000F4BA
		internal static void Enter(TraceSource traceSource, string method, string parameters)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Information))
			{
				return;
			}
			Logging.Enter(traceSource, method + "(" + parameters + ")");
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x000112DD File Offset: 0x0000F4DD
		internal static void Enter(TraceSource traceSource, string msg)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Information))
			{
				return;
			}
			Logging.PrintLine(traceSource, TraceEventType.Verbose, 0, msg);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x000112F4 File Offset: 0x0000F4F4
		internal static void Exit(TraceSource traceSource, object obj, string method, object retObject)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Information))
			{
				return;
			}
			string retValue = "";
			if (retObject != null)
			{
				retValue = Logging.GetObjectName(retObject) + "#" + ValidationHelper.HashString(retObject);
			}
			Logging.Exit(traceSource, obj, method, retValue);
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00011334 File Offset: 0x0000F534
		internal static void Exit(TraceSource traceSource, string obj, string method, object retObject)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Information))
			{
				return;
			}
			string retValue = "";
			if (retObject != null)
			{
				retValue = Logging.GetObjectName(retObject) + "#" + ValidationHelper.HashString(retObject);
			}
			Logging.Exit(traceSource, obj, method, retValue);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00011374 File Offset: 0x0000F574
		internal static void Exit(TraceSource traceSource, object obj, string method, string retValue)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Information))
			{
				return;
			}
			Logging.Exit(traceSource, Logging.GetObjectName(obj) + "#" + ValidationHelper.HashString(obj), method, retValue);
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x000113A0 File Offset: 0x0000F5A0
		internal static void Exit(TraceSource traceSource, string obj, string method, string retValue)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Information))
			{
				return;
			}
			if (!ValidationHelper.IsBlankString(retValue))
			{
				retValue = "\t-> " + retValue;
			}
			Logging.Exit(traceSource, string.Concat(new string[]
			{
				obj,
				"::",
				method,
				"() ",
				retValue
			}));
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x000113FB File Offset: 0x0000F5FB
		internal static void Exit(TraceSource traceSource, string method, string parameters)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Information))
			{
				return;
			}
			Logging.Exit(traceSource, method + "() " + parameters);
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00011419 File Offset: 0x0000F619
		internal static void Exit(TraceSource traceSource, string msg)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Information))
			{
				return;
			}
			Logging.PrintLine(traceSource, TraceEventType.Verbose, 0, "Exiting " + msg);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00011444 File Offset: 0x0000F644
		internal static void Exception(TraceSource traceSource, object obj, string method, Exception e)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Error))
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder(e.Message);
			if (e is AggregateException)
			{
				AggregateException ex = e as AggregateException;
				ReadOnlyCollection<Exception> innerExceptions = ex.Flatten().InnerExceptions;
				if (innerExceptions.Count > 0)
				{
					string text = string.Join(", ", from innerException in innerExceptions
					select innerException.Message);
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " InnerExceptions: {0}", new object[]
					{
						text
					});
				}
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, SysSR.net_log_exception, new object[]
			{
				Logging.GetObjectLogHash(obj),
				method,
				stringBuilder.ToString()
			});
			if (!ValidationHelper.IsBlankString(e.StackTrace))
			{
				text2 = text2 + "\r\n" + e.StackTrace;
			}
			Logging.PrintLine(traceSource, TraceEventType.Error, 0, text2);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00011538 File Offset: 0x0000F738
		internal static void PrintInfo(TraceSource traceSource, string msg)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Information))
			{
				return;
			}
			Logging.PrintLine(traceSource, TraceEventType.Information, 0, msg);
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00011550 File Offset: 0x0000F750
		internal static void PrintInfo(TraceSource traceSource, object obj, string msg)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Information))
			{
				return;
			}
			Logging.PrintLine(traceSource, TraceEventType.Information, 0, string.Concat(new string[]
			{
				Logging.GetObjectName(obj),
				"#",
				ValidationHelper.HashString(obj),
				" - ",
				msg
			}));
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x000115A4 File Offset: 0x0000F7A4
		internal static void PrintInfo(TraceSource traceSource, object obj, string method, string param)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Information))
			{
				return;
			}
			Logging.PrintLine(traceSource, TraceEventType.Information, 0, string.Concat(new string[]
			{
				Logging.GetObjectName(obj),
				"#",
				ValidationHelper.HashString(obj),
				"::",
				method,
				"(",
				param,
				")"
			}));
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0001160A File Offset: 0x0000F80A
		internal static void PrintWarning(TraceSource traceSource, string msg)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Warning))
			{
				return;
			}
			Logging.PrintLine(traceSource, TraceEventType.Warning, 0, msg);
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00011620 File Offset: 0x0000F820
		internal static void PrintWarning(TraceSource traceSource, object obj, string method, string msg)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Warning))
			{
				return;
			}
			Logging.PrintLine(traceSource, TraceEventType.Warning, 0, string.Concat(new string[]
			{
				Logging.GetObjectName(obj),
				"#",
				ValidationHelper.HashString(obj),
				"::",
				method,
				"() - ",
				msg
			}));
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0001167E File Offset: 0x0000F87E
		internal static void PrintError(TraceSource traceSource, string msg)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Error))
			{
				return;
			}
			Logging.PrintLine(traceSource, TraceEventType.Error, 0, msg);
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00011694 File Offset: 0x0000F894
		internal static void PrintError(TraceSource traceSource, object obj, string method, string msg)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Error))
			{
				return;
			}
			Logging.PrintLine(traceSource, TraceEventType.Error, 0, string.Concat(new string[]
			{
				Logging.GetObjectName(obj),
				"#",
				ValidationHelper.HashString(obj),
				"::",
				method,
				"() - ",
				msg
			}));
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x000116F2 File Offset: 0x0000F8F2
		internal static string GetObjectLogHash(object obj)
		{
			return Logging.GetObjectName(obj) + "#" + ValidationHelper.HashString(obj);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0001170C File Offset: 0x0000F90C
		internal static void Dump(TraceSource traceSource, object obj, string method, byte[] buffer, int offset, int length)
		{
			if (!Logging.ValidateSettings(traceSource, TraceEventType.Verbose))
			{
				return;
			}
			if (buffer == null)
			{
				Logging.PrintLine(traceSource, TraceEventType.Verbose, 0, "(null)");
				return;
			}
			if (offset > buffer.Length)
			{
				Logging.PrintLine(traceSource, TraceEventType.Verbose, 0, "(offset out of range)");
				return;
			}
			Logging.PrintLine(traceSource, TraceEventType.Verbose, 0, string.Concat(new string[]
			{
				"Data from ",
				Logging.GetObjectName(obj),
				"#",
				ValidationHelper.HashString(obj),
				"::",
				method
			}));
			int maxDumpSizeSetting = Logging.GetMaxDumpSizeSetting(traceSource);
			if (length > maxDumpSizeSetting)
			{
				Logging.PrintLine(traceSource, TraceEventType.Verbose, 0, string.Concat(new string[]
				{
					"(printing ",
					maxDumpSizeSetting.ToString(NumberFormatInfo.InvariantInfo),
					" out of ",
					length.ToString(NumberFormatInfo.InvariantInfo),
					")"
				}));
				length = maxDumpSizeSetting;
			}
			if (length < 0 || length > buffer.Length - offset)
			{
				length = buffer.Length - offset;
			}
			if (Logging.GetUseProtocolTextSetting(traceSource))
			{
				string msg = "<<" + Logging.headerEncoding.GetString(buffer, offset, length) + ">>";
				Logging.PrintLine(traceSource, TraceEventType.Verbose, 0, msg);
				return;
			}
			do
			{
				int num = Math.Min(length, 16);
				string text = string.Format(CultureInfo.CurrentCulture, "{0:X8} : ", new object[]
				{
					offset
				});
				for (int i = 0; i < num; i++)
				{
					text = text + string.Format(CultureInfo.CurrentCulture, "{0:X2}", new object[]
					{
						buffer[offset + i]
					}) + ((i == 7) ? '-' : ' ');
				}
				for (int j = num; j < 16; j++)
				{
					text += "   ";
				}
				text += ": ";
				for (int k = 0; k < num; k++)
				{
					text += (char)((buffer[offset + k] < 32 || buffer[offset + k] > 126) ? 46 : buffer[offset + k]);
				}
				Logging.PrintLine(traceSource, TraceEventType.Verbose, 0, text);
				offset += num;
				length -= num;
			}
			while (length > 0);
		}

		// Token: 0x0400018C RID: 396
		private const int DefaultMaxDumpSize = 1024;

		// Token: 0x0400018D RID: 397
		private const bool DefaultUseProtocolTextOnly = false;

		// Token: 0x0400018E RID: 398
		private const string AttributeNameMaxSize = "maxdatasize";

		// Token: 0x0400018F RID: 399
		private const string AttributeNameTraceMode = "tracemode";

		// Token: 0x04000190 RID: 400
		private const string AttributeValueProtocolOnly = "protocolonly";

		// Token: 0x04000191 RID: 401
		private const string TraceSourceWebName = "System.Net";

		// Token: 0x04000192 RID: 402
		private const string TraceSourceHttpListenerName = "System.Net.HttpListener";

		// Token: 0x04000193 RID: 403
		private const string TraceSourceSocketsName = "System.Net.Sockets";

		// Token: 0x04000194 RID: 404
		private const string TraceSourceWebSocketsName = "System.Net.WebSockets";

		// Token: 0x04000195 RID: 405
		private const string TraceSourceCacheName = "System.Net.Cache";

		// Token: 0x04000196 RID: 406
		private const string TraceSourceHttpName = "System.Net.Http";

		// Token: 0x04000197 RID: 407
		private static volatile bool s_LoggingEnabled = true;

		// Token: 0x04000198 RID: 408
		private static volatile bool s_LoggingInitialized;

		// Token: 0x04000199 RID: 409
		private static volatile bool s_AppDomainShutdown;

		// Token: 0x0400019A RID: 410
		private static readonly string[] SupportedAttributes = new string[]
		{
			"maxdatasize",
			"tracemode"
		};

		// Token: 0x0400019B RID: 411
		private static TraceSource s_WebTraceSource;

		// Token: 0x0400019C RID: 412
		private static TraceSource s_HttpListenerTraceSource;

		// Token: 0x0400019D RID: 413
		private static TraceSource s_SocketsTraceSource;

		// Token: 0x0400019E RID: 414
		private static TraceSource s_WebSocketsTraceSource;

		// Token: 0x0400019F RID: 415
		private static TraceSource s_CacheTraceSource;

		// Token: 0x040001A0 RID: 416
		private static TraceSource s_TraceSourceHttpName;

		// Token: 0x040001A1 RID: 417
		private static object s_InternalSyncObject;

		// Token: 0x040001A2 RID: 418
		private static Encoding headerEncoding = Encoding.GetEncoding(28591);

		// Token: 0x02000053 RID: 83
		private class NclTraceSource : TraceSource
		{
			// Token: 0x06000469 RID: 1129 RVA: 0x00011989 File Offset: 0x0000FB89
			internal NclTraceSource(string name) : base(name)
			{
			}

			// Token: 0x0600046A RID: 1130 RVA: 0x00011992 File Offset: 0x0000FB92
			protected override string[] GetSupportedAttributes()
			{
				return Logging.SupportedAttributes;
			}
		}
	}
}
