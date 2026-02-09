using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000049 RID: 73
	[Guid("0002E170-0000-0000-C000-000000000046")]
	[ClassInterface(0)]
	[DefaultMember("Name")]
	[TypeLibType(2)]
	[ComImport]
	public class CodeModuleClass : _CodeModule, CodeModule
	{
		// Token: 0x06000176 RID: 374
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern CodeModuleClass();

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000177 RID: 375
		[DispId(1610743808)]
		public virtual extern VBComponent Parent { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000178 RID: 376
		[DispId(1610743809)]
		public virtual extern VBE VBE { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000179 RID: 377
		// (set) Token: 0x0600017A RID: 378
		[DispId(0)]
		[IndexerName("Name")]
		public virtual extern string Name { [DispId(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600017B RID: 379
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddFromString([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x0600017C RID: 380
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddFromFile([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600017D RID: 381
		[DispId(1610743814)]
		public virtual extern string Lines { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600017E RID: 382
		[DispId(1610743815)]
		public virtual extern int CountOfLines { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600017F RID: 383
		[DispId(1610743816)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void InsertLines([In] int Line, [MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x06000180 RID: 384
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DeleteLines([In] int StartLine, [In] int Count = 1);

		// Token: 0x06000181 RID: 385
		[DispId(1610743818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReplaceLine([In] int Line, [MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000182 RID: 386
		[DispId(1610743819)]
		public virtual extern int ProcStartLine { [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000183 RID: 387
		[DispId(1610743820)]
		public virtual extern int ProcCountLines { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000184 RID: 388
		[DispId(1610743821)]
		public virtual extern int ProcBodyLine { [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000185 RID: 389
		[DispId(1610743822)]
		public virtual extern string ProcOfLine { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000186 RID: 390
		[DispId(1610743823)]
		public virtual extern int CountOfDeclarationLines { [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000187 RID: 391
		[DispId(1610743824)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int CreateEventProc([MarshalAs(UnmanagedType.BStr)] [In] string EventName, [MarshalAs(UnmanagedType.BStr)] [In] string ObjectName);

		// Token: 0x06000188 RID: 392
		[DispId(1610743825)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Find([MarshalAs(UnmanagedType.BStr)] [In] string Target, [In] [Out] ref int StartLine, [In] [Out] ref int StartColumn, [In] [Out] ref int EndLine, [In] [Out] ref int EndColumn, [In] bool WholeWord = false, [In] bool MatchCase = false, [In] bool PatternSearch = false);

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000189 RID: 393
		[DispId(1610743826)]
		public virtual extern CodePane CodePane { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
