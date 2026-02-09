using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001CD RID: 461
	[DefaultMember("Item")]
	[Guid("000C03C2-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface RulerLevels2 : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x060010A6 RID: 4262
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x060010A7 RID: 4263
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x060010A8 RID: 4264
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x060010A9 RID: 4265
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060010AA RID: 4266
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		RulerLevel2 Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060010AB RID: 4267
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
