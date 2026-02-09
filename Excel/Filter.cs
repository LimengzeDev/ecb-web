using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000241 RID: 577
	[Guid("00024434-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface Filter
	{
		// Token: 0x17001844 RID: 6212
		// (get) Token: 0x06003192 RID: 12690
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001845 RID: 6213
		// (get) Token: 0x06003193 RID: 12691
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001846 RID: 6214
		// (get) Token: 0x06003194 RID: 12692
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001847 RID: 6215
		// (get) Token: 0x06003195 RID: 12693
		[DispId(1618)]
		bool On { [DispId(1618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001848 RID: 6216
		// (get) Token: 0x06003196 RID: 12694
		[DispId(796)]
		object Criteria1 { [DispId(796)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001849 RID: 6217
		// (get) Token: 0x06003197 RID: 12695
		[DispId(797)]
		XlAutoFilterOperator Operator { [DispId(797)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700184A RID: 6218
		// (get) Token: 0x06003198 RID: 12696
		[DispId(798)]
		object Criteria2 { [DispId(798)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
