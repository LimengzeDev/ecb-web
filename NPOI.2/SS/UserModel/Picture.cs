using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000007 RID: 7
	public interface Picture : Shape
	{
		// Token: 0x0600002C RID: 44
		void Resize();

		// Token: 0x0600002D RID: 45
		void Resize(double scale);

		// Token: 0x0600002E RID: 46
		ClientAnchor GetPreferredSize();
	}
}
