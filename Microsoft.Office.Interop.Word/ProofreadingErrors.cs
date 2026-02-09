using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200016A RID: 362
	[Guid("000209BB-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ProofreadingErrors : IEnumerable
	{
		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06001239 RID: 4665
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x0600123A RID: 4666
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x0600123B RID: 4667
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600123C RID: 4668
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x0600123D RID: 4669
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x0600123E RID: 4670
		[DispId(2)]
		WdProofreadingErrorType Type { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009F3 RID: 2547
		[DispId(0)]
		Range this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
