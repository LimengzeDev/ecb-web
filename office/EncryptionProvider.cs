using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001D1 RID: 465
	[TypeLibType(4160)]
	[Guid("000CD809-0000-0000-C000-000000000046")]
	[ComImport]
	public interface EncryptionProvider
	{
		// Token: 0x060010B3 RID: 4275
		[DispId(1610743808)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object GetProviderDetail([In] EncryptionProviderDetail encprovdet);

		// Token: 0x060010B4 RID: 4276
		[DispId(1610743809)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int NewSession([MarshalAs(UnmanagedType.IUnknown)] [In] object ParentWindow);

		// Token: 0x060010B5 RID: 4277
		[DispId(1610743810)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Authenticate([MarshalAs(UnmanagedType.IUnknown)] [In] object ParentWindow, [MarshalAs(UnmanagedType.IUnknown)] [In] object EncryptionData, out uint PermissionsMask);

		// Token: 0x060010B6 RID: 4278
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int CloneSession([In] int SessionHandle);

		// Token: 0x060010B7 RID: 4279
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndSession([In] int SessionHandle);

		// Token: 0x060010B8 RID: 4280
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Save([In] int SessionHandle, [MarshalAs(UnmanagedType.IUnknown)] [In] object EncryptionData);

		// Token: 0x060010B9 RID: 4281
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EncryptStream([In] int SessionHandle, [MarshalAs(UnmanagedType.BStr)] [In] string StreamName, [MarshalAs(UnmanagedType.IUnknown)] [In] object UnencryptedStream, [MarshalAs(UnmanagedType.IUnknown)] [In] object EncryptedStream);

		// Token: 0x060010BA RID: 4282
		[DispId(1610743815)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DecryptStream([In] int SessionHandle, [MarshalAs(UnmanagedType.BStr)] [In] string StreamName, [MarshalAs(UnmanagedType.IUnknown)] [In] object EncryptedStream, [MarshalAs(UnmanagedType.IUnknown)] [In] object UnencryptedStream);

		// Token: 0x060010BB RID: 4283
		[DispId(1610743816)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowSettings([In] int SessionHandle, [MarshalAs(UnmanagedType.IUnknown)] [In] object ParentWindow, [In] bool ReadOnly, out bool Remove);
	}
}
