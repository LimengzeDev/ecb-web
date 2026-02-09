using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200000D RID: 13
	[Guid("0002E187-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[ClassInterface(0)]
	[TypeLibType(2)]
	[ComImport]
	public class LinkedWindowsClass : _LinkedWindows, LinkedWindows, IEnumerable
	{
		// Token: 0x06000041 RID: 65
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern LinkedWindowsClass();

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000042 RID: 66
		[DispId(1)]
		public virtual extern VBE VBE { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000043 RID: 67
		[DispId(2)]
		public virtual extern Window Parent { [DispId(2)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000044 RID: 68
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Window Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000045 RID: 69
		[DispId(201)]
		public virtual extern int Count { [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000046 RID: 70
		[DispId(-4)]
		[TypeLibFunc(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		public virtual extern IEnumerator GetEnumerator();

		// Token: 0x06000047 RID: 71
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove([MarshalAs(UnmanagedType.Interface)] [In] Window Window);

		// Token: 0x06000048 RID: 72
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Add([MarshalAs(UnmanagedType.Interface)] [In] Window Window);
	}
}
