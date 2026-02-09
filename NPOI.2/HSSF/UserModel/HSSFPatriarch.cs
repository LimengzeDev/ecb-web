using System;
using System.Collections;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020002B6 RID: 694
	public class HSSFPatriarch : HSSFShapeContainer, Drawing
	{
		// Token: 0x06001945 RID: 6469 RVA: 0x00046D8C File Offset: 0x00044F8C
		public HSSFPatriarch(HSSFSheet sheet, EscherAggregate boundAggregate)
		{
			this.boundAggregate = boundAggregate;
			this.sheet = sheet;
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x00046DC4 File Offset: 0x00044FC4
		public HSSFShapeGroup CreateGroup(HSSFClientAnchor anchor)
		{
			HSSFShapeGroup hssfshapeGroup = new HSSFShapeGroup(null, anchor);
			hssfshapeGroup.Anchor = anchor;
			this.shapes.Add(hssfshapeGroup);
			return hssfshapeGroup;
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x00046DF0 File Offset: 0x00044FF0
		public HSSFSimpleShape CreateSimpleShape(HSSFClientAnchor anchor)
		{
			HSSFSimpleShape hssfsimpleShape = new HSSFSimpleShape(null, anchor);
			hssfsimpleShape.Anchor = anchor;
			this.shapes.Add(hssfsimpleShape);
			return hssfsimpleShape;
		}

		// Token: 0x06001948 RID: 6472 RVA: 0x00046E1C File Offset: 0x0004501C
		public Picture CreatePicture(ClientAnchor anchor, int pictureIndex)
		{
			HSSFPicture hssfpicture = new HSSFPicture(null, (HSSFClientAnchor)anchor);
			hssfpicture.PictureIndex = pictureIndex;
			hssfpicture.Anchor = (HSSFClientAnchor)anchor;
			hssfpicture.Patriarch = this;
			this.shapes.Add(hssfpicture);
			return hssfpicture;
		}

		// Token: 0x06001949 RID: 6473 RVA: 0x00046E60 File Offset: 0x00045060
		public HSSFPolygon CreatePolygon(ClientAnchor anchor)
		{
			HSSFPolygon hssfpolygon = new HSSFPolygon(null, (HSSFAnchor)anchor);
			hssfpolygon.Anchor = (HSSFAnchor)anchor;
			this.shapes.Add(hssfpolygon);
			return hssfpolygon;
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x00046E94 File Offset: 0x00045094
		public Textbox CreateTextbox(ClientAnchor anchor)
		{
			HSSFTextbox hssftextbox = new HSSFTextbox(null, (HSSFAnchor)anchor);
			hssftextbox.Anchor = (HSSFAnchor)anchor;
			this.shapes.Add(hssftextbox);
			return hssftextbox;
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x00046EC8 File Offset: 0x000450C8
		public Comment CreateCellComment(ClientAnchor anchor)
		{
			HSSFComment hssfcomment = new HSSFComment(null, (HSSFAnchor)anchor);
			hssfcomment.Anchor = (HSSFAnchor)anchor;
			this.shapes.Add(hssfcomment);
			return hssfcomment;
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x0600194C RID: 6476 RVA: 0x00046EFC File Offset: 0x000450FC
		public IList Children
		{
			get
			{
				return this.shapes;
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x0600194D RID: 6477 RVA: 0x00046F04 File Offset: 0x00045104
		public int CountOfAllChildren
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

		// Token: 0x0600194E RID: 6478 RVA: 0x00046F49 File Offset: 0x00045149
		public void SetCoordinates(int x1, int y1, int x2, int y2)
		{
			this.x1 = x1;
			this.y1 = y1;
			this.x2 = x2;
			this.y2 = y2;
		}

		// Token: 0x0600194F RID: 6479 RVA: 0x00046F68 File Offset: 0x00045168
		public bool ContainsChart()
		{
			EscherOptRecord escherOptRecord = (EscherOptRecord)this.boundAggregate.FindFirstWithId(-4085);
			if (escherOptRecord == null)
			{
				return false;
			}
			foreach (object obj in escherOptRecord.EscherProperties)
			{
				EscherProperty escherProperty = (EscherProperty)obj;
				if (escherProperty.PropertyNumber == 896 && escherProperty.IsComplex)
				{
					EscherComplexProperty escherComplexProperty = (EscherComplexProperty)escherProperty;
					string fromUnicodeLE = StringUtil.GetFromUnicodeLE(escherComplexProperty.ComplexData);
					if (fromUnicodeLE.Equals("Chart 1\0"))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06001950 RID: 6480 RVA: 0x00046FEC File Offset: 0x000451EC
		public int X1
		{
			get
			{
				return this.x1;
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06001951 RID: 6481 RVA: 0x00046FF4 File Offset: 0x000451F4
		public int Y1
		{
			get
			{
				return this.y1;
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06001952 RID: 6482 RVA: 0x00046FFC File Offset: 0x000451FC
		public int X2
		{
			get
			{
				return this.x2;
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06001953 RID: 6483 RVA: 0x00047004 File Offset: 0x00045204
		public int Y2
		{
			get
			{
				return this.y2;
			}
		}

		// Token: 0x06001954 RID: 6484 RVA: 0x0004700C File Offset: 0x0004520C
		protected EscherAggregate _GetBoundAggregate()
		{
			return this.boundAggregate;
		}

		// Token: 0x04000BFD RID: 3069
		private IList shapes = new ArrayList();

		// Token: 0x04000BFE RID: 3070
		public HSSFSheet sheet;

		// Token: 0x04000BFF RID: 3071
		private int x1;

		// Token: 0x04000C00 RID: 3072
		private int y1;

		// Token: 0x04000C01 RID: 3073
		private int x2 = 1023;

		// Token: 0x04000C02 RID: 3074
		private int y2 = 255;

		// Token: 0x04000C03 RID: 3075
		private EscherAggregate boundAggregate;
	}
}
