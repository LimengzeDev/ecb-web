using System;

namespace NPOI.SS.UserModel.Charts
{
	// Token: 0x02000528 RID: 1320
	public interface IManualLayout
	{
		// Token: 0x06002D1D RID: 11549
		void SetTarget(LayoutTarget target);

		// Token: 0x06002D1E RID: 11550
		LayoutTarget GetTarget();

		// Token: 0x06002D1F RID: 11551
		void SetXMode(LayoutMode mode);

		// Token: 0x06002D20 RID: 11552
		LayoutMode GetXMode();

		// Token: 0x06002D21 RID: 11553
		void SetYMode(LayoutMode mode);

		// Token: 0x06002D22 RID: 11554
		LayoutMode GetYMode();

		// Token: 0x06002D23 RID: 11555
		double GetX();

		// Token: 0x06002D24 RID: 11556
		void SetX(double x);

		// Token: 0x06002D25 RID: 11557
		double GetY();

		// Token: 0x06002D26 RID: 11558
		void SetY(double y);

		// Token: 0x06002D27 RID: 11559
		void SetWidthMode(LayoutMode mode);

		// Token: 0x06002D28 RID: 11560
		LayoutMode GetWidthMode();

		// Token: 0x06002D29 RID: 11561
		void SetHeightMode(LayoutMode mode);

		// Token: 0x06002D2A RID: 11562
		LayoutMode GetHeightMode();

		// Token: 0x06002D2B RID: 11563
		void SetWidthRatio(double ratio);

		// Token: 0x06002D2C RID: 11564
		double GetWidthRatio();

		// Token: 0x06002D2D RID: 11565
		void SetHeightRatio(double ratio);

		// Token: 0x06002D2E RID: 11566
		double GetHeightRatio();
	}
}
