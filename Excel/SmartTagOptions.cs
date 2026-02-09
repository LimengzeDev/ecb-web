using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200028D RID: 653
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024464-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SmartTagOptions
	{
		// Token: 0x17001BC6 RID: 7110
		// (get) Token: 0x0600375B RID: 14171
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001BC7 RID: 7111
		// (get) Token: 0x0600375C RID: 14172
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BC8 RID: 7112
		// (get) Token: 0x0600375D RID: 14173
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001BC9 RID: 7113
		// (get) Token: 0x0600375E RID: 14174
		// (set) Token: 0x0600375F RID: 14175
		[DispId(2218)]
		XlSmartTagDisplayMode DisplaySmartTags { [DispId(2218)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2218)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BCA RID: 7114
		// (get) Token: 0x06003760 RID: 14176
		// (set) Token: 0x06003761 RID: 14177
		[DispId(2219)]
		bool EmbedSmartTags { [DispId(2219)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2219)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
