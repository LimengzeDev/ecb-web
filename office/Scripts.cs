using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000065 RID: 101
	[Guid("000C0340-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[DefaultMember("Item")]
	[ComImport]
	public interface Scripts : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000332 RID: 818
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000333 RID: 819
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000334 RID: 820
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000335 RID: 821
		[DispId(1610809345)]
		int Count { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000336 RID: 822
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000337 RID: 823
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Script Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000338 RID: 824
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Script Add([IDispatchConstant] [MarshalAs(UnmanagedType.IDispatch)] [In] [Optional] object Anchor, [In] MsoScriptLocation Location = MsoScriptLocation.msoScriptLocationInBody, [In] MsoScriptLanguage Language = MsoScriptLanguage.msoScriptLanguageVisualBasic, [MarshalAs(UnmanagedType.BStr)] [In] string Id = "", [MarshalAs(UnmanagedType.BStr)] [In] string Extended = "", [MarshalAs(UnmanagedType.BStr)] [In] string ScriptText = "");

		// Token: 0x06000339 RID: 825
		[DispId(1610809349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
