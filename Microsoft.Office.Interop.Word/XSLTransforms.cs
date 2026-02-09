using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000265 RID: 613
	[TypeLibType(4288)]
	[Guid("C774F5EA-A539-4284-A1BE-30AEC052D899")]
	[ComImport]
	public interface XSLTransforms : IEnumerable
	{
		// Token: 0x06001BBB RID: 7099
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x06001BBC RID: 7100
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x06001BBD RID: 7101
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x06001BBE RID: 7102
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x06001BBF RID: 7103
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E3B RID: 3643
		[DispId(0)]
		XSLTransform this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001BC1 RID: 7105
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		XSLTransform Add([MarshalAs(UnmanagedType.BStr)] [In] string Location, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Alias, [In] bool InstallForAllUsers = false);
	}
}
