using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000235 RID: 565
	[TypeLibType(4304)]
	[Guid("00020A00-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IApplicationEvents3
	{
		// Token: 0x06001AAB RID: 6827
		[TypeLibFunc(65)]
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Startup();

		// Token: 0x06001AAC RID: 6828
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Quit();

		// Token: 0x06001AAD RID: 6829
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentChange();

		// Token: 0x06001AAE RID: 6830
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentOpen([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001AAF RID: 6831
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforeClose([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);

		// Token: 0x06001AB0 RID: 6832
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforePrint([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);

		// Token: 0x06001AB1 RID: 6833
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforeSave([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool SaveAsUI, [In] ref bool Cancel);

		// Token: 0x06001AB2 RID: 6834
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NewDocument([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001AB3 RID: 6835
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowActivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001AB4 RID: 6836
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001AB5 RID: 6837
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowSelectionChange([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel);

		// Token: 0x06001AB6 RID: 6838
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowBeforeRightClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);

		// Token: 0x06001AB7 RID: 6839
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowBeforeDoubleClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);

		// Token: 0x06001AB8 RID: 6840
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EPostagePropertyDialog([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001AB9 RID: 6841
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EPostageInsert([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001ABA RID: 6842
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeAfterMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Document DocResult);

		// Token: 0x06001ABB RID: 6843
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeAfterRecordMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001ABC RID: 6844
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeBeforeMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] int StartRecord, [In] int EndRecord, [In] ref bool Cancel);

		// Token: 0x06001ABD RID: 6845
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeBeforeRecordMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);

		// Token: 0x06001ABE RID: 6846
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeDataSourceLoad([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001ABF RID: 6847
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeDataSourceValidate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Handled);

		// Token: 0x06001AC0 RID: 6848
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeWizardSendToCustom([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001AC1 RID: 6849
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeWizardStateChange([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref int FromState, [In] ref int ToState, [In] ref bool Handled);

		// Token: 0x06001AC2 RID: 6850
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowSize([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
	}
}
