using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001D6 RID: 470
	[Guid("000C03C5-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface IBlogPictureExtensibility
	{
		// Token: 0x060010C4 RID: 4292
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BlogPictureProviderProperties([MarshalAs(UnmanagedType.BStr)] out string BlogPictureProvider, [MarshalAs(UnmanagedType.BStr)] out string FriendlyName);

		// Token: 0x060010C5 RID: 4293
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreatePictureAccount([MarshalAs(UnmanagedType.BStr)] [In] string Account, [MarshalAs(UnmanagedType.BStr)] [In] string BlogProvider, [In] int ParentWindow, [MarshalAs(UnmanagedType.IDispatch)] [In] object Document);

		// Token: 0x060010C6 RID: 4294
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PublishPicture([MarshalAs(UnmanagedType.BStr)] [In] string Account, [In] int ParentWindow, [MarshalAs(UnmanagedType.IDispatch)] [In] object Document, [MarshalAs(UnmanagedType.IUnknown)] [In] object Image, [MarshalAs(UnmanagedType.BStr)] out string PictureURI, [In] int ImageType);
	}
}
