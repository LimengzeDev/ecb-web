using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200018B RID: 395
	[Guid("00024444-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface PublishObject
	{
		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06001C0D RID: 7181
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06001C0E RID: 7182
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06001C0F RID: 7183
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001C10 RID: 7184
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001C11 RID: 7185
		[DispId(1895)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Publish([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Create);

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06001C12 RID: 7186
		[DispId(1894)]
		string DivID { [DispId(1894)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06001C13 RID: 7187
		[DispId(751)]
		string Sheet { [DispId(751)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06001C14 RID: 7188
		[DispId(685)]
		XlSourceType SourceType { [DispId(685)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06001C15 RID: 7189
		[DispId(222)]
		string Source { [DispId(222)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06001C16 RID: 7190
		// (set) Token: 0x06001C17 RID: 7191
		[DispId(1893)]
		XlHtmlType HtmlType { [DispId(1893)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1893)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06001C18 RID: 7192
		// (set) Token: 0x06001C19 RID: 7193
		[DispId(199)]
		string Title { [DispId(199)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(199)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06001C1A RID: 7194
		// (set) Token: 0x06001C1B RID: 7195
		[DispId(1415)]
		string Filename { [DispId(1415)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1415)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06001C1C RID: 7196
		// (set) Token: 0x06001C1D RID: 7197
		[DispId(2178)]
		bool AutoRepublish { [DispId(2178)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2178)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
