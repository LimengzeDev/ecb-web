using System;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;

namespace System.Web
{
	// Token: 0x0200010C RID: 268
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
	public class WebPageTraceListener : TraceListener
	{
		// Token: 0x060010A2 RID: 4258 RVA: 0x0002E2FC File Offset: 0x0002C4FC
		public override void Write(string message)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(null, string.Empty, TraceEventType.Verbose, 0, message, null, null, null))
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.Trace.WriteInternal(message, false);
			}
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x0002E344 File Offset: 0x0002C544
		public override void Write(string message, string category)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(null, string.Empty, TraceEventType.Verbose, 0, message, null, null, null))
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.Trace.WriteInternal(category, message, false);
			}
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x0002E38C File Offset: 0x0002C58C
		public override void WriteLine(string message)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(null, string.Empty, TraceEventType.Verbose, 0, message, null, null, null))
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.Trace.WriteInternal(message, false);
			}
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x0002E3D4 File Offset: 0x0002C5D4
		public override void WriteLine(string message, string category)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(null, string.Empty, TraceEventType.Verbose, 0, message, null, null, null))
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.Trace.WriteInternal(category, message, false);
			}
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x0002E41C File Offset: 0x0002C61C
		public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType severity, int id, string message)
		{
			if (base.Filter != null && !base.Filter.ShouldTrace(eventCache, source, severity, id, message, null, null, null))
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				return;
			}
			string message2 = string.Concat(new object[]
			{
				SR.GetString("WebPageTraceListener_Event"),
				" ",
				id,
				": ",
				message
			});
			if (severity <= TraceEventType.Warning)
			{
				httpContext.Trace.WarnInternal(source, message2, false);
				return;
			}
			httpContext.Trace.WriteInternal(source, message2, false);
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x00027706 File Offset: 0x00025906
		public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType severity, int id, string format, params object[] args)
		{
			this.TraceEvent(eventCache, source, severity, id, string.Format(CultureInfo.InvariantCulture, format, args));
		}
	}
}
