using System;
using NPOI.DDF;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200034C RID: 844
	public class HSSFChildAnchor : HSSFAnchor
	{
		// Token: 0x060020BA RID: 8378 RVA: 0x0006FA89 File Offset: 0x0006DC89
		public HSSFChildAnchor(EscherChildAnchorRecord escherChildAnchorRecord)
		{
			this._escherChildAnchor = escherChildAnchorRecord;
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x0006FA98 File Offset: 0x0006DC98
		public HSSFChildAnchor()
		{
			this._escherChildAnchor = new EscherChildAnchorRecord();
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x0006FAAB File Offset: 0x0006DCAB
		public HSSFChildAnchor(int dx1, int dy1, int dx2, int dy2) : base(Math.Min(dx1, dx2), Math.Min(dy1, dy2), Math.Max(dx1, dx2), Math.Max(dy1, dy2))
		{
			if (dx1 > dx2)
			{
				this._isHorizontallyFlipped = true;
			}
			if (dy1 > dy2)
			{
				this._isVerticallyFlipped = true;
			}
		}

		// Token: 0x060020BD RID: 8381 RVA: 0x0006FAE8 File Offset: 0x0006DCE8
		public void SetAnchor(int dx1, int dy1, int dx2, int dy2)
		{
			this.Dx1 = Math.Min(dx1, dx2);
			this.Dy1 = Math.Min(dy1, dy2);
			this.Dx2 = Math.Max(dx1, dx2);
			this.Dy2 = Math.Max(dy1, dy2);
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x060020BE RID: 8382 RVA: 0x0006FB20 File Offset: 0x0006DD20
		public override bool IsHorizontallyFlipped
		{
			get
			{
				return this._isHorizontallyFlipped;
			}
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x060020BF RID: 8383 RVA: 0x0006FB28 File Offset: 0x0006DD28
		public override bool IsVerticallyFlipped
		{
			get
			{
				return this._isVerticallyFlipped;
			}
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x060020C0 RID: 8384 RVA: 0x0006FB30 File Offset: 0x0006DD30
		// (set) Token: 0x060020C1 RID: 8385 RVA: 0x0006FB3D File Offset: 0x0006DD3D
		public override int Dx1
		{
			get
			{
				return this._escherChildAnchor.Dx1;
			}
			set
			{
				this._escherChildAnchor.Dx1 = (int)((short)value);
			}
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x060020C2 RID: 8386 RVA: 0x0006FB4C File Offset: 0x0006DD4C
		// (set) Token: 0x060020C3 RID: 8387 RVA: 0x0006FB59 File Offset: 0x0006DD59
		public override int Dx2
		{
			get
			{
				return this._escherChildAnchor.Dx2;
			}
			set
			{
				this._escherChildAnchor.Dx2 = (int)((short)value);
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x060020C4 RID: 8388 RVA: 0x0006FB68 File Offset: 0x0006DD68
		// (set) Token: 0x060020C5 RID: 8389 RVA: 0x0006FB75 File Offset: 0x0006DD75
		public override int Dy1
		{
			get
			{
				return this._escherChildAnchor.Dy1;
			}
			set
			{
				this._escherChildAnchor.Dy1 = (int)((short)value);
			}
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x060020C6 RID: 8390 RVA: 0x0006FB84 File Offset: 0x0006DD84
		// (set) Token: 0x060020C7 RID: 8391 RVA: 0x0006FB91 File Offset: 0x0006DD91
		public override int Dy2
		{
			get
			{
				return this._escherChildAnchor.Dy2;
			}
			set
			{
				this._escherChildAnchor.Dy2 = (int)((short)value);
			}
		}

		// Token: 0x060020C8 RID: 8392 RVA: 0x0006FBA0 File Offset: 0x0006DDA0
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (obj == this)
			{
				return true;
			}
			if (obj.GetType() != base.GetType())
			{
				return false;
			}
			HSSFChildAnchor hssfchildAnchor = (HSSFChildAnchor)obj;
			return hssfchildAnchor.Dx1 == this.Dx1 && hssfchildAnchor.Dx2 == this.Dx2 && hssfchildAnchor.Dy1 == this.Dy1 && hssfchildAnchor.Dy2 == this.Dy2;
		}

		// Token: 0x060020C9 RID: 8393 RVA: 0x0006FC0E File Offset: 0x0006DE0E
		internal override EscherRecord GetEscherAnchor()
		{
			return this._escherChildAnchor;
		}

		// Token: 0x060020CA RID: 8394 RVA: 0x0006FC16 File Offset: 0x0006DE16
		protected override void CreateEscherAnchor()
		{
			this._escherChildAnchor = new EscherChildAnchorRecord();
		}

		// Token: 0x04001188 RID: 4488
		private EscherChildAnchorRecord _escherChildAnchor;
	}
}
