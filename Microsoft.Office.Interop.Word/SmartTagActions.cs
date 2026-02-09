using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200024F RID: 591
	[Guid("CDE12CD8-767B-4757-8A31-13029A086305")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SmartTagActions : IEnumerable
	{
		// Token: 0x06001AEF RID: 6895
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06001AF0 RID: 6896
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06001AF1 RID: 6897
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x06001AF2 RID: 6898
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x06001AF3 RID: 6899
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D9E RID: 3486
		[DispId(0)]
		SmartTagAction this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001AF5 RID: 6901
		[DispId(1003)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReloadActions();
	}
}
