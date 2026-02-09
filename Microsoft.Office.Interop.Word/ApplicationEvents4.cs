using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000269 RID: 617
	[InterfaceType(2)]
	[TypeLibType(4112)]
	[Guid("00020A01-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ApplicationEvents4
	{
		// Token: 0x06001BEE RID: 7150
		[DispId(1)]
		[TypeLibFunc(65)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Startup();

		// Token: 0x06001BEF RID: 7151
		[DispId(2)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Quit();

		// Token: 0x06001BF0 RID: 7152
		[DispId(3)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentChange();

		// Token: 0x06001BF1 RID: 7153
		[DispId(4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentOpen([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001BF2 RID: 7154
		[DispId(6)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentBeforeClose([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Cancel);

		// Token: 0x06001BF3 RID: 7155
		[DispId(7)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentBeforePrint([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Cancel);

		// Token: 0x06001BF4 RID: 7156
		[DispId(8)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentBeforeSave([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool SaveAsUI, [In] [Out] ref bool Cancel);

		// Token: 0x06001BF5 RID: 7157
		[DispId(9)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void NewDocument([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001BF6 RID: 7158
		[DispId(10)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowActivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001BF7 RID: 7159
		[DispId(11)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001BF8 RID: 7160
		[DispId(12)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowSelectionChange([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel);

		// Token: 0x06001BF9 RID: 7161
		[DispId(13)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowBeforeRightClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] [Out] ref bool Cancel);

		// Token: 0x06001BFA RID: 7162
		[DispId(14)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowBeforeDoubleClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] [Out] ref bool Cancel);

		// Token: 0x06001BFB RID: 7163
		[DispId(15)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void EPostagePropertyDialog([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001BFC RID: 7164
		[DispId(16)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void EPostageInsert([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001BFD RID: 7165
		[DispId(17)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeAfterMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Document DocResult);

		// Token: 0x06001BFE RID: 7166
		[DispId(18)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeAfterRecordMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001BFF RID: 7167
		[DispId(19)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeBeforeMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] int StartRecord, [In] int EndRecord, [In] [Out] ref bool Cancel);

		// Token: 0x06001C00 RID: 7168
		[DispId(20)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeBeforeRecordMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Cancel);

		// Token: 0x06001C01 RID: 7169
		[DispId(21)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeDataSourceLoad([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001C02 RID: 7170
		[DispId(22)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeDataSourceValidate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Handled);

		// Token: 0x06001C03 RID: 7171
		[DispId(23)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeWizardSendToCustom([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001C04 RID: 7172
		[DispId(24)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeWizardStateChange([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref int FromState, [In] ref int ToState, [In] ref bool Handled);

		// Token: 0x06001C05 RID: 7173
		[DispId(25)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowSize([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001C06 RID: 7174
		[DispId(26)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void XMLSelectionChange([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [MarshalAs(UnmanagedType.Interface)] [In] XMLNode OldXMLNode, [MarshalAs(UnmanagedType.Interface)] [In] XMLNode NewXMLNode, [In] ref int Reason);

		// Token: 0x06001C07 RID: 7175
		[DispId(27)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void XMLValidationError([MarshalAs(UnmanagedType.Interface)] [In] XMLNode XMLNode);

		// Token: 0x06001C08 RID: 7176
		[DispId(28)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentSync([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] MsoSyncEventType SyncEventType);

		// Token: 0x06001C09 RID: 7177
		[DispId(29)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void EPostageInsertEx([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] int cpDeliveryAddrStart, [In] int cpDeliveryAddrEnd, [In] int cpReturnAddrStart, [In] int cpReturnAddrEnd, [In] int xaWidth, [In] int yaHeight, [MarshalAs(UnmanagedType.BStr)] [In] string bstrPrinterName, [MarshalAs(UnmanagedType.BStr)] [In] string bstrPaperFeed, [In] bool fPrint, [In] [Out] ref bool fCancel);
	}
}
