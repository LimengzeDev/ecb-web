using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000048 RID: 72
	[DefaultMember("Name")]
	[Guid("0002E16E-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface _CodeModule
	{
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000163 RID: 355
		[DispId(1610743808)]
		VBComponent Parent { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000164 RID: 356
		[DispId(1610743809)]
		VBE VBE { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000165 RID: 357
		// (set) Token: 0x06000166 RID: 358
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000167 RID: 359
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddFromString([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x06000168 RID: 360
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddFromFile([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000169 RID: 361
		[DispId(1610743814)]
		string Lines { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600016A RID: 362
		[DispId(1610743815)]
		int CountOfLines { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600016B RID: 363
		[DispId(1610743816)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertLines([In] int Line, [MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x0600016C RID: 364
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteLines([In] int StartLine, [In] int Count = 1);

		// Token: 0x0600016D RID: 365
		[DispId(1610743818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplaceLine([In] int Line, [MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600016E RID: 366
		[DispId(1610743819)]
		int ProcStartLine { [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600016F RID: 367
		[DispId(1610743820)]
		int ProcCountLines { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000170 RID: 368
		[DispId(1610743821)]
		int ProcBodyLine { [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000171 RID: 369
		[DispId(1610743822)]
		string ProcOfLine { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000172 RID: 370
		[DispId(1610743823)]
		int CountOfDeclarationLines { [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000173 RID: 371
		[DispId(1610743824)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int CreateEventProc([MarshalAs(UnmanagedType.BStr)] [In] string EventName, [MarshalAs(UnmanagedType.BStr)] [In] string ObjectName);

		// Token: 0x06000174 RID: 372
		[DispId(1610743825)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Find([MarshalAs(UnmanagedType.BStr)] [In] string Target, [In] [Out] ref int StartLine, [In] [Out] ref int StartColumn, [In] [Out] ref int EndLine, [In] [Out] ref int EndColumn, [In] bool WholeWord = false, [In] bool MatchCase = false, [In] bool PatternSearch = false);

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000175 RID: 373
		[DispId(1610743826)]
		CodePane CodePane { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
