using System;
using System.Drawing;
using NPOI.HSSF.Util;
using NPOI.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020002E8 RID: 744
	public class EscherGraphics
	{
		// Token: 0x06001B04 RID: 6916 RVA: 0x0004BFA0 File Offset: 0x0004A1A0
		public EscherGraphics(HSSFShapeGroup escherGroup, HSSFWorkbook workbook, Color forecolor, float verticalPointsPerPixel)
		{
			this.escherGroup = escherGroup;
			this.workbook = workbook;
			this.verticalPointsPerPixel = verticalPointsPerPixel;
			this.verticalPixelsPerPoint = 1f / verticalPointsPerPixel;
			this.font = new Font("Arial", 10f);
			this.foreground = forecolor;
		}

		// Token: 0x06001B05 RID: 6917 RVA: 0x0004C00C File Offset: 0x0004A20C
		private EscherGraphics(HSSFShapeGroup escherGroup, HSSFWorkbook workbook, Color foreground, Font font, float verticalPointsPerPixel)
		{
			this.escherGroup = escherGroup;
			this.workbook = workbook;
			this.foreground = foreground;
			this.font = font;
			this.verticalPointsPerPixel = verticalPointsPerPixel;
			this.verticalPixelsPerPoint = 1f / verticalPointsPerPixel;
		}

		// Token: 0x06001B06 RID: 6918 RVA: 0x0004C068 File Offset: 0x0004A268
		public void ClearRect(int x, int y, int width, int height)
		{
			Color color = this.foreground;
			this.SetColor(this.background);
			this.FillRect(x, y, width, height);
			this.SetColor(color);
		}

		// Token: 0x06001B07 RID: 6919 RVA: 0x0004C09A File Offset: 0x0004A29A
		public void ClipRect(int x, int y, int width, int height)
		{
			if (EscherGraphics.Logger.Check(POILogger.WARN))
			{
				EscherGraphics.Logger.Log(POILogger.WARN, "clipRect not supported");
			}
		}

		// Token: 0x06001B08 RID: 6920 RVA: 0x0004C0C1 File Offset: 0x0004A2C1
		public void CopyArea(int x, int y, int width, int height, int dx, int dy)
		{
			if (EscherGraphics.Logger.Check(POILogger.WARN))
			{
				EscherGraphics.Logger.Log(POILogger.WARN, "copyArea not supported");
			}
		}

		// Token: 0x06001B09 RID: 6921 RVA: 0x0004C0E8 File Offset: 0x0004A2E8
		public EscherGraphics Create()
		{
			return new EscherGraphics(this.escherGroup, this.workbook, this.foreground, this.font, this.verticalPointsPerPixel);
		}

		// Token: 0x06001B0A RID: 6922 RVA: 0x0004C11A File Offset: 0x0004A31A
		public void DrawArc(int x, int y, int width, int height, int startAngle, int arcAngle)
		{
			if (EscherGraphics.Logger.Check(POILogger.WARN))
			{
				EscherGraphics.Logger.Log(POILogger.WARN, "DrawArc not supported");
			}
		}

		// Token: 0x06001B0B RID: 6923 RVA: 0x0004C141 File Offset: 0x0004A341
		public bool DrawImage(Image img, int dx1, int dy1, int dx2, int dy2, int sx1, int sy1, int sx2, int sy2, Color bgcolor)
		{
			if (EscherGraphics.Logger.Check(POILogger.WARN))
			{
				EscherGraphics.Logger.Log(POILogger.WARN, "DrawImage not supported");
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001B0C RID: 6924 RVA: 0x0004C16D File Offset: 0x0004A36D
		public bool DrawImage(Image img, int dx1, int dy1, int dx2, int dy2, int sx1, int sy1, int sx2, int sy2)
		{
			if (EscherGraphics.Logger.Check(POILogger.WARN))
			{
				EscherGraphics.Logger.Log(POILogger.WARN, "DrawImage not supported");
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001B0D RID: 6925 RVA: 0x0004C19C File Offset: 0x0004A39C
		public bool DrawImage(Image image, int i, int j, int k, int l, Color color)
		{
			return this.DrawImage(image, i, j, i + k, j + l, 0, 0, image.Width, image.Height, color);
		}

		// Token: 0x06001B0E RID: 6926 RVA: 0x0004C1CC File Offset: 0x0004A3CC
		public bool DrawImage(Image image, int i, int j, int k, int l)
		{
			return this.DrawImage(image, i, j, i + k, j + l, 0, 0, image.Width, image.Height);
		}

		// Token: 0x06001B0F RID: 6927 RVA: 0x0004C1F8 File Offset: 0x0004A3F8
		public bool DrawImage(Image image, int i, int j, Color color)
		{
			return this.DrawImage(image, i, j, image.Width, image.Height, color);
		}

		// Token: 0x06001B10 RID: 6928 RVA: 0x0004C211 File Offset: 0x0004A411
		public bool DrawImage(Image image, int i, int j)
		{
			return this.DrawImage(image, i, j, image.Width, image.Height);
		}

		// Token: 0x06001B11 RID: 6929 RVA: 0x0004C228 File Offset: 0x0004A428
		public void DrawLine(int x1, int y1, int x2, int y2)
		{
			this.DrawLine(x1, y1, x2, y2, 0);
		}

		// Token: 0x06001B12 RID: 6930 RVA: 0x0004C238 File Offset: 0x0004A438
		public void DrawLine(int x1, int y1, int x2, int y2, int width)
		{
			HSSFSimpleShape hssfsimpleShape = this.escherGroup.CreateShape(new HSSFChildAnchor(x1, y1, x2, y2));
			hssfsimpleShape.ShapeType = 1;
			hssfsimpleShape.LineWidth = width;
			hssfsimpleShape.SetLineStyleColor((int)this.foreground.R, (int)this.foreground.G, (int)this.foreground.B);
		}

		// Token: 0x06001B13 RID: 6931 RVA: 0x0004C294 File Offset: 0x0004A494
		public void DrawOval(int x, int y, int width, int height)
		{
			HSSFSimpleShape hssfsimpleShape = this.escherGroup.CreateShape(new HSSFChildAnchor(x, y, x + width, y + height));
			hssfsimpleShape.ShapeType = 3;
			hssfsimpleShape.LineWidth = 0;
			hssfsimpleShape.SetLineStyleColor((int)this.foreground.R, (int)this.foreground.G, (int)this.foreground.B);
			hssfsimpleShape.IsNoFill = true;
		}

		// Token: 0x06001B14 RID: 6932 RVA: 0x0004C2F8 File Offset: 0x0004A4F8
		public void DrawPolygon(int[] xPoints, int[] yPoints, int nPoints)
		{
			int num = this.FindBiggest(xPoints);
			int num2 = this.FindBiggest(yPoints);
			int num3 = this.FindSmallest(xPoints);
			int num4 = this.FindSmallest(yPoints);
			HSSFPolygon hssfpolygon = this.escherGroup.CreatePolygon(new HSSFChildAnchor(num3, num4, num, num2));
			hssfpolygon.SetPolygonDrawArea(num - num3, num2 - num4);
			hssfpolygon.SetPoints(this.AddToAll(xPoints, -num3), this.AddToAll(yPoints, -num4));
			hssfpolygon.SetLineStyleColor((int)this.foreground.R, (int)this.foreground.G, (int)this.foreground.B);
			hssfpolygon.LineWidth = 0;
			hssfpolygon.IsNoFill = true;
		}

		// Token: 0x06001B15 RID: 6933 RVA: 0x0004C39C File Offset: 0x0004A59C
		private int[] AddToAll(int[] values, int amount)
		{
			int[] array = new int[values.Length];
			for (int i = 0; i < values.Length; i++)
			{
				array[i] = values[i] + amount;
			}
			return array;
		}

		// Token: 0x06001B16 RID: 6934 RVA: 0x0004C3C9 File Offset: 0x0004A5C9
		public void DrawPolyline(int[] xPoints, int[] yPoints, int nPoints)
		{
			if (EscherGraphics.Logger.Check(POILogger.WARN))
			{
				EscherGraphics.Logger.Log(POILogger.WARN, "DrawPolyline not supported");
			}
		}

		// Token: 0x06001B17 RID: 6935 RVA: 0x0004C3F0 File Offset: 0x0004A5F0
		public void DrawRect(int x, int y, int width, int height)
		{
			if (EscherGraphics.Logger.Check(POILogger.WARN))
			{
				EscherGraphics.Logger.Log(POILogger.WARN, "DrawRect not supported");
			}
		}

		// Token: 0x06001B18 RID: 6936 RVA: 0x0004C417 File Offset: 0x0004A617
		public void DrawRoundRect(int x, int y, int width, int height, int arcWidth, int arcHeight)
		{
			if (EscherGraphics.Logger.Check(POILogger.WARN))
			{
				EscherGraphics.Logger.Log(POILogger.WARN, "DrawRoundRect not supported");
			}
		}

		// Token: 0x06001B19 RID: 6937 RVA: 0x0004C440 File Offset: 0x0004A640
		public void DrawString(string str, int x, int y)
		{
			if (str == null || str.Equals(""))
			{
				return;
			}
			Font font = this.font;
			if (this.font.Name.Equals("SansSerif"))
			{
				font = new Font("Arial", (float)((int)(this.font.Size / this.verticalPixelsPerPoint)), this.font.Style);
			}
			else
			{
				font = new Font(this.font.Name, (float)((int)(this.font.Size / this.verticalPixelsPerPoint)), this.font.Style);
			}
			FontDetails fontDetails = StaticFontMetrics.GetFontDetails(font);
			int num = fontDetails.GetStringWidth(str) * 8 + 12;
			int num2 = (int)(this.font.Size / this.verticalPixelsPerPoint + 6f) * 2;
			y -= Convert.ToInt32(this.font.Size / this.verticalPixelsPerPoint + 2f * this.verticalPixelsPerPoint);
			HSSFTextbox hssftextbox = this.escherGroup.CreateTextbox(new HSSFChildAnchor(x, y, x + num, y + num2));
			hssftextbox.IsNoFill = true;
			hssftextbox.LineStyle = HSSFShape.LINESTYLE_NONE;
			HSSFRichTextString hssfrichTextString = new HSSFRichTextString(str);
			HSSFFont hssffont = this.MatchFont(font);
			hssfrichTextString.ApplyFont(hssffont);
			hssftextbox.String = hssfrichTextString;
		}

		// Token: 0x06001B1A RID: 6938 RVA: 0x0004C584 File Offset: 0x0004A784
		private HSSFFont MatchFont(Font font)
		{
			HSSFColor hssfcolor = this.workbook.GetCustomPalette().FindColor(this.foreground.R, this.foreground.G, this.foreground.B);
			if (hssfcolor == null)
			{
				hssfcolor = this.workbook.GetCustomPalette().FindSimilarColor(this.foreground.R, this.foreground.G, this.foreground.B);
			}
			bool bold = font.Bold;
			bool italic = font.Italic;
			HSSFFont hssffont = (HSSFFont)this.workbook.FindFont(bold ? 700 : 400, hssfcolor.GetIndex(), (short)(font.Size * 20f), font.Name, italic, false, 0, 0);
			if (hssffont == null)
			{
				hssffont = (HSSFFont)this.workbook.CreateFont();
				hssffont.Boldweight = (bold ? 700 : 0);
				hssffont.Color = hssfcolor.GetIndex();
				hssffont.FontHeight = (short)(font.Size * 20f);
				hssffont.FontName = font.Name;
				hssffont.IsItalic = italic;
				hssffont.IsStrikeout = false;
				hssffont.TypeOffset = 0;
				hssffont.Underline = 0;
			}
			return hssffont;
		}

		// Token: 0x06001B1B RID: 6939 RVA: 0x0004C6B0 File Offset: 0x0004A8B0
		public void FillArc(int x, int y, int width, int height, int startAngle, int arcAngle)
		{
			if (EscherGraphics.Logger.Check(POILogger.WARN))
			{
				EscherGraphics.Logger.Log(POILogger.WARN, "FillArc not supported");
			}
		}

		// Token: 0x06001B1C RID: 6940 RVA: 0x0004C6D8 File Offset: 0x0004A8D8
		public void FillOval(int x, int y, int width, int height)
		{
			HSSFSimpleShape hssfsimpleShape = this.escherGroup.CreateShape(new HSSFChildAnchor(x, y, x + width, y + height));
			hssfsimpleShape.ShapeType = 3;
			hssfsimpleShape.LineStyle = HSSFShape.LINESTYLE_NONE;
			hssfsimpleShape.SetFillColor((int)this.foreground.R, (int)this.foreground.G, (int)this.foreground.B);
			hssfsimpleShape.SetLineStyleColor((int)this.foreground.R, (int)this.foreground.G, (int)this.foreground.B);
		}

		// Token: 0x06001B1D RID: 6941 RVA: 0x0004C760 File Offset: 0x0004A960
		public void FillPolygon(int[] xPoints, int[] yPoints, int nPoints)
		{
			int num = this.FindBiggest(xPoints);
			int num2 = this.FindBiggest(yPoints);
			int num3 = this.FindSmallest(xPoints);
			int num4 = this.FindSmallest(yPoints);
			HSSFPolygon hssfpolygon = this.escherGroup.CreatePolygon(new HSSFChildAnchor(num3, num4, num, num2));
			hssfpolygon.SetPolygonDrawArea(num - num3, num2 - num4);
			hssfpolygon.SetPoints(this.AddToAll(xPoints, -num3), this.AddToAll(yPoints, -num4));
			hssfpolygon.SetLineStyleColor((int)this.foreground.R, (int)this.foreground.G, (int)this.foreground.B);
			hssfpolygon.SetFillColor((int)this.foreground.R, (int)this.foreground.G, (int)this.foreground.B);
		}

		// Token: 0x06001B1E RID: 6942 RVA: 0x0004C81C File Offset: 0x0004AA1C
		private int FindBiggest(int[] values)
		{
			int num = int.MinValue;
			for (int i = 0; i < values.Length; i++)
			{
				if (values[i] > num)
				{
					num = values[i];
				}
			}
			return num;
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x0004C848 File Offset: 0x0004AA48
		private int FindSmallest(int[] values)
		{
			int num = int.MaxValue;
			for (int i = 0; i < values.Length; i++)
			{
				if (values[i] < num)
				{
					num = values[i];
				}
			}
			return num;
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x0004C874 File Offset: 0x0004AA74
		public void FillRect(int x, int y, int width, int height)
		{
			HSSFSimpleShape hssfsimpleShape = this.escherGroup.CreateShape(new HSSFChildAnchor(x, y, x + width, y + height));
			hssfsimpleShape.ShapeType = 2;
			hssfsimpleShape.LineStyle = HSSFShape.LINESTYLE_NONE;
			hssfsimpleShape.SetFillColor((int)this.foreground.R, (int)this.foreground.G, (int)this.foreground.B);
			hssfsimpleShape.SetLineStyleColor((int)this.foreground.R, (int)this.foreground.G, (int)this.foreground.B);
		}

		// Token: 0x06001B21 RID: 6945 RVA: 0x0004C8FB File Offset: 0x0004AAFB
		public void FillRoundRect(int x, int y, int width, int height, int arcWidth, int arcHeight)
		{
			if (EscherGraphics.Logger.Check(POILogger.WARN))
			{
				EscherGraphics.Logger.Log(POILogger.WARN, "FillRoundRect not supported");
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06001B22 RID: 6946 RVA: 0x0004C922 File Offset: 0x0004AB22
		public Rectangle Clip
		{
			get
			{
				return this.ClipBounds;
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06001B23 RID: 6947 RVA: 0x0004C92A File Offset: 0x0004AB2A
		public Rectangle ClipBounds
		{
			get
			{
				return Rectangle.Empty;
			}
		}

		// Token: 0x06001B24 RID: 6948 RVA: 0x0004C931 File Offset: 0x0004AB31
		public Rectangle GetClipRect()
		{
			return this.ClipBounds;
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06001B25 RID: 6949 RVA: 0x0004C939 File Offset: 0x0004AB39
		public Color Color
		{
			get
			{
				return this.foreground;
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06001B26 RID: 6950 RVA: 0x0004C941 File Offset: 0x0004AB41
		public Font Font
		{
			get
			{
				return this.font;
			}
		}

		// Token: 0x06001B27 RID: 6951 RVA: 0x0004C949 File Offset: 0x0004AB49
		public void SetClip(int x, int y, int width, int height)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001B28 RID: 6952 RVA: 0x0004C950 File Offset: 0x0004AB50
		public void SetColor(Color color)
		{
			this.foreground = color;
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x0004C959 File Offset: 0x0004AB59
		public void SetFont(Font f)
		{
			this.font = f;
		}

		// Token: 0x06001B2A RID: 6954 RVA: 0x0004C962 File Offset: 0x0004AB62
		public void SetPaintMode()
		{
			if (EscherGraphics.Logger.Check(POILogger.WARN))
			{
				EscherGraphics.Logger.Log(POILogger.WARN, "SetPaintMode not supported");
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001B2B RID: 6955 RVA: 0x0004C98E File Offset: 0x0004AB8E
		public void SetXORMode(Color color)
		{
			if (EscherGraphics.Logger.Check(POILogger.WARN))
			{
				EscherGraphics.Logger.Log(POILogger.WARN, "SetXORMode not supported");
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001B2C RID: 6956 RVA: 0x0004C9BA File Offset: 0x0004ABBA
		public void Translate(int x, int y)
		{
			if (EscherGraphics.Logger.Check(POILogger.WARN))
			{
				EscherGraphics.Logger.Log(POILogger.WARN, "translate not supported");
			}
			throw new NotImplementedException();
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06001B2D RID: 6957 RVA: 0x0004C9E6 File Offset: 0x0004ABE6
		// (set) Token: 0x06001B2E RID: 6958 RVA: 0x0004C9EE File Offset: 0x0004ABEE
		public Color Background
		{
			get
			{
				return this.background;
			}
			set
			{
				this.background = value;
			}
		}

		// Token: 0x06001B2F RID: 6959 RVA: 0x0004C9F7 File Offset: 0x0004ABF7
		private HSSFShapeGroup GetEscherGraphics()
		{
			return this.escherGroup;
		}

		// Token: 0x04000CFF RID: 3327
		private HSSFShapeGroup escherGroup;

		// Token: 0x04000D00 RID: 3328
		private HSSFWorkbook workbook;

		// Token: 0x04000D01 RID: 3329
		private float verticalPointsPerPixel = 1f;

		// Token: 0x04000D02 RID: 3330
		private float verticalPixelsPerPoint;

		// Token: 0x04000D03 RID: 3331
		private Color foreground;

		// Token: 0x04000D04 RID: 3332
		private Color background = Color.White;

		// Token: 0x04000D05 RID: 3333
		private Font font;

		// Token: 0x04000D06 RID: 3334
		private static POILogger Logger = POILogFactory.GetLogger(typeof(EscherGraphics));
	}
}
