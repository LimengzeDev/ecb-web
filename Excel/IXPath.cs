using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001C4 RID: 452
	[TypeLibType(4112)]
	[Guid("0002447E-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[ComImport]
	public interface IXPath
	{
		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x06001ED7 RID: 7895
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x06001ED8 RID: 7896
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06001ED9 RID: 7897
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x06001EDA RID: 7898
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06001EDB RID: 7899
		[DispId(6)]
		string Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06001EDC RID: 7900
		[DispId(2262)]
		XmlMap Map { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001EDD RID: 7901
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetValue([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SelectionNamespace, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Repeating);

		// Token: 0x06001EDE RID: 7902
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x06001EDF RID: 7903
		[DispId(2360)]
		bool Repeating { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
