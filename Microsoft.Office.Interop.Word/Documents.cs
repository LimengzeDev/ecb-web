using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000C7 RID: 199
	[TypeLibType(4288)]
	[Guid("0002096C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Documents : IEnumerable
	{
		// Token: 0x0600013A RID: 314
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600013B RID: 315
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600013C RID: 316
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600013D RID: 317
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600013E RID: 318
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000B6 RID: 182
		[DispId(0)]
		Document this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000140 RID: 320
		[DispId(1105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OriginalFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RouteDocument);

		// Token: 0x06000141 RID: 321
		[TypeLibFunc(64)]
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document AddOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Template, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NewTemplate);

		// Token: 0x06000142 RID: 322
		[DispId(12)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document OpenOld([MarshalAs(UnmanagedType.Struct)] [In] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format);

		// Token: 0x06000143 RID: 323
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NoPrompt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OriginalFormat);

		// Token: 0x06000144 RID: 324
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Template, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NewTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DocumentType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Visible);

		// Token: 0x06000145 RID: 325
		[TypeLibFunc(64)]
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Open2000([MarshalAs(UnmanagedType.Struct)] [In] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Encoding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Visible);

		// Token: 0x06000146 RID: 326
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckOut([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x06000147 RID: 327
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool CanCheckOut([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x06000148 RID: 328
		[TypeLibFunc(64)]
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Open2002([MarshalAs(UnmanagedType.Struct)] [In] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Encoding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Visible, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OpenAndRepair, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DocumentDirection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NoEncodingDialog);

		// Token: 0x06000149 RID: 329
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Open([MarshalAs(UnmanagedType.Struct)] [In] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Encoding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Visible, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OpenAndRepair, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DocumentDirection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NoEncodingDialog, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object XMLTransform);
	}
}
