using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000156 RID: 342
	[Guid("000209B6-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface GroupShapes : IEnumerable
	{
		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06000EE0 RID: 3808
		[DispId(8000)]
		Application Application { [DispId(8000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06000EE1 RID: 3809
		[DispId(8001)]
		int Creator { [DispId(8001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06000EE2 RID: 3810
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06000EE3 RID: 3811
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000EE4 RID: 3812
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000822 RID: 2082
		[DispId(0)]
		Shape this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000EE6 RID: 3814
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Range([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);
	}
}
