using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000E4 RID: 228
	[DefaultMember("DomainName")]
	[Guid("000C0381-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SharedWorkspaceMember : _IMsoDispObj
	{
		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000874 RID: 2164
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000875 RID: 2165
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000876 RID: 2166
		[DispId(0)]
		[IndexerName("DomainName")]
		string DomainName { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000877 RID: 2167
		[DispId(1)]
		string Name { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000878 RID: 2168
		[DispId(2)]
		string Email { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000879 RID: 2169
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600087A RID: 2170
		[DispId(4)]
		string Id { [TypeLibFunc(64)] [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x0600087B RID: 2171
		[DispId(5)]
		object Parent { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
