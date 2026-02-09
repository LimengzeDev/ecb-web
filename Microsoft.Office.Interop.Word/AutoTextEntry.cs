using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000100 RID: 256
	[TypeLibType(4288)]
	[Guid("00020936-0000-0000-C000-000000000046")]
	[DefaultMember("Value")]
	[ComImport]
	public interface AutoTextEntry
	{
		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060008C1 RID: 2241
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060008C2 RID: 2242
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060008C3 RID: 2243
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060008C4 RID: 2244
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x060008C5 RID: 2245
		// (set) Token: 0x060008C6 RID: 2246
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x060008C7 RID: 2247
		[DispId(3)]
		string StyleName { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x060008C8 RID: 2248
		// (set) Token: 0x060008C9 RID: 2249
		[DispId(0)]
		[IndexerName("Value")]
		string Value { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060008CA RID: 2250
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060008CB RID: 2251
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Insert([MarshalAs(UnmanagedType.Interface)] [In] Range Where, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RichText);
	}
}
