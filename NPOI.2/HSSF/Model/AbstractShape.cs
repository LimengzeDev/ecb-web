using System;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;

namespace NPOI.HSSF.Model
{
	// Token: 0x020000DB RID: 219
	public abstract class AbstractShape
	{
		// Token: 0x0600072A RID: 1834 RVA: 0x00010A70 File Offset: 0x0000EC70
		public static AbstractShape CreateShape(HSSFShape hssfShape, int shapeId)
		{
			AbstractShape abstractShape;
			if (hssfShape is HSSFComment)
			{
				abstractShape = new CommentShape((HSSFComment)hssfShape, shapeId);
			}
			else if (hssfShape is HSSFTextbox)
			{
				abstractShape = new TextboxShape((HSSFTextbox)hssfShape, shapeId);
			}
			else if (hssfShape is HSSFPolygon)
			{
				abstractShape = new PolygonShape((HSSFPolygon)hssfShape, shapeId);
			}
			else
			{
				if (!(hssfShape is HSSFSimpleShape))
				{
					throw new ArgumentException("Unknown shape type");
				}
				HSSFSimpleShape hssfsimpleShape = (HSSFSimpleShape)hssfShape;
				int shapeType = hssfsimpleShape.ShapeType;
				switch (shapeType)
				{
				case 1:
					abstractShape = new LineShape(hssfsimpleShape, shapeId);
					break;
				case 2:
				case 3:
					abstractShape = new SimpleFilledShape(hssfsimpleShape, shapeId);
					break;
				default:
					if (shapeType != 8)
					{
						throw new ArgumentException("Do not know how to handle this type of shape");
					}
					abstractShape = new PictureShape(hssfsimpleShape, shapeId);
					break;
				}
			}
			EscherSpRecord childById = abstractShape.SpContainer.GetChildById(-4086);
			if (hssfShape.Parent != null)
			{
				childById.Flags |= 2;
			}
			return abstractShape;
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600072C RID: 1836
		public abstract EscherContainerRecord SpContainer { get; }

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600072D RID: 1837
		public abstract ObjRecord ObjRecord { get; }

		// Token: 0x0600072E RID: 1838 RVA: 0x00010B57 File Offset: 0x0000ED57
		protected virtual EscherRecord CreateAnchor(HSSFAnchor userAnchor)
		{
			return ConvertAnchor.CreateAnchor(userAnchor);
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00010B60 File Offset: 0x0000ED60
		protected virtual int AddStandardOptions(HSSFShape shape, EscherOptRecord opt)
		{
			opt.AddEscherProperty(new EscherBoolProperty(191, 524288));
			if (shape.IsNoFill)
			{
				opt.AddEscherProperty(new EscherBoolProperty(447, 1114112));
			}
			else
			{
				opt.AddEscherProperty(new EscherBoolProperty(447, 65536));
			}
			opt.AddEscherProperty(new EscherRGBProperty(385, shape.FillColor));
			opt.AddEscherProperty(new EscherBoolProperty(959, 524288));
			opt.AddEscherProperty(new EscherRGBProperty(448, shape.LineStyleColor));
			int num = 5;
			if (shape.LineWidth != HSSFShape.LINEWIDTH_DEFAULT)
			{
				opt.AddEscherProperty(new EscherSimpleProperty(459, shape.LineWidth));
				num++;
			}
			if (shape.LineStyle != HSSFShape.LINESTYLE_SOLID)
			{
				opt.AddEscherProperty(new EscherSimpleProperty(462, shape.LineStyle));
				opt.AddEscherProperty(new EscherSimpleProperty(471, 0));
				if (shape.LineStyle == HSSFShape.LINESTYLE_NONE)
				{
					opt.AddEscherProperty(new EscherBoolProperty(511, 524288));
				}
				else
				{
					opt.AddEscherProperty(new EscherBoolProperty(511, 524296));
				}
				num += 3;
			}
			opt.SortProperties();
			return num;
		}
	}
}
