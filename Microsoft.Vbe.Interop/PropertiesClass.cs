using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000041 RID: 65
	[Guid("0002E18B-0000-0000-C000-000000000046")]
	[ClassInterface(0)]
	[DefaultMember("Item")]
	[TypeLibType(2)]
	[ComImport]
	public class PropertiesClass : _Properties, Properties, IEnumerable
	{
		// Token: 0x06000145 RID: 325
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern PropertiesClass();

		// Token: 0x06000146 RID: 326
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Property Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000147 RID: 327
		[DispId(1)]
		public virtual extern Application Application { [TypeLibFunc(64)] [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000148 RID: 328
		[DispId(2)]
		public virtual extern object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000149 RID: 329
		[DispId(40)]
		public virtual extern int Count { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600014A RID: 330
		[DispId(-4)]
		[TypeLibFunc(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		public virtual extern IEnumerator GetEnumerator();

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600014B RID: 331
		[DispId(10)]
		public virtual extern VBE VBE { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
