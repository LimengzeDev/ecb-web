using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200015A RID: 346
	[Guid("000C03A2-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[DefaultMember("Colors")]
	[ComImport]
	public interface ThemeColorScheme : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06000B72 RID: 2930
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06000B73 RID: 2931
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06000B74 RID: 2932
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06000B75 RID: 2933
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000B76 RID: 2934
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ThemeColor Colors([In] MsoThemeColorSchemeIndex Index);

		// Token: 0x06000B77 RID: 2935
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000B78 RID: 2936
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Load([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x06000B79 RID: 2937
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x06000B7A RID: 2938
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: ComAliasName("Microsoft.Office.Core.MsoRGBType")]
		int GetCustomColor([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
