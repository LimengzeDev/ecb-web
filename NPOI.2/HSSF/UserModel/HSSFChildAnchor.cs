using System;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200031F RID: 799
	public class HSSFChildAnchor : HSSFAnchor
	{
		// Token: 0x06001D84 RID: 7556 RVA: 0x000546E9 File Offset: 0x000528E9
		public HSSFChildAnchor()
		{
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x000546F1 File Offset: 0x000528F1
		public HSSFChildAnchor(int dx1, int dy1, int dx2, int dy2) : base(dx1, dy1, dx2, dy2)
		{
		}

		// Token: 0x06001D86 RID: 7558 RVA: 0x000546FE File Offset: 0x000528FE
		public void SetAnchor(int dx1, int dy1, int dx2, int dy2)
		{
			base.Dx1 = dx1;
			base.Dy1 = dy1;
			base.Dx2 = dx2;
			base.Dy2 = dy2;
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06001D87 RID: 7559 RVA: 0x0005471D File Offset: 0x0005291D
		public override bool IsHorizontallyFlipped
		{
			get
			{
				return base.Dx1 > base.Dx2;
			}
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06001D88 RID: 7560 RVA: 0x0005472D File Offset: 0x0005292D
		public override bool IsVerticallyFlipped
		{
			get
			{
				return base.Dy1 > base.Dy2;
			}
		}
	}
}
