using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200028C RID: 652
	[InterfaceType(2)]
	[Guid("00024463-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface SmartTagRecognizers
	{
		// Token: 0x17001BBF RID: 7103
		// (get) Token: 0x06003752 RID: 14162
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001BC0 RID: 7104
		// (get) Token: 0x06003753 RID: 14163
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BC1 RID: 7105
		// (get) Token: 0x06003754 RID: 14164
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001BC2 RID: 7106
		// (get) Token: 0x06003755 RID: 14165
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BC3 RID: 7107
		// (get) Token: 0x06003756 RID: 14166
		[DispId(170)]
		SmartTagRecognizer Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001BC4 RID: 7108
		[DispId(0)]
		[IndexerName("_Default")]
		SmartTagRecognizer this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06003758 RID: 14168
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17001BC5 RID: 7109
		// (get) Token: 0x06003759 RID: 14169
		// (set) Token: 0x0600375A RID: 14170
		[DispId(2217)]
		bool Recognize { [DispId(2217)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2217)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
