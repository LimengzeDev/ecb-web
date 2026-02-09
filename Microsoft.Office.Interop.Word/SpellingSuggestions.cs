using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200015F RID: 351
	[Guid("000209AA-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SpellingSuggestions : IEnumerable
	{
		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x0600104A RID: 4170
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x0600104B RID: 4171
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x0600104C RID: 4172
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600104D RID: 4173
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x0600104E RID: 4174
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x0600104F RID: 4175
		[DispId(2)]
		WdSpellingErrorType SpellingErrorType { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008EB RID: 2283
		[DispId(0)]
		SpellingSuggestion this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
