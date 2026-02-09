using System;
using NPOI.OpenXmlFormats.Dml;
using NPOI.OpenXmlFormats.Dml.Spreadsheet;
using NPOI.SS.UserModel;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000051 RID: 81
	public abstract class XSSFShape : IShape
	{
		// Token: 0x060004DC RID: 1244 RVA: 0x000155FD File Offset: 0x000137FD
		public XSSFDrawing GetDrawing()
		{
			return this.drawing;
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x00015605 File Offset: 0x00013805
		public IShape Parent
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0001560D File Offset: 0x0001380D
		public XSSFAnchor GetAnchor()
		{
			return this.anchor;
		}

		// Token: 0x060004DF RID: 1247
		protected internal abstract NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_ShapeProperties GetShapeProperties();

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x00015615 File Offset: 0x00013815
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x00015628 File Offset: 0x00013828
		public bool IsNoFill
		{
			get
			{
				return this.GetShapeProperties().noFill != null;
			}
			set
			{
				NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_ShapeProperties shapeProperties = this.GetShapeProperties();
				if (shapeProperties.IsSetPattFill())
				{
					shapeProperties.unsetPattFill();
				}
				if (shapeProperties.IsSetSolidFill())
				{
					shapeProperties.unsetSolidFill();
				}
				shapeProperties.noFill = new CT_NoFillProperties();
			}
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00015664 File Offset: 0x00013864
		public void SetFillColor(int red, int green, int blue)
		{
			NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_ShapeProperties shapeProperties = this.GetShapeProperties();
			CT_SolidColorFillProperties ct_SolidColorFillProperties = shapeProperties.IsSetSolidFill() ? shapeProperties.solidFill : shapeProperties.AddNewSolidFill();
			ct_SolidColorFillProperties.srgbClr = new CT_SRgbColor
			{
				val = new byte[]
				{
					(byte)red,
					(byte)green,
					(byte)blue
				}
			};
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x000156BC File Offset: 0x000138BC
		public void SetLineStyleColor(int red, int green, int blue)
		{
			NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_ShapeProperties shapeProperties = this.GetShapeProperties();
			CT_LineProperties ct_LineProperties = shapeProperties.IsSetLn() ? shapeProperties.ln : shapeProperties.AddNewLn();
			CT_SolidColorFillProperties ct_SolidColorFillProperties = ct_LineProperties.IsSetSolidFill() ? ct_LineProperties.solidFill : ct_LineProperties.AddNewSolidFill();
			ct_SolidColorFillProperties.srgbClr = new CT_SRgbColor
			{
				val = new byte[]
				{
					(byte)red,
					(byte)green,
					(byte)blue
				}
			};
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x0001572D File Offset: 0x0001392D
		public int CountOfAllChildren
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x00015734 File Offset: 0x00013934
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x0001573B File Offset: 0x0001393B
		public int FillColor
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x00015742 File Offset: 0x00013942
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x0001574C File Offset: 0x0001394C
		public virtual LineStyle LineStyle
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_ShapeProperties shapeProperties = this.GetShapeProperties();
				CT_LineProperties ct_LineProperties = shapeProperties.IsSetLn() ? shapeProperties.ln : shapeProperties.AddNewLn();
				ct_LineProperties.prstDash = new CT_PresetLineDashProperties
				{
					val = value + ST_PresetLineDashVal.dot
				};
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0001578D File Offset: 0x0001398D
		public virtual int LineStyleColor
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x00015794 File Offset: 0x00013994
		// (set) Token: 0x060004EB RID: 1259 RVA: 0x000157D8 File Offset: 0x000139D8
		public virtual double LineWidth
		{
			get
			{
				NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_ShapeProperties shapeProperties = this.GetShapeProperties();
				if (shapeProperties.IsSetLn())
				{
					return (double)shapeProperties.ln.w * 1.0 / (double)XSSFShape.EMU_PER_POINT;
				}
				return 0.0;
			}
			set
			{
				NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_ShapeProperties shapeProperties = this.GetShapeProperties();
				CT_LineProperties ct_LineProperties = shapeProperties.IsSetLn() ? shapeProperties.ln : shapeProperties.AddNewLn();
				ct_LineProperties.w = (int)(value * (double)XSSFShape.EMU_PER_POINT);
			}
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00015812 File Offset: 0x00013A12
		public void SetLineStyleColor(int lineStyleColor)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04000134 RID: 308
		public static int EMU_PER_PIXEL = 9525;

		// Token: 0x04000135 RID: 309
		public static int EMU_PER_POINT = 12700;

		// Token: 0x04000136 RID: 310
		public static int POINT_DPI = 72;

		// Token: 0x04000137 RID: 311
		public static int PIXEL_DPI = 96;

		// Token: 0x04000138 RID: 312
		protected XSSFDrawing drawing;

		// Token: 0x04000139 RID: 313
		public XSSFShapeGroup parent;

		// Token: 0x0400013A RID: 314
		internal XSSFAnchor anchor;
	}
}
