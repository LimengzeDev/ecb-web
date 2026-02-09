using System;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.Model
{
	// Token: 0x0200017E RID: 382
	[Obsolete]
	public abstract class AbstractShape
	{
		// Token: 0x06000B7D RID: 2941 RVA: 0x0002C048 File Offset: 0x0002A248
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
				if (hssfShape is HSSFSimpleShape)
				{
					HSSFSimpleShape hssfsimpleShape = (HSSFSimpleShape)hssfShape;
					int shapeType = hssfsimpleShape.ShapeType;
					if (shapeType <= 20)
					{
						switch (shapeType)
						{
						case 1:
						case 3:
							abstractShape = new SimpleFilledShape(hssfsimpleShape, shapeId);
							goto IL_D1;
						case 2:
							break;
						default:
							if (shapeType == 20)
							{
								abstractShape = new LineShape(hssfsimpleShape, shapeId);
								goto IL_D1;
							}
							break;
						}
					}
					else
					{
						if (shapeType == 75)
						{
							abstractShape = new PictureShape(hssfsimpleShape, shapeId);
							goto IL_D1;
						}
						if (shapeType == 201)
						{
							abstractShape = new ComboboxShape(hssfsimpleShape, shapeId);
							goto IL_D1;
						}
					}
					throw new ArgumentException("Do not know how to handle this type of shape");
				}
				throw new ArgumentException("Unknown shape type");
			}
			IL_D1:
			EscherSpRecord escherSpRecord = (EscherSpRecord)abstractShape.SpContainer.GetChildById(-4086);
			if (hssfShape.Parent != null)
			{
				escherSpRecord.Flags |= 2;
			}
			return abstractShape;
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000B7F RID: 2943
		public abstract EscherContainerRecord SpContainer { get; }

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000B80 RID: 2944
		public abstract ObjRecord ObjRecord { get; }

		// Token: 0x06000B81 RID: 2945 RVA: 0x0002C15B File Offset: 0x0002A35B
		protected virtual EscherRecord CreateAnchor(HSSFAnchor userAnchor)
		{
			return ConvertAnchor.CreateAnchor(userAnchor);
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0002C164 File Offset: 0x0002A364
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
			if (shape.LineWidth != 9525)
			{
				opt.AddEscherProperty(new EscherSimpleProperty(459, shape.LineWidth));
				num++;
			}
			if (shape.LineStyle != LineStyle.Solid)
			{
				opt.AddEscherProperty(new EscherSimpleProperty(462, (int)shape.LineStyle));
				opt.AddEscherProperty(new EscherSimpleProperty(471, 0));
				if (shape.LineStyle == LineStyle.None)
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

		// Token: 0x06000B83 RID: 2947 RVA: 0x0002C293 File Offset: 0x0002A493
		protected virtual int GetCmoObjectId(int shapeId)
		{
			return shapeId - 1024;
		}
	}
}
