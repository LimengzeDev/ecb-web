using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000A6 RID: 166
	[TypeLibType(4304)]
	[DefaultMember("State")]
	[Guid("000C0356-0000-0000-C000-000000000046")]
	[ComImport]
	public interface HTMLProject : _IMsoDispObj
	{
		// Token: 0x1700039C RID: 924
		// (get) Token: 0x060006A0 RID: 1696
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x060006A1 RID: 1697
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x060006A2 RID: 1698
		[DispId(0)]
		[IndexerName("State")]
		MsoHTMLProjectState State { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060006A3 RID: 1699
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshProject([In] bool Refresh = true);

		// Token: 0x060006A4 RID: 1700
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshDocument([In] bool Refresh = true);

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x060006A5 RID: 1701
		[DispId(3)]
		HTMLProjectItems HTMLProjectItems { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x060006A6 RID: 1702
		[DispId(4)]
		object Parent { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060006A7 RID: 1703
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open([In] MsoHTMLProjectOpen OpenKind = (MsoHTMLProjectOpen)0);
	}
}
