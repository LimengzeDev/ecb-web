using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000251 RID: 593
	[Guid("F2B60A10-DED5-46FB-A914-3C6F4EBB6451")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SmartTagRecognizers : IEnumerable
	{
		// Token: 0x06001AFE RID: 6910
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06001AFF RID: 6911
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x06001B00 RID: 6912
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06001B01 RID: 6913
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06001B02 RID: 6914
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DAA RID: 3498
		[DispId(0)]
		SmartTagRecognizer this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001B04 RID: 6916
		[DispId(1003)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReloadRecognizers();
	}
}
