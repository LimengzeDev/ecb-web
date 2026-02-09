using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200022B RID: 555
	[Guid("799A6814-EA41-11D3-87CC-00105AA31A34")]
	[TypeLibType(4288)]
	[ComImport]
	public interface MappedDataFields : IEnumerable
	{
		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06001A35 RID: 6709
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06001A36 RID: 6710
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06001A37 RID: 6711
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06001A38 RID: 6712
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001A39 RID: 6713
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000D4B RID: 3403
		[DispId(0)]
		MappedDataField this[[In] WdMappedDataFields Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
