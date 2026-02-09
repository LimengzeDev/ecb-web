using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200015C RID: 348
	[TypeLibType(4160)]
	[DefaultMember("Item")]
	[Guid("000C03A4-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ThemeFonts : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06000B80 RID: 2944
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06000B81 RID: 2945
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06000B82 RID: 2946
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06000B83 RID: 2947
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000B84 RID: 2948
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ThemeFont Item([In] MsoFontLanguageIndex Index);

		// Token: 0x06000B85 RID: 2949
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
