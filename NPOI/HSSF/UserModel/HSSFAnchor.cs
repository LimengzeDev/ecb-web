using System;
using NPOI.DDF;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000343 RID: 835
	public abstract class HSSFAnchor
	{
		// Token: 0x06001FA1 RID: 8097 RVA: 0x0006D826 File Offset: 0x0006BA26
		public HSSFAnchor()
		{
			this.CreateEscherAnchor();
		}

		// Token: 0x06001FA2 RID: 8098 RVA: 0x0006D834 File Offset: 0x0006BA34
		public HSSFAnchor(int dx1, int dy1, int dx2, int dy2)
		{
			this.CreateEscherAnchor();
			this.Dx1 = dx1;
			this.Dy1 = dy1;
			this.Dx2 = dx2;
			this.Dy2 = dy2;
		}

		// Token: 0x06001FA3 RID: 8099 RVA: 0x0006D860 File Offset: 0x0006BA60
		public static HSSFAnchor CreateAnchorFromEscher(EscherContainerRecord container)
		{
			if (container.GetChildById(-4081) != null)
			{
				return new HSSFChildAnchor((EscherChildAnchorRecord)container.GetChildById(-4081));
			}
			if (container.GetChildById(-4080) != null)
			{
				return new HSSFClientAnchor((EscherClientAnchorRecord)container.GetChildById(-4080));
			}
			return null;
		}

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x06001FA4 RID: 8100
		// (set) Token: 0x06001FA5 RID: 8101
		public abstract int Dx1 { get; set; }

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x06001FA6 RID: 8102
		// (set) Token: 0x06001FA7 RID: 8103
		public abstract int Dy1 { get; set; }

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x06001FA8 RID: 8104
		// (set) Token: 0x06001FA9 RID: 8105
		public abstract int Dy2 { get; set; }

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x06001FAA RID: 8106
		// (set) Token: 0x06001FAB RID: 8107
		public abstract int Dx2 { get; set; }

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06001FAC RID: 8108
		public abstract bool IsHorizontallyFlipped { get; }

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06001FAD RID: 8109
		public abstract bool IsVerticallyFlipped { get; }

		// Token: 0x06001FAE RID: 8110
		internal abstract EscherRecord GetEscherAnchor();

		// Token: 0x06001FAF RID: 8111
		protected abstract void CreateEscherAnchor();

		// Token: 0x04001170 RID: 4464
		protected bool _isHorizontallyFlipped;

		// Token: 0x04001171 RID: 4465
		protected bool _isVerticallyFlipped;
	}
}
