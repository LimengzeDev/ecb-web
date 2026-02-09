using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000163 RID: 355
	[TypeLibType(4112)]
	[Guid("0002085B-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IAxes : IEnumerable
	{
		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x0600189B RID: 6299
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x0600189C RID: 6300
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x0600189D RID: 6301
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x0600189E RID: 6302
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600189F RID: 6303
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Axis Item([In] XlAxisType Type, [In] XlAxisGroup AxisGroup = XlAxisGroup.xlPrimary);

		// Token: 0x060018A0 RID: 6304
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
