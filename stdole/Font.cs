using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x0200000A RID: 10
	[TypeLibType(4096)]
	[DefaultMember("Name")]
	[Guid("BEF6E003-A874-101A-8BBA-00AA00300CAB")]
	[InterfaceType(2)]
	[ComImport]
	public interface Font
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001B RID: 27
		// (set) Token: 0x0600001C RID: 28
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001D RID: 29
		// (set) Token: 0x0600001E RID: 30
		[DispId(2)]
		decimal Size { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001F RID: 31
		// (set) Token: 0x06000020 RID: 32
		[DispId(3)]
		bool Bold { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000021 RID: 33
		// (set) Token: 0x06000022 RID: 34
		[DispId(4)]
		bool Italic { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000023 RID: 35
		// (set) Token: 0x06000024 RID: 36
		[DispId(5)]
		bool Underline { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000025 RID: 37
		// (set) Token: 0x06000026 RID: 38
		[DispId(6)]
		bool Strikethrough { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000027 RID: 39
		// (set) Token: 0x06000028 RID: 40
		[DispId(7)]
		short Weight { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000029 RID: 41
		// (set) Token: 0x0600002A RID: 42
		[DispId(8)]
		short Charset { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] set; }
	}
}
