using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200011E RID: 286
	[Guid("00020917-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface MailingLabel
	{
		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06000AEB RID: 2795
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06000AEC RID: 2796
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06000AED RID: 2797
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06000AEE RID: 2798
		// (set) Token: 0x06000AEF RID: 2799
		[DispId(2)]
		bool DefaultPrintBarCode { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06000AF0 RID: 2800
		// (set) Token: 0x06000AF1 RID: 2801
		[DispId(4)]
		WdPaperTray DefaultLaserTray { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06000AF2 RID: 2802
		[DispId(8)]
		CustomLabels CustomLabels { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06000AF3 RID: 2803
		// (set) Token: 0x06000AF4 RID: 2804
		[DispId(9)]
		string DefaultLabelName { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000AF5 RID: 2805
		[TypeLibFunc(64)]
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document CreateNewDocument2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LaserTray);

		// Token: 0x06000AF6 RID: 2806
		[TypeLibFunc(64)]
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LaserTray, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SingleLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Row, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Column);

		// Token: 0x06000AF7 RID: 2807
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LabelOptions();

		// Token: 0x06000AF8 RID: 2808
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document CreateNewDocument([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LaserTray, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintEPostageLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Vertical);

		// Token: 0x06000AF9 RID: 2809
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LaserTray, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SingleLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Row, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Column, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintEPostageLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Vertical);

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06000AFA RID: 2810
		// (set) Token: 0x06000AFB RID: 2811
		[DispId(10)]
		bool Vertical { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
