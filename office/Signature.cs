using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000B0 RID: 176
	[Guid("000C0411-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Signature : _IMsoDispObj
	{
		// Token: 0x170003CA RID: 970
		// (get) Token: 0x060006EC RID: 1772
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x060006ED RID: 1773
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x060006EE RID: 1774
		[DispId(1610809344)]
		string Signer { [DispId(1610809344)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x060006EF RID: 1775
		[DispId(1610809345)]
		string Issuer { [DispId(1610809345)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x060006F0 RID: 1776
		[DispId(1610809346)]
		object ExpireDate { [DispId(1610809346)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x060006F1 RID: 1777
		[DispId(1610809347)]
		bool IsValid { [DispId(1610809347)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x060006F2 RID: 1778
		// (set) Token: 0x060006F3 RID: 1779
		[DispId(1610809348)]
		bool AttachCertificate { [TypeLibFunc(64)] [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809348)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060006F4 RID: 1780
		[DispId(1610809350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x060006F5 RID: 1781
		[DispId(1610809351)]
		object Parent { [DispId(1610809351)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x060006F6 RID: 1782
		[DispId(1610809352)]
		bool IsCertificateExpired { [DispId(1610809352)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x060006F7 RID: 1783
		[DispId(1610809353)]
		bool IsCertificateRevoked { [TypeLibFunc(64)] [DispId(1610809353)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x060006F8 RID: 1784
		[DispId(1610809354)]
		object SignDate { [TypeLibFunc(64)] [DispId(1610809354)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x060006F9 RID: 1785
		[DispId(1610809355)]
		bool IsSigned { [DispId(1610809355)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060006FA RID: 1786
		[DispId(1610809356)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Sign([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varSigImg, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varDelSuggSigner, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varDelSuggSignerLine2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varDelSuggSignerEmail);

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x060006FB RID: 1787
		[DispId(1610809357)]
		SignatureInfo Details { [DispId(1610809357)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060006FC RID: 1788
		[DispId(1610809358)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowDetails();

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x060006FD RID: 1789
		[DispId(1610809359)]
		bool CanSetup { [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x060006FE RID: 1790
		[DispId(1610809360)]
		SignatureSetup Setup { [DispId(1610809360)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x060006FF RID: 1791
		[DispId(1610809361)]
		bool IsSignatureLine { [DispId(1610809361)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000700 RID: 1792
		[DispId(1610809362)]
		object SignatureLineShape { [DispId(1610809362)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000701 RID: 1793
		[DispId(1610809363)]
		int SortHint { [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
