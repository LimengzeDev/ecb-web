using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000271 RID: 625
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024441-0000-0000-C000-000000000046")]
	[ComImport]
	public interface OLEFormat
	{
		// Token: 0x17001AD5 RID: 6869
		// (get) Token: 0x06003607 RID: 13831
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001AD6 RID: 6870
		// (get) Token: 0x06003608 RID: 13832
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001AD7 RID: 6871
		// (get) Token: 0x06003609 RID: 13833
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600360A RID: 13834
		[DispId(304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x17001AD8 RID: 6872
		// (get) Token: 0x0600360B RID: 13835
		[DispId(1049)]
		object Object { [DispId(1049)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001AD9 RID: 6873
		// (get) Token: 0x0600360C RID: 13836
		[DispId(1523)]
		string progID { [DispId(1523)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600360D RID: 13837
		[DispId(606)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Verb([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Verb);
	}
}
