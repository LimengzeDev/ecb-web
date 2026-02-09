using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200014F RID: 335
	[TypeLibType(4112)]
	[Guid("0002442A-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IParameter
	{
		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06001714 RID: 5908
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06001715 RID: 5909
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06001716 RID: 5910
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06001717 RID: 5911
		// (set) Token: 0x06001718 RID: 5912
		[DispId(722)]
		XlParameterDataType DataType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06001719 RID: 5913
		[DispId(108)]
		XlParameterType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x0600171A RID: 5914
		[DispId(1599)]
		string PromptString { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x0600171B RID: 5915
		[DispId(6)]
		object Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x0600171C RID: 5916
		[DispId(1600)]
		Range SourceRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x0600171D RID: 5917
		// (set) Token: 0x0600171E RID: 5918
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600171F RID: 5919
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetParam([In] XlParameterType Type, [MarshalAs(UnmanagedType.Struct)] [In] object Value);

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06001720 RID: 5920
		// (set) Token: 0x06001721 RID: 5921
		[DispId(1879)]
		bool RefreshOnChange { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
