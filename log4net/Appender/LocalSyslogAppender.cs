using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x0200002A RID: 42
	public class LocalSyslogAppender : AppenderSkeleton
	{
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600018D RID: 397 RVA: 0x0000714C File Offset: 0x0000614C
		// (set) Token: 0x0600018E RID: 398 RVA: 0x00007164 File Offset: 0x00006164
		public string Identity
		{
			get
			{
				return this.m_identity;
			}
			set
			{
				this.m_identity = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00007170 File Offset: 0x00006170
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00007188 File Offset: 0x00006188
		public LocalSyslogAppender.SyslogFacility Facility
		{
			get
			{
				return this.m_facility;
			}
			set
			{
				this.m_facility = value;
			}
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00007192 File Offset: 0x00006192
		public void AddMapping(LocalSyslogAppender.LevelSeverity mapping)
		{
			this.m_levelMapping.Add(mapping);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x000071A4 File Offset: 0x000061A4
		[SecuritySafeCritical]
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			this.m_levelMapping.ActivateOptions();
			string text = this.m_identity;
			if (text == null)
			{
				text = SystemInfo.ApplicationFriendlyName;
			}
			this.m_handleToIdentity = Marshal.StringToHGlobalAnsi(text);
			LocalSyslogAppender.openlog(this.m_handleToIdentity, 1, this.m_facility);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00007200 File Offset: 0x00006200
		[SecuritySafeCritical]
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		protected override void Append(LoggingEvent loggingEvent)
		{
			int priority = LocalSyslogAppender.GeneratePriority(this.m_facility, this.GetSeverity(loggingEvent.Level));
			string message = base.RenderLoggingEvent(loggingEvent);
			LocalSyslogAppender.syslog(priority, "%s", message);
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000723C File Offset: 0x0000623C
		[SecuritySafeCritical]
		protected override void OnClose()
		{
			base.OnClose();
			try
			{
				LocalSyslogAppender.closelog();
			}
			catch (DllNotFoundException)
			{
			}
			if (this.m_handleToIdentity != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.m_handleToIdentity);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00007298 File Offset: 0x00006298
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000072AC File Offset: 0x000062AC
		protected virtual LocalSyslogAppender.SyslogSeverity GetSeverity(Level level)
		{
			LocalSyslogAppender.LevelSeverity levelSeverity = this.m_levelMapping.Lookup(level) as LocalSyslogAppender.LevelSeverity;
			LocalSyslogAppender.SyslogSeverity result;
			if (levelSeverity != null)
			{
				result = levelSeverity.Severity;
			}
			else if (level >= Level.Alert)
			{
				result = LocalSyslogAppender.SyslogSeverity.Alert;
			}
			else if (level >= Level.Critical)
			{
				result = LocalSyslogAppender.SyslogSeverity.Critical;
			}
			else if (level >= Level.Error)
			{
				result = LocalSyslogAppender.SyslogSeverity.Error;
			}
			else if (level >= Level.Warn)
			{
				result = LocalSyslogAppender.SyslogSeverity.Warning;
			}
			else if (level >= Level.Notice)
			{
				result = LocalSyslogAppender.SyslogSeverity.Notice;
			}
			else if (level >= Level.Info)
			{
				result = LocalSyslogAppender.SyslogSeverity.Informational;
			}
			else
			{
				result = LocalSyslogAppender.SyslogSeverity.Debug;
			}
			return result;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00007370 File Offset: 0x00006370
		private static int GeneratePriority(LocalSyslogAppender.SyslogFacility facility, LocalSyslogAppender.SyslogSeverity severity)
		{
			return (int)(facility * LocalSyslogAppender.SyslogFacility.Uucp + (int)severity);
		}

		// Token: 0x06000198 RID: 408
		[DllImport("libc")]
		private static extern void openlog(IntPtr ident, int option, LocalSyslogAppender.SyslogFacility facility);

		// Token: 0x06000199 RID: 409
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern void syslog(int priority, string format, string message);

		// Token: 0x0600019A RID: 410
		[DllImport("libc")]
		private static extern void closelog();

		// Token: 0x04000099 RID: 153
		private LocalSyslogAppender.SyslogFacility m_facility = LocalSyslogAppender.SyslogFacility.User;

		// Token: 0x0400009A RID: 154
		private string m_identity;

		// Token: 0x0400009B RID: 155
		private IntPtr m_handleToIdentity = IntPtr.Zero;

		// Token: 0x0400009C RID: 156
		private LevelMapping m_levelMapping = new LevelMapping();

		// Token: 0x0200002B RID: 43
		public enum SyslogSeverity
		{
			// Token: 0x0400009E RID: 158
			Emergency,
			// Token: 0x0400009F RID: 159
			Alert,
			// Token: 0x040000A0 RID: 160
			Critical,
			// Token: 0x040000A1 RID: 161
			Error,
			// Token: 0x040000A2 RID: 162
			Warning,
			// Token: 0x040000A3 RID: 163
			Notice,
			// Token: 0x040000A4 RID: 164
			Informational,
			// Token: 0x040000A5 RID: 165
			Debug
		}

		// Token: 0x0200002C RID: 44
		public enum SyslogFacility
		{
			// Token: 0x040000A7 RID: 167
			Kernel,
			// Token: 0x040000A8 RID: 168
			User,
			// Token: 0x040000A9 RID: 169
			Mail,
			// Token: 0x040000AA RID: 170
			Daemons,
			// Token: 0x040000AB RID: 171
			Authorization,
			// Token: 0x040000AC RID: 172
			Syslog,
			// Token: 0x040000AD RID: 173
			Printer,
			// Token: 0x040000AE RID: 174
			News,
			// Token: 0x040000AF RID: 175
			Uucp,
			// Token: 0x040000B0 RID: 176
			Clock,
			// Token: 0x040000B1 RID: 177
			Authorization2,
			// Token: 0x040000B2 RID: 178
			Ftp,
			// Token: 0x040000B3 RID: 179
			Ntp,
			// Token: 0x040000B4 RID: 180
			Audit,
			// Token: 0x040000B5 RID: 181
			Alert,
			// Token: 0x040000B6 RID: 182
			Clock2,
			// Token: 0x040000B7 RID: 183
			Local0,
			// Token: 0x040000B8 RID: 184
			Local1,
			// Token: 0x040000B9 RID: 185
			Local2,
			// Token: 0x040000BA RID: 186
			Local3,
			// Token: 0x040000BB RID: 187
			Local4,
			// Token: 0x040000BC RID: 188
			Local5,
			// Token: 0x040000BD RID: 189
			Local6,
			// Token: 0x040000BE RID: 190
			Local7
		}

		// Token: 0x0200002D RID: 45
		public class LevelSeverity : LevelMappingEntry
		{
			// Token: 0x17000060 RID: 96
			// (get) Token: 0x0600019B RID: 411 RVA: 0x00007388 File Offset: 0x00006388
			// (set) Token: 0x0600019C RID: 412 RVA: 0x000073A0 File Offset: 0x000063A0
			public LocalSyslogAppender.SyslogSeverity Severity
			{
				get
				{
					return this.m_severity;
				}
				set
				{
					this.m_severity = value;
				}
			}

			// Token: 0x040000BF RID: 191
			private LocalSyslogAppender.SyslogSeverity m_severity;
		}
	}
}
