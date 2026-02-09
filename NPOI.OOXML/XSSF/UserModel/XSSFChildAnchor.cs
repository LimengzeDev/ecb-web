using System;
using NPOI.OpenXmlFormats.Dml;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200004B RID: 75
	public class XSSFChildAnchor : XSSFAnchor
	{
		// Token: 0x06000479 RID: 1145 RVA: 0x000146B4 File Offset: 0x000128B4
		public XSSFChildAnchor(int x, int y, int cx, int cy)
		{
			this.t2d = new CT_Transform2D();
			CT_Point2D ct_Point2D = this.t2d.AddNewOff();
			CT_PositiveSize2D ct_PositiveSize2D = this.t2d.AddNewExt();
			ct_Point2D.x = (long)x;
			ct_Point2D.y = (long)y;
			ct_PositiveSize2D.cx = (long)Math.Abs(cx - x);
			ct_PositiveSize2D.cy = (long)Math.Abs(cy - y);
			if (x > cx)
			{
				this.t2d.flipH = true;
			}
			if (y > cy)
			{
				this.t2d.flipV = true;
			}
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0001473A File Offset: 0x0001293A
		public XSSFChildAnchor(CT_Transform2D t2d)
		{
			this.t2d = t2d;
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00014749 File Offset: 0x00012949
		public CT_Transform2D GetCTTransform2D()
		{
			return this.t2d;
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x00014751 File Offset: 0x00012951
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x00014764 File Offset: 0x00012964
		public override int Dx1
		{
			get
			{
				return (int)this.t2d.off.x;
			}
			set
			{
				this.t2d.off.y = (long)value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x00014778 File Offset: 0x00012978
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x0001478B File Offset: 0x0001298B
		public override int Dy1
		{
			get
			{
				return (int)this.t2d.off.y;
			}
			set
			{
				this.t2d.off.y = (long)value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x0001479F File Offset: 0x0001299F
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x000147BA File Offset: 0x000129BA
		public override int Dy2
		{
			get
			{
				return (int)((long)this.Dy1 + this.t2d.ext.cy);
			}
			set
			{
				this.t2d.ext.cy = (long)(value - this.Dy1);
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x000147D5 File Offset: 0x000129D5
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x000147F0 File Offset: 0x000129F0
		public override int Dx2
		{
			get
			{
				return (int)((long)this.Dx1 + this.t2d.ext.cx);
			}
			set
			{
				this.t2d.ext.cx = (long)(value - this.Dx1);
			}
		}

		// Token: 0x04000127 RID: 295
		private CT_Transform2D t2d;
	}
}
