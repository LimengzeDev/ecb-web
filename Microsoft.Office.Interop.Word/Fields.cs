using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000105 RID: 261
	[TypeLibType(4288)]
	[Guid("00020930-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Fields : IEnumerable
	{
		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x0600091F RID: 2335
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000920 RID: 2336
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000921 RID: 2337
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000922 RID: 2338
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000923 RID: 2339
		// (set) Token: 0x06000924 RID: 2340
		[DispId(2)]
		int Locked { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000925 RID: 2341
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170004E7 RID: 1255
		[DispId(0)]
		Field this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000927 RID: 2343
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleShowCodes();

		// Token: 0x06000928 RID: 2344
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Update();

		// Token: 0x06000929 RID: 2345
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unlink();

		// Token: 0x0600092A RID: 2346
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateSource();

		// Token: 0x0600092B RID: 2347
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PreserveFormatting);
	}
}
