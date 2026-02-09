using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x02000494 RID: 1172
	[__DynamicallyInvokable]
	public static class Debug
	{
		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06002B5A RID: 11098 RVA: 0x000C4ACA File Offset: 0x000C2CCA
		public static TraceListenerCollection Listeners
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
			get
			{
				return TraceInternal.Listeners;
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06002B5B RID: 11099 RVA: 0x000C4AD1 File Offset: 0x000C2CD1
		// (set) Token: 0x06002B5C RID: 11100 RVA: 0x000C4AD8 File Offset: 0x000C2CD8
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

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06002B5D RID: 11101 RVA: 0x000C4AE0 File Offset: 0x000C2CE0
		// (set) Token: 0x06002B5E RID: 11102 RVA: 0x000C4AE7 File Offset: 0x000C2CE7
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

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06002B5F RID: 11103 RVA: 0x000C4AEF File Offset: 0x000C2CEF
		// (set) Token: 0x06002B60 RID: 11104 RVA: 0x000C4AF6 File Offset: 0x000C2CF6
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

		// Token: 0x06002B61 RID: 11105 RVA: 0x000C4AFE File Offset: 0x000C2CFE
		[Conditional("DEBUG")]
		public static void Flush()
		{
			TraceInternal.Flush();
		}

		// Token: 0x06002B62 RID: 11106 RVA: 0x000C4B05 File Offset: 0x000C2D05
		[Conditional("DEBUG")]
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public static void Close()
		{
			TraceInternal.Close();
		}

		// Token: 0x06002B63 RID: 11107 RVA: 0x000C4B0C File Offset: 0x000C2D0C
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void Assert(bool condition)
		{
			TraceInternal.Assert(condition);
		}

		// Token: 0x06002B64 RID: 11108 RVA: 0x000C4B14 File Offset: 0x000C2D14
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void Assert(bool condition, string message)
		{
			TraceInternal.Assert(condition, message);
		}

		// Token: 0x06002B65 RID: 11109 RVA: 0x000C4B1D File Offset: 0x000C2D1D
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void Assert(bool condition, string message, string detailMessage)
		{
			TraceInternal.Assert(condition, message, detailMessage);
		}

		// Token: 0x06002B66 RID: 11110 RVA: 0x000C4B27 File Offset: 0x000C2D27
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void Assert(bool condition, string message, string detailMessageFormat, params object[] args)
		{
			TraceInternal.Assert(condition, message, string.Format(CultureInfo.InvariantCulture, detailMessageFormat, args));
		}

		// Token: 0x06002B67 RID: 11111 RVA: 0x000C4B3C File Offset: 0x000C2D3C
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void Fail(string message)
		{
			TraceInternal.Fail(message);
		}

		// Token: 0x06002B68 RID: 11112 RVA: 0x000C4B44 File Offset: 0x000C2D44
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void Fail(string message, string detailMessage)
		{
			TraceInternal.Fail(message, detailMessage);
		}

		// Token: 0x06002B69 RID: 11113 RVA: 0x000C4B4D File Offset: 0x000C2D4D
		[Conditional("DEBUG")]
		public static void Print(string message)
		{
			TraceInternal.WriteLine(message);
		}

		// Token: 0x06002B6A RID: 11114 RVA: 0x000C4B55 File Offset: 0x000C2D55
		[Conditional("DEBUG")]
		public static void Print(string format, params object[] args)
		{
			TraceInternal.WriteLine(string.Format(CultureInfo.InvariantCulture, format, args));
		}

		// Token: 0x06002B6B RID: 11115 RVA: 0x000C4B68 File Offset: 0x000C2D68
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void Write(string message)
		{
			TraceInternal.Write(message);
		}

		// Token: 0x06002B6C RID: 11116 RVA: 0x000C4B70 File Offset: 0x000C2D70
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void Write(object value)
		{
			TraceInternal.Write(value);
		}

		// Token: 0x06002B6D RID: 11117 RVA: 0x000C4B78 File Offset: 0x000C2D78
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void Write(string message, string category)
		{
			TraceInternal.Write(message, category);
		}

		// Token: 0x06002B6E RID: 11118 RVA: 0x000C4B81 File Offset: 0x000C2D81
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void Write(object value, string category)
		{
			TraceInternal.Write(value, category);
		}

		// Token: 0x06002B6F RID: 11119 RVA: 0x000C4B8A File Offset: 0x000C2D8A
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void WriteLine(string message)
		{
			TraceInternal.WriteLine(message);
		}

		// Token: 0x06002B70 RID: 11120 RVA: 0x000C4B92 File Offset: 0x000C2D92
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void WriteLine(object value)
		{
			TraceInternal.WriteLine(value);
		}

		// Token: 0x06002B71 RID: 11121 RVA: 0x000C4B9A File Offset: 0x000C2D9A
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void WriteLine(string message, string category)
		{
			TraceInternal.WriteLine(message, category);
		}

		// Token: 0x06002B72 RID: 11122 RVA: 0x000C4BA3 File Offset: 0x000C2DA3
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void WriteLine(object value, string category)
		{
			TraceInternal.WriteLine(value, category);
		}

		// Token: 0x06002B73 RID: 11123 RVA: 0x000C4BAC File Offset: 0x000C2DAC
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void WriteLine(string format, params object[] args)
		{
			TraceInternal.WriteLine(string.Format(CultureInfo.InvariantCulture, format, args));
		}

		// Token: 0x06002B74 RID: 11124 RVA: 0x000C4BBF File Offset: 0x000C2DBF
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void WriteIf(bool condition, string message)
		{
			TraceInternal.WriteIf(condition, message);
		}

		// Token: 0x06002B75 RID: 11125 RVA: 0x000C4BC8 File Offset: 0x000C2DC8
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void WriteIf(bool condition, object value)
		{
			TraceInternal.WriteIf(condition, value);
		}

		// Token: 0x06002B76 RID: 11126 RVA: 0x000C4BD1 File Offset: 0x000C2DD1
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void WriteIf(bool condition, string message, string category)
		{
			TraceInternal.WriteIf(condition, message, category);
		}

		// Token: 0x06002B77 RID: 11127 RVA: 0x000C4BDB File Offset: 0x000C2DDB
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void WriteIf(bool condition, object value, string category)
		{
			TraceInternal.WriteIf(condition, value, category);
		}

		// Token: 0x06002B78 RID: 11128 RVA: 0x000C4BE5 File Offset: 0x000C2DE5
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void WriteLineIf(bool condition, string message)
		{
			TraceInternal.WriteLineIf(condition, message);
		}

		// Token: 0x06002B79 RID: 11129 RVA: 0x000C4BEE File Offset: 0x000C2DEE
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void WriteLineIf(bool condition, object value)
		{
			TraceInternal.WriteLineIf(condition, value);
		}

		// Token: 0x06002B7A RID: 11130 RVA: 0x000C4BF7 File Offset: 0x000C2DF7
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void WriteLineIf(bool condition, string message, string category)
		{
			TraceInternal.WriteLineIf(condition, message, category);
		}

		// Token: 0x06002B7B RID: 11131 RVA: 0x000C4C01 File Offset: 0x000C2E01
		[Conditional("DEBUG")]
		[__DynamicallyInvokable]
		public static void WriteLineIf(bool condition, object value, string category)
		{
			TraceInternal.WriteLineIf(condition, value, category);
		}

		// Token: 0x06002B7C RID: 11132 RVA: 0x000C4C0B File Offset: 0x000C2E0B
		[Conditional("DEBUG")]
		public static void Indent()
		{
			TraceInternal.Indent();
		}

		// Token: 0x06002B7D RID: 11133 RVA: 0x000C4C12 File Offset: 0x000C2E12
		[Conditional("DEBUG")]
		public static void Unindent()
		{
			TraceInternal.Unindent();
		}
	}
}
