using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002A7 RID: 679
	[DefaultMember("_Default")]
	[Guid("0002447E-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface XPath
	{
		// Token: 0x17001C7E RID: 7294
		// (get) Token: 0x06003864 RID: 14436
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C7F RID: 7295
		// (get) Token: 0x06003865 RID: 14437
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C80 RID: 7296
		// (get) Token: 0x06003866 RID: 14438
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001C81 RID: 7297
		// (get) Token: 0x06003867 RID: 14439
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001C82 RID: 7298
		// (get) Token: 0x06003868 RID: 14440
		[DispId(6)]
		string Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001C83 RID: 7299
		// (get) Token: 0x06003869 RID: 14441
		[DispId(2262)]
		XmlMap Map { [DispId(2262)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600386A RID: 14442
		[DispId(2358)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetValue([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SelectionNamespace, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Repeating);

		// Token: 0x0600386B RID: 14443
		[DispId(111)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Clear();

		// Token: 0x17001C84 RID: 7300
		// (get) Token: 0x0600386C RID: 14444
		[DispId(2360)]
		bool Repeating { [DispId(2360)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
