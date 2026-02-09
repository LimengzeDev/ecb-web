using System;
using System.Net;
using System.Text;
using log4net.Core;
using log4net.Layout;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000034 RID: 52
	public class RemoteSyslogAppender : UdpAppender
	{
		// Token: 0x060001D7 RID: 471 RVA: 0x00007E90 File Offset: 0x00006E90
		public RemoteSyslogAppender()
		{
			base.RemotePort = 514;
			base.RemoteAddress = IPAddress.Parse("127.0.0.1");
			base.Encoding = Encoding.ASCII;
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00007EE4 File Offset: 0x00006EE4
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x00007EFC File Offset: 0x00006EFC
		public PatternLayout Identity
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

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00007F08 File Offset: 0x00006F08
		// (set) Token: 0x060001DB RID: 475 RVA: 0x00007F20 File Offset: 0x00006F20
		public RemoteSyslogAppender.SyslogFacility Facility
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

		// Token: 0x060001DC RID: 476 RVA: 0x00007F2A File Offset: 0x00006F2A
		public void AddMapping(RemoteSyslogAppender.LevelSeverity mapping)
		{
			this.m_levelMapping.Add(mapping);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00007F3C File Offset: 0x00006F3C
		protected override void Append(LoggingEvent loggingEvent)
		{
			try
			{
				int value = RemoteSyslogAppender.GeneratePriority(this.m_facility, this.GetSeverity(loggingEvent.Level));
				string value2;
				if (this.m_identity != null)
				{
					value2 = this.m_identity.Format(loggingEvent);
				}
				else
				{
					value2 = loggingEvent.Domain;
				}
				string text = base.RenderLoggingEvent(loggingEvent);
				int i = 0;
				StringBuilder stringBuilder = new StringBuilder();
				while (i < text.Length)
				{
					stringBuilder.Length = 0;
					stringBuilder.Append('<');
					stringBuilder.Append(value);
					stringBuilder.Append('>');
					stringBuilder.Append(value2);
					stringBuilder.Append(": ");
					while (i < text.Length)
					{
						char c = text[i];
						if (c >= ' ' && c <= '~')
						{
							stringBuilder.Append(c);
						}
						else if (c == '\r' || c == '\n')
						{
							if (text.Length > i + 1 && (text[i + 1] == '\r' || text[i + 1] == '\n'))
							{
								i++;
							}
							i++;
							break;
						}
						i++;
					}
					byte[] bytes = base.Encoding.GetBytes(stringBuilder.ToString());
					base.Client.Send(bytes, bytes.Length, base.RemoteEndPoint);
				}
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error(string.Concat(new object[]
				{
					"Unable to send logging event to remote syslog ",
					base.RemoteAddress.ToString(),
					" on port ",
					base.RemotePort,
					"."
				}), e, ErrorCode.WriteFailure);
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000814C File Offset: 0x0000714C
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			this.m_levelMapping.ActivateOptions();
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00008164 File Offset: 0x00007164
		protected virtual RemoteSyslogAppender.SyslogSeverity GetSeverity(Level level)
		{
			RemoteSyslogAppender.LevelSeverity levelSeverity = this.m_levelMapping.Lookup(level) as RemoteSyslogAppender.LevelSeverity;
			RemoteSyslogAppender.SyslogSeverity result;
			if (levelSeverity != null)
			{
				result = levelSeverity.Severity;
			}
			else if (level >= Level.Alert)
			{
				result = RemoteSyslogAppender.SyslogSeverity.Alert;
			}
			else if (level >= Level.Critical)
			{
				result = RemoteSyslogAppender.SyslogSeverity.Critical;
			}
			else if (level >= Level.Error)
			{
				result = RemoteSyslogAppender.SyslogSeverity.Error;
			}
			else if (level >= Level.Warn)
			{
				result = RemoteSyslogAppender.SyslogSeverity.Warning;
			}
			else if (level >= Level.Notice)
			{
				result = RemoteSyslogAppender.SyslogSeverity.Notice;
			}
			else if (level >= Level.Info)
			{
				result = RemoteSyslogAppender.SyslogSeverity.Informational;
			}
			else
			{
				result = RemoteSyslogAppender.SyslogSeverity.Debug;
			}
			return result;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00008228 File Offset: 0x00007228
		public static int GeneratePriority(RemoteSyslogAppender.SyslogFacility facility, RemoteSyslogAppender.SyslogSeverity severity)
		{
			if (facility < RemoteSyslogAppender.SyslogFacility.Kernel || facility > RemoteSyslogAppender.SyslogFacility.Local7)
			{
				throw new ArgumentException("SyslogFacility out of range", "facility");
			}
			if (severity < RemoteSyslogAppender.SyslogSeverity.Emergency || severity > RemoteSyslogAppender.SyslogSeverity.Debug)
			{
				throw new ArgumentException("SyslogSeverity out of range", "severity");
			}
			return (int)(facility * RemoteSyslogAppender.SyslogFacility.Uucp + (int)severity);
		}

		// Token: 0x040000D4 RID: 212
		private const int DefaultSyslogPort = 514;

		// Token: 0x040000D5 RID: 213
		private const int c_renderBufferSize = 256;

		// Token: 0x040000D6 RID: 214
		private const int c_renderBufferMaxCapacity = 1024;

		// Token: 0x040000D7 RID: 215
		private RemoteSyslogAppender.SyslogFacility m_facility = RemoteSyslogAppender.SyslogFacility.User;

		// Token: 0x040000D8 RID: 216
		private PatternLayout m_identity;

		// Token: 0x040000D9 RID: 217
		private LevelMapping m_levelMapping = new LevelMapping();

		// Token: 0x02000035 RID: 53
		public enum SyslogSeverity
		{
			// Token: 0x040000DB RID: 219
			Emergency,
			// Token: 0x040000DC RID: 220
			Alert,
			// Token: 0x040000DD RID: 221
			Critical,
			// Token: 0x040000DE RID: 222
			Error,
			// Token: 0x040000DF RID: 223
			Warning,
			// Token: 0x040000E0 RID: 224
			Notice,
			// Token: 0x040000E1 RID: 225
			Informational,
			// Token: 0x040000E2 RID: 226
			Debug
		}

		// Token: 0x02000036 RID: 54
		public enum SyslogFacility
		{
			// Token: 0x040000E4 RID: 228
			Kernel,
			// Token: 0x040000E5 RID: 229
			User,
			// Token: 0x040000E6 RID: 230
			Mail,
			// Token: 0x040000E7 RID: 231
			Daemons,
			// Token: 0x040000E8 RID: 232
			Authorization,
			// Token: 0x040000E9 RID: 233
			Syslog,
			// Token: 0x040000EA RID: 234
			Printer,
			// Token: 0x040000EB RID: 235
			News,
			// Token: 0x040000EC RID: 236
			Uucp,
			// Token: 0x040000ED RID: 237
			Clock,
			// Token: 0x040000EE RID: 238
			Authorization2,
			// Token: 0x040000EF RID: 239
			Ftp,
			// Token: 0x040000F0 RID: 240
			Ntp,
			// Token: 0x040000F1 RID: 241
			Audit,
			// Token: 0x040000F2 RID: 242
			Alert,
			// Token: 0x040000F3 RID: 243
			Clock2,
			// Token: 0x040000F4 RID: 244
			Local0,
			// Token: 0x040000F5 RID: 245
			Local1,
			// Token: 0x040000F6 RID: 246
			Local2,
			// Token: 0x040000F7 RID: 247
			Local3,
			// Token: 0x040000F8 RID: 248
			Local4,
			// Token: 0x040000F9 RID: 249
			Local5,
			// Token: 0x040000FA RID: 250
			Local6,
			// Token: 0x040000FB RID: 251
			Local7
		}

		// Token: 0x02000037 RID: 55
		public class LevelSeverity : LevelMappingEntry
		{
			// Token: 0x17000078 RID: 120
			// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000828C File Offset: 0x0000728C
			// (set) Token: 0x060001E2 RID: 482 RVA: 0x000082A4 File Offset: 0x000072A4
			public RemoteSyslogAppender.SyslogSeverity Severity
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

			// Token: 0x040000FC RID: 252
			private RemoteSyslogAppender.SyslogSeverity m_severity;
		}
	}
}
