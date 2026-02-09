using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200028B RID: 651
	[InterfaceType(2)]
	[Guid("00024462-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface SmartTagRecognizer
	{
		// Token: 0x17001BB8 RID: 7096
		// (get) Token: 0x0600374A RID: 14154
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001BB9 RID: 7097
		// (get) Token: 0x0600374B RID: 14155
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BBA RID: 7098
		// (get) Token: 0x0600374C RID: 14156
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001BBB RID: 7099
		// (get) Token: 0x0600374D RID: 14157
		// (set) Token: 0x0600374E RID: 14158
		[DispId(600)]
		bool Enabled { [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BBC RID: 7100
		// (get) Token: 0x0600374F RID: 14159
		[DispId(2216)]
		string progID { [DispId(2216)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001BBD RID: 7101
		// (get) Token: 0x06003750 RID: 14160
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001BBE RID: 7102
		// (get) Token: 0x06003751 RID: 14161
		[DispId(289)]
		string FullName { [DispId(289)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
