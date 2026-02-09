using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.XPath;

namespace System.Transactions.Diagnostics
{
	// Token: 0x02000086 RID: 134
	internal static class DiagnosticTrace
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00014FC4 File Offset: 0x000143C4
		private static string ProcessName
		{
			get
			{
				string result = null;
				using (Process currentProcess = Process.GetCurrentProcess())
				{
					result = currentProcess.ProcessName;
				}
				return result;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x0001500C File Offset: 0x0001440C
		private static int ProcessId
		{
			get
			{
				int result = -1;
				using (Process currentProcess = Process.GetCurrentProcess())
				{
					result = currentProcess.Id;
				}
				return result;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00015054 File Offset: 0x00014454
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x00015068 File Offset: 0x00014468
		private static TraceSource TraceSource
		{
			get
			{
				return DiagnosticTrace.traceSource;
			}
			set
			{
				DiagnosticTrace.traceSource = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x0001507C File Offset: 0x0001447C
		private static Dictionary<int, string> TraceEventTypeNames
		{
			get
			{
				return DiagnosticTrace.traceEventTypeNames;
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00015090 File Offset: 0x00014490
		private static SourceLevels FixLevel(SourceLevels level)
		{
			if ((level & (SourceLevels)(-16) & SourceLevels.Verbose) != SourceLevels.Off)
			{
				level |= SourceLevels.Verbose;
			}
			else if ((level & (SourceLevels)(-8) & SourceLevels.Information) != SourceLevels.Off)
			{
				level |= SourceLevels.Information;
			}
			else if ((level & (SourceLevels)(-4) & SourceLevels.Warning) != SourceLevels.Off)
			{
				level |= SourceLevels.Warning;
			}
			if ((level & ~SourceLevels.Critical & SourceLevels.Error) != SourceLevels.Off)
			{
				level |= SourceLevels.Error;
			}
			if ((level & SourceLevels.Critical) != SourceLevels.Off)
			{
				level |= SourceLevels.Critical;
			}
			if ((level & (SourceLevels)(-8)) == SourceLevels.Off)
			{
				return level;
			}
			return level | SourceLevels.ActivityTracing;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x000150F4 File Offset: 0x000144F4
		private static void SetLevel(SourceLevels level)
		{
			SourceLevels sourceLevels = DiagnosticTrace.FixLevel(level);
			DiagnosticTrace.level = sourceLevels;
			if (DiagnosticTrace.TraceSource != null)
			{
				DiagnosticTrace.TraceSource.Switch.Level = sourceLevels;
				DiagnosticTrace.shouldCorrelate = DiagnosticTrace.ShouldTrace(TraceEventType.Transfer);
				DiagnosticTrace.shouldTraceVerbose = DiagnosticTrace.ShouldTrace(TraceEventType.Verbose);
				DiagnosticTrace.shouldTraceInformation = DiagnosticTrace.ShouldTrace(TraceEventType.Information);
				DiagnosticTrace.shouldTraceWarning = DiagnosticTrace.ShouldTrace(TraceEventType.Warning);
				DiagnosticTrace.shouldTraceError = DiagnosticTrace.ShouldTrace(TraceEventType.Error);
				DiagnosticTrace.shouldTraceCritical = DiagnosticTrace.ShouldTrace(TraceEventType.Critical);
			}
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0001516C File Offset: 0x0001456C
		private static void SetLevelThreadSafe(SourceLevels level)
		{
			if (DiagnosticTrace.TracingEnabled && level != DiagnosticTrace.Level)
			{
				object obj = DiagnosticTrace.localSyncObject;
				lock (obj)
				{
					DiagnosticTrace.SetLevel(level);
				}
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x000151C8 File Offset: 0x000145C8
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x0001520C File Offset: 0x0001460C
		internal static SourceLevels Level
		{
			get
			{
				if (DiagnosticTrace.TraceSource != null && DiagnosticTrace.TraceSource.Switch.Level != DiagnosticTrace.level)
				{
					DiagnosticTrace.level = DiagnosticTrace.TraceSource.Switch.Level;
				}
				return DiagnosticTrace.level;
			}
			set
			{
				DiagnosticTrace.SetLevelThreadSafe(value);
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x00015220 File Offset: 0x00014620
		internal static bool HaveListeners
		{
			get
			{
				return DiagnosticTrace.haveListeners;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x00015234 File Offset: 0x00014634
		internal static bool TracingEnabled
		{
			get
			{
				return DiagnosticTrace.tracingEnabled && DiagnosticTrace.traceSource != null;
			}
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00015254 File Offset: 0x00014654
		static DiagnosticTrace()
		{
			DiagnosticTrace.AppDomainFriendlyName = AppDomain.CurrentDomain.FriendlyName;
			DiagnosticTrace.traceEventTypeNames = new Dictionary<int, string>();
			DiagnosticTrace.traceEventTypeNames[1] = "Critical";
			DiagnosticTrace.traceEventTypeNames[2] = "Error";
			DiagnosticTrace.traceEventTypeNames[4] = "Warning";
			DiagnosticTrace.traceEventTypeNames[8] = "Information";
			DiagnosticTrace.traceEventTypeNames[16] = "Verbose";
			DiagnosticTrace.traceEventTypeNames[2048] = "Resume";
			DiagnosticTrace.traceEventTypeNames[256] = "Start";
			DiagnosticTrace.traceEventTypeNames[512] = "Stop";
			DiagnosticTrace.traceEventTypeNames[1024] = "Suspend";
			DiagnosticTrace.traceEventTypeNames[4096] = "Transfer";
			DiagnosticTrace.TraceFailureThreshold = 10;
			DiagnosticTrace.TraceFailureCount = DiagnosticTrace.TraceFailureThreshold + 1;
			try
			{
				DiagnosticTrace.traceSource = new TraceSource("System.Transactions", SourceLevels.Critical);
				AppDomain currentDomain = AppDomain.CurrentDomain;
				if (DiagnosticTrace.TraceSource.Switch.ShouldTrace(TraceEventType.Critical))
				{
					currentDomain.UnhandledException += DiagnosticTrace.UnhandledExceptionHandler;
				}
				currentDomain.DomainUnload += DiagnosticTrace.ExitOrUnloadEventHandler;
				currentDomain.ProcessExit += DiagnosticTrace.ExitOrUnloadEventHandler;
				DiagnosticTrace.haveListeners = (DiagnosticTrace.TraceSource.Listeners.Count > 0);
				DiagnosticTrace.SetLevel(DiagnosticTrace.TraceSource.Switch.Level);
			}
			catch (ConfigurationErrorsException)
			{
				throw;
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (StackOverflowException)
			{
				throw;
			}
			catch (ThreadAbortException)
			{
				throw;
			}
			catch (Exception ex)
			{
				if (DiagnosticTrace.TraceSource == null)
				{
					DiagnosticTrace.LogEvent(TraceEventType.Error, string.Format(CultureInfo.CurrentCulture, SR.GetString("FailedToCreateTraceSource"), new object[]
					{
						ex
					}), true);
				}
				else
				{
					DiagnosticTrace.TraceSource = null;
					DiagnosticTrace.LogEvent(TraceEventType.Error, string.Format(CultureInfo.CurrentCulture, SR.GetString("FailedToInitializeTraceSource"), new object[]
					{
						ex
					}), true);
				}
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0001551C File Offset: 0x0001491C
		internal static bool ShouldTrace(TraceEventType type)
		{
			return (type & (TraceEventType)DiagnosticTrace.Level) != (TraceEventType)0 && DiagnosticTrace.TraceSource != null && DiagnosticTrace.HaveListeners;
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x00015540 File Offset: 0x00014940
		internal static bool ShouldCorrelate
		{
			get
			{
				return DiagnosticTrace.shouldCorrelate;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x00015554 File Offset: 0x00014954
		internal static bool Critical
		{
			get
			{
				return DiagnosticTrace.shouldTraceCritical;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x00015568 File Offset: 0x00014968
		internal static bool Error
		{
			get
			{
				return DiagnosticTrace.shouldTraceError;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0001557C File Offset: 0x0001497C
		internal static bool Warning
		{
			get
			{
				return DiagnosticTrace.shouldTraceWarning;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x00015590 File Offset: 0x00014990
		internal static bool Information
		{
			get
			{
				return DiagnosticTrace.shouldTraceInformation;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x000155A4 File Offset: 0x000149A4
		internal static bool Verbose
		{
			get
			{
				return DiagnosticTrace.shouldTraceVerbose;
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x000155B8 File Offset: 0x000149B8
		internal static void TraceEvent(TraceEventType type, string code, string description)
		{
			DiagnosticTrace.TraceEvent(type, code, description, null, null, ref DiagnosticTrace.EmptyGuid, false, null);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x000155D8 File Offset: 0x000149D8
		internal static void TraceEvent(TraceEventType type, string code, string description, TraceRecord trace)
		{
			DiagnosticTrace.TraceEvent(type, code, description, trace, null, ref DiagnosticTrace.EmptyGuid, false, null);
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x000155F8 File Offset: 0x000149F8
		internal static void TraceEvent(TraceEventType type, string code, string description, TraceRecord trace, Exception exception)
		{
			DiagnosticTrace.TraceEvent(type, code, description, trace, exception, ref DiagnosticTrace.EmptyGuid, false, null);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00015618 File Offset: 0x00014A18
		internal static void TraceEvent(TraceEventType type, string code, string description, TraceRecord trace, Exception exception, ref Guid activityId, bool emitTransfer, object source)
		{
			if (DiagnosticTrace.ShouldTrace(type))
			{
				using (Activity.CreateActivity(activityId, emitTransfer))
				{
					XPathNavigator data = DiagnosticTrace.BuildTraceString(type, code, description, trace, exception, source);
					try
					{
						DiagnosticTrace.TraceSource.TraceData(type, 0, data);
						if (DiagnosticTrace.calledShutdown)
						{
							DiagnosticTrace.TraceSource.Flush();
						}
					}
					catch (OutOfMemoryException)
					{
						throw;
					}
					catch (StackOverflowException)
					{
						throw;
					}
					catch (ThreadAbortException)
					{
						throw;
					}
					catch (Exception e)
					{
						string @string = SR.GetString("TraceFailure", new object[]
						{
							type.ToString(),
							code,
							description,
							(source == null) ? string.Empty : DiagnosticTrace.CreateSourceString(source)
						});
						DiagnosticTrace.LogTraceFailure(@string, e);
					}
				}
			}
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0001574C File Offset: 0x00014B4C
		internal static void TraceAndLogEvent(TraceEventType type, string code, string description, TraceRecord trace, Exception exception, ref Guid activityId, object source)
		{
			bool flag = DiagnosticTrace.ShouldTrace(type);
			string traceString = null;
			try
			{
				DiagnosticTrace.LogEvent(type, code, description, trace, exception, source);
				if (flag)
				{
					DiagnosticTrace.TraceEvent(type, code, description, trace, exception, ref activityId, false, source);
				}
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (StackOverflowException)
			{
				throw;
			}
			catch (ThreadAbortException)
			{
				throw;
			}
			catch (Exception e)
			{
				DiagnosticTrace.LogTraceFailure(traceString, e);
			}
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00015804 File Offset: 0x00014C04
		internal static void TraceTransfer(Guid newId)
		{
			Guid activityId = DiagnosticTrace.GetActivityId();
			if (DiagnosticTrace.ShouldCorrelate && newId != activityId && DiagnosticTrace.HaveListeners)
			{
				try
				{
					if (newId != activityId)
					{
						DiagnosticTrace.TraceSource.TraceTransfer(0, null, newId);
					}
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (StackOverflowException)
				{
					throw;
				}
				catch (ThreadAbortException)
				{
					throw;
				}
				catch (Exception e)
				{
					DiagnosticTrace.LogTraceFailure(null, e);
				}
			}
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x000158C4 File Offset: 0x00014CC4
		internal static Guid GetActivityId()
		{
			object obj = Trace.CorrelationManager.ActivityId;
			if (obj != null)
			{
				return (Guid)obj;
			}
			return Guid.Empty;
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x000158F0 File Offset: 0x00014CF0
		internal static void GetActivityId(ref Guid guid)
		{
			if (DiagnosticTrace.ShouldCorrelate)
			{
				guid = DiagnosticTrace.GetActivityId();
			}
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00015910 File Offset: 0x00014D10
		internal static void SetActivityId(Guid id)
		{
			Trace.CorrelationManager.ActivityId = id;
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00015928 File Offset: 0x00014D28
		private static string CreateSourceString(object source)
		{
			return source.GetType().ToString() + "/" + source.GetHashCode().ToString(CultureInfo.CurrentCulture);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00015960 File Offset: 0x00014D60
		private static void LogEvent(TraceEventType type, string code, string description, TraceRecord trace, Exception exception, object source)
		{
			StringBuilder stringBuilder = new StringBuilder(SR.GetString("EventLogValue", new object[]
			{
				DiagnosticTrace.ProcessName,
				DiagnosticTrace.ProcessId.ToString(CultureInfo.CurrentCulture),
				code,
				description
			}));
			if (source != null)
			{
				stringBuilder.AppendLine(SR.GetString("EventLogSourceValue", new object[]
				{
					DiagnosticTrace.CreateSourceString(source)
				}));
			}
			if (exception != null)
			{
				stringBuilder.AppendLine(SR.GetString("EventLogExceptionValue", new object[]
				{
					exception.ToString()
				}));
			}
			if (trace != null)
			{
				stringBuilder.AppendLine(SR.GetString("EventLogEventIdValue", new object[]
				{
					trace.EventId
				}));
				stringBuilder.AppendLine(SR.GetString("EventLogTraceValue", new object[]
				{
					trace.ToString()
				}));
			}
			DiagnosticTrace.LogEvent(type, stringBuilder.ToString(), false);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00015A44 File Offset: 0x00014E44
		internal static void LogEvent(TraceEventType type, string message, bool addProcessInfo)
		{
			if (addProcessInfo)
			{
				message = string.Format(CultureInfo.CurrentCulture, "{0}: {1}\n{2}: {3}\n{4}", new object[]
				{
					"ProcessName",
					DiagnosticTrace.ProcessName,
					"ProcessId",
					DiagnosticTrace.ProcessId,
					message
				});
			}
			DiagnosticTrace.LogEvent(type, message);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00015A9C File Offset: 0x00014E9C
		internal static void LogEvent(TraceEventType type, string message)
		{
			try
			{
				if (!string.IsNullOrEmpty(message) && message.Length >= 8192)
				{
					message = message.Substring(0, 8191);
				}
				EventLog.WriteEntry(".NET Runtime", message, DiagnosticTrace.EventLogEntryTypeFromEventType(type));
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (StackOverflowException)
			{
				throw;
			}
			catch (ThreadAbortException)
			{
				throw;
			}
			catch
			{
			}
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00015B58 File Offset: 0x00014F58
		private static string LookupSeverity(TraceEventType type)
		{
			int num = (int)(type & (TraceEventType)31);
			if ((type & (TraceEventType)768) != (TraceEventType)0)
			{
				num = (int)type;
			}
			else if (num == 0)
			{
				num = 16;
			}
			return DiagnosticTrace.TraceEventTypeNames[num];
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00015B88 File Offset: 0x00014F88
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x00015B9C File Offset: 0x00014F9C
		private static int TraceFailureCount
		{
			get
			{
				return DiagnosticTrace.traceFailureCount;
			}
			set
			{
				DiagnosticTrace.traceFailureCount = value;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00015BB0 File Offset: 0x00014FB0
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x00015BC4 File Offset: 0x00014FC4
		private static int TraceFailureThreshold
		{
			get
			{
				return DiagnosticTrace.traceFailureThreshold;
			}
			set
			{
				DiagnosticTrace.traceFailureThreshold = value;
			}
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00015BD8 File Offset: 0x00014FD8
		private static void LogTraceFailure(string traceString, Exception e)
		{
			if (e != null)
			{
				traceString = string.Format(CultureInfo.CurrentCulture, SR.GetString("FailedToTraceEvent"), new object[]
				{
					e,
					(traceString != null) ? traceString : ""
				});
			}
			object obj = DiagnosticTrace.localSyncObject;
			lock (obj)
			{
				if (DiagnosticTrace.TraceFailureCount > DiagnosticTrace.TraceFailureThreshold)
				{
					DiagnosticTrace.TraceFailureCount = 1;
					DiagnosticTrace.TraceFailureThreshold *= 2;
					DiagnosticTrace.LogEvent(TraceEventType.Error, traceString, true);
				}
				else
				{
					DiagnosticTrace.TraceFailureCount++;
				}
			}
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00015C84 File Offset: 0x00015084
		private static void ShutdownTracing()
		{
			if (DiagnosticTrace.TraceSource != null)
			{
				try
				{
					if (DiagnosticTrace.Level != SourceLevels.Off)
					{
						if (DiagnosticTrace.Information)
						{
							Dictionary<string, string> dictionary = new Dictionary<string, string>(3);
							dictionary["AppDomain.FriendlyName"] = AppDomain.CurrentDomain.FriendlyName;
							dictionary["ProcessName"] = DiagnosticTrace.ProcessName;
							dictionary["ProcessId"] = DiagnosticTrace.ProcessId.ToString(CultureInfo.CurrentCulture);
							DiagnosticTrace.TraceEvent(TraceEventType.Information, "http://msdn.microsoft.com/TraceCodes/System/ActivityTracing/2004/07/Diagnostics/AppDomainUnload", SR.GetString("TraceCodeAppDomainUnloading"), new DictionaryTraceRecord(dictionary), null, ref DiagnosticTrace.EmptyGuid, false, null);
						}
						DiagnosticTrace.calledShutdown = true;
						DiagnosticTrace.TraceSource.Flush();
					}
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (StackOverflowException)
				{
					throw;
				}
				catch (ThreadAbortException)
				{
					throw;
				}
				catch (Exception e)
				{
					DiagnosticTrace.LogTraceFailure(null, e);
				}
			}
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00015DA8 File Offset: 0x000151A8
		private static void ExitOrUnloadEventHandler(object sender, EventArgs e)
		{
			DiagnosticTrace.ShutdownTracing();
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00015DBC File Offset: 0x000151BC
		private static void UnhandledExceptionHandler(object sender, UnhandledExceptionEventArgs args)
		{
			Exception exception = (Exception)args.ExceptionObject;
			DiagnosticTrace.TraceEvent(TraceEventType.Critical, "http://msdn.microsoft.com/TraceCodes/System/ActivityTracing/2004/07/Reliability/Exception/Unhandled", SR.GetString("UnhandledException"), null, exception, ref DiagnosticTrace.EmptyGuid, false, null);
			DiagnosticTrace.ShutdownTracing();
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00015DF8 File Offset: 0x000151F8
		private static XPathNavigator BuildTraceString(TraceEventType type, string code, string description, TraceRecord trace, Exception exception, object source)
		{
			return DiagnosticTrace.BuildTraceString(new PlainXmlWriter(), type, code, description, trace, exception, source);
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00015E18 File Offset: 0x00015218
		private static XPathNavigator BuildTraceString(PlainXmlWriter xml, TraceEventType type, string code, string description, TraceRecord trace, Exception exception, object source)
		{
			xml.WriteStartElement("TraceRecord");
			xml.WriteAttributeString("xmlns", "http://schemas.microsoft.com/2004/10/E2ETraceEvent/TraceRecord");
			xml.WriteAttributeString("Severity", DiagnosticTrace.LookupSeverity(type));
			xml.WriteElementString("TraceIdentifier", code);
			xml.WriteElementString("Description", description);
			xml.WriteElementString("AppDomain", DiagnosticTrace.AppDomainFriendlyName);
			if (source != null)
			{
				xml.WriteElementString("Source", DiagnosticTrace.CreateSourceString(source));
			}
			if (trace != null)
			{
				xml.WriteStartElement("ExtendedData");
				xml.WriteAttributeString("xmlns", trace.EventId);
				trace.WriteTo(xml);
				xml.WriteEndElement();
			}
			if (exception != null)
			{
				xml.WriteStartElement("Exception");
				DiagnosticTrace.AddExceptionToTraceString(xml, exception);
				xml.WriteEndElement();
			}
			xml.WriteEndElement();
			return xml.ToNavigator();
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00015EE8 File Offset: 0x000152E8
		private static void AddExceptionToTraceString(XmlWriter xml, Exception exception)
		{
			xml.WriteElementString("ExceptionType", DiagnosticTrace.XmlEncode(exception.GetType().AssemblyQualifiedName));
			xml.WriteElementString("Message", DiagnosticTrace.XmlEncode(exception.Message));
			xml.WriteElementString("StackTrace", DiagnosticTrace.XmlEncode(DiagnosticTrace.StackTraceString(exception)));
			xml.WriteElementString("ExceptionString", DiagnosticTrace.XmlEncode(exception.ToString()));
			Win32Exception ex = exception as Win32Exception;
			if (ex != null)
			{
				xml.WriteElementString("NativeErrorCode", ex.NativeErrorCode.ToString("X", CultureInfo.InvariantCulture));
			}
			if (exception.Data != null && exception.Data.Count > 0)
			{
				xml.WriteStartElement("DataItems");
				foreach (object obj in exception.Data.Keys)
				{
					xml.WriteStartElement("Data");
					if (obj != null && exception.Data[obj] != null)
					{
						xml.WriteElementString("Key", DiagnosticTrace.XmlEncode(obj.ToString()));
						xml.WriteElementString("Value", DiagnosticTrace.XmlEncode(exception.Data[obj].ToString()));
					}
					xml.WriteEndElement();
				}
				xml.WriteEndElement();
			}
			if (exception.InnerException != null)
			{
				xml.WriteStartElement("InnerException");
				DiagnosticTrace.AddExceptionToTraceString(xml, exception.InnerException);
				xml.WriteEndElement();
			}
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0001607C File Offset: 0x0001547C
		private static string StackTraceString(Exception exception)
		{
			string text = exception.StackTrace;
			if (string.IsNullOrEmpty(text))
			{
				StackTrace stackTrace = new StackTrace(true);
				StackFrame[] frames = stackTrace.GetFrames();
				int num = 0;
				foreach (StackFrame stackFrame in frames)
				{
					Type declaringType = stackFrame.GetMethod().DeclaringType;
					if (!(declaringType == typeof(DiagnosticTrace)))
					{
						break;
					}
					num++;
				}
				stackTrace = new StackTrace(num);
				text = stackTrace.ToString();
			}
			return text;
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x000160F8 File Offset: 0x000154F8
		internal static string XmlEncode(string text)
		{
			if (text == null)
			{
				return null;
			}
			int length = text.Length;
			StringBuilder stringBuilder = new StringBuilder(length + 8);
			for (int i = 0; i < length; i++)
			{
				char c = text[i];
				if (c != '&')
				{
					if (c != '<')
					{
						if (c != '>')
						{
							stringBuilder.Append(c);
						}
						else
						{
							stringBuilder.Append("&gt;");
						}
					}
					else
					{
						stringBuilder.Append("&lt;");
					}
				}
				else
				{
					stringBuilder.Append("&amp;");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00016178 File Offset: 0x00015578
		private static EventLogEntryType EventLogEntryTypeFromEventType(TraceEventType type)
		{
			EventLogEntryType result = EventLogEntryType.Information;
			if (type - TraceEventType.Critical > 1)
			{
				if (type == TraceEventType.Warning)
				{
					result = EventLogEntryType.Warning;
				}
			}
			else
			{
				result = EventLogEntryType.Error;
			}
			return result;
		}

		// Token: 0x04000195 RID: 405
		internal const string DefaultTraceListenerName = "Default";

		// Token: 0x04000196 RID: 406
		private static TraceSource traceSource = null;

		// Token: 0x04000197 RID: 407
		private static bool tracingEnabled = true;

		// Token: 0x04000198 RID: 408
		private static bool haveListeners = false;

		// Token: 0x04000199 RID: 409
		private static Dictionary<int, string> traceEventTypeNames;

		// Token: 0x0400019A RID: 410
		private static object localSyncObject = new object();

		// Token: 0x0400019B RID: 411
		private static int traceFailureCount = 0;

		// Token: 0x0400019C RID: 412
		private static int traceFailureThreshold = 0;

		// Token: 0x0400019D RID: 413
		private static SourceLevels level;

		// Token: 0x0400019E RID: 414
		private static bool calledShutdown = false;

		// Token: 0x0400019F RID: 415
		private static bool shouldCorrelate = false;

		// Token: 0x040001A0 RID: 416
		private static bool shouldTraceVerbose = false;

		// Token: 0x040001A1 RID: 417
		private static bool shouldTraceInformation = false;

		// Token: 0x040001A2 RID: 418
		private static bool shouldTraceWarning = false;

		// Token: 0x040001A3 RID: 419
		private static bool shouldTraceError = false;

		// Token: 0x040001A4 RID: 420
		private static bool shouldTraceCritical = false;

		// Token: 0x040001A5 RID: 421
		internal static Guid EmptyGuid = Guid.Empty;

		// Token: 0x040001A6 RID: 422
		private static string AppDomainFriendlyName = null;

		// Token: 0x040001A7 RID: 423
		private const string subType = "";

		// Token: 0x040001A8 RID: 424
		private const string version = "1";

		// Token: 0x040001A9 RID: 425
		private const int traceFailureLogThreshold = 10;

		// Token: 0x040001AA RID: 426
		private const string EventLogSourceName = ".NET Runtime";

		// Token: 0x040001AB RID: 427
		private const string TraceSourceName = "System.Transactions";

		// Token: 0x040001AC RID: 428
		private const string TraceRecordVersion = "http://schemas.microsoft.com/2004/10/E2ETraceEvent/TraceRecord";
	}
}
