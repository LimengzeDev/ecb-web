using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000374 RID: 884
	public interface IColor
	{
		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x060022C1 RID: 8897
		short Indexed { get; }

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x060022C2 RID: 8898
		byte[] RGB { get; }
	}
}
