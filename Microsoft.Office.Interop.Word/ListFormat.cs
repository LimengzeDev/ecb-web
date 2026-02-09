using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000D7 RID: 215
	[TypeLibType(4288)]
	[Guid("000209C0-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ListFormat
	{
		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000468 RID: 1128
		// (set) Token: 0x06000469 RID: 1129
		[DispId(68)]
		int ListLevelNumber { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x0600046A RID: 1130
		[DispId(69)]
		List List { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x0600046B RID: 1131
		[DispId(70)]
		ListTemplate ListTemplate { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x0600046C RID: 1132
		[DispId(71)]
		int ListValue { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x0600046D RID: 1133
		[DispId(72)]
		bool SingleList { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x0600046E RID: 1134
		[DispId(73)]
		bool SingleListTemplate { [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x0600046F RID: 1135
		[DispId(74)]
		WdListType ListType { [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000470 RID: 1136
		[DispId(75)]
		string ListString { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000471 RID: 1137
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000472 RID: 1138
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000473 RID: 1139
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000474 RID: 1140
		[DispId(184)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		WdContinue CanContinuePreviousList([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate);

		// Token: 0x06000475 RID: 1141
		[DispId(185)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveNumbers([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x06000476 RID: 1142
		[DispId(186)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertNumbersToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x06000477 RID: 1143
		[DispId(187)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int CountNumberedItems([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);

		// Token: 0x06000478 RID: 1144
		[TypeLibFunc(64)]
		[DispId(188)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyBulletDefaultOld();

		// Token: 0x06000479 RID: 1145
		[TypeLibFunc(64)]
		[DispId(189)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyNumberDefaultOld();

		// Token: 0x0600047A RID: 1146
		[TypeLibFunc(64)]
		[DispId(190)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyOutlineNumberDefaultOld();

		// Token: 0x0600047B RID: 1147
		[TypeLibFunc(64)]
		[DispId(191)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyListTemplateOld([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContinuePreviousList, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyTo);

		// Token: 0x0600047C RID: 1148
		[DispId(210)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ListOutdent();

		// Token: 0x0600047D RID: 1149
		[DispId(211)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ListIndent();

		// Token: 0x0600047E RID: 1150
		[DispId(212)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyBulletDefault([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultListBehavior);

		// Token: 0x0600047F RID: 1151
		[DispId(213)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyNumberDefault([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultListBehavior);

		// Token: 0x06000480 RID: 1152
		[DispId(214)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyOutlineNumberDefault([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultListBehavior);

		// Token: 0x06000481 RID: 1153
		[DispId(215)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyListTemplate([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContinuePreviousList, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyTo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultListBehavior);

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000482 RID: 1154
		[DispId(76)]
		InlineShape ListPictureBullet { [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
