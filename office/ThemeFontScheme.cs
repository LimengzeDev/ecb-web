using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200015D RID: 349
	[Guid("000C03A5-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[ComImport]
	public interface ThemeFontScheme : _IMsoDispObj
	{
		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06000B86 RID: 2950
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06000B87 RID: 2951
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06000B88 RID: 2952
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000B89 RID: 2953
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Load([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x06000B8A RID: 2954
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06000B8B RID: 2955
		[DispId(4)]
		ThemeFonts MinorFont { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06000B8C RID: 2956
		[DispId(5)]
		ThemeFonts MajorFont { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
