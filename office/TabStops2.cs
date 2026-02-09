using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001C9 RID: 457
	[DefaultMember("Item")]
	[Guid("000C03BA-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TabStops2 : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06001090 RID: 4240
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06001091 RID: 4241
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001092 RID: 4242
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TabStop2 Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06001093 RID: 4243
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001094 RID: 4244
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TabStop2 Add([In] MsoTabStopType Type, [In] float Position);

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06001095 RID: 4245
		[DispId(3)]
		int Count { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06001096 RID: 4246
		// (set) Token: 0x06001097 RID: 4247
		[DispId(4)]
		float DefaultSpacing { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001098 RID: 4248
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
