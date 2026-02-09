using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000102 RID: 258
	[TypeLibType(4288)]
	[Guid("00020933-0000-0000-C000-000000000046")]
	[ComImport]
	public interface OLEFormat
	{
		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x060008E4 RID: 2276
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x060008E5 RID: 2277
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x060008E6 RID: 2278
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x060008E7 RID: 2279
		// (set) Token: 0x060008E8 RID: 2280
		[DispId(2)]
		string ClassType { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x060008E9 RID: 2281
		// (set) Token: 0x060008EA RID: 2282
		[DispId(3)]
		bool DisplayAsIcon { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x060008EB RID: 2283
		// (set) Token: 0x060008EC RID: 2284
		[DispId(7)]
		string IconName { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x060008ED RID: 2285
		[DispId(8)]
		string IconPath { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x060008EE RID: 2286
		// (set) Token: 0x060008EF RID: 2287
		[DispId(9)]
		int IconIndex { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x060008F0 RID: 2288
		// (set) Token: 0x060008F1 RID: 2289
		[DispId(10)]
		string IconLabel { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x060008F2 RID: 2290
		[DispId(12)]
		string Label { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x060008F3 RID: 2291
		[DispId(14)]
		object Object { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x060008F4 RID: 2292
		[DispId(22)]
		string ProgID { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060008F5 RID: 2293
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x060008F6 RID: 2294
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Edit();

		// Token: 0x060008F7 RID: 2295
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open();

		// Token: 0x060008F8 RID: 2296
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoVerb([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object VerbIndex);

		// Token: 0x060008F9 RID: 2297
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertTo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ClassType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconLabel);

		// Token: 0x060008FA RID: 2298
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ActivateAs([MarshalAs(UnmanagedType.BStr)] [In] string ClassType);

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x060008FB RID: 2299
		// (set) Token: 0x060008FC RID: 2300
		[DispId(112)]
		bool PreserveFormattingOnUpdate { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
