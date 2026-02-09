using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000F4 RID: 244
	[TypeLibType(4288)]
	[Guid("000208DB-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Workbooks : IEnumerable
	{
		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000805 RID: 2053
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000806 RID: 2054
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000807 RID: 2055
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000808 RID: 2056
		[DispId(181)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Workbook Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Template);

		// Token: 0x06000809 RID: 2057
		[LCIDConversion(0)]
		[DispId(277)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close();

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x0600080A RID: 2058
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x0600080B RID: 2059
		[DispId(170)]
		Workbook Item { [DispId(170)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600080C RID: 2060
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x0600080D RID: 2061
		[TypeLibFunc(1088)]
		[LCIDConversion(13)]
		[DispId(682)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Workbook _Open([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UpdateLinks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Origin, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Delimiter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Editable, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Notify, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Converter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru);

		// Token: 0x0600080E RID: 2062
		[TypeLibFunc(1088)]
		[DispId(683)]
		[LCIDConversion(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void __OpenText([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Origin, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object StartRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DataType, [In] XlTextQualifier TextQualifier = XlTextQualifier.xlTextQualifierDoubleQuote, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ConsecutiveDelimiter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Tab, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Semicolon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Comma, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Space, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Other, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OtherChar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FieldInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x170003A9 RID: 937
		[DispId(0)]
		[IndexerName("_Default")]
		Workbook this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000810 RID: 2064
		[TypeLibFunc(1088)]
		[DispId(1773)]
		[LCIDConversion(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _OpenText([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Origin, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object StartRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DataType, [In] XlTextQualifier TextQualifier = XlTextQualifier.xlTextQualifierDoubleQuote, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ConsecutiveDelimiter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Tab, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Semicolon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Comma, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Space, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Other, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OtherChar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FieldInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DecimalSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ThousandsSeparator);

		// Token: 0x06000811 RID: 2065
		[LCIDConversion(15)]
		[DispId(1923)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Workbook Open([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UpdateLinks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Origin, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Delimiter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Editable, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Notify, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Converter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CorruptLoad);

		// Token: 0x06000812 RID: 2066
		[LCIDConversion(18)]
		[DispId(1924)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenText([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Origin, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object StartRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DataType, [In] XlTextQualifier TextQualifier = XlTextQualifier.xlTextQualifierDoubleQuote, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ConsecutiveDelimiter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Tab, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Semicolon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Comma, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Space, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Other, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OtherChar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FieldInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DecimalSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ThousandsSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TrailingMinusNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local);

		// Token: 0x06000813 RID: 2067
		[DispId(2067)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Workbook OpenDatabase([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CommandText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CommandType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ImportDataAs);

		// Token: 0x06000814 RID: 2068
		[DispId(2069)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckOut([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x06000815 RID: 2069
		[DispId(2070)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool CanCheckOut([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x06000816 RID: 2070
		[TypeLibFunc(1088)]
		[DispId(2071)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Workbook _OpenXML([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Stylesheets);

		// Token: 0x06000817 RID: 2071
		[DispId(2280)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Workbook OpenXML([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Stylesheets, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LoadOption);
	}
}
