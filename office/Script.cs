using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000064 RID: 100
	[Guid("000C0341-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[DefaultMember("ScriptText")]
	[ComImport]
	public interface Script : _IMsoDispObj
	{
		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000324 RID: 804
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000325 RID: 805
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000326 RID: 806
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000327 RID: 807
		// (set) Token: 0x06000328 RID: 808
		[DispId(1610809345)]
		string Extended { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000329 RID: 809
		// (set) Token: 0x0600032A RID: 810
		[DispId(1610809347)]
		string Id { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600032B RID: 811
		// (set) Token: 0x0600032C RID: 812
		[DispId(1610809349)]
		MsoScriptLanguage Language { [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600032D RID: 813
		[DispId(1610809351)]
		MsoScriptLocation Location { [DispId(1610809351)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600032E RID: 814
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600032F RID: 815
		[DispId(1610809353)]
		object Shape { [DispId(1610809353)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000330 RID: 816
		// (set) Token: 0x06000331 RID: 817
		[DispId(0)]
		[IndexerName("ScriptText")]
		string ScriptText { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
