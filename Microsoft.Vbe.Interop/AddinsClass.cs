using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000044 RID: 68
	[Guid("DA936B63-AC8B-11D1-B6E5-00A0C90F2744")]
	[ClassInterface(0)]
	[DefaultMember("Item")]
	[TypeLibType(2)]
	[ComImport]
	public class AddinsClass : _AddIns, Addins, IEnumerable
	{
		// Token: 0x06000152 RID: 338
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern AddinsClass();

		// Token: 0x06000153 RID: 339
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern AddIn Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000154 RID: 340
		[DispId(1)]
		public virtual extern VBE VBE { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000155 RID: 341
		[DispId(2)]
		public virtual extern object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000156 RID: 342
		[DispId(40)]
		public virtual extern int Count { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000157 RID: 343
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		public virtual extern IEnumerator GetEnumerator();

		// Token: 0x06000158 RID: 344
		[DispId(41)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Update();
	}
}
