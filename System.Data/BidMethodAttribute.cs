using System;
using System.Diagnostics;

// Token: 0x02000031 RID: 49
[Conditional("CODE_ANALYSIS")]
[AttributeUsage(AttributeTargets.Method)]
internal sealed class BidMethodAttribute : Attribute
{
	// Token: 0x06000129 RID: 297 RVA: 0x00039A7C File Offset: 0x00038E7C
	internal BidMethodAttribute()
	{
		this.m_enabled = true;
	}

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x0600012A RID: 298 RVA: 0x00039A98 File Offset: 0x00038E98
	// (set) Token: 0x0600012B RID: 299 RVA: 0x00039AAC File Offset: 0x00038EAC
	public bool Enabled
	{
		get
		{
			return this.m_enabled;
		}
		set
		{
			this.m_enabled = value;
		}
	}

	// Token: 0x040000C1 RID: 193
	private bool m_enabled;
}
