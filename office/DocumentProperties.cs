using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000076 RID: 118
	[Guid("2DF8D04D-5BFA-101B-BDE5-00AA0044DE52")]
	[TypeLibType(4096)]
	[ComImport]
	public interface DocumentProperties : IEnumerable
	{
		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000501 RID: 1281
		[DispId(1)]
		object Parent { [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002C8 RID: 712
		[DispId(0)]
		DocumentProperty this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[LCIDConversion(1)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000503 RID: 1283
		[DispId(4)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000504 RID: 1284
		[LCIDConversion(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DocumentProperty Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] bool LinkToContent, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Value, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LinkSource);

		// Token: 0x06000505 RID: 1285
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000506 RID: 1286
		[DispId(1610743813)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000507 RID: 1287
		[DispId(1610743814)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
