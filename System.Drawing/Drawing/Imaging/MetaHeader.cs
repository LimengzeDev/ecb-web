using System;
using System.Runtime.InteropServices;

namespace System.Drawing.Imaging
{
	// Token: 0x020000AB RID: 171
	[StructLayout(LayoutKind.Sequential, Pack = 2)]
	public sealed class MetaHeader
	{
		// Token: 0x17000388 RID: 904
		// (get) Token: 0x060009F9 RID: 2553 RVA: 0x000256AC File Offset: 0x000238AC
		// (set) Token: 0x060009FA RID: 2554 RVA: 0x000256B4 File Offset: 0x000238B4
		public short Type
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x000256BD File Offset: 0x000238BD
		// (set) Token: 0x060009FC RID: 2556 RVA: 0x000256C5 File Offset: 0x000238C5
		public short HeaderSize
		{
			get
			{
				return this.headerSize;
			}
			set
			{
				this.headerSize = value;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x060009FD RID: 2557 RVA: 0x000256CE File Offset: 0x000238CE
		// (set) Token: 0x060009FE RID: 2558 RVA: 0x000256D6 File Offset: 0x000238D6
		public short Version
		{
			get
			{
				return this.version;
			}
			set
			{
				this.version = value;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x060009FF RID: 2559 RVA: 0x000256DF File Offset: 0x000238DF
		// (set) Token: 0x06000A00 RID: 2560 RVA: 0x000256E7 File Offset: 0x000238E7
		public int Size
		{
			get
			{
				return this.size;
			}
			set
			{
				this.size = value;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000A01 RID: 2561 RVA: 0x000256F0 File Offset: 0x000238F0
		// (set) Token: 0x06000A02 RID: 2562 RVA: 0x000256F8 File Offset: 0x000238F8
		public short NoObjects
		{
			get
			{
				return this.noObjects;
			}
			set
			{
				this.noObjects = value;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000A03 RID: 2563 RVA: 0x00025701 File Offset: 0x00023901
		// (set) Token: 0x06000A04 RID: 2564 RVA: 0x00025709 File Offset: 0x00023909
		public int MaxRecord
		{
			get
			{
				return this.maxRecord;
			}
			set
			{
				this.maxRecord = value;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000A05 RID: 2565 RVA: 0x00025712 File Offset: 0x00023912
		// (set) Token: 0x06000A06 RID: 2566 RVA: 0x0002571A File Offset: 0x0002391A
		public short NoParameters
		{
			get
			{
				return this.noParameters;
			}
			set
			{
				this.noParameters = value;
			}
		}

		// Token: 0x0400092A RID: 2346
		private short type;

		// Token: 0x0400092B RID: 2347
		private short headerSize;

		// Token: 0x0400092C RID: 2348
		private short version;

		// Token: 0x0400092D RID: 2349
		private int size;

		// Token: 0x0400092E RID: 2350
		private short noObjects;

		// Token: 0x0400092F RID: 2351
		private int maxRecord;

		// Token: 0x04000930 RID: 2352
		private short noParameters;
	}
}
