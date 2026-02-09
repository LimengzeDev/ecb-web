using System;
using System.Collections;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020003E2 RID: 994
	public class HSSFShapeGroup : HSSFShape, HSSFShapeContainer
	{
		// Token: 0x060023FC RID: 9212 RVA: 0x0006C2D2 File Offset: 0x0006A4D2
		public HSSFShapeGroup(HSSFShape parent, HSSFAnchor anchor) : base(parent, anchor)
		{
		}

		// Token: 0x060023FD RID: 9213 RVA: 0x0006C300 File Offset: 0x0006A500
		public HSSFShapeGroup CreateGroup(HSSFChildAnchor anchor)
		{
			HSSFShapeGroup hssfshapeGroup = new HSSFShapeGroup(this, anchor);
			hssfshapeGroup.Anchor = anchor;
			this.shapes.Add(hssfshapeGroup);
			return hssfshapeGroup;
		}

		// Token: 0x060023FE RID: 9214 RVA: 0x0006C32C File Offset: 0x0006A52C
		public HSSFSimpleShape CreateShape(HSSFChildAnchor anchor)
		{
			HSSFSimpleShape hssfsimpleShape = new HSSFSimpleShape(this, anchor);
			hssfsimpleShape.Anchor = anchor;
			this.shapes.Add(hssfsimpleShape);
			return hssfsimpleShape;
		}

		// Token: 0x060023FF RID: 9215 RVA: 0x0006C358 File Offset: 0x0006A558
		public HSSFTextbox CreateTextbox(HSSFChildAnchor anchor)
		{
			HSSFTextbox hssftextbox = new HSSFTextbox(this, anchor);
			hssftextbox.Anchor = anchor;
			this.shapes.Add(hssftextbox);
			return hssftextbox;
		}

		// Token: 0x06002400 RID: 9216 RVA: 0x0006C384 File Offset: 0x0006A584
		public HSSFPolygon CreatePolygon(HSSFChildAnchor anchor)
		{
			HSSFPolygon hssfpolygon = new HSSFPolygon(this, anchor);
			hssfpolygon.Anchor = anchor;
			this.shapes.Add(hssfpolygon);
			return hssfpolygon;
		}

		// Token: 0x06002401 RID: 9217 RVA: 0x0006C3B0 File Offset: 0x0006A5B0
		public HSSFPicture CreatePicture(HSSFChildAnchor anchor, int pictureIndex)
		{
			HSSFPicture hssfpicture = new HSSFPicture(this, anchor);
			hssfpicture.Anchor = anchor;
			hssfpicture.PictureIndex = pictureIndex;
			this.shapes.Add(hssfpicture);
			return hssfpicture;
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06002402 RID: 9218 RVA: 0x0006C3E1 File Offset: 0x0006A5E1
		public IList Children
		{
			get
			{
				return this.shapes;
			}
		}

		// Token: 0x06002403 RID: 9219 RVA: 0x0006C3E9 File Offset: 0x0006A5E9
		public void SetCoordinates(int x1, int y1, int x2, int y2)
		{
			this.x1 = x1;
			this.y1 = y1;
			this.x2 = x2;
			this.y2 = y2;
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06002404 RID: 9220 RVA: 0x0006C408 File Offset: 0x0006A608
		public int X1
		{
			get
			{
				return this.x1;
			}
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06002405 RID: 9221 RVA: 0x0006C410 File Offset: 0x0006A610
		public int Y1
		{
			get
			{
				return this.y1;
			}
		}

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06002406 RID: 9222 RVA: 0x0006C418 File Offset: 0x0006A618
		public int X2
		{
			get
			{
				return this.x2;
			}
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06002407 RID: 9223 RVA: 0x0006C420 File Offset: 0x0006A620
		public int Y2
		{
			get
			{
				return this.y2;
			}
		}

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x06002408 RID: 9224 RVA: 0x0006C428 File Offset: 0x0006A628
		public override int CountOfAllChildren
		{
			get
			{
				int num = this.shapes.Count;
				foreach (object obj in this.shapes)
				{
					HSSFShape hssfshape = (HSSFShape)obj;
					num += hssfshape.CountOfAllChildren;
				}
				return num;
			}
		}

		// Token: 0x040010FB RID: 4347
		private IList shapes = new ArrayList();

		// Token: 0x040010FC RID: 4348
		private int x1;

		// Token: 0x040010FD RID: 4349
		private int y1;

		// Token: 0x040010FE RID: 4350
		private int x2 = 1023;

		// Token: 0x040010FF RID: 4351
		private int y2 = 255;
	}
}
