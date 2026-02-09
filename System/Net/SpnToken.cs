using System;

namespace System.Net
{
	// Token: 0x0200020D RID: 525
	internal class SpnToken
	{
		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x0600138D RID: 5005 RVA: 0x00066D14 File Offset: 0x00064F14
		// (set) Token: 0x0600138E RID: 5006 RVA: 0x00066D1C File Offset: 0x00064F1C
		internal bool IsTrusted
		{
			get
			{
				return this.isTrusted;
			}
			set
			{
				this.isTrusted = false;
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x0600138F RID: 5007 RVA: 0x00066D25 File Offset: 0x00064F25
		internal string Spn
		{
			get
			{
				return this.spn;
			}
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x00066D2D File Offset: 0x00064F2D
		internal SpnToken(string spn) : this(spn, true)
		{
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x00066D37 File Offset: 0x00064F37
		internal SpnToken(string spn, bool trusted)
		{
			this.spn = spn;
			this.isTrusted = trusted;
		}

		// Token: 0x04001550 RID: 5456
		private readonly string spn;

		// Token: 0x04001551 RID: 5457
		private bool isTrusted;
	}
}
