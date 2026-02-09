using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200029C RID: 668
	[DefaultMember("_Default")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024473-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ListColumn
	{
		// Token: 0x17001C23 RID: 7203
		// (get) Token: 0x060037EF RID: 14319
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C24 RID: 7204
		// (get) Token: 0x060037F0 RID: 14320
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C25 RID: 7205
		// (get) Token: 0x060037F1 RID: 14321
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060037F2 RID: 14322
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001C26 RID: 7206
		// (get) Token: 0x060037F3 RID: 14323
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001C27 RID: 7207
		// (get) Token: 0x060037F4 RID: 14324
		[DispId(2321)]
		ListDataFormat ListDataFormat { [DispId(2321)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C28 RID: 7208
		// (get) Token: 0x060037F5 RID: 14325
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C29 RID: 7209
		// (get) Token: 0x060037F6 RID: 14326
		// (set) Token: 0x060037F7 RID: 14327
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001C2A RID: 7210
		// (get) Token: 0x060037F8 RID: 14328
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C2B RID: 7211
		// (get) Token: 0x060037F9 RID: 14329
		// (set) Token: 0x060037FA RID: 14330
		[DispId(2322)]
		XlTotalsCalculation TotalsCalculation { [DispId(2322)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2322)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C2C RID: 7212
		// (get) Token: 0x060037FB RID: 14331
		[DispId(2258)]
		XPath XPath { [DispId(2258)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C2D RID: 7213
		// (get) Token: 0x060037FC RID: 14332
		[DispId(2323)]
		string SharePointFormula { [DispId(2323)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
