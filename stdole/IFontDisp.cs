using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x0200000B RID: 11
	[Guid("BEF6E003-A874-101A-8BBA-00AA00300CAB")]
	[InterfaceType(2)]
	[DefaultMember("Name")]
	[ComImport]
	public interface IFontDisp
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002B RID: 43
		// (set) Token: 0x0600002C RID: 44
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002D RID: 45
		// (set) Token: 0x0600002E RID: 46
		[DispId(2)]
		decimal Size { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002F RID: 47
		// (set) Token: 0x06000030 RID: 48
		[DispId(3)]
		bool Bold { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000031 RID: 49
		// (set) Token: 0x06000032 RID: 50
		[DispId(4)]
		bool Italic { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000033 RID: 51
		// (set) Token: 0x06000034 RID: 52
		[DispId(5)]
		bool Underline { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000035 RID: 53
		// (set) Token: 0x06000036 RID: 54
		[DispId(6)]
		bool Strikethrough { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000037 RID: 55
		// (set) Token: 0x06000038 RID: 56
		[DispId(7)]
		short Weight { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000039 RID: 57
		// (set) Token: 0x0600003A RID: 58
		[DispId(8)]
		short Charset { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] set; }
	}
}
