using System;

namespace System.Net.Mime
{
	// Token: 0x0200023D RID: 573
	internal class Base64WriteStateInfo : WriteStateInfoBase
	{
		// Token: 0x060015A8 RID: 5544 RVA: 0x000704FA File Offset: 0x0006E6FA
		internal Base64WriteStateInfo()
		{
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x00070502 File Offset: 0x0006E702
		internal Base64WriteStateInfo(int bufferSize, byte[] header, byte[] footer, int maxLineLength, int mimeHeaderLength) : base(bufferSize, header, footer, maxLineLength, mimeHeaderLength)
		{
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x060015AA RID: 5546 RVA: 0x00070511 File Offset: 0x0006E711
		// (set) Token: 0x060015AB RID: 5547 RVA: 0x00070519 File Offset: 0x0006E719
		internal int Padding { get; set; }

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x060015AC RID: 5548 RVA: 0x00070522 File Offset: 0x0006E722
		// (set) Token: 0x060015AD RID: 5549 RVA: 0x0007052A File Offset: 0x0006E72A
		internal byte LastBits { get; set; }
	}
}
