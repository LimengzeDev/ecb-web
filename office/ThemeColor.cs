using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000159 RID: 345
	[DefaultMember("RGB")]
	[Guid("000C03A1-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[ComImport]
	public interface ThemeColor : _IMsoDispObj
	{
		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06000B6C RID: 2924
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06000B6D RID: 2925
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06000B6E RID: 2926
		// (set) Token: 0x06000B6F RID: 2927
		[ComAliasName("Microsoft.Office.Core.MsoRGBType")]
		[DispId(0)]
		[IndexerName("RGB")]
		int RGB { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("Microsoft.Office.Core.MsoRGBType")] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("Microsoft.Office.Core.MsoRGBType")] [param: In] set; }

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06000B70 RID: 2928
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06000B71 RID: 2929
		[DispId(1610809347)]
		MsoThemeColorSchemeIndex ThemeColorSchemeIndex { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
