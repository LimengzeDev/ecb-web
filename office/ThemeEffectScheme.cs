using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200015E RID: 350
	[Guid("000C03A6-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[ComImport]
	public interface ThemeEffectScheme : _IMsoDispObj
	{
		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06000B8D RID: 2957
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06000B8E RID: 2958
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06000B8F RID: 2959
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000B90 RID: 2960
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Load([MarshalAs(UnmanagedType.BStr)] [In] string FileName);
	}
}
