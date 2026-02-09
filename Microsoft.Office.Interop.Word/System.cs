using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000101 RID: 257
	[Guid("00020935-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface System
	{
		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x060008CC RID: 2252
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x060008CD RID: 2253
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x060008CE RID: 2254
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x060008CF RID: 2255
		[DispId(1)]
		string OperatingSystem { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x060008D0 RID: 2256
		[DispId(2)]
		string ProcessorType { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x060008D1 RID: 2257
		[DispId(3)]
		string Version { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x060008D2 RID: 2258
		[DispId(4)]
		int FreeDiskSpace { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x060008D3 RID: 2259
		[DispId(5)]
		WdCountry Country { [TypeLibFunc(64)] [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x060008D4 RID: 2260
		[DispId(6)]
		string LanguageDesignation { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x060008D5 RID: 2261
		[DispId(7)]
		int HorizontalResolution { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x060008D6 RID: 2262
		[DispId(8)]
		int VerticalResolution { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x060008D7 RID: 2263
		// (set) Token: 0x060008D8 RID: 2264
		[DispId(9)]
		string ProfileString { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x060008D9 RID: 2265
		// (set) Token: 0x060008DA RID: 2266
		[DispId(10)]
		string PrivateProfileString { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x060008DB RID: 2267
		[DispId(11)]
		bool MathCoprocessorInstalled { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x060008DC RID: 2268
		[DispId(12)]
		string ComputerType { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x060008DD RID: 2269
		[DispId(14)]
		string MacintoshName { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x060008DE RID: 2270
		[DispId(15)]
		bool QuickDrawInstalled { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x060008DF RID: 2271
		// (set) Token: 0x060008E0 RID: 2272
		[DispId(16)]
		WdCursorType Cursor { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060008E1 RID: 2273
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MSInfo();

		// Token: 0x060008E2 RID: 2274
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Connect([MarshalAs(UnmanagedType.BStr)] [In] string Path, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Drive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password);

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x060008E3 RID: 2275
		[DispId(103)]
		WdCountry CountryRegion { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
