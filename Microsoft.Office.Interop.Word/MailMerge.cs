using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000115 RID: 277
	[TypeLibType(4288)]
	[Guid("00020920-0000-0000-C000-000000000046")]
	[ComImport]
	public interface MailMerge
	{
		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06000A34 RID: 2612
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06000A35 RID: 2613
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06000A36 RID: 2614
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06000A37 RID: 2615
		// (set) Token: 0x06000A38 RID: 2616
		[DispId(1)]
		WdMailMergeMainDocType MainDocumentType { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06000A39 RID: 2617
		[DispId(2)]
		WdMailMergeState State { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06000A3A RID: 2618
		// (set) Token: 0x06000A3B RID: 2619
		[DispId(3)]
		WdMailMergeDestination Destination { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06000A3C RID: 2620
		[DispId(4)]
		MailMergeDataSource DataSource { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06000A3D RID: 2621
		[DispId(5)]
		MailMergeFields Fields { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06000A3E RID: 2622
		// (set) Token: 0x06000A3F RID: 2623
		[DispId(6)]
		int ViewMailMergeFieldCodes { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06000A40 RID: 2624
		// (set) Token: 0x06000A41 RID: 2625
		[DispId(7)]
		bool SuppressBlankLines { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06000A42 RID: 2626
		// (set) Token: 0x06000A43 RID: 2627
		[DispId(8)]
		bool MailAsAttachment { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06000A44 RID: 2628
		// (set) Token: 0x06000A45 RID: 2629
		[DispId(9)]
		string MailAddressFieldName { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06000A46 RID: 2630
		// (set) Token: 0x06000A47 RID: 2631
		[DispId(10)]
		string MailSubject { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000A48 RID: 2632
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreateDataSource([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeaderRecord, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MSQuery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Connection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToSource);

		// Token: 0x06000A49 RID: 2633
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreateHeaderSource([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeaderRecord);

		// Token: 0x06000A4A RID: 2634
		[TypeLibFunc(64)]
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenDataSource2000([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Connection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement1);

		// Token: 0x06000A4B RID: 2635
		[TypeLibFunc(64)]
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenHeaderSource2000([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate);

		// Token: 0x06000A4C RID: 2636
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pause);

		// Token: 0x06000A4D RID: 2637
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Check();

		// Token: 0x06000A4E RID: 2638
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EditDataSource();

		// Token: 0x06000A4F RID: 2639
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EditHeaderSource();

		// Token: 0x06000A50 RID: 2640
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EditMainDocument();

		// Token: 0x06000A51 RID: 2641
		[DispId(111)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UseAddressBook([MarshalAs(UnmanagedType.BStr)] [In] string Type);

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06000A52 RID: 2642
		// (set) Token: 0x06000A53 RID: 2643
		[DispId(11)]
		bool HighlightMergeFields { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06000A54 RID: 2644
		// (set) Token: 0x06000A55 RID: 2645
		[DispId(12)]
		WdMailMergeMailFormat MailFormat { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06000A56 RID: 2646
		// (set) Token: 0x06000A57 RID: 2647
		[DispId(13)]
		string ShowSendToCustom { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06000A58 RID: 2648
		// (set) Token: 0x06000A59 RID: 2649
		[DispId(14)]
		int WizardState { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000A5A RID: 2650
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenDataSource([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Connection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OpenExclusive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SubType);

		// Token: 0x06000A5B RID: 2651
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenHeaderSource([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OpenExclusive);

		// Token: 0x06000A5C RID: 2652
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowWizard([MarshalAs(UnmanagedType.Struct)] [In] ref object InitialState, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowDocumentStep, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowTemplateStep, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowDataStep, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowWriteStep, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowPreviewStep, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowMergeStep);
	}
}
