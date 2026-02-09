using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000141 RID: 321
	[Guid("000208B8-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface INames : IEnumerable
	{
		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x060015BE RID: 5566
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x060015BF RID: 5567
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x060015C0 RID: 5568
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060015C1 RID: 5569
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Name Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersTo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Visible, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MacroType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShortcutKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Category, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NameLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersToLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersToR1C1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersToR1C1Local);

		// Token: 0x060015C2 RID: 5570
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Name Item([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IndexLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersTo);

		// Token: 0x060015C3 RID: 5571
		[LCIDConversion(3)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Name _Default([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IndexLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersTo);

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x060015C4 RID: 5572
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060015C5 RID: 5573
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
