using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001D5 RID: 469
	[TypeLibType(4288)]
	[Guid("000C03C4-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IBlogExtensibility
	{
		// Token: 0x060010BC RID: 4284
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BlogProviderProperties([MarshalAs(UnmanagedType.BStr)] out string BlogProvider, [MarshalAs(UnmanagedType.BStr)] out string FriendlyName, out MsoBlogCategorySupport CategorySupport, out bool Padding);

		// Token: 0x060010BD RID: 4285
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetupBlogAccount([MarshalAs(UnmanagedType.BStr)] [In] string Account, [In] int ParentWindow, [MarshalAs(UnmanagedType.IDispatch)] [In] object Document, [In] bool NewAccount, out bool ShowPictureUI);

		// Token: 0x060010BE RID: 4286
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetUserBlogs([MarshalAs(UnmanagedType.BStr)] [In] string Account, [In] int ParentWindow, [MarshalAs(UnmanagedType.IDispatch)] [In] object Document, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out Array BlogNames, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out Array BlogIDs, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out Array BlogURLs);

		// Token: 0x060010BF RID: 4287
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetRecentPosts([MarshalAs(UnmanagedType.BStr)] [In] string Account, [In] int ParentWindow, [MarshalAs(UnmanagedType.IDispatch)] [In] object Document, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out Array PostTitles, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out Array PostDates, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out Array PostIDs);

		// Token: 0x060010C0 RID: 4288
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open([MarshalAs(UnmanagedType.BStr)] [In] string Account, [MarshalAs(UnmanagedType.BStr)] [In] string PostID, [In] int ParentWindow, [MarshalAs(UnmanagedType.BStr)] out string xHTML, [MarshalAs(UnmanagedType.BStr)] out string Title, [MarshalAs(UnmanagedType.BStr)] out string DatePosted, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out Array Categories);

		// Token: 0x060010C1 RID: 4289
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PublishPost([MarshalAs(UnmanagedType.BStr)] [In] string Account, [In] int ParentWindow, [MarshalAs(UnmanagedType.IDispatch)] [In] object Document, [MarshalAs(UnmanagedType.BStr)] [In] string xHTML, [MarshalAs(UnmanagedType.BStr)] [In] string Title, [MarshalAs(UnmanagedType.BStr)] [In] string DateTime, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] [In] Array Categories, [In] bool Draft, [MarshalAs(UnmanagedType.BStr)] out string PostID, [MarshalAs(UnmanagedType.BStr)] out string PublishMessage);

		// Token: 0x060010C2 RID: 4290
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RepublishPost([MarshalAs(UnmanagedType.BStr)] [In] string Account, [In] int ParentWindow, [MarshalAs(UnmanagedType.IDispatch)] [In] object Document, [MarshalAs(UnmanagedType.BStr)] [In] string PostID, [MarshalAs(UnmanagedType.BStr)] [In] string xHTML, [MarshalAs(UnmanagedType.BStr)] [In] string Title, [MarshalAs(UnmanagedType.BStr)] [In] string DateTime, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] [In] Array Categories, [In] bool Draft, [MarshalAs(UnmanagedType.BStr)] out string PublishMessage);

		// Token: 0x060010C3 RID: 4291
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetCategories([MarshalAs(UnmanagedType.BStr)] [In] string Account, [In] int ParentWindow, [MarshalAs(UnmanagedType.IDispatch)] [In] object Document, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out Array Categories);
	}
}
