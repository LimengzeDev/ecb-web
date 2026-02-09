using System;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x020004AB RID: 1195
	public sealed class Trace
	{
		// Token: 0x06002C45 RID: 11333 RVA: 0x000C75D8 File Offset: 0x000C57D8
		private Trace()
		{
		}

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06002C46 RID: 11334 RVA: 0x000C75E0 File Offset: 0x000C57E0
		public static TraceListenerCollection Listeners
		{
			[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
			get
			{
				new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
				return TraceInternal.Listeners;
			}
		}

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06002C47 RID: 11335 RVA: 0x000C75F2 File Offset: 0x000C57F2
		// (set) Token: 0x06002C48 RID: 11336 RVA: 0x000C75F9 File Offset: 0x000C57F9
		public static bool AutoFlush
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				return TraceInternal.AutoFlush;
			}
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			set
			{
				TraceInternal.AutoFlush = value;
			}
		}

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06002C49 RID: 11337 RVA: 0x000C7601 File Offset: 0x000C5801
		// (set) Token: 0x06002C4A RID: 11338 RVA: 0x000C7608 File Offset: 0x000C5808
		public static bool UseGlobalLock
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				return TraceInternal.UseGlobalLock;
			}
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			set
			{
				TraceInternal.UseGlobalLock = value;
			}
		}

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06002C4B RID: 11339 RVA: 0x000C7610 File Offset: 0x000C5810
		public static CorrelationManager CorrelationManager
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				if (Trace.correlationManager == null)
				{
					Trace.correlationManager = new CorrelationManager();
				}
				return Trace.correlationManager;
			}
		}

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06002C4C RID: 11340 RVA: 0x000C762E File Offset: 0x000C582E
		// (set) Token: 0x06002C4D RID: 11341 RVA: 0x000C7635 File Offset: 0x000C5835
		public static int IndentLevel
		{
			get
			{
				return TraceInternal.IndentLevel;
			}
			set
			{
				TraceInternal.IndentLevel = value;
			}
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06002C4E RID: 11342 RVA: 0x000C763D File Offset: 0x000C583D
		// (set) Token: 0x06002C4F RID: 11343 RVA: 0x000C7644 File Offset: 0x000C5844
		public static int IndentSize
		{
			get
			{
				return TraceInternal.IndentSize;
			}
			set
			{
				TraceInternal.IndentSize = value;
			}
		}

		// Token: 0x06002C50 RID: 11344 RVA: 0x000C764C File Offset: 0x000C584C
		[Conditional("TRACE")]
		public static void Flush()
		{
			TraceInternal.Flush();
		}

		// Token: 0x06002C51 RID: 11345 RVA: 0x000C7653 File Offset: 0x000C5853
		[Conditional("TRACE")]
		public static void Close()
		{
			new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
			TraceInternal.Close();
		}

		// Token: 0x06002C52 RID: 11346 RVA: 0x000C7665 File Offset: 0x000C5865
		[Conditional("TRACE")]
		public static void Assert(bool condition)
		{
			TraceInternal.Assert(condition);
		}

		// Token: 0x06002C53 RID: 11347 RVA: 0x000C766D File Offset: 0x000C586D
		[Conditional("TRACE")]
		public static void Assert(bool condition, string message)
		{
			TraceInternal.Assert(condition, message);
		}

		// Token: 0x06002C54 RID: 11348 RVA: 0x000C7676 File Offset: 0x000C5876
		[Conditional("TRACE")]
		public static void Assert(bool condition, string message, string detailMessage)
		{
			TraceInternal.Assert(condition, message, detailMessage);
		}

		// Token: 0x06002C55 RID: 11349 RVA: 0x000C7680 File Offset: 0x000C5880
		[Conditional("TRACE")]
		public static void Fail(string message)
		{
			TraceInternal.Fail(message);
		}

		// Token: 0x06002C56 RID: 11350 RVA: 0x000C7688 File Offset: 0x000C5888
		[Conditional("TRACE")]
		public static void Fail(string message, string detailMessage)
		{
			TraceInternal.Fail(message, detailMessage);
		}

		// Token: 0x06002C57 RID: 11351 RVA: 0x000C7691 File Offset: 0x000C5891
		public static void Refresh()
		{
			DiagnosticsConfiguration.Refresh();
			Switch.RefreshAll();
			TraceSource.RefreshAll();
			TraceInternal.Refresh();
		}

		// Token: 0x06002C58 RID: 11352 RVA: 0x000C76A7 File Offset: 0x000C58A7
		[Conditional("TRACE")]
		public static void TraceInformation(string message)
		{
			TraceInternal.TraceEvent(TraceEventType.Information, 0, message, null);
		}

		// Token: 0x06002C59 RID: 11353 RVA: 0x000C76B2 File Offset: 0x000C58B2
		[Conditional("TRACE")]
		public static void TraceInformation(string format, params object[] args)
		{
			TraceInternal.TraceEvent(TraceEventType.Information, 0, format, args);
		}

		// Token: 0x06002C5A RID: 11354 RVA: 0x000C76BD File Offset: 0x000C58BD
		[Conditional("TRACE")]
		public static void TraceWarning(string message)
		{
			TraceInternal.TraceEvent(TraceEventType.Warning, 0, message, null);
		}

		// Token: 0x06002C5B RID: 11355 RVA: 0x000C76C8 File Offset: 0x000C58C8
		[Conditional("TRACE")]
		public static void TraceWarning(string format, params object[] args)
		{
			TraceInternal.TraceEvent(TraceEventType.Warning, 0, format, args);
		}

		// Token: 0x06002C5C RID: 11356 RVA: 0x000C76D3 File Offset: 0x000C58D3
		[Conditional("TRACE")]
		public static void TraceError(string message)
		{
			TraceInternal.TraceEvent(TraceEventType.Error, 0, message, null);
		}

		// Token: 0x06002C5D RID: 11357 RVA: 0x000C76DE File Offset: 0x000C58DE
		[Conditional("TRACE")]
		public static void TraceError(string format, params object[] args)
		{
			TraceInternal.TraceEvent(TraceEventType.Error, 0, format, args);
		}

		// Token: 0x06002C5E RID: 11358 RVA: 0x000C76E9 File Offset: 0x000C58E9
		[Conditional("TRACE")]
		public static void Write(string message)
		{
			TraceInternal.Write(message);
		}

		// Token: 0x06002C5F RID: 11359 RVA: 0x000C76F1 File Offset: 0x000C58F1
		[Conditional("TRACE")]
		public static void Write(object value)
		{
			TraceInternal.Write(value);
		}

		// Token: 0x06002C60 RID: 11360 RVA: 0x000C76F9 File Offset: 0x000C58F9
		[Conditional("TRACE")]
		public static void Write(string message, string category)
		{
			TraceInternal.Write(message, category);
		}

		// Token: 0x06002C61 RID: 11361 RVA: 0x000C7702 File Offset: 0x000C5902
		[Conditional("TRACE")]
		public static void Write(object value, string category)
		{
			TraceInternal.Write(value, category);
		}

		// Token: 0x06002C62 RID: 11362 RVA: 0x000C770B File Offset: 0x000C590B
		[Conditional("TRACE")]
		public static void WriteLine(string message)
		{
			TraceInternal.WriteLine(message);
		}

		// Token: 0x06002C63 RID: 11363 RVA: 0x000C7713 File Offset: 0x000C5913
		[Conditional("TRACE")]
		public static void WriteLine(object value)
		{
			TraceInternal.WriteLine(value);
		}

		// Token: 0x06002C64 RID: 11364 RVA: 0x000C771B File Offset: 0x000C591B
		[Conditional("TRACE")]
		public static void WriteLine(string message, string category)
		{
			TraceInternal.WriteLine(message, category);
		}

		// Token: 0x06002C65 RID: 11365 RVA: 0x000C7724 File Offset: 0x000C5924
		[Conditional("TRACE")]
		public static void WriteLine(object value, string category)
		{
			TraceInternal.WriteLine(value, category);
		}

		// Token: 0x06002C66 RID: 11366 RVA: 0x000C772D File Offset: 0x000C592D
		[Conditional("TRACE")]
		public static void WriteIf(bool condition, string message)
		{
			TraceInternal.WriteIf(condition, message);
		}

		// Token: 0x06002C67 RID: 11367 RVA: 0x000C7736 File Offset: 0x000C5936
		[Conditional("TRACE")]
		public static void WriteIf(bool condition, object value)
		{
			TraceInternal.WriteIf(condition, value);
		}

		// Token: 0x06002C68 RID: 11368 RVA: 0x000C773F File Offset: 0x000C593F
		[Conditional("TRACE")]
		public static void WriteIf(bool condition, string message, string category)
		{
			TraceInternal.WriteIf(condition, message, category);
		}

		// Token: 0x06002C69 RID: 11369 RVA: 0x000C7749 File Offset: 0x000C5949
		[Conditional("TRACE")]
		public static void WriteIf(bool condition, object value, string category)
		{
			TraceInternal.WriteIf(condition, value, category);
		}

		// Token: 0x06002C6A RID: 11370 RVA: 0x000C7753 File Offset: 0x000C5953
		[Conditional("TRACE")]
		public static void WriteLineIf(bool condition, string message)
		{
			TraceInternal.WriteLineIf(condition, message);
		}

		// Token: 0x06002C6B RID: 11371 RVA: 0x000C775C File Offset: 0x000C595C
		[Conditional("TRACE")]
		public static void WriteLineIf(bool condition, object value)
		{
			TraceInternal.WriteLineIf(condition, value);
		}

		// Token: 0x06002C6C RID: 11372 RVA: 0x000C7765 File Offset: 0x000C5965
		[Conditional("TRACE")]
		public static void WriteLineIf(bool condition, string message, string category)
		{
			TraceInternal.WriteLineIf(condition, message, category);
		}

		// Token: 0x06002C6D RID: 11373 RVA: 0x000C776F File Offset: 0x000C596F
		[Conditional("TRACE")]
		public static void WriteLineIf(bool condition, object value, string category)
		{
			TraceInternal.WriteLineIf(condition, value, category);
		}

		// Token: 0x06002C6E RID: 11374 RVA: 0x000C7779 File Offset: 0x000C5979
		[Conditional("TRACE")]
		public static void Indent()
		{
			TraceInternal.Indent();
		}

		// Token: 0x06002C6F RID: 11375 RVA: 0x000C7780 File Offset: 0x000C5980
		[Conditional("TRACE")]
		public static void Unindent()
		{
			TraceInternal.Unindent();
		}

		// Token: 0x040026AC RID: 9900
		private static volatile CorrelationManager correlationManager;
	}
}
