using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000183 RID: 387
	[TypeLibType(4112)]
	[Guid("0002443C-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[ComImport]
	public interface IGroupShapes : IEnumerable
	{
		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x06001B9B RID: 7067
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x06001B9C RID: 7068
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x06001B9D RID: 7069
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06001B9E RID: 7070
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001B9F RID: 7071
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001BA0 RID: 7072
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape _Default([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001BA1 RID: 7073
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06001BA2 RID: 7074
		[DispId(197)]
		ShapeRange Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
