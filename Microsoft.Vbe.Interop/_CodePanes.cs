using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200004B RID: 75
	[DefaultMember("Item")]
	[Guid("0002E172-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _CodePanes : IEnumerable
	{
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600018A RID: 394
		[DispId(1610743808)]
		VBE Parent { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600018B RID: 395
		[DispId(1610743809)]
		VBE VBE { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600018C RID: 396
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CodePane Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600018D RID: 397
		[DispId(1610743811)]
		int Count { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600018E RID: 398
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600018F RID: 399
		// (set) Token: 0x06000190 RID: 400
		[DispId(1610743813)]
		CodePane Current { [TypeLibFunc(64)] [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [TypeLibFunc(64)] [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }
	}
}
