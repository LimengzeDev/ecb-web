using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200025F RID: 607
	[Guid("356B06EC-4908-42A4-81FC-4B5A51F3483B")]
	[TypeLibType(4288)]
	[ComImport]
	public interface XMLSchemaReferences : IEnumerable
	{
		// Token: 0x06001B7F RID: 7039
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x06001B80 RID: 7040
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x06001B81 RID: 7041
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x06001B82 RID: 7042
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x06001B83 RID: 7043
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06001B84 RID: 7044
		// (set) Token: 0x06001B85 RID: 7045
		[DispId(3)]
		bool AutomaticValidation { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06001B86 RID: 7046
		// (set) Token: 0x06001B87 RID: 7047
		[DispId(4)]
		bool AllowSaveAsXMLWithoutValidation { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x06001B88 RID: 7048
		// (set) Token: 0x06001B89 RID: 7049
		[DispId(5)]
		bool HideValidationErrors { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x06001B8A RID: 7050
		// (set) Token: 0x06001B8B RID: 7051
		[DispId(6)]
		bool IgnoreMixedContent { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x06001B8C RID: 7052
		// (set) Token: 0x06001B8D RID: 7053
		[DispId(7)]
		bool ShowPlaceholderText { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E19 RID: 3609
		[DispId(0)]
		XMLSchemaReference this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001B8F RID: 7055
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Validate();

		// Token: 0x06001B90 RID: 7056
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		XMLSchemaReference Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NamespaceURI, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Alias, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [In] bool InstallForAllUsers = false);
	}
}
