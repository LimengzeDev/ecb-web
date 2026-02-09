using System;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Permissions;

// Token: 0x0200002D RID: 45
[ComVisible(false)]
internal static class Bid
{
	// Token: 0x060000AE RID: 174 RVA: 0x00037608 File Offset: 0x00036A08
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal static void PoolerTrace(string fmtPrintfW, int a1)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Pooling) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1);
		}
	}

	// Token: 0x060000AF RID: 175 RVA: 0x0003764C File Offset: 0x00036A4C
	internal static void PoolerTrace(string fmtPrintfW, int a1, int a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Pooling) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2);
		}
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00037690 File Offset: 0x00036A90
	internal static void PoolerTrace(string fmtPrintfW, int a1, int a2, int a3)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Pooling) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3);
		}
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x000376D4 File Offset: 0x00036AD4
	internal static void PoolerTrace(string fmtPrintfW, int a1, int a2, int a3, int a4)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Pooling) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3, a4);
		}
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x0003771C File Offset: 0x00036B1C
	internal static void PoolerTrace(string fmtPrintfW, int a1, Exception a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Pooling) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2.ToString());
		}
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x00037764 File Offset: 0x00036B64
	internal static void PoolerScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Pooling) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x000377B0 File Offset: 0x00036BB0
	internal static void NotificationsScopeEnter(out IntPtr hScp, string fmtPrintfW, string fmtPrintfW2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, fmtPrintfW2);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x000377FC File Offset: 0x00036BFC
	internal static void NotificationsScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00037848 File Offset: 0x00036C48
	internal static void NotificationsScopeEnter(out IntPtr hScp, string fmtPrintfW, string fmtPrintfW2, string fmtPrintfW3)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, fmtPrintfW2, fmtPrintfW3);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00037894 File Offset: 0x00036C94
	internal static void NotificationsScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1, string fmtPrintfW2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1, fmtPrintfW2);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x000378E0 File Offset: 0x00036CE0
	internal static void NotificationsScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1, int a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1, a2);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x0003792C File Offset: 0x00036D2C
	internal static void NotificationsScopeEnter(out IntPtr hScp, string fmtPrintfW, string fmtPrintfW2, string fmtPrintfW3, string fmtPrintfW4)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, fmtPrintfW2, fmtPrintfW3, fmtPrintfW4);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000BA RID: 186 RVA: 0x0003797C File Offset: 0x00036D7C
	internal static void NotificationsScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1, string fmtPrintfW2, int a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1, fmtPrintfW2, a2);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000BB RID: 187 RVA: 0x000379CC File Offset: 0x00036DCC
	internal static void NotificationsScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1, string fmtPrintfW2, string fmtPrintfW3, int a4)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1, fmtPrintfW2, fmtPrintfW3, a4);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00037A1C File Offset: 0x00036E1C
	internal static void NotificationsTrace(string fmtPrintfW)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW);
		}
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00037A5C File Offset: 0x00036E5C
	internal static void NotificationsTrace(string fmtPrintfW, string fmtPrintfW2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, fmtPrintfW2);
		}
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00037AA0 File Offset: 0x00036EA0
	internal static void NotificationsTrace(string fmtPrintfW, int a1)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1);
		}
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00037AE4 File Offset: 0x00036EE4
	internal static void NotificationsTrace(string fmtPrintfW, bool a1)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1);
		}
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00037B28 File Offset: 0x00036F28
	internal static void NotificationsTrace(string fmtPrintfW, string fmtPrintfW2, int a1)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, fmtPrintfW2, a1);
		}
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00037B6C File Offset: 0x00036F6C
	internal static void NotificationsTrace(string fmtPrintfW, int a1, string fmtPrintfW2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, fmtPrintfW2);
		}
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00037BB0 File Offset: 0x00036FB0
	internal static void NotificationsTrace(string fmtPrintfW, int a1, int a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2);
		}
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00037BF4 File Offset: 0x00036FF4
	internal static void NotificationsTrace(string fmtPrintfW, int a1, bool a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2);
		}
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x00037C38 File Offset: 0x00037038
	internal static void NotificationsTrace(string fmtPrintfW, string a1, string a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2);
		}
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00037C7C File Offset: 0x0003707C
	internal static void NotificationsTrace(string fmtPrintfW, string fmtPrintfW2, string fmtPrintfW3, int a1)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, fmtPrintfW2, fmtPrintfW3, (long)a1);
		}
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x00037CC0 File Offset: 0x000370C0
	internal static void NotificationsTrace(string fmtPrintfW, bool a1, string fmtPrintfW2, string fmtPrintfW3, string fmtPrintfW4)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, fmtPrintfW2, fmtPrintfW3, fmtPrintfW4);
		}
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00037D08 File Offset: 0x00037108
	internal static void NotificationsTrace(string fmtPrintfW, int a1, string fmtPrintfW2, string fmtPrintfW3, string fmtPrintfW4)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Dependency) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, fmtPrintfW2, fmtPrintfW3, fmtPrintfW4);
		}
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x00037D50 File Offset: 0x00037150
	internal static void CorrelationTrace(string fmtPrintfW, int a1)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Correlation) != Bid.ApiGroup.Off && (Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			ActivityCorrelator.ActivityId activityId = ActivityCorrelator.Next();
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, activityId.ToString());
		}
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x00037DA8 File Offset: 0x000371A8
	internal static void CorrelationTrace(string fmtPrintfW)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Correlation) != Bid.ApiGroup.Off && (Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			ActivityCorrelator.ActivityId activityId = ActivityCorrelator.Next();
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, activityId.ToString());
		}
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00037E00 File Offset: 0x00037200
	internal static void CorrelationTrace(string fmtPrintfW, int a1, int a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Correlation) != Bid.ApiGroup.Off && (Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			ActivityCorrelator.ActivityId activityId = ActivityCorrelator.Next();
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, activityId.ToString());
		}
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00037E58 File Offset: 0x00037258
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal static void TraceSqlReturn(string fmtPrintfW, ODBC32.RetCode a1)
	{
		if ((a1 != ODBC32.RetCode.SUCCESS || (Bid.modFlags & Bid.ApiGroup.StatusOk) != Bid.ApiGroup.Off) && (Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, (int)a1);
		}
	}

	// Token: 0x060000CC RID: 204 RVA: 0x00037EA4 File Offset: 0x000372A4
	internal static void TraceSqlReturn(string fmtPrintfW, ODBC32.RetCode a1, string a2)
	{
		if ((a1 != ODBC32.RetCode.SUCCESS || (Bid.modFlags & Bid.ApiGroup.StatusOk) != Bid.ApiGroup.Off) && (Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, (int)a1, a2);
		}
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00037EF0 File Offset: 0x000372F0
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal static void Trace(string fmtPrintfW, OleDbHResult a1)
	{
		if ((a1 != OleDbHResult.S_OK || (Bid.modFlags & Bid.ApiGroup.StatusOk) != Bid.ApiGroup.Off) && (Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, (int)a1);
		}
	}

	// Token: 0x060000CE RID: 206 RVA: 0x00037F3C File Offset: 0x0003733C
	internal static void Trace(string fmtPrintfW, OleDbHResult a1, string a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, (int)a1, a2);
		}
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00037F7C File Offset: 0x0003737C
	internal static void Trace(string fmtPrintfW, OleDbHResult a1, IntPtr a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, (int)a1, a2);
		}
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00037FBC File Offset: 0x000373BC
	internal static void Trace(string fmtPrintfW, OleDbHResult a1, int a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, (int)a1, a2);
		}
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00037FFC File Offset: 0x000373FC
	internal static void Trace(string fmtPrintfW, string a1, string a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2);
		}
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x0003803C File Offset: 0x0003743C
	internal static void Trace(string fmtPrintfW, int a1, string a2, bool a3)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3);
		}
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x0003807C File Offset: 0x0003747C
	internal static void Trace(string fmtPrintfW, int a1, int a2, string a3, string a4, int a5)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3, a4, a5);
		}
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x000380C0 File Offset: 0x000374C0
	internal static void Trace(string fmtPrintfW, int a1, int a2, long a3, uint a4, int a5, uint a6, uint a7)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3, a4, a5, a6, a7);
		}
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x00038108 File Offset: 0x00037508
	internal static void ScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1, Guid a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Scope) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1, a2.ToString());
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x0003815C File Offset: 0x0003755C
	internal static void ScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1, string a2, int a3)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Scope) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1, a2, a3);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x000381A8 File Offset: 0x000375A8
	internal static void ScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1, bool a2, int a3)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Scope) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1, a2, a3);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x000381F4 File Offset: 0x000375F4
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal static void Trace(string fmtPrintfW, int a1, string a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2);
		}
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00038234 File Offset: 0x00037634
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal static void Trace(string fmtPrintfW, IntPtr a1)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1);
		}
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00038274 File Offset: 0x00037674
	internal static void Trace(string fmtPrintfW, int a1)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1);
		}
	}

	// Token: 0x060000DB RID: 219 RVA: 0x000382B4 File Offset: 0x000376B4
	internal static void Trace(string fmtPrintfW, int a1, int a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2);
		}
	}

	// Token: 0x060000DC RID: 220 RVA: 0x000382F4 File Offset: 0x000376F4
	internal static void Trace(string fmtPrintfW, int a1, IntPtr a2, IntPtr a3)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3);
		}
	}

	// Token: 0x060000DD RID: 221 RVA: 0x00038334 File Offset: 0x00037734
	internal static void Trace(string fmtPrintfW, int a1, IntPtr a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2);
		}
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00038374 File Offset: 0x00037774
	internal static void Trace(string fmtPrintfW, int a1, string a2, string a3)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3);
		}
	}

	// Token: 0x060000DF RID: 223 RVA: 0x000383B4 File Offset: 0x000377B4
	internal static void Trace(string fmtPrintfW, int a1, string a2, int a3)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3);
		}
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x000383F4 File Offset: 0x000377F4
	internal static void Trace(string fmtPrintfW, int a1, string a2, string a3, int a4)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3, a4);
		}
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x00038438 File Offset: 0x00037838
	internal static void Trace(string fmtPrintfW, int a1, int a2, int a3, string a4, string a5, int a6)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3, a4, a5, a6);
		}
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x00038480 File Offset: 0x00037880
	internal static void Trace(string fmtPrintfW, int a1, int a2, int a3)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3);
		}
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x000384C0 File Offset: 0x000378C0
	internal static void Trace(string fmtPrintfW, int a1, bool a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2);
		}
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00038500 File Offset: 0x00037900
	internal static void Trace(string fmtPrintfW, int a1, int a2, int a3, int a4)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3, a4);
		}
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00038544 File Offset: 0x00037944
	internal static void Trace(string fmtPrintfW, int a1, int a2, bool a3)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3);
		}
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00038584 File Offset: 0x00037984
	internal static void Trace(string fmtPrintfW, int a1, int a2, int a3, int a4, int a5, int a6, int a7)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3, a4, a5, a6, a7);
		}
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x000385CC File Offset: 0x000379CC
	internal static void Trace(string fmtPrintfW, int a1, string a2, int a3, int a4, bool a5)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3, a4, a5);
		}
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x00038610 File Offset: 0x00037A10
	internal static void Trace(string fmtPrintfW, int a1, long a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2);
		}
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00038650 File Offset: 0x00037A50
	internal static void Trace(string fmtPrintfW, int a1, int a2, long a3)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3);
		}
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00038690 File Offset: 0x00037A90
	internal static void Trace(string fmtPrintfW, int a1, string a2, string a3, string a4, int a5, long a6)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3, a4, a5, a6);
		}
	}

	// Token: 0x060000EB RID: 235 RVA: 0x000386D8 File Offset: 0x00037AD8
	internal static void Trace(string fmtPrintfW, int a1, long a2, int a3, int a4)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3, a4);
		}
	}

	// Token: 0x060000EC RID: 236 RVA: 0x0003871C File Offset: 0x00037B1C
	internal static void Trace(string fmtPrintfW, int a1, int a2, long a3, int a4)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3, a4);
		}
	}

	// Token: 0x060000ED RID: 237 RVA: 0x00038760 File Offset: 0x00037B60
	internal static void Trace(string fmtPrintfW, int a1, int a2, int a3, int a4, string a5, string a6, string a7, int a8)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3, a4, a5, a6, a7, a8);
		}
	}

	// Token: 0x060000EE RID: 238 RVA: 0x000387AC File Offset: 0x00037BAC
	internal static void Trace(string fmtPrintfW, int a1, int a2, string a3, string a4)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1, a2, a3, a4);
		}
	}

	// Token: 0x060000EF RID: 239 RVA: 0x000387F0 File Offset: 0x00037BF0
	internal static void ScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1, string a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Scope) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1, a2);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00038838 File Offset: 0x00037C38
	internal static void ScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1, bool a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Scope) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1, a2);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x00038880 File Offset: 0x00037C80
	internal static void ScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1, int a2, string a3)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Scope) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1, a2, a3);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x000388CC File Offset: 0x00037CCC
	internal static void ScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1, string a2, bool a3)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Scope) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1, a2, a3);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00038918 File Offset: 0x00037D18
	internal static void ScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1, int a2, bool a3)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Scope) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1, a2, a3);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00038964 File Offset: 0x00037D64
	internal static void ScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1, int a2, int a3, string a4)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Scope) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1, a2, a3, a4);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x000389B0 File Offset: 0x00037DB0
	internal static void ScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1, int a2, int a3)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Scope) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1, a2, a3);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x000389FC File Offset: 0x00037DFC
	internal static void ScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1, int a2, bool a3, int a4)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Scope) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1, a2, a3, a4);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x060000F7 RID: 247 RVA: 0x00038A48 File Offset: 0x00037E48
	internal static bool TraceOn
	{
		get
		{
			return (Bid.modFlags & Bid.ApiGroup.Trace) > Bid.ApiGroup.Off;
		}
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x060000F8 RID: 248 RVA: 0x00038A60 File Offset: 0x00037E60
	internal static bool ScopeOn
	{
		get
		{
			return (Bid.modFlags & Bid.ApiGroup.Scope) > Bid.ApiGroup.Off;
		}
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x060000F9 RID: 249 RVA: 0x00038A78 File Offset: 0x00037E78
	internal static bool AdvancedOn
	{
		get
		{
			return (Bid.modFlags & Bid.ApiGroup.Advanced) > Bid.ApiGroup.Off;
		}
	}

	// Token: 0x060000FA RID: 250 RVA: 0x00038A94 File Offset: 0x00037E94
	internal static bool IsOn(Bid.ApiGroup flag)
	{
		return (Bid.modFlags & flag) > Bid.ApiGroup.Off;
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x060000FB RID: 251 RVA: 0x00038AAC File Offset: 0x00037EAC
	internal static IntPtr NoData
	{
		get
		{
			return Bid.__noData;
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x060000FC RID: 252 RVA: 0x00038AC0 File Offset: 0x00037EC0
	internal static IntPtr ID
	{
		get
		{
			return Bid.modID;
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x060000FD RID: 253 RVA: 0x00038AD4 File Offset: 0x00037ED4
	internal static bool IsInitialized
	{
		get
		{
			return Bid.modID != Bid.NoData;
		}
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00038AF0 File Offset: 0x00037EF0
	internal static void PutStr(string str)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.PutStr(Bid.modID, UIntPtr.Zero, (UIntPtr)0U, str);
		}
	}

	// Token: 0x060000FF RID: 255 RVA: 0x00038B30 File Offset: 0x00037F30
	internal static void Trace(string strConst)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, strConst);
		}
	}

	// Token: 0x06000100 RID: 256 RVA: 0x00038B6C File Offset: 0x00037F6C
	internal static void TraceEx(uint flags, string strConst)
	{
		if (Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, (UIntPtr)flags, strConst);
		}
	}

	// Token: 0x06000101 RID: 257 RVA: 0x00038BA0 File Offset: 0x00037FA0
	internal static void Trace(string fmtPrintfW, string a1)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, fmtPrintfW, a1);
		}
	}

	// Token: 0x06000102 RID: 258 RVA: 0x00038BE0 File Offset: 0x00037FE0
	internal static void TraceEx(uint flags, string fmtPrintfW, string a1)
	{
		if (Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.Trace(Bid.modID, UIntPtr.Zero, (UIntPtr)flags, fmtPrintfW, a1);
		}
	}

	// Token: 0x06000103 RID: 259 RVA: 0x00038C18 File Offset: 0x00038018
	internal static void ScopeLeave(ref IntPtr hScp)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Scope) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			if (hScp != Bid.NoData)
			{
				Bid.NativeMethods.ScopeLeave(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, ref hScp);
				return;
			}
		}
		else
		{
			hScp = Bid.NoData;
		}
	}

	// Token: 0x06000104 RID: 260 RVA: 0x00038C6C File Offset: 0x0003806C
	internal static void ScopeEnter(out IntPtr hScp, string strConst)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Scope) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, strConst);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x06000105 RID: 261 RVA: 0x00038CB4 File Offset: 0x000380B4
	internal static void ScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Scope) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x06000106 RID: 262 RVA: 0x00038CFC File Offset: 0x000380FC
	internal static void ScopeEnter(out IntPtr hScp, string fmtPrintfW, int a1, int a2)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Scope) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.ScopeEnter(Bid.modID, UIntPtr.Zero, UIntPtr.Zero, out hScp, fmtPrintfW, a1, a2);
			return;
		}
		hScp = Bid.NoData;
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00038D44 File Offset: 0x00038144
	internal static void TraceBin(string constStrHeader, byte[] buff, ushort length)
	{
		if (Bid.modID != Bid.NoData)
		{
			if (constStrHeader != null && constStrHeader.Length > 0)
			{
				Bid.NativeMethods.PutStr(Bid.modID, UIntPtr.Zero, (UIntPtr)1U, constStrHeader);
			}
			if ((ushort)buff.Length < length)
			{
				length = (ushort)buff.Length;
			}
			Bid.NativeMethods.TraceBin(Bid.modID, UIntPtr.Zero, (UIntPtr)16U, "<Trace|BLOB> %p %u\n", buff, (uint)length);
		}
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00038DB0 File Offset: 0x000381B0
	internal static void TraceBinEx(byte[] buff, ushort length)
	{
		if (Bid.modID != Bid.NoData)
		{
			if ((ushort)buff.Length < length)
			{
				length = (ushort)buff.Length;
			}
			Bid.NativeMethods.TraceBin(Bid.modID, UIntPtr.Zero, (UIntPtr)16U, "<Trace|BLOB> %p %u\n", buff, (uint)length);
		}
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00038DF8 File Offset: 0x000381F8
	internal static Bid.ApiGroup SetApiGroupBits(Bid.ApiGroup mask, Bid.ApiGroup bits)
	{
		object setBitsLock = Bid._setBitsLock;
		Bid.ApiGroup result;
		lock (setBitsLock)
		{
			Bid.ApiGroup apiGroup = Bid.modFlags;
			if (mask != Bid.ApiGroup.Off)
			{
				Bid.modFlags ^= ((bits ^ apiGroup) & mask);
			}
			result = apiGroup;
		}
		return result;
	}

	// Token: 0x0600010A RID: 266 RVA: 0x00038E5C File Offset: 0x0003825C
	internal static bool AddMetaText(string metaStr)
	{
		if (Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.AddMetaText(Bid.modID, Bid.DefaultCmdSpace, Bid.CtlCmd.AddMetaText, IntPtr.Zero, metaStr, IntPtr.Zero);
		}
		return true;
	}

	// Token: 0x0600010B RID: 267 RVA: 0x00038E9C File Offset: 0x0003829C
	[Conditional("DEBUG")]
	internal static void DTRACE(string strConst)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.PutStr(Bid.modID, UIntPtr.Zero, (UIntPtr)1U, strConst);
		}
	}

	// Token: 0x0600010C RID: 268 RVA: 0x00038EDC File Offset: 0x000382DC
	[Conditional("DEBUG")]
	internal static void DTRACE(string clrFormatString, params object[] args)
	{
		if ((Bid.modFlags & Bid.ApiGroup.Trace) != Bid.ApiGroup.Off && Bid.modID != Bid.NoData)
		{
			Bid.NativeMethods.PutStr(Bid.modID, UIntPtr.Zero, (UIntPtr)1U, string.Format(CultureInfo.CurrentCulture, clrFormatString, args));
		}
	}

	// Token: 0x0600010D RID: 269 RVA: 0x00038F24 File Offset: 0x00038324
	[Conditional("DEBUG")]
	internal static void DASSERT(bool condition)
	{
		if (!condition)
		{
			System.Diagnostics.Trace.Assert(false);
		}
	}

	// Token: 0x0600010E RID: 270 RVA: 0x00038F3C File Offset: 0x0003833C
	private static void deterministicStaticInit()
	{
		Bid.__noData = (IntPtr)(-1);
		Bid.__defaultCmdSpace = (IntPtr)(-1);
		Bid.modFlags = Bid.ApiGroup.Off;
		Bid.modIdentity = string.Empty;
		Bid.ctrlCallback = new Bid.CtrlCB(Bid.SetApiGroupBits);
		Bid.cookieObject = new Bid.BindingCookie();
		Bid.hCookie = GCHandle.Alloc(Bid.cookieObject, GCHandleType.Pinned);
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x0600010F RID: 271 RVA: 0x00038F9C File Offset: 0x0003839C
	internal static IntPtr DefaultCmdSpace
	{
		get
		{
			return Bid.__defaultCmdSpace;
		}
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00038FB0 File Offset: 0x000383B0
	private static string getIdentity(Module mod)
	{
		object[] customAttributes = mod.GetCustomAttributes(typeof(BidIdentityAttribute), true);
		string result;
		if (customAttributes.Length == 0)
		{
			result = mod.Name;
		}
		else
		{
			result = ((BidIdentityAttribute)customAttributes[0]).IdentityString;
		}
		return result;
	}

	// Token: 0x06000111 RID: 273 RVA: 0x00038FEC File Offset: 0x000383EC
	private static string getAppDomainFriendlyName()
	{
		string text = AppDomain.CurrentDomain.FriendlyName;
		if (text == null || text.Length <= 0)
		{
			text = "AppDomain.H" + AppDomain.CurrentDomain.GetHashCode();
		}
		return VersioningHelper.MakeVersionSafeName(text, ResourceScope.Machine, ResourceScope.AppDomain);
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00039034 File Offset: 0x00038434
	[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
	private static string getModulePath(Module mod)
	{
		return mod.FullyQualifiedName;
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00039048 File Offset: 0x00038448
	private static void initEntryPoint()
	{
		Bid.NativeMethods.DllBidInitialize();
		Module manifestModule = Assembly.GetExecutingAssembly().ManifestModule;
		Bid.modIdentity = Bid.getIdentity(manifestModule);
		Bid.modID = Bid.NoData;
		string appDomainFriendlyName = Bid.getAppDomainFriendlyName();
		Bid.BIDEXTINFO bidextinfo = new Bid.BIDEXTINFO(Marshal.GetHINSTANCE(manifestModule), Bid.getModulePath(manifestModule), appDomainFriendlyName, Bid.hCookie.AddrOfPinnedObject());
		Bid.NativeMethods.DllBidEntryPoint(ref Bid.modID, 9210, Bid.modIdentity, 3489660928U, ref Bid.modFlags, Bid.ctrlCallback, ref bidextinfo, IntPtr.Zero, IntPtr.Zero);
		if (Bid.modID != Bid.NoData)
		{
			object[] customAttributes = manifestModule.GetCustomAttributes(typeof(BidMetaTextAttribute), true);
			foreach (object obj in customAttributes)
			{
				Bid.AddMetaText(((BidMetaTextAttribute)obj).MetaText);
			}
			Bid.Trace("<ds.Bid|Info> VersionSafeName='%ls'\n", appDomainFriendlyName);
		}
	}

	// Token: 0x06000114 RID: 276 RVA: 0x00039124 File Offset: 0x00038524
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	private static void doneEntryPoint()
	{
		if (Bid.modID == Bid.NoData)
		{
			Bid.modFlags = Bid.ApiGroup.Off;
			return;
		}
		try
		{
			Bid.NativeMethods.DllBidEntryPoint(ref Bid.modID, 0, IntPtr.Zero, 3489660928U, ref Bid.modFlags, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
			Bid.NativeMethods.DllBidFinalize();
		}
		catch
		{
			Bid.modFlags = Bid.ApiGroup.Off;
		}
		finally
		{
			Bid.cookieObject.Invalidate();
			Bid.modID = Bid.NoData;
			Bid.modFlags = Bid.ApiGroup.Off;
		}
	}

	// Token: 0x06000115 RID: 277 RVA: 0x000391DC File Offset: 0x000385DC
	private static IntPtr internalInitialize()
	{
		Bid.deterministicStaticInit();
		Bid.ai = new Bid.AutoInit();
		return Bid.modID;
	}

	// Token: 0x040000AD RID: 173
	private const string dllName = "System.Data.dll";

	// Token: 0x040000AE RID: 174
	private static IntPtr __noData;

	// Token: 0x040000AF RID: 175
	private static object _setBitsLock = new object();

	// Token: 0x040000B0 RID: 176
	private static IntPtr modID = Bid.internalInitialize();

	// Token: 0x040000B1 RID: 177
	private static Bid.ApiGroup modFlags;

	// Token: 0x040000B2 RID: 178
	private static string modIdentity;

	// Token: 0x040000B3 RID: 179
	private static Bid.CtrlCB ctrlCallback;

	// Token: 0x040000B4 RID: 180
	private static Bid.BindingCookie cookieObject;

	// Token: 0x040000B5 RID: 181
	private static GCHandle hCookie;

	// Token: 0x040000B6 RID: 182
	private static IntPtr __defaultCmdSpace;

	// Token: 0x040000B7 RID: 183
	private const int BidVer = 9210;

	// Token: 0x040000B8 RID: 184
	private const uint configFlags = 3489660928U;

	// Token: 0x040000B9 RID: 185
	private static Bid.AutoInit ai;

	// Token: 0x02000336 RID: 822
	[ComVisible(false)]
	[SuppressUnmanagedCodeSecurity]
	private static class NativeMethods
	{
		// Token: 0x06003384 RID: 13188
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, int a2, string a3, string a4, int a5);

		// Token: 0x06003385 RID: 13189
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, string a2, bool a3);

		// Token: 0x06003386 RID: 13190
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, int a2, long a3, uint a4, int a5, uint a6, uint a7);

		// Token: 0x06003387 RID: 13191
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, string a1, string a2);

		// Token: 0x06003388 RID: 13192
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidScopeEnterCW")]
		internal static extern void ScopeEnter(IntPtr hID, UIntPtr src, UIntPtr info, out IntPtr hScp, string fmtPrintfW, string a1, string a2);

		// Token: 0x06003389 RID: 13193
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidScopeEnterCW")]
		internal static extern void ScopeEnter(IntPtr hID, UIntPtr src, UIntPtr info, out IntPtr hScp, string fmtPrintfW, int a1, string a2, int a3);

		// Token: 0x0600338A RID: 13194
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidScopeEnterCW")]
		internal static extern void ScopeEnter(IntPtr hID, UIntPtr src, UIntPtr info, out IntPtr hScp, string fmtPrintfW, int a1, bool a2, int a3);

		// Token: 0x0600338B RID: 13195
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidScopeEnterCW")]
		internal static extern void ScopeEnter(IntPtr hID, UIntPtr src, UIntPtr info, out IntPtr hScp, string fmtPrintfW, string a1, string a2, string a3);

		// Token: 0x0600338C RID: 13196
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidScopeEnterCW")]
		internal static extern void ScopeEnter(IntPtr hID, UIntPtr src, UIntPtr info, out IntPtr hScp, string fmtPrintfW, int a1, string a2, string a3, int a4);

		// Token: 0x0600338D RID: 13197
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, IntPtr a1);

		// Token: 0x0600338E RID: 13198
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1);

		// Token: 0x0600338F RID: 13199
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, bool a1);

		// Token: 0x06003390 RID: 13200
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, string fmtPrintfW2, int a1);

		// Token: 0x06003391 RID: 13201
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, string a2);

		// Token: 0x06003392 RID: 13202
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, int a2, string a3);

		// Token: 0x06003393 RID: 13203
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, int a2);

		// Token: 0x06003394 RID: 13204
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, IntPtr a2, IntPtr a3);

		// Token: 0x06003395 RID: 13205
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, IntPtr a2);

		// Token: 0x06003396 RID: 13206
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, string a2, string a3);

		// Token: 0x06003397 RID: 13207
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, string a2, int a3);

		// Token: 0x06003398 RID: 13208
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, string a2, string a3, int a4);

		// Token: 0x06003399 RID: 13209
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, int a2, int a3, string a4, string a5, int a6);

		// Token: 0x0600339A RID: 13210
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, int a2, int a3);

		// Token: 0x0600339B RID: 13211
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, bool a2);

		// Token: 0x0600339C RID: 13212
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, string a2, string a3, string a4);

		// Token: 0x0600339D RID: 13213
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, bool a1, string a2, string a3, string a4);

		// Token: 0x0600339E RID: 13214
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, int a2, int a3, int a4);

		// Token: 0x0600339F RID: 13215
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, int a2, bool a3);

		// Token: 0x060033A0 RID: 13216
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, int a2, int a3, int a4, int a5, int a6, int a7);

		// Token: 0x060033A1 RID: 13217
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, string a2, int a3, int a4, bool a5);

		// Token: 0x060033A2 RID: 13218
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, long a2);

		// Token: 0x060033A3 RID: 13219
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, int a2, long a3);

		// Token: 0x060033A4 RID: 13220
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW1, string fmtPrintfW2, string fmtPrintfW3, long a4);

		// Token: 0x060033A5 RID: 13221
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, string a2, string a3, string a4, int a5, long a6);

		// Token: 0x060033A6 RID: 13222
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, long a2, int a3, int a4);

		// Token: 0x060033A7 RID: 13223
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, int a2, long a3, int a4);

		// Token: 0x060033A8 RID: 13224
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, int a2, int a3, int a4, string a5, string a6, string a7, int a8);

		// Token: 0x060033A9 RID: 13225
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, int a1, int a2, string a3, string a4);

		// Token: 0x060033AA RID: 13226
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidScopeEnterCW")]
		internal static extern void ScopeEnter(IntPtr hID, UIntPtr src, UIntPtr info, out IntPtr hScp, string fmtPrintfW, string a1);

		// Token: 0x060033AB RID: 13227
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidScopeEnterCW")]
		internal static extern void ScopeEnter(IntPtr hID, UIntPtr src, UIntPtr info, out IntPtr hScp, string fmtPrintfW, int a1, string a2);

		// Token: 0x060033AC RID: 13228
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidScopeEnterCW")]
		internal static extern void ScopeEnter(IntPtr hID, UIntPtr src, UIntPtr info, out IntPtr hScp, string fmtPrintfW, int a1, bool a2);

		// Token: 0x060033AD RID: 13229
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidScopeEnterCW")]
		internal static extern void ScopeEnter(IntPtr hID, UIntPtr src, UIntPtr info, out IntPtr hScp, string fmtPrintfW, int a1, int a2, string a3);

		// Token: 0x060033AE RID: 13230
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidScopeEnterCW")]
		internal static extern void ScopeEnter(IntPtr hID, UIntPtr src, UIntPtr info, out IntPtr hScp, string fmtPrintfW, int a1, string a2, bool a3);

		// Token: 0x060033AF RID: 13231
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidScopeEnterCW")]
		internal static extern void ScopeEnter(IntPtr hID, UIntPtr src, UIntPtr info, out IntPtr hScp, string fmtPrintfW, int a1, int a2, bool a3);

		// Token: 0x060033B0 RID: 13232
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidScopeEnterCW")]
		internal static extern void ScopeEnter(IntPtr hID, UIntPtr src, UIntPtr info, out IntPtr hScp, string fmtPrintfW, int a1, int a2, int a3, string a4);

		// Token: 0x060033B1 RID: 13233
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidScopeEnterCW")]
		internal static extern void ScopeEnter(IntPtr hID, UIntPtr src, UIntPtr info, out IntPtr hScp, string fmtPrintfW, int a1, int a2, int a3);

		// Token: 0x060033B2 RID: 13234
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidScopeEnterCW")]
		internal static extern void ScopeEnter(IntPtr hID, UIntPtr src, UIntPtr info, out IntPtr hScp, string fmtPrintfW, int a1, int a2, bool a3, int a4);

		// Token: 0x060033B3 RID: 13235
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, EntryPoint = "DllBidPutStrW")]
		internal static extern void PutStr(IntPtr hID, UIntPtr src, UIntPtr info, string str);

		// Token: 0x060033B4 RID: 13236
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string strConst);

		// Token: 0x060033B5 RID: 13237
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void Trace(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, string a1);

		// Token: 0x060033B6 RID: 13238
		[DllImport("System.Data.dll", EntryPoint = "DllBidScopeLeave")]
		internal static extern void ScopeLeave(IntPtr hID, UIntPtr src, UIntPtr info, ref IntPtr hScp);

		// Token: 0x060033B7 RID: 13239
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidScopeEnterCW")]
		internal static extern void ScopeEnter(IntPtr hID, UIntPtr src, UIntPtr info, out IntPtr hScp, string strConst);

		// Token: 0x060033B8 RID: 13240
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidScopeEnterCW")]
		internal static extern void ScopeEnter(IntPtr hID, UIntPtr src, UIntPtr info, out IntPtr hScp, string fmtPrintfW, int a1);

		// Token: 0x060033B9 RID: 13241
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidScopeEnterCW")]
		internal static extern void ScopeEnter(IntPtr hID, UIntPtr src, UIntPtr info, out IntPtr hScp, string fmtPrintfW, int a1, int a2);

		// Token: 0x060033BA RID: 13242
		[DllImport("System.Data.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, EntryPoint = "DllBidTraceCW")]
		internal static extern void TraceBin(IntPtr hID, UIntPtr src, UIntPtr info, string fmtPrintfW, byte[] buff, uint len);

		// Token: 0x060033BB RID: 13243
		[DllImport("System.Data.dll", CharSet = CharSet.Unicode, EntryPoint = "DllBidCtlProc")]
		internal static extern void AddMetaText(IntPtr hID, IntPtr cmdSpace, Bid.CtlCmd cmd, IntPtr nop1, string txtID, IntPtr nop2);

		// Token: 0x060033BC RID: 13244
		[DllImport("System.Data.dll", BestFitMapping = false, CharSet = CharSet.Ansi)]
		internal static extern void DllBidEntryPoint(ref IntPtr hID, int bInitAndVer, string sIdentity, uint propBits, ref Bid.ApiGroup pGblFlags, Bid.CtrlCB fAddr, ref Bid.BIDEXTINFO pExtInfo, IntPtr pHooks, IntPtr pHdr);

		// Token: 0x060033BD RID: 13245
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("System.Data.dll")]
		internal static extern void DllBidEntryPoint(ref IntPtr hID, int bInitAndVer, IntPtr unused1, uint propBits, ref Bid.ApiGroup pGblFlags, IntPtr unused2, IntPtr unused3, IntPtr unused4, IntPtr unused5);

		// Token: 0x060033BE RID: 13246
		[DllImport("System.Data.dll")]
		internal static extern void DllBidInitialize();

		// Token: 0x060033BF RID: 13247
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("System.Data.dll")]
		internal static extern void DllBidFinalize();
	}

	// Token: 0x02000337 RID: 823
	internal enum ApiGroup : uint
	{
		// Token: 0x04001E28 RID: 7720
		Off,
		// Token: 0x04001E29 RID: 7721
		Default,
		// Token: 0x04001E2A RID: 7722
		Trace,
		// Token: 0x04001E2B RID: 7723
		Scope = 4U,
		// Token: 0x04001E2C RID: 7724
		Perf = 8U,
		// Token: 0x04001E2D RID: 7725
		Resource = 16U,
		// Token: 0x04001E2E RID: 7726
		Memory = 32U,
		// Token: 0x04001E2F RID: 7727
		StatusOk = 64U,
		// Token: 0x04001E30 RID: 7728
		Advanced = 128U,
		// Token: 0x04001E31 RID: 7729
		Pooling = 4096U,
		// Token: 0x04001E32 RID: 7730
		Dependency = 8192U,
		// Token: 0x04001E33 RID: 7731
		StateDump = 16384U,
		// Token: 0x04001E34 RID: 7732
		Correlation = 262144U,
		// Token: 0x04001E35 RID: 7733
		MaskBid = 4095U,
		// Token: 0x04001E36 RID: 7734
		MaskUser = 4294963200U,
		// Token: 0x04001E37 RID: 7735
		MaskAll = 4294967295U
	}

	// Token: 0x02000338 RID: 824
	// (Invoke) Token: 0x060033C1 RID: 13249
	private delegate Bid.ApiGroup CtrlCB(Bid.ApiGroup mask, Bid.ApiGroup bits);

	// Token: 0x02000339 RID: 825
	[StructLayout(LayoutKind.Sequential)]
	private class BindingCookie
	{
		// Token: 0x060033C4 RID: 13252 RVA: 0x0013EC04 File Offset: 0x0013E004
		internal BindingCookie()
		{
			this._data = (IntPtr)(-1);
		}

		// Token: 0x060033C5 RID: 13253 RVA: 0x0013EC24 File Offset: 0x0013E024
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		internal void Invalidate()
		{
			this._data = (IntPtr)(-1);
		}

		// Token: 0x04001E38 RID: 7736
		internal IntPtr _data;
	}

	// Token: 0x0200033A RID: 826
	private enum CtlCmd : uint
	{
		// Token: 0x04001E3A RID: 7738
		Reverse = 1U,
		// Token: 0x04001E3B RID: 7739
		Unicode,
		// Token: 0x04001E3C RID: 7740
		DcsBase = 1073741824U,
		// Token: 0x04001E3D RID: 7741
		DcsMax = 1610612732U,
		// Token: 0x04001E3E RID: 7742
		CplBase = 1610612736U,
		// Token: 0x04001E3F RID: 7743
		CplMax = 2147483644U,
		// Token: 0x04001E40 RID: 7744
		CmdSpaceCount = 1073741824U,
		// Token: 0x04001E41 RID: 7745
		CmdSpaceEnum = 1073741828U,
		// Token: 0x04001E42 RID: 7746
		CmdSpaceQuery = 1073741832U,
		// Token: 0x04001E43 RID: 7747
		GetEventID = 1073741846U,
		// Token: 0x04001E44 RID: 7748
		ParseString = 1073741850U,
		// Token: 0x04001E45 RID: 7749
		AddExtension = 1073741854U,
		// Token: 0x04001E46 RID: 7750
		AddMetaText = 1073741858U,
		// Token: 0x04001E47 RID: 7751
		AddResHandle = 1073741862U,
		// Token: 0x04001E48 RID: 7752
		Shutdown = 1073741866U,
		// Token: 0x04001E49 RID: 7753
		LastItem
	}

	// Token: 0x0200033B RID: 827
	private struct BIDEXTINFO
	{
		// Token: 0x060033C6 RID: 13254 RVA: 0x0013EC40 File Offset: 0x0013E040
		internal BIDEXTINFO(IntPtr hMod, string modPath, string friendlyName, IntPtr cookiePtr)
		{
			this.hModule = hMod;
			this.DomainName = friendlyName;
			this.Reserved2 = 0;
			this.Reserved = 0;
			this.ModulePath = modPath;
			this.ModulePathA = IntPtr.Zero;
			this.pBindCookie = cookiePtr;
		}

		// Token: 0x04001E4A RID: 7754
		private IntPtr hModule;

		// Token: 0x04001E4B RID: 7755
		[MarshalAs(UnmanagedType.LPWStr)]
		private string DomainName;

		// Token: 0x04001E4C RID: 7756
		private int Reserved2;

		// Token: 0x04001E4D RID: 7757
		private int Reserved;

		// Token: 0x04001E4E RID: 7758
		[MarshalAs(UnmanagedType.LPWStr)]
		private string ModulePath;

		// Token: 0x04001E4F RID: 7759
		private IntPtr ModulePathA;

		// Token: 0x04001E50 RID: 7760
		private IntPtr pBindCookie;
	}

	// Token: 0x0200033C RID: 828
	private sealed class AutoInit : SafeHandle
	{
		// Token: 0x060033C7 RID: 13255 RVA: 0x0013EC84 File Offset: 0x0013E084
		internal AutoInit() : base(IntPtr.Zero, true)
		{
			Bid.initEntryPoint();
			this._bInitialized = true;
		}

		// Token: 0x060033C8 RID: 13256 RVA: 0x0013ECAC File Offset: 0x0013E0AC
		protected override bool ReleaseHandle()
		{
			this._bInitialized = false;
			Bid.doneEntryPoint();
			return true;
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x060033C9 RID: 13257 RVA: 0x0013ECC8 File Offset: 0x0013E0C8
		public override bool IsInvalid
		{
			get
			{
				return !this._bInitialized;
			}
		}

		// Token: 0x04001E51 RID: 7761
		private bool _bInitialized;
	}
}
