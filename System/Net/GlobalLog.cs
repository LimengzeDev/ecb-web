using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.ConstrainedExecution;

namespace System.Net
{
	// Token: 0x020001C3 RID: 451
	internal static class GlobalLog
	{
		// Token: 0x060011AF RID: 4527 RVA: 0x0005FEEE File Offset: 0x0005E0EE
		[ReliabilityContract(Consistency.MayCorruptAppDomain, Cer.None)]
		private static BaseLoggingObject LoggingInitialize()
		{
			return new BaseLoggingObject();
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x060011B0 RID: 4528 RVA: 0x0005FEF5 File Offset: 0x0005E0F5
		internal static ThreadKinds CurrentThreadKind
		{
			get
			{
				return ThreadKinds.Unknown;
			}
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x0005FEF8 File Offset: 0x0005E0F8
		[Conditional("DEBUG")]
		[ReliabilityContract(Consistency.MayCorruptAppDomain, Cer.None)]
		internal static void SetThreadSource(ThreadKinds source)
		{
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x0005FEFA File Offset: 0x0005E0FA
		[Conditional("DEBUG")]
		[ReliabilityContract(Consistency.MayCorruptAppDomain, Cer.None)]
		internal static void ThreadContract(ThreadKinds kind, string errorMsg)
		{
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x0005FEFC File Offset: 0x0005E0FC
		[Conditional("DEBUG")]
		[ReliabilityContract(Consistency.MayCorruptAppDomain, Cer.None)]
		internal static void ThreadContract(ThreadKinds kind, ThreadKinds allowedSources, string errorMsg)
		{
			if ((kind & ThreadKinds.SourceMask) != ThreadKinds.Unknown || (allowedSources & ThreadKinds.SourceMask) != allowedSources)
			{
				throw new InternalException();
			}
			ThreadKinds currentThreadKind = GlobalLog.CurrentThreadKind;
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x0005FF28 File Offset: 0x0005E128
		[Conditional("TRAVE")]
		public static void AddToArray(string msg)
		{
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x0005FF2A File Offset: 0x0005E12A
		[Conditional("TRAVE")]
		public static void Ignore(object msg)
		{
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x0005FF2C File Offset: 0x0005E12C
		[Conditional("TRAVE")]
		[ReliabilityContract(Consistency.MayCorruptAppDomain, Cer.None)]
		public static void Print(string msg)
		{
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x0005FF2E File Offset: 0x0005E12E
		[Conditional("TRAVE")]
		public static void PrintHex(string msg, object value)
		{
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x0005FF30 File Offset: 0x0005E130
		[Conditional("TRAVE")]
		public static void Enter(string func)
		{
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x0005FF32 File Offset: 0x0005E132
		[Conditional("TRAVE")]
		public static void Enter(string func, string parms)
		{
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x0005FF34 File Offset: 0x0005E134
		[Conditional("DEBUG")]
		[Conditional("_FORCE_ASSERTS")]
		[ReliabilityContract(Consistency.MayCorruptAppDomain, Cer.None)]
		public static void Assert(bool condition, string messageFormat, params object[] data)
		{
			if (!condition)
			{
				string text = string.Format(CultureInfo.InvariantCulture, messageFormat, data);
				int num = text.IndexOf('|');
				if (num != -1)
				{
					int num2 = text.Length - num - 1;
				}
			}
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x0005FF69 File Offset: 0x0005E169
		[Conditional("DEBUG")]
		[Conditional("_FORCE_ASSERTS")]
		[ReliabilityContract(Consistency.MayCorruptAppDomain, Cer.None)]
		public static void Assert(string message)
		{
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x0005FF6C File Offset: 0x0005E16C
		[Conditional("DEBUG")]
		[Conditional("_FORCE_ASSERTS")]
		[ReliabilityContract(Consistency.MayCorruptAppDomain, Cer.None)]
		public static void Assert(string message, string detailMessage)
		{
			try
			{
				GlobalLog.Logobject.DumpArray(false);
			}
			finally
			{
				UnsafeNclNativeMethods.DebugBreak();
				Debugger.Break();
			}
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x0005FFA4 File Offset: 0x0005E1A4
		[Conditional("TRAVE")]
		public static void LeaveException(string func, Exception exception)
		{
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x0005FFA6 File Offset: 0x0005E1A6
		[Conditional("TRAVE")]
		public static void Leave(string func)
		{
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x0005FFA8 File Offset: 0x0005E1A8
		[Conditional("TRAVE")]
		public static void Leave(string func, string result)
		{
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x0005FFAA File Offset: 0x0005E1AA
		[Conditional("TRAVE")]
		public static void Leave(string func, int returnval)
		{
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x0005FFAC File Offset: 0x0005E1AC
		[Conditional("TRAVE")]
		public static void Leave(string func, bool returnval)
		{
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x0005FFAE File Offset: 0x0005E1AE
		[Conditional("TRAVE")]
		public static void DumpArray()
		{
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x0005FFB0 File Offset: 0x0005E1B0
		[Conditional("TRAVE")]
		public static void Dump(byte[] buffer)
		{
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x0005FFB2 File Offset: 0x0005E1B2
		[Conditional("TRAVE")]
		public static void Dump(byte[] buffer, int length)
		{
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x0005FFB4 File Offset: 0x0005E1B4
		[Conditional("TRAVE")]
		public static void Dump(byte[] buffer, int offset, int length)
		{
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x0005FFB6 File Offset: 0x0005E1B6
		[Conditional("TRAVE")]
		public static void Dump(IntPtr buffer, int offset, int length)
		{
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x0005FFB8 File Offset: 0x0005E1B8
		[Conditional("DEBUG")]
		internal static void DebugAddRequest(HttpWebRequest request, Connection connection, int flags)
		{
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x0005FFBA File Offset: 0x0005E1BA
		[Conditional("DEBUG")]
		internal static void DebugRemoveRequest(HttpWebRequest request)
		{
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x0005FFBC File Offset: 0x0005E1BC
		[Conditional("DEBUG")]
		internal static void DebugUpdateRequest(HttpWebRequest request, Connection connection, int flags)
		{
		}

		// Token: 0x0400145F RID: 5215
		private static BaseLoggingObject Logobject = GlobalLog.LoggingInitialize();
	}
}
