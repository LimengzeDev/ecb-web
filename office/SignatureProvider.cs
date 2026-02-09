using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using stdole;

namespace Microsoft.Office.Core
{
	// Token: 0x02000119 RID: 281
	[Guid("000CD6A3-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[ComImport]
	public interface SignatureProvider
	{
		// Token: 0x060009BB RID: 2491
		[DispId(1610743808)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: ComAliasName("stdole.IPictureDisp")]
		[return: MarshalAs(UnmanagedType.Interface)]
		IPictureDisp GenerateSignatureLineImage([In] SignatureLineImage siglnimg, [MarshalAs(UnmanagedType.Interface)] [In] SignatureSetup psigsetup, [MarshalAs(UnmanagedType.Interface)] [In] SignatureInfo psiginfo, [MarshalAs(UnmanagedType.IUnknown)] [In] object XmlDsigStream);

		// Token: 0x060009BC RID: 2492
		[DispId(1610743809)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowSignatureSetup([MarshalAs(UnmanagedType.IUnknown)] [In] object ParentWindow, [MarshalAs(UnmanagedType.Interface)] [In] SignatureSetup psigsetup);

		// Token: 0x060009BD RID: 2493
		[DispId(1610743810)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowSigningCeremony([MarshalAs(UnmanagedType.IUnknown)] [In] object ParentWindow, [MarshalAs(UnmanagedType.Interface)] [In] SignatureSetup psigsetup, [MarshalAs(UnmanagedType.Interface)] [In] SignatureInfo psiginfo);

		// Token: 0x060009BE RID: 2494
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SignXmlDsig([MarshalAs(UnmanagedType.IUnknown)] [In] object QueryContinue, [MarshalAs(UnmanagedType.Interface)] [In] SignatureSetup psigsetup, [MarshalAs(UnmanagedType.Interface)] [In] SignatureInfo psiginfo, [MarshalAs(UnmanagedType.IUnknown)] [In] object XmlDsigStream);

		// Token: 0x060009BF RID: 2495
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NotifySignatureAdded([MarshalAs(UnmanagedType.IUnknown)] [In] object ParentWindow, [MarshalAs(UnmanagedType.Interface)] [In] SignatureSetup psigsetup, [MarshalAs(UnmanagedType.Interface)] [In] SignatureInfo psiginfo);

		// Token: 0x060009C0 RID: 2496
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void VerifyXmlDsig([MarshalAs(UnmanagedType.IUnknown)] [In] object QueryContinue, [MarshalAs(UnmanagedType.Interface)] [In] SignatureSetup psigsetup, [MarshalAs(UnmanagedType.Interface)] [In] SignatureInfo psiginfo, [MarshalAs(UnmanagedType.IUnknown)] [In] object XmlDsigStream, [In] [Out] ref ContentVerificationResults pcontverres, [In] [Out] ref CertificateVerificationResults pcertverres);

		// Token: 0x060009C1 RID: 2497
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowSignatureDetails([MarshalAs(UnmanagedType.IUnknown)] [In] object ParentWindow, [MarshalAs(UnmanagedType.Interface)] [In] SignatureSetup psigsetup, [MarshalAs(UnmanagedType.Interface)] [In] SignatureInfo psiginfo, [MarshalAs(UnmanagedType.IUnknown)] [In] object XmlDsigStream, [In] [Out] ref ContentVerificationResults pcontverres, [In] [Out] ref CertificateVerificationResults pcertverres);

		// Token: 0x060009C2 RID: 2498
		[DispId(1610743815)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object GetProviderDetail([In] SignatureProviderDetail sigprovdet);

		// Token: 0x060009C3 RID: 2499
		[DispId(1610743816)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)]
		Array HashStream([MarshalAs(UnmanagedType.IUnknown)] [In] object QueryContinue, [MarshalAs(UnmanagedType.IUnknown)] [In] object Stream);
	}
}
