using System;
using System.Drawing;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000339 RID: 825
	public class EscherGraphics : IDisposable
	{
		// Token: 0x06001F12 RID: 7954 RVA: 0x0006C250 File Offset: 0x0006A450
		public EscherGraphics(HSSFShapeGroup escherGroup, HSSFWorkbook workbook, Color forecolor, float verticalPointsPerPixel)
		{
			this.escherGroup = escherGroup;
			this.workbook = workbook;
			this.verticalPointsPerPixel = verticalPointsPerPixel;
			this.verticalPixelsPerPoint = 1f / verticalPointsPerPixel;
			this.font = new Font("Arial", 10f);
			this.foreground = forecolor;
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x0006C2BC File Offset: 0x0006A4BC
		private EscherGraphics(HSSFShapeGroup escherGroup, HSSFWorkbook workbook, Color foreground, Font font, float verticalPointsPerPixel)
		{
			this.escherGroup = escherGroup;
			this.workbook = workbook;
			this.foreground = foreground;
			this.font = font;
			this.verticalPointsPerPixel = verticalPointsPerPixel;
			this.verticalPixelsPerPoint = 1f / verticalPointsPerPixel;
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x0006C318 File Offset: 0x0006A518
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x0006C327 File Offset: 0x0006A527
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.font != null)
			{
				this.font.Dispose();
				this.font = null;
			}
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x0006C348 File Offset: 0x0006A548
		public void ClearRect(int x, int y, int width, int height)
		{
			Color color = this.foreground;
			this.SetColor(this.background);
			this.FillRect(x, y, width, height);
			this.SetColor(color);
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x0006C37A File Offset: 0x0006A57A
		public void ClipRect(int x, int y, int width, int height)
		{
			if (EscherGraphics.Logger.Check(5))
			{
				EscherGraphics.Logger.Log(5, "clipRect not supported");
			}
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x0006C399 File Offset: 0x0006A599
		public void CopyArea(int x, int y, int width, int height, int dx, int dy)
		{
			if (EscherGraphics.Logger.Check(5))
			{
				EscherGraphics.Logger.Log(5, "copyArea not supported");
			}
		}

		// Token: 0x06001F19 RID: 7961 RVA: 0x0006C3B8 File Offset: 0x0006A5B8
		public EscherGraphics Create()
		{
			return new EscherGraphics(this.escherGroup, this.workbook, this.foreground, this.font, this.verticalPointsPerPixel);
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x0006C3EA File Offset: 0x0006A5EA
		public void DrawArc(int x, int y, int width, int height, int startAngle, int arcAngle)
		{
			if (EscherGraphics.Logger.Check(5))
			{
				EscherGraphics.Logger.Log(5, "DrawArc not supported");
			}
		}

		// Token: 0x06001F1B RID: 7963 RVA: 0x0006C409 File Offset: 0x0006A609
		public bool DrawImage(Image img, int dx1, int dy1, int dx2, int dy2, int sx1, int sy1, int sx2, int sy2, Color bgcolor)
		{
			if (EscherGraphics.Logger.Check(5))
			{
				EscherGraphics.Logger.Log(5, "DrawImage not supported");
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x0006C42D File Offset: 0x0006A62D
		public bool DrawImage(Image img, int dx1, int dy1, int dx2, int dy2, int sx1, int sy1, int sx2, int sy2)
		{
			if (EscherGraphics.Logger.Check(5))
			{
				EscherGraphics.Logger.Log(5, "DrawImage not supported");
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001F1D RID: 7965 RVA: 0x0006C454 File Offset: 0x0006A654
		public bool DrawImage(Image image, int i, int j, int k, int l, Color color)
		{
			return this.DrawImage(image, i, j, i + k, j + l, 0, 0, image.Width, image.Height, color);
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x0006C484 File Offset: 0x0006A684
		public bool DrawImage(Image image, int i, int j, int k, int l)
		{
			return this.DrawImage(image, i, j, i + k, j + l, 0, 0, image.Width, image.Height);
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x0006C4B0 File Offset: 0x0006A6B0
		public bool DrawImage(Image image, int i, int j, Color color)
		{
			return this.DrawImage(image, i, j, image.Width, image.Height, color);
		}

		// Token: 0x06001F20 RID: 7968 RVA: 0x0006C4C9 File Offset: 0x0006A6C9
		public bool DrawImage(Image image, int i, int j)
		{
			return this.DrawImage(image, i, j, image.Width, image.Height);
		}

		// Token: 0x06001F21 RID: 7969 RVA: 0x0006C4E0 File Offset: 0x0006A6E0
		public void DrawLine(int x1, int y1, int x2, int y2)
		{
			this.DrawLine(x1, y1, x2, y2, 0);
		}

		// Token: 0x06001F22 RID: 7970 RVA: 0x0006C4F0 File Offset: 0x0006A6F0
		public void DrawLine(int x1, int y1, int x2, int y2, int width)
		{
			HSSFSimpleShape hssfsimpleShape = this.escherGroup.CreateShape(new HSSFChildAnchor(x1, y1, x2, y2));
			hssfsimpleShape.ShapeType = 20;
			hssfsimpleShape.LineWidth = width;
			hssfsimpleShape.SetLineStyleColor((int)this.foreground.R, (int)this.foreground.G, (int)this.foreground.B);
		}

		// Token: 0x06001F23 RID: 7971 RVA: 0x0006C54C File Offset: 0x0006A74C
		public void DrawOval(int x, int y, int width, int height)
		{
			HSSFSimpleShape hssfsimpleShape = this.escherGroup.CreateShape(new HSSFChildAnchor(x, y, x + width, y + height));
			hssfsimpleShape.ShapeType = 3;
			hssfsimpleShape.LineWidth = 0;
			hssfsimpleShape.SetLineStyleColor((int)this.foreground.R, (int)this.foreground.G, (int)this.foreground.B);
			hssfsimpleShape.IsNoFill = true;
		}

		// Token: 0x06001F24 RID: 7972 RVA: 0x0006C5B0 File Offset: 0x0006A7B0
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

		// Token: 0x06001F25 RID: 7973 RVA: 0x0006C654 File Offset: 0x0006A854
		private int[] AddToAll(int[] values, int amount)
		{
			int[] array = new int[values.Length];
			for (int i = 0; i < values.Length; i++)
			{
				array[i] = values[i] + amount;
			}
			return array;
		}

		// Token: 0x06001F26 RID: 7974 RVA: 0x0006C681 File Offset: 0x0006A881
		public void DrawPolyline(int[] xPoints, int[] yPoints, int nPoints)
		{
			if (EscherGraphics.Logger.Check(5))
			{
				EscherGraphics.Logger.Log(5, "DrawPolyline not supported");
			}
		}

		// Token: 0x06001F27 RID: 7975 RVA: 0x0006C6A0 File Offset: 0x0006A8A0
		public void DrawRect(int x, int y, int width, int height)
		{
			if (EscherGraphics.Logger.Check(5))
			{
				EscherGraphics.Logger.Log(5, "DrawRect not supported");
			}
		}

		// Token: 0x06001F28 RID: 7976 RVA: 0x0006C6BF File Offset: 0x0006A8BF
		public void DrawRoundRect(int x, int y, int width, int height, int arcWidth, int arcHeight)
		{
			if (EscherGraphics.Logger.Check(5))
			{
				EscherGraphics.Logger.Log(5, "DrawRoundRect not supported");
			}
		}

		// Token: 0x06001F29 RID: 7977 RVA: 0x0006C6E0 File Offset: 0x0006A8E0
		public void DrawString(string str, int x, int y)
		{
			if (string.IsNullOrEmpty(str))
			{
				return;
			}
			using (Font font = new Font(this.font.Name.Equals("SansSerif") ? "Arial" : this.font.Name, (float)((int)(this.font.Size / this.verticalPixelsPerPoint)), this.font.Style))
			{
				FontDetails fontDetails = StaticFontMetrics.GetFontDetails(font);
				int num = fontDetails.GetStringWidth(str) * 8 + 12;
				int num2 = (int)(this.font.Size / this.verticalPixelsPerPoint + 6f) * 2;
				y -= Convert.ToInt32(this.font.Size / this.verticalPixelsPerPoint + 2f * this.verticalPixelsPerPoint);
				HSSFTextbox hssftextbox = this.escherGroup.CreateTextbox(new HSSFChildAnchor(x, y, x + num, y + num2));
				hssftextbox.IsNoFill = true;
				hssftextbox.LineStyle = LineStyle.None;
				HSSFRichTextString hssfrichTextString = new HSSFRichTextString(str);
				HSSFFont hssffont = this.MatchFont(font);
				hssfrichTextString.ApplyFont(hssffont);
				hssftextbox.String = hssfrichTextString;
			}
		}

		// Token: 0x06001F2A RID: 7978 RVA: 0x0006C808 File Offset: 0x0006AA08
		private HSSFFont MatchFont(Font font)
		{
			HSSFColor hssfcolor = this.workbook.GetCustomPalette().FindColor(this.foreground.R, this.foreground.G, this.foreground.B);
			if (hssfcolor == null)
			{
				hssfcolor = this.workbook.GetCustomPalette().FindSimilarColor(this.foreground.R, this.foreground.G, this.foreground.B);
			}
			bool bold = font.Bold;
			bool italic = font.Italic;
			HSSFFont hssffont = (HSSFFont)this.workbook.FindFont(bold ? 700 : 400, hssfcolor.Indexed, (short)(font.Size * 20f), font.Name, italic, false, FontSuperScript.None, FontUnderlineType.None);
			if (hssffont == null)
			{
				hssffont = (HSSFFont)this.workbook.CreateFont();
				hssffont.Boldweight = (bold ? 700 : 0);
				hssffont.Color = hssfcolor.Indexed;
				hssffont.FontHeight = (double)((short)(font.Size * 20f));
				hssffont.FontName = font.Name;
				hssffont.IsItalic = italic;
				hssffont.IsStrikeout = false;
				hssffont.TypeOffset = FontSuperScript.None;
				hssffont.Underline = FontUnderlineType.None;
			}
			return hssffont;
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x0006C935 File Offset: 0x0006AB35
		public void FillArc(int x, int y, int width, int height, int startAngle, int arcAngle)
		{
			if (EscherGraphics.Logger.Check(5))
			{
				EscherGraphics.Logger.Log(5, "FillArc not supported");
			}
		}

		// Token: 0x06001F2C RID: 7980 RVA: 0x0006C954 File Offset: 0x0006AB54
		public void FillOval(int x, int y, int width, int height)
		{
			HSSFSimpleShape hssfsimpleShape = this.escherGroup.CreateShape(new HSSFChildAnchor(x, y, x + width, y + height));
			hssfsimpleShape.ShapeType = 3;
			hssfsimpleShape.LineStyle = LineStyle.None;
			hssfsimpleShape.SetFillColor((int)this.foreground.R, (int)this.foreground.G, (int)this.foreground.B);
			hssfsimpleShape.SetLineStyleColor((int)this.foreground.R, (int)this.foreground.G, (int)this.foreground.B);
			hssfsimpleShape.IsNoFill = false;
		}

		// Token: 0x06001F2D RID: 7981 RVA: 0x0006C9E0 File Offset: 0x0006ABE0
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

		// Token: 0x06001F2E RID: 7982 RVA: 0x0006CA9C File Offset: 0x0006AC9C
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

		// Token: 0x06001F2F RID: 7983 RVA: 0x0006CAC8 File Offset: 0x0006ACC8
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

		// Token: 0x06001F30 RID: 7984 RVA: 0x0006CAF4 File Offset: 0x0006ACF4
		public void FillRect(int x, int y, int width, int height)
		{
			HSSFSimpleShape hssfsimpleShape = this.escherGroup.CreateShape(new HSSFChildAnchor(x, y, x + width, y + height));
			hssfsimpleShape.ShapeType = 1;
			hssfsimpleShape.LineStyle = LineStyle.None;
			hssfsimpleShape.SetFillColor((int)this.foreground.R, (int)this.foreground.G, (int)this.foreground.B);
			hssfsimpleShape.SetLineStyleColor((int)this.foreground.R, (int)this.foreground.G, (int)this.foreground.B);
		}

		// Token: 0x06001F31 RID: 7985 RVA: 0x0006CB77 File Offset: 0x0006AD77
		public void FillRoundRect(int x, int y, int width, int height, int arcWidth, int arcHeight)
		{
			if (EscherGraphics.Logger.Check(5))
			{
				EscherGraphics.Logger.Log(5, "FillRoundRect not supported");
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06001F32 RID: 7986 RVA: 0x0006CB96 File Offset: 0x0006AD96
		public Rectangle Clip
		{
			get
			{
				return this.ClipBounds;
			}
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06001F33 RID: 7987 RVA: 0x0006CB9E File Offset: 0x0006AD9E
		public Rectangle ClipBounds
		{
			get
			{
				return Rectangle.Empty;
			}
		}

		// Token: 0x06001F34 RID: 7988 RVA: 0x0006CBA5 File Offset: 0x0006ADA5
		public Rectangle GetClipRect()
		{
			return this.ClipBounds;
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06001F35 RID: 7989 RVA: 0x0006CBAD File Offset: 0x0006ADAD
		public Color Color
		{
			get
			{
				return this.foreground;
			}
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06001F36 RID: 7990 RVA: 0x0006CBB5 File Offset: 0x0006ADB5
		public Font Font
		{
			get
			{
				return this.font;
			}
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x0006CBBD File Offset: 0x0006ADBD
		public void SetClip(int x, int y, int width, int height)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001F38 RID: 7992 RVA: 0x0006CBC4 File Offset: 0x0006ADC4
		public void SetColor(Color color)
		{
			this.foreground = color;
		}

		// Token: 0x06001F39 RID: 7993 RVA: 0x0006CBCD File Offset: 0x0006ADCD
		public void SetFont(Font f)
		{
			this.font = f;
		}

		// Token: 0x06001F3A RID: 7994 RVA: 0x0006CBD6 File Offset: 0x0006ADD6
		public void SetPaintMode()
		{
			if (EscherGraphics.Logger.Check(5))
			{
				EscherGraphics.Logger.Log(5, "SetPaintMode not supported");
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001F3B RID: 7995 RVA: 0x0006CBFA File Offset: 0x0006ADFA
		public void SetXORMode(Color color)
		{
			if (EscherGraphics.Logger.Check(5))
			{
				EscherGraphics.Logger.Log(5, "SetXORMode not supported");
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x0006CC1E File Offset: 0x0006AE1E
		public void Translate(int x, int y)
		{
			if (EscherGraphics.Logger.Check(5))
			{
				EscherGraphics.Logger.Log(5, "translate not supported");
			}
			throw new NotImplementedException();
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06001F3D RID: 7997 RVA: 0x0006CC42 File Offset: 0x0006AE42
		// (set) Token: 0x06001F3E RID: 7998 RVA: 0x0006CC4A File Offset: 0x0006AE4A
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

		// Token: 0x06001F3F RID: 7999 RVA: 0x0006CC53 File Offset: 0x0006AE53
		private HSSFShapeGroup GetEscherGraphics()
		{
			return this.escherGroup;
		}

		// Token: 0x0400114C RID: 4428
		private HSSFShapeGroup escherGroup;

		// Token: 0x0400114D RID: 4429
		private HSSFWorkbook workbook;

		// Token: 0x0400114E RID: 4430
		private float verticalPointsPerPixel = 1f;

		// Token: 0x0400114F RID: 4431
		private float verticalPixelsPerPoint;

		// Token: 0x04001150 RID: 4432
		private Color foreground;

		// Token: 0x04001151 RID: 4433
		private Color background = Color.White;

		// Token: 0x04001152 RID: 4434
		private Font font;

		// Token: 0x04001153 RID: 4435
		private static POILogger Logger = POILogFactory.GetLogger(typeof(EscherGraphics));
	}
}
