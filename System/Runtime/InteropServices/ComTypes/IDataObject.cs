using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020003E1 RID: 993
	[Guid("0000010E-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IDataObject
	{
		// Token: 0x060025FC RID: 9724
		void GetData([In] ref FORMATETC format, out STGMEDIUM medium);

		// Token: 0x060025FD RID: 9725
		void GetDataHere([In] ref FORMATETC format, ref STGMEDIUM medium);

		// Token: 0x060025FE RID: 9726
		[PreserveSig]
		int QueryGetData([In] ref FORMATETC format);

		// Token: 0x060025FF RID: 9727
		[PreserveSig]
		int GetCanonicalFormatEtc([In] ref FORMATETC formatIn, out FORMATETC formatOut);

		// Token: 0x06002600 RID: 9728
		void SetData([In] ref FORMATETC formatIn, [In] ref STGMEDIUM medium, [MarshalAs(UnmanagedType.Bool)] bool release);

		// Token: 0x06002601 RID: 9729
		IEnumFORMATETC EnumFormatEtc(DATADIR direction);

		// Token: 0x06002602 RID: 9730
		[PreserveSig]
		int DAdvise([In] ref FORMATETC pFormatetc, ADVF advf, IAdviseSink adviseSink, out int connection);

		// Token: 0x06002603 RID: 9731
		void DUnadvise(int connection);

		// Token: 0x06002604 RID: 9732
		[PreserveSig]
		int EnumDAdvise(out IEnumSTATDATA enumAdvise);
	}
}
