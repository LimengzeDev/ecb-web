using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000161 RID: 353
	[Guid("000209AC-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Dictionaries : IEnumerable
	{
		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06001055 RID: 4181
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06001056 RID: 4182
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06001057 RID: 4183
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001058 RID: 4184
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06001059 RID: 4185
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x0600105A RID: 4186
		[DispId(2)]
		int Maximum { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x0600105B RID: 4187
		// (set) Token: 0x0600105C RID: 4188
		[DispId(3)]
		Dictionary ActiveCustomDictionary { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170008F6 RID: 2294
		[DispId(0)]
		Dictionary this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600105E RID: 4190
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Dictionary Add([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x0600105F RID: 4191
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearAll();
	}
}
