using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using stdole;

namespace Microsoft.Office.Core
{
	// Token: 0x02000118 RID: 280
	[Guid("000CD6A2-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[ComImport]
	public interface SignatureInfo : _IMsoDispObj
	{
		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x060009A6 RID: 2470
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x060009A7 RID: 2471
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x060009A8 RID: 2472
		[DispId(1)]
		bool ReadOnly { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060009A9 RID: 2473
		[DispId(2)]
		string SignatureProvider { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x060009AA RID: 2474
		// (set) Token: 0x060009AB RID: 2475
		[DispId(3)]
		string SignatureText { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x060009AC RID: 2476
		// (set) Token: 0x060009AD RID: 2477
		[DispId(4)]
		[ComAliasName("stdole.IPictureDisp")]
		IPictureDisp SignatureImage { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("stdole.IPictureDisp")] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("stdole.IPictureDisp")] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x060009AE RID: 2478
		// (set) Token: 0x060009AF RID: 2479
		[DispId(5)]
		string SignatureComment { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060009B0 RID: 2480
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object GetSignatureDetail([In] SignatureDetail sigdet);

		// Token: 0x060009B1 RID: 2481
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object GetCertificateDetail([In] CertificateDetail certdet);

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x060009B2 RID: 2482
		[DispId(8)]
		ContentVerificationResults ContentVerificationResults { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x060009B3 RID: 2483
		[DispId(9)]
		CertificateVerificationResults CertificateVerificationResults { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x060009B4 RID: 2484
		[DispId(10)]
		bool IsValid { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x060009B5 RID: 2485
		[DispId(11)]
		bool IsCertificateExpired { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x060009B6 RID: 2486
		[DispId(12)]
		bool IsCertificateRevoked { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x060009B7 RID: 2487
		[DispId(13)]
		bool IsCertificateUntrusted { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060009B8 RID: 2488
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowSignatureCertificate([MarshalAs(UnmanagedType.IUnknown)] [In] object ParentWindow);

		// Token: 0x060009B9 RID: 2489
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectSignatureCertificate([MarshalAs(UnmanagedType.IUnknown)] [In] object ParentWindow);

		// Token: 0x060009BA RID: 2490
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCertificateDetailByThumbprint([MarshalAs(UnmanagedType.BStr)] [In] string bstrThumbprint);
	}
}
