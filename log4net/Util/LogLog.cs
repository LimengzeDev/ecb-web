using System;
using System.Collections;
using System.Diagnostics;

namespace log4net.Util
{
	// Token: 0x020000ED RID: 237
	public sealed class LogLog
	{
		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06000727 RID: 1831 RVA: 0x0001C6B4 File Offset: 0x0001B6B4
		// (remove) Token: 0x06000728 RID: 1832 RVA: 0x0001C6F0 File Offset: 0x0001B6F0
		public static event LogReceivedEventHandler LogReceived;

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x0001C72C File Offset: 0x0001B72C
		public Type Source
		{
			get
			{
				return this.source;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x0001C744 File Offset: 0x0001B744
		public DateTime TimeStamp
		{
			get
			{
				return this.timeStamp;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x0001C75C File Offset: 0x0001B75C
		public string Prefix
		{
			get
			{
				return this.prefix;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x0001C774 File Offset: 0x0001B774
		public string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x0001C78C File Offset: 0x0001B78C
		public Exception Exception
		{
			get
			{
				return this.exception;
			}
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x0001C7A4 File Offset: 0x0001B7A4
		public override string ToString()
		{
			return this.Prefix + this.Source.Name + ": " + this.Message;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x0001C7D7 File Offset: 0x0001B7D7
		public LogLog(Type source, string prefix, string message, Exception exception)
		{
			this.timeStamp = DateTime.Now;
			this.source = source;
			this.prefix = prefix;
			this.message = message;
			this.exception = exception;
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0001C80C File Offset: 0x0001B80C
		static LogLog()
		{
			try
			{
				LogLog.InternalDebugging = OptionConverter.ToBoolean(SystemInfo.GetAppSetting("log4net.Internal.Debug"), false);
				LogLog.QuietMode = OptionConverter.ToBoolean(SystemInfo.GetAppSetting("log4net.Internal.Quiet"), false);
				LogLog.EmitInternalMessages = OptionConverter.ToBoolean(SystemInfo.GetAppSetting("log4net.Internal.Emit"), true);
			}
			catch (Exception ex)
			{
				LogLog.Error(typeof(LogLog), "Exception while reading ConfigurationSettings. Check your .config file is well formed XML.", ex);
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x0001C8A0 File Offset: 0x0001B8A0
		// (set) Token: 0x06000732 RID: 1842 RVA: 0x0001C8B7 File Offset: 0x0001B8B7
		public static bool InternalDebugging
		{
			get
			{
				return LogLog.s_debugEnabled;
			}
			set
			{
				LogLog.s_debugEnabled = value;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x0001C8C0 File Offset: 0x0001B8C0
		// (set) Token: 0x06000734 RID: 1844 RVA: 0x0001C8D7 File Offset: 0x0001B8D7
		public static bool QuietMode
		{
			get
			{
				return LogLog.s_quietMode;
			}
			set
			{
				LogLog.s_quietMode = value;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x0001C8E0 File Offset: 0x0001B8E0
		// (set) Token: 0x06000736 RID: 1846 RVA: 0x0001C8F7 File Offset: 0x0001B8F7
		public static bool EmitInternalMessages
		{
			get
			{
				return LogLog.s_emitInternalMessages;
			}
			set
			{
				LogLog.s_emitInternalMessages = value;
			}
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x0001C900 File Offset: 0x0001B900
		public static void OnLogReceived(Type source, string prefix, string message, Exception exception)
		{
			if (LogLog.LogReceived != null)
			{
				LogLog.LogReceived(null, new LogReceivedEventArgs(new LogLog(source, prefix, message, exception)));
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x0001C938 File Offset: 0x0001B938
		public static bool IsDebugEnabled
		{
			get
			{
				return LogLog.s_debugEnabled && !LogLog.s_quietMode;
			}
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0001C960 File Offset: 0x0001B960
		public static void Debug(Type source, string message)
		{
			if (LogLog.IsDebugEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitOutLine("log4net: " + message);
				}
				LogLog.OnLogReceived(source, "log4net: ", message, null);
			}
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0001C9AC File Offset: 0x0001B9AC
		public static void Debug(Type source, string message, Exception exception)
		{
			if (LogLog.IsDebugEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitOutLine("log4net: " + message);
					if (exception != null)
					{
						LogLog.EmitOutLine(exception.ToString());
					}
				}
				LogLog.OnLogReceived(source, "log4net: ", message, exception);
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x0001CA0C File Offset: 0x0001BA0C
		public static bool IsWarnEnabled
		{
			get
			{
				return !LogLog.s_quietMode;
			}
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0001CA28 File Offset: 0x0001BA28
		public static void Warn(Type source, string message)
		{
			if (LogLog.IsWarnEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitErrorLine("log4net:WARN " + message);
				}
				LogLog.OnLogReceived(source, "log4net:WARN ", message, null);
			}
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0001CA74 File Offset: 0x0001BA74
		public static void Warn(Type source, string message, Exception exception)
		{
			if (LogLog.IsWarnEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitErrorLine("log4net:WARN " + message);
					if (exception != null)
					{
						LogLog.EmitErrorLine(exception.ToString());
					}
				}
				LogLog.OnLogReceived(source, "log4net:WARN ", message, exception);
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x0001CAD4 File Offset: 0x0001BAD4
		public static bool IsErrorEnabled
		{
			get
			{
				return !LogLog.s_quietMode;
			}
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0001CAF0 File Offset: 0x0001BAF0
		public static void Error(Type source, string message)
		{
			if (LogLog.IsErrorEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitErrorLine("log4net:ERROR " + message);
				}
				LogLog.OnLogReceived(source, "log4net:ERROR ", message, null);
			}
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0001CB3C File Offset: 0x0001BB3C
		public static void Error(Type source, string message, Exception exception)
		{
			if (LogLog.IsErrorEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitErrorLine("log4net:ERROR " + message);
					if (exception != null)
					{
						LogLog.EmitErrorLine(exception.ToString());
					}
				}
				LogLog.OnLogReceived(source, "log4net:ERROR ", message, exception);
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0001CB9C File Offset: 0x0001BB9C
		private static void EmitOutLine(string message)
		{
			try
			{
				Console.Out.WriteLine(message);
				Trace.WriteLine(message);
			}
			catch
			{
			}
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x0001CBD8 File Offset: 0x0001BBD8
		private static void EmitErrorLine(string message)
		{
			try
			{
				Console.Error.WriteLine(message);
				Trace.WriteLine(message);
			}
			catch
			{
			}
		}

		// Token: 0x040002AB RID: 683
		private const string PREFIX = "log4net: ";

		// Token: 0x040002AC RID: 684
		private const string ERR_PREFIX = "log4net:ERROR ";

		// Token: 0x040002AD RID: 685
		private const string WARN_PREFIX = "log4net:WARN ";

		// Token: 0x040002AF RID: 687
		private readonly Type source;

		// Token: 0x040002B0 RID: 688
		private readonly DateTime timeStamp;

		// Token: 0x040002B1 RID: 689
		private readonly string prefix;

		// Token: 0x040002B2 RID: 690
		private readonly string message;

		// Token: 0x040002B3 RID: 691
		private readonly Exception exception;

		// Token: 0x040002B4 RID: 692
		private static bool s_debugEnabled = false;

		// Token: 0x040002B5 RID: 693
		private static bool s_quietMode = false;

		// Token: 0x040002B6 RID: 694
		private static bool s_emitInternalMessages = true;

		// Token: 0x020000EE RID: 238
		public class LogReceivedAdapter : IDisposable
		{
			// Token: 0x06000743 RID: 1859 RVA: 0x0001CC14 File Offset: 0x0001BC14
			public LogReceivedAdapter(IList items)
			{
				this.items = items;
				this.handler = new LogReceivedEventHandler(this.LogLog_LogReceived);
				LogLog.LogReceived += this.handler;
			}

			// Token: 0x06000744 RID: 1860 RVA: 0x0001CC44 File Offset: 0x0001BC44
			private void LogLog_LogReceived(object source, LogReceivedEventArgs e)
			{
				this.items.Add(e.LogLog);
			}

			// Token: 0x17000189 RID: 393
			// (get) Token: 0x06000745 RID: 1861 RVA: 0x0001CC5C File Offset: 0x0001BC5C
			public IList Items
			{
				get
				{
					return this.items;
				}
			}

			// Token: 0x06000746 RID: 1862 RVA: 0x0001CC74 File Offset: 0x0001BC74
			public void Dispose()
			{
				LogLog.LogReceived -= this.handler;
			}

			// Token: 0x040002B7 RID: 695
			private readonly IList items;

			// Token: 0x040002B8 RID: 696
			private readonly LogReceivedEventHandler handler;
		}
	}
}
