using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000AF RID: 175
	[Guid("000C0410-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SignatureSet : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x060006DE RID: 1758
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x060006DF RID: 1759
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060006E0 RID: 1760
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x060006E1 RID: 1761
		[DispId(1610809345)]
		int Count { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003C5 RID: 965
		[DispId(0)]
		Signature this[[In] int iSig]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060006E3 RID: 1763
		[TypeLibFunc(64)]
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Signature Add();

		// Token: 0x060006E4 RID: 1764
		[TypeLibFunc(64)]
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Commit();

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x060006E5 RID: 1765
		[DispId(1610809349)]
		object Parent { [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060006E6 RID: 1766
		[DispId(1610809350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Signature AddNonVisibleSignature([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varSigProv);

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060006E7 RID: 1767
		[DispId(1610809351)]
		bool CanAddSignatureLine { [DispId(1610809351)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060006E8 RID: 1768
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Signature AddSignatureLine([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varSigProv);

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x060006E9 RID: 1769
		// (set) Token: 0x060006EA RID: 1770
		[DispId(1610809353)]
		MsoSignatureSubset Subset { [DispId(1610809353)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809353)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003C9 RID: 969
		// (set) Token: 0x060006EB RID: 1771
		[DispId(1610809355)]
		bool ShowSignaturesPane { [DispId(1610809355)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
