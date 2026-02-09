using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000268 RID: 616
	[TypeLibType(4304)]
	[Guid("00020A01-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IApplicationEvents4
	{
		// Token: 0x06001BD2 RID: 7122
		[TypeLibFunc(65)]
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Startup();

		// Token: 0x06001BD3 RID: 7123
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Quit();

		// Token: 0x06001BD4 RID: 7124
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentChange();

		// Token: 0x06001BD5 RID: 7125
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentOpen([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001BD6 RID: 7126
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforeClose([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Cancel);

		// Token: 0x06001BD7 RID: 7127
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforePrint([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Cancel);

		// Token: 0x06001BD8 RID: 7128
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforeSave([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool SaveAsUI, [In] [Out] ref bool Cancel);

		// Token: 0x06001BD9 RID: 7129
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NewDocument([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001BDA RID: 7130
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowActivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001BDB RID: 7131
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001BDC RID: 7132
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowSelectionChange([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel);

		// Token: 0x06001BDD RID: 7133
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowBeforeRightClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] [Out] ref bool Cancel);

		// Token: 0x06001BDE RID: 7134
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowBeforeDoubleClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] [Out] ref bool Cancel);

		// Token: 0x06001BDF RID: 7135
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EPostagePropertyDialog([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001BE0 RID: 7136
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EPostageInsert([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001BE1 RID: 7137
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeAfterMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Document DocResult);

		// Token: 0x06001BE2 RID: 7138
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeAfterRecordMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001BE3 RID: 7139
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeBeforeMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] int StartRecord, [In] int EndRecord, [In] [Out] ref bool Cancel);

		// Token: 0x06001BE4 RID: 7140
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeBeforeRecordMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Cancel);

		// Token: 0x06001BE5 RID: 7141
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeDataSourceLoad([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001BE6 RID: 7142
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeDataSourceValidate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Handled);

		// Token: 0x06001BE7 RID: 7143
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeWizardSendToCustom([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001BE8 RID: 7144
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeWizardStateChange([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref int FromState, [In] ref int ToState, [In] ref bool Handled);

		// Token: 0x06001BE9 RID: 7145
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowSize([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001BEA RID: 7146
		[DispId(26)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void XMLSelectionChange([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [MarshalAs(UnmanagedType.Interface)] [In] XMLNode OldXMLNode, [MarshalAs(UnmanagedType.Interface)] [In] XMLNode NewXMLNode, [In] ref int Reason);

		// Token: 0x06001BEB RID: 7147
		[DispId(27)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void XMLValidationError([MarshalAs(UnmanagedType.Interface)] [In] XMLNode XMLNode);

		// Token: 0x06001BEC RID: 7148
		[DispId(28)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentSync([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] MsoSyncEventType SyncEventType);

		// Token: 0x06001BED RID: 7149
		[DispId(29)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EPostageInsertEx([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] int cpDeliveryAddrStart, [In] int cpDeliveryAddrEnd, [In] int cpReturnAddrStart, [In] int cpReturnAddrEnd, [In] int xaWidth, [In] int yaHeight, [MarshalAs(UnmanagedType.BStr)] [In] string bstrPrinterName, [MarshalAs(UnmanagedType.BStr)] [In] string bstrPaperFeed, [In] bool fPrint, [In] [Out] ref bool fCancel);
	}
}
