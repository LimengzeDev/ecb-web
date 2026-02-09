using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200015F RID: 351
	[TypeLibType(4160)]
	[Guid("000C03A0-0000-0000-C000-000000000046")]
	[ComImport]
	public interface OfficeTheme : _IMsoDispObj
	{
		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06000B91 RID: 2961
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06000B92 RID: 2962
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06000B93 RID: 2963
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06000B94 RID: 2964
		[DispId(2)]
		ThemeColorScheme ThemeColorScheme { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06000B95 RID: 2965
		[DispId(3)]
		ThemeFontScheme ThemeFontScheme { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06000B96 RID: 2966
		[DispId(4)]
		ThemeEffectScheme ThemeEffectScheme { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
