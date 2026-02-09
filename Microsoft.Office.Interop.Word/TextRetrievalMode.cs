using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000FE RID: 254
	[Guid("00020939-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("ViewType")]
	[ComImport]
	public interface TextRetrievalMode
	{
		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060008AF RID: 2223
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060008B0 RID: 2224
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060008B1 RID: 2225
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x060008B2 RID: 2226
		// (set) Token: 0x060008B3 RID: 2227
		[DispId(0)]
		[IndexerName("ViewType")]
		WdViewType ViewType { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x060008B4 RID: 2228
		[DispId(1)]
		TextRetrievalMode Duplicate { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x060008B5 RID: 2229
		// (set) Token: 0x060008B6 RID: 2230
		[DispId(2)]
		bool IncludeHiddenText { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x060008B7 RID: 2231
		// (set) Token: 0x060008B8 RID: 2232
		[DispId(3)]
		bool IncludeFieldCodes { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
