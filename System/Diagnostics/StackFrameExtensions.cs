using System;
using System.ComponentModel;

namespace System.Diagnostics
{
	// Token: 0x020004BA RID: 1210
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class StackFrameExtensions
	{
		// Token: 0x06002D40 RID: 11584 RVA: 0x000CBB54 File Offset: 0x000C9D54
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool HasNativeImage(this StackFrame stackFrame)
		{
			return stackFrame.GetNativeImageBase() != IntPtr.Zero;
		}

		// Token: 0x06002D41 RID: 11585 RVA: 0x000CBB66 File Offset: 0x000C9D66
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool HasMethod(this StackFrame stackFrame)
		{
			return stackFrame.GetMethod() != null;
		}

		// Token: 0x06002D42 RID: 11586 RVA: 0x000CBB74 File Offset: 0x000C9D74
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool HasILOffset(this StackFrame stackFrame)
		{
			return stackFrame.GetILOffset() != -1;
		}

		// Token: 0x06002D43 RID: 11587 RVA: 0x000CBB82 File Offset: 0x000C9D82
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool HasSource(this StackFrame stackFrame)
		{
			return stackFrame.GetFileName() != null;
		}

		// Token: 0x06002D44 RID: 11588 RVA: 0x000CBB8D File Offset: 0x000C9D8D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IntPtr GetNativeIP(this StackFrame stackFrame)
		{
			return IntPtr.Zero;
		}

		// Token: 0x06002D45 RID: 11589 RVA: 0x000CBB94 File Offset: 0x000C9D94
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IntPtr GetNativeImageBase(this StackFrame stackFrame)
		{
			return IntPtr.Zero;
		}
	}
}
