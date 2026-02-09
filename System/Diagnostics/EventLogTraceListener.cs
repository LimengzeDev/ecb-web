using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;

namespace System.Diagnostics
{
	// Token: 0x020004D3 RID: 1235
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
	public sealed class EventLogTraceListener : TraceListener
	{
		// Token: 0x06002E86 RID: 11910 RVA: 0x000D173B File Offset: 0x000CF93B
		public EventLogTraceListener()
		{
		}

		// Token: 0x06002E87 RID: 11911 RVA: 0x000D1743 File Offset: 0x000CF943
		public EventLogTraceListener(EventLog eventLog) : base((eventLog != null) ? eventLog.Source : string.Empty)
		{
			this.eventLog = eventLog;
		}

		// Token: 0x06002E88 RID: 11912 RVA: 0x000D1762 File Offset: 0x000CF962
		public EventLogTraceListener(string source)
		{
			this.eventLog = new EventLog();
			this.eventLog.Source = source;
		}

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06002E89 RID: 11913 RVA: 0x000D1781 File Offset: 0x000CF981
		// (set) Token: 0x06002E8A RID: 11914 RVA: 0x000D1789 File Offset: 0x000CF989
		public EventLog EventLog
		{
			get
			{
				return this.eventLog;
			}
			set
			{
				this.eventLog = value;
			}
		}

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06002E8B RID: 11915 RVA: 0x000D1792 File Offset: 0x000CF992
		// (set) Token: 0x06002E8C RID: 11916 RVA: 0x000D17C2 File Offset: 0x000CF9C2
		public override string Name
		{
			get
			{
				if (!this.nameSet && this.eventLog != null)
				{
					this.nameSet = true;
					base.Name = this.eventLog.Source;
				}
				return base.Name;
			}
			set
			{
				this.nameSet = true;
				base.Name = value;
			}
		}

		// Token: 0x06002E8D RID: 11917 RVA: 0x000D17D2 File Offset: 0x000CF9D2
		public override void Close()
		{
			if (this.eventLog != null)
			{
				this.eventLog.Close();
			}
		}

		// Token: 0x06002E8E RID: 11918 RVA: 0x000D17E8 File Offset: 0x000CF9E8
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					this.Close();
				}
				else
				{
					if (this.eventLog != null)
					{
						this.eventLog.Close();
					}
					this.eventLog = null;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06002E8F RID: 11919 RVA: 0x000D1834 File Offset: 0x000CFA34
		public override void Write(string message)
		{
			if (this.eventLog != null)
			{
				this.eventLog.WriteEntry(message);
			}
		}

		// Token: 0x06002E90 RID: 11920 RVA: 0x000D184A File Offset: 0x000CFA4A
		public override void WriteLine(string message)
		{
			this.Write(message);
		}

		// Token: 0x06002E91 RID: 11921 RVA: 0x000D1854 File Offset: 0x000CFA54
		[ComVisible(false)]
		public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType severity, int id, string format, params object[] args)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(eventCache, source, severity, id, format, args))
			{
				return;
			}
			EventInstance instance = this.CreateEventInstance(severity, id);
			if (args == null)
			{
				this.eventLog.WriteEvent(instance, new object[]
				{
					format
				});
				return;
			}
			if (string.IsNullOrEmpty(format))
			{
				string[] array = new string[args.Length];
				for (int i = 0; i < args.Length; i++)
				{
					array[i] = args[i].ToString();
				}
				this.eventLog.WriteEvent(instance, array);
				return;
			}
			this.eventLog.WriteEvent(instance, new object[]
			{
				string.Format(CultureInfo.InvariantCulture, format, args)
			});
		}

		// Token: 0x06002E92 RID: 11922 RVA: 0x000D1908 File Offset: 0x000CFB08
		[ComVisible(false)]
		public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType severity, int id, string message)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(eventCache, source, severity, id, message))
			{
				return;
			}
			EventInstance instance = this.CreateEventInstance(severity, id);
			this.eventLog.WriteEvent(instance, new object[]
			{
				message
			});
		}

		// Token: 0x06002E93 RID: 11923 RVA: 0x000D1954 File Offset: 0x000CFB54
		[ComVisible(false)]
		public override void TraceData(TraceEventCache eventCache, string source, TraceEventType severity, int id, object data)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(eventCache, source, severity, id, null, null, data))
			{
				return;
			}
			EventInstance instance = this.CreateEventInstance(severity, id);
			this.eventLog.WriteEvent(instance, new object[]
			{
				data
			});
		}

		// Token: 0x06002E94 RID: 11924 RVA: 0x000D19A4 File Offset: 0x000CFBA4
		[ComVisible(false)]
		public override void TraceData(TraceEventCache eventCache, string source, TraceEventType severity, int id, params object[] data)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(eventCache, source, severity, id, null, null, null, data))
			{
				return;
			}
			EventInstance instance = this.CreateEventInstance(severity, id);
			StringBuilder stringBuilder = new StringBuilder();
			if (data != null)
			{
				for (int i = 0; i < data.Length; i++)
				{
					if (i != 0)
					{
						stringBuilder.Append(", ");
					}
					if (data[i] != null)
					{
						stringBuilder.Append(data[i].ToString());
					}
				}
			}
			this.eventLog.WriteEvent(instance, new object[]
			{
				stringBuilder.ToString()
			});
		}

		// Token: 0x06002E95 RID: 11925 RVA: 0x000D1A34 File Offset: 0x000CFC34
		private EventInstance CreateEventInstance(TraceEventType severity, int id)
		{
			if (id > 65535)
			{
				id = 65535;
			}
			if (id < 0)
			{
				id = 0;
			}
			EventInstance eventInstance = new EventInstance((long)id, 0);
			if (severity == TraceEventType.Error || severity == TraceEventType.Critical)
			{
				eventInstance.EntryType = EventLogEntryType.Error;
			}
			else if (severity == TraceEventType.Warning)
			{
				eventInstance.EntryType = EventLogEntryType.Warning;
			}
			else
			{
				eventInstance.EntryType = EventLogEntryType.Information;
			}
			return eventInstance;
		}

		// Token: 0x04002760 RID: 10080
		private EventLog eventLog;

		// Token: 0x04002761 RID: 10081
		private bool nameSet;
	}
}
