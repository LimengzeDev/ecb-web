using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200004C RID: 76
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("0002E174-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[ComImport]
	public class CodePanesClass : _CodePanes, CodePanes, IEnumerable
	{
		// Token: 0x06000191 RID: 401
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern CodePanesClass();

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000192 RID: 402
		[DispId(1610743808)]
		public virtual extern VBE Parent { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000193 RID: 403
		[DispId(1610743809)]
		public virtual extern VBE VBE { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000194 RID: 404
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CodePane Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000195 RID: 405
		[DispId(1610743811)]
		public virtual extern int Count { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000196 RID: 406
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		public virtual extern IEnumerator GetEnumerator();

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000197 RID: 407
		// (set) Token: 0x06000198 RID: 408
		[DispId(1610743813)]
		public virtual extern CodePane Current { [DispId(1610743813)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1610743813)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }
	}
}
