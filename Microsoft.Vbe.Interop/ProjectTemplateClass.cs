using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000022 RID: 34
	[ClassInterface(0)]
	[Guid("32CDF9E0-1602-11CE-BFDC-08002B2B8CDA")]
	[TypeLibType(18)]
	[ComImport]
	public class ProjectTemplateClass : _ProjectTemplate, ProjectTemplate
	{
		// Token: 0x0600006E RID: 110
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ProjectTemplateClass();

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600006F RID: 111
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000070 RID: 112
		[DispId(2)]
		public virtual extern Application Parent { [DispId(2)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
