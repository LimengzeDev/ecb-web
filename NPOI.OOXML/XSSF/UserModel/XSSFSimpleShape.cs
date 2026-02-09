using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using NPOI.HSSF.Util;
using NPOI.OpenXmlFormats.Dml;
using NPOI.OpenXmlFormats.Dml.Spreadsheet;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200007C RID: 124
	public class XSSFSimpleShape : XSSFShape, IEnumerable<XSSFTextParagraph>, IEnumerable
	{
		// Token: 0x060007B9 RID: 1977 RVA: 0x0001D6D0 File Offset: 0x0001B8D0
		protected internal XSSFSimpleShape(XSSFDrawing Drawing, CT_Shape ctShape)
		{
			this.drawing = Drawing;
			this.ctShape = ctShape;
			this._paragraphs = new List<XSSFTextParagraph>();
			NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_TextBody txBody = ctShape.txBody;
			if (txBody != null)
			{
				for (int i = 0; i < txBody.SizeOfPArray(); i++)
				{
					this._paragraphs.Add(new XSSFTextParagraph(txBody.GetPArray(i), ctShape));
				}
			}
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0001D730 File Offset: 0x0001B930
		protected internal static CT_Shape GetPrototype()
		{
			if (XSSFSimpleShape.prototype == null)
			{
				CT_Shape ct_Shape = new CT_Shape();
				CT_ShapeNonVisual ct_ShapeNonVisual = ct_Shape.AddNewNvSpPr();
				NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_NonVisualDrawingProps ct_NonVisualDrawingProps = ct_ShapeNonVisual.AddNewCNvPr();
				ct_NonVisualDrawingProps.id = 1U;
				ct_NonVisualDrawingProps.name = "Shape 1";
				ct_ShapeNonVisual.AddNewCNvSpPr();
				NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_ShapeProperties ct_ShapeProperties = ct_Shape.AddNewSpPr();
				CT_Transform2D ct_Transform2D = ct_ShapeProperties.AddNewXfrm();
				CT_PositiveSize2D ct_PositiveSize2D = ct_Transform2D.AddNewExt();
				ct_PositiveSize2D.cx = 0L;
				ct_PositiveSize2D.cy = 0L;
				CT_Point2D ct_Point2D = ct_Transform2D.AddNewOff();
				ct_Point2D.x = 0L;
				ct_Point2D.y = 0L;
				CT_PresetGeometry2D ct_PresetGeometry2D = ct_ShapeProperties.AddNewPrstGeom();
				ct_PresetGeometry2D.prst = ST_ShapeType.rect;
				ct_PresetGeometry2D.AddNewAvLst();
				NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_TextBody ct_TextBody = ct_Shape.AddNewTxBody();
				CT_TextBodyProperties ct_TextBodyProperties = ct_TextBody.AddNewBodyPr();
				ct_TextBodyProperties.anchor = ST_TextAnchoringType.t;
				ct_TextBodyProperties.rtlCol = false;
				CT_TextParagraph ct_TextParagraph = ct_TextBody.AddNewP();
				ct_TextParagraph.AddNewPPr().algn = ST_TextAlignType.l;
				CT_TextCharacterProperties ct_TextCharacterProperties = ct_TextParagraph.AddNewEndParaRPr();
				ct_TextCharacterProperties.lang = "en-US";
				ct_TextCharacterProperties.sz = 1100;
				CT_SolidColorFillProperties ct_SolidColorFillProperties = ct_TextCharacterProperties.AddNewSolidFill();
				CT_SRgbColor ct_SRgbColor = ct_SolidColorFillProperties.AddNewSrgbClr();
				byte[] val = new byte[3];
				ct_SRgbColor.val = val;
				ct_TextBody.AddNewLstStyle();
				XSSFSimpleShape.prototype = ct_Shape;
			}
			return XSSFSimpleShape.prototype;
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0001D85B File Offset: 0x0001BA5B
		public CT_Shape GetCTShape()
		{
			return this.ctShape;
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x0001D863 File Offset: 0x0001BA63
		public IEnumerator<XSSFTextParagraph> GetEnumerator()
		{
			return this._paragraphs.GetEnumerator();
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x0001D875 File Offset: 0x0001BA75
		IEnumerator IEnumerable.GetEnumerator()
		{
			throw new NotImplementedException();
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x0001D87C File Offset: 0x0001BA7C
		public string Text
		{
			get
			{
				int num = 9;
				StringBuilder stringBuilder = new StringBuilder();
				List<int> list = new List<int>(num);
				for (int i = 0; i < num; i++)
				{
					list.Add(0);
				}
				for (int j = 0; j < this._paragraphs.Count; j++)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append('\n');
					}
					XSSFTextParagraph xssftextParagraph = this._paragraphs[j];
					if (xssftextParagraph.IsBullet && xssftextParagraph.Text.Length > 0)
					{
						int num2 = Math.Min(xssftextParagraph.Level, num - 1);
						if (xssftextParagraph.IsBulletAutoNumber)
						{
							j = this.ProcessAutoNumGroup(j, num2, list, stringBuilder);
						}
						else
						{
							for (int k = 0; k < num2; k++)
							{
								stringBuilder.Append('\t');
							}
							string bulletCharacter = xssftextParagraph.BulletCharacter;
							stringBuilder.Append((bulletCharacter.Length > 0) ? (bulletCharacter + " ") : "- ");
							stringBuilder.Append(xssftextParagraph.Text);
						}
					}
					else
					{
						stringBuilder.Append(xssftextParagraph.Text);
						for (int l = 0; l < num; l++)
						{
							list[l] = 0;
						}
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x0001D9B4 File Offset: 0x0001BBB4
		private int ProcessAutoNumGroup(int index, int level, List<int> levelCount, StringBuilder out1)
		{
			XSSFTextParagraph xssftextParagraph = this._paragraphs[index];
			int bulletAutoNumberStart = xssftextParagraph.BulletAutoNumberStart;
			ListAutoNumber bulletAutoNumberScheme = xssftextParagraph.BulletAutoNumberScheme;
			if (levelCount[level] == 0)
			{
				levelCount[level] = ((bulletAutoNumberStart == 0) ? 1 : bulletAutoNumberStart);
			}
			for (int i = 0; i < level; i++)
			{
				out1.Append('\t');
			}
			if (xssftextParagraph.Text.Length > 0)
			{
				out1.Append(this.GetBulletPrefix(bulletAutoNumberScheme, levelCount[level]));
				out1.Append(xssftextParagraph.Text);
			}
			for (;;)
			{
				XSSFTextParagraph xssftextParagraph2 = (index + 1 == this._paragraphs.Count) ? null : this._paragraphs[index + 1];
				if (xssftextParagraph2 == null || !xssftextParagraph2.IsBullet || !xssftextParagraph.IsBulletAutoNumber)
				{
					break;
				}
				if (xssftextParagraph2.Level > level)
				{
					if (out1.Length > 0)
					{
						out1.Append('\n');
					}
					index = this.ProcessAutoNumGroup(index + 1, xssftextParagraph2.Level, levelCount, out1);
				}
				else
				{
					if (xssftextParagraph2.Level < level)
					{
						break;
					}
					ListAutoNumber bulletAutoNumberScheme2 = xssftextParagraph2.BulletAutoNumberScheme;
					int bulletAutoNumberStart2 = xssftextParagraph2.BulletAutoNumberStart;
					if (bulletAutoNumberScheme2 != bulletAutoNumberScheme || bulletAutoNumberStart2 != bulletAutoNumberStart)
					{
						break;
					}
					index++;
					if (out1.Length > 0)
					{
						out1.Append('\n');
					}
					for (int j = 0; j < level; j++)
					{
						out1.Append('\t');
					}
					if (xssftextParagraph2.Text.Length > 0)
					{
						levelCount[level] = levelCount[level + 1];
						out1.Append(this.GetBulletPrefix(bulletAutoNumberScheme2, levelCount[level]));
						out1.Append(xssftextParagraph2.Text);
					}
				}
			}
			levelCount[level] = 0;
			return index;
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x0001DB68 File Offset: 0x0001BD68
		private string GetBulletPrefix(ListAutoNumber scheme, int value)
		{
			StringBuilder stringBuilder = new StringBuilder();
			switch (scheme)
			{
			case ListAutoNumber.ALPHA_LC_PARENT_BOTH:
			case ListAutoNumber.ALPHA_LC_PARENT_R:
				if (scheme == ListAutoNumber.ALPHA_LC_PARENT_BOTH)
				{
					stringBuilder.Append('(');
				}
				stringBuilder.Append(this.valueToAlpha(value).ToLower());
				stringBuilder.Append(')');
				break;
			case ListAutoNumber.ALPHA_UC_PARENT_BOTH:
			case ListAutoNumber.ALPHA_UC_PARENT_R:
				if (scheme == ListAutoNumber.ALPHA_UC_PARENT_BOTH)
				{
					stringBuilder.Append('(');
				}
				stringBuilder.Append(this.valueToAlpha(value));
				stringBuilder.Append(')');
				break;
			case ListAutoNumber.ALPHA_LC_PERIOD:
				stringBuilder.Append(this.valueToAlpha(value).ToLower());
				stringBuilder.Append('.');
				break;
			case ListAutoNumber.ALPHA_UC_PERIOD:
				stringBuilder.Append(this.valueToAlpha(value));
				stringBuilder.Append('.');
				break;
			case ListAutoNumber.ARABIC_PARENT_BOTH:
			case ListAutoNumber.ARABIC_PARENT_R:
				if (scheme == ListAutoNumber.ARABIC_PARENT_BOTH)
				{
					stringBuilder.Append('(');
				}
				stringBuilder.Append(value);
				stringBuilder.Append(')');
				break;
			case ListAutoNumber.ARABIC_PERIOD:
				stringBuilder.Append(value);
				stringBuilder.Append('.');
				break;
			case ListAutoNumber.ARABIC_PLAIN:
				stringBuilder.Append(value);
				break;
			case ListAutoNumber.ROMAN_LC_PARENT_BOTH:
			case ListAutoNumber.ROMAN_LC_PARENT_R:
				if (scheme == ListAutoNumber.ROMAN_LC_PARENT_BOTH)
				{
					stringBuilder.Append('(');
				}
				stringBuilder.Append(this.valueToRoman(value).ToLower());
				stringBuilder.Append(')');
				break;
			case ListAutoNumber.ROMAN_UC_PARENT_BOTH:
			case ListAutoNumber.ROMAN_UC_PARENT_R:
				if (scheme == ListAutoNumber.ROMAN_UC_PARENT_BOTH)
				{
					stringBuilder.Append('(');
				}
				stringBuilder.Append(this.valueToRoman(value));
				stringBuilder.Append(')');
				break;
			case ListAutoNumber.ROMAN_LC_PERIOD:
				stringBuilder.Append(this.valueToRoman(value).ToLower());
				stringBuilder.Append('.');
				break;
			case ListAutoNumber.ROMAN_UC_PERIOD:
				stringBuilder.Append(this.valueToRoman(value));
				stringBuilder.Append('.');
				break;
			default:
				stringBuilder.Append('•');
				break;
			}
			stringBuilder.Append(" ");
			return stringBuilder.ToString();
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0001DD4C File Offset: 0x0001BF4C
		private string valueToAlpha(int value)
		{
			string text = "";
			while (value > 0)
			{
				int num = (value - 1) % 26;
				text = (char)(65 + num) + text;
				value = (value - num) / 26;
			}
			return text;
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x0001DD88 File Offset: 0x0001BF88
		private string valueToRoman(int value)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			while (value > 0 && num < XSSFSimpleShape._romanChars.Length)
			{
				while (XSSFSimpleShape._romanAlphaValues[num] <= value)
				{
					stringBuilder.Append(XSSFSimpleShape._romanChars[num]);
					value -= XSSFSimpleShape._romanAlphaValues[num];
				}
				num++;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x0001DDDC File Offset: 0x0001BFDC
		public void ClearText()
		{
			this._paragraphs.Clear();
			NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_TextBody txBody = this.ctShape.txBody;
			txBody.SetPArray(null);
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x0001DE07 File Offset: 0x0001C007
		public void SetText(string text)
		{
			this.ClearText();
			this.AddNewTextParagraph().AddNewTextRun().Text = text;
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x0001DE20 File Offset: 0x0001C020
		public void SetText(XSSFRichTextString str)
		{
			XSSFWorkbook xssfworkbook = (XSSFWorkbook)base.GetDrawing().GetParent().GetParent();
			str.SetStylesTableReference(xssfworkbook.GetStylesSource());
			CT_TextParagraph ct_TextParagraph = new CT_TextParagraph();
			if (str.NumFormattingRuns == 0)
			{
				CT_RegularTextRun ct_RegularTextRun = ct_TextParagraph.AddNewR();
				CT_TextCharacterProperties ct_TextCharacterProperties = ct_RegularTextRun.AddNewRPr();
				ct_TextCharacterProperties.lang = "en-US";
				ct_TextCharacterProperties.sz = 1100;
				ct_RegularTextRun.t = str.String;
			}
			else
			{
				for (int i = 0; i < str.GetCTRst().SizeOfRArray(); i++)
				{
					CT_RElt rarray = str.GetCTRst().GetRArray(i);
					CT_RPrElt ct_RPrElt = rarray.rPr;
					if (ct_RPrElt == null)
					{
						ct_RPrElt = rarray.AddNewRPr();
					}
					CT_RegularTextRun ct_RegularTextRun2 = ct_TextParagraph.AddNewR();
					CT_TextCharacterProperties ct_TextCharacterProperties2 = ct_RegularTextRun2.AddNewRPr();
					ct_TextCharacterProperties2.lang = "en-US";
					XSSFSimpleShape.ApplyAttributes(ct_RPrElt, ct_TextCharacterProperties2);
					ct_RegularTextRun2.t = rarray.t;
				}
			}
			this.ClearText();
			this.ctShape.txBody.SetPArray(new CT_TextParagraph[]
			{
				ct_TextParagraph
			});
			this._paragraphs.Add(new XSSFTextParagraph(this.ctShape.txBody.GetPArray(0), this.ctShape));
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x0001DF4E File Offset: 0x0001C14E
		public List<XSSFTextParagraph> TextParagraphs
		{
			get
			{
				return this._paragraphs;
			}
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x0001DF58 File Offset: 0x0001C158
		public XSSFTextParagraph AddNewTextParagraph()
		{
			NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_TextBody txBody = this.ctShape.txBody;
			CT_TextParagraph p = txBody.AddNewP();
			XSSFTextParagraph xssftextParagraph = new XSSFTextParagraph(p, this.ctShape);
			this._paragraphs.Add(xssftextParagraph);
			return xssftextParagraph;
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x0001DF94 File Offset: 0x0001C194
		public XSSFTextParagraph AddNewTextParagraph(string text)
		{
			XSSFTextParagraph xssftextParagraph = this.AddNewTextParagraph();
			xssftextParagraph.AddNewTextRun().Text = text;
			return xssftextParagraph;
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x0001DFB8 File Offset: 0x0001C1B8
		public XSSFTextParagraph AddNewTextParagraph(XSSFRichTextString str)
		{
			NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_TextBody txBody = this.ctShape.txBody;
			CT_TextParagraph ct_TextParagraph = txBody.AddNewP();
			if (str.NumFormattingRuns == 0)
			{
				CT_RegularTextRun ct_RegularTextRun = ct_TextParagraph.AddNewR();
				CT_TextCharacterProperties ct_TextCharacterProperties = ct_RegularTextRun.AddNewRPr();
				ct_TextCharacterProperties.lang = "en-US";
				ct_TextCharacterProperties.sz = 1100;
				ct_RegularTextRun.t = str.String;
			}
			else
			{
				for (int i = 0; i < str.GetCTRst().SizeOfRArray(); i++)
				{
					CT_RElt rarray = str.GetCTRst().GetRArray(i);
					CT_RPrElt ct_RPrElt = rarray.rPr;
					if (ct_RPrElt == null)
					{
						ct_RPrElt = rarray.AddNewRPr();
					}
					CT_RegularTextRun ct_RegularTextRun2 = ct_TextParagraph.AddNewR();
					CT_TextCharacterProperties ct_TextCharacterProperties2 = ct_RegularTextRun2.AddNewRPr();
					ct_TextCharacterProperties2.lang = "en-US";
					XSSFSimpleShape.ApplyAttributes(ct_RPrElt, ct_TextCharacterProperties2);
					ct_RegularTextRun2.t = rarray.t;
				}
			}
			XSSFTextParagraph xssftextParagraph = new XSSFTextParagraph(ct_TextParagraph, this.ctShape);
			this._paragraphs.Add(xssftextParagraph);
			return xssftextParagraph;
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x0001E0A4 File Offset: 0x0001C2A4
		// (set) Token: 0x060007CB RID: 1995 RVA: 0x0001E0D8 File Offset: 0x0001C2D8
		public TextHorizontalOverflow TextHorizontalOverflow
		{
			get
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null && bodyPr.IsSetHorzOverflow())
				{
					return (TextHorizontalOverflow)(bodyPr.horzOverflow - 1);
				}
				return TextHorizontalOverflow.OVERFLOW;
			}
			set
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null)
				{
					if (value == TextHorizontalOverflow.None)
					{
						if (bodyPr.IsSetHorzOverflow())
						{
							bodyPr.UnsetHorzOverflow();
							return;
						}
					}
					else
					{
						bodyPr.horzOverflow = (ST_TextHorzOverflowType)(value + 1);
					}
				}
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x0001E114 File Offset: 0x0001C314
		// (set) Token: 0x060007CD RID: 1997 RVA: 0x0001E148 File Offset: 0x0001C348
		public TextVerticalOverflow TextVerticalOverflow
		{
			get
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null && bodyPr.IsSetVertOverflow())
				{
					return (TextVerticalOverflow)(bodyPr.vertOverflow - 1);
				}
				return TextVerticalOverflow.OVERFLOW;
			}
			set
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null)
				{
					if (value == TextVerticalOverflow.None)
					{
						if (bodyPr.IsSetVertOverflow())
						{
							bodyPr.UnsetVertOverflow();
							return;
						}
					}
					else
					{
						bodyPr.vertOverflow = (ST_TextVertOverflowType)(value + 1);
					}
				}
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x0001E184 File Offset: 0x0001C384
		// (set) Token: 0x060007CF RID: 1999 RVA: 0x0001E1B8 File Offset: 0x0001C3B8
		public VerticalAlignment VerticalAlignment
		{
			get
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null && bodyPr.IsSetAnchor())
				{
					return (VerticalAlignment)bodyPr.anchor;
				}
				return VerticalAlignment.TOP;
			}
			set
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null)
				{
					if (value == (VerticalAlignment)(-1))
					{
						if (bodyPr.IsSetAnchor())
						{
							bodyPr.UnsetAnchor();
							return;
						}
					}
					else
					{
						bodyPr.anchor = (ST_TextAnchoringType)value;
					}
				}
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x0001E1F4 File Offset: 0x0001C3F4
		// (set) Token: 0x060007D1 RID: 2001 RVA: 0x0001E224 File Offset: 0x0001C424
		public TextDirection TextDirection
		{
			get
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null)
				{
					ST_TextVerticalType vert = bodyPr.vert;
					if (vert != ST_TextVerticalType.horz)
					{
						return (TextDirection)(vert - 1);
					}
				}
				return TextDirection.HORIZONTAL;
			}
			set
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null)
				{
					if (value == TextDirection.None)
					{
						if (bodyPr.IsSetVert())
						{
							bodyPr.UnsetVert();
							return;
						}
					}
					else
					{
						bodyPr.vert = (ST_TextVerticalType)(value + 1);
					}
				}
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x0001E260 File Offset: 0x0001C460
		// (set) Token: 0x060007D3 RID: 2003 RVA: 0x0001E2A0 File Offset: 0x0001C4A0
		public double BottomInset
		{
			get
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null && bodyPr.IsSetBIns())
				{
					return Units.ToPoints((long)bodyPr.bIns);
				}
				return 3.6;
			}
			set
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null)
				{
					if (value == -1.0)
					{
						if (bodyPr.IsSetBIns())
						{
							bodyPr.UnsetBIns();
							return;
						}
					}
					else
					{
						bodyPr.bIns = Units.ToEMU(value);
					}
				}
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x0001E2E8 File Offset: 0x0001C4E8
		// (set) Token: 0x060007D5 RID: 2005 RVA: 0x0001E328 File Offset: 0x0001C528
		public double LeftInset
		{
			get
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null && bodyPr.IsSetLIns())
				{
					return Units.ToPoints((long)bodyPr.lIns);
				}
				return 3.6;
			}
			set
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null)
				{
					if (value == -1.0)
					{
						if (bodyPr.IsSetLIns())
						{
							bodyPr.UnsetLIns();
							return;
						}
					}
					else
					{
						bodyPr.lIns = Units.ToEMU(value);
					}
				}
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x0001E370 File Offset: 0x0001C570
		// (set) Token: 0x060007D7 RID: 2007 RVA: 0x0001E3B0 File Offset: 0x0001C5B0
		public double RightInset
		{
			get
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null && bodyPr.IsSetRIns())
				{
					return Units.ToPoints((long)bodyPr.rIns);
				}
				return 3.6;
			}
			set
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null)
				{
					if (value == -1.0)
					{
						if (bodyPr.IsSetRIns())
						{
							bodyPr.UnsetRIns();
							return;
						}
					}
					else
					{
						bodyPr.rIns = Units.ToEMU(value);
					}
				}
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x0001E3F8 File Offset: 0x0001C5F8
		// (set) Token: 0x060007D9 RID: 2009 RVA: 0x0001E438 File Offset: 0x0001C638
		public double TopInset
		{
			get
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null && bodyPr.IsSetTIns())
				{
					return Units.ToPoints((long)bodyPr.tIns);
				}
				return 3.6;
			}
			set
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null)
				{
					if (value == -1.0)
					{
						if (bodyPr.IsSetTIns())
						{
							bodyPr.UnsetTIns();
							return;
						}
					}
					else
					{
						bodyPr.tIns = Units.ToEMU(value);
					}
				}
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x0001E480 File Offset: 0x0001C680
		// (set) Token: 0x060007DB RID: 2011 RVA: 0x0001E4B4 File Offset: 0x0001C6B4
		public bool WordWrap
		{
			get
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				return bodyPr == null || !bodyPr.IsSetWrap() || bodyPr.wrap == ST_TextWrappingType.square;
			}
			set
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null)
				{
					bodyPr.wrap = (value ? ST_TextWrappingType.square : ST_TextWrappingType.none);
				}
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x0001E4E4 File Offset: 0x0001C6E4
		// (set) Token: 0x060007DD RID: 2013 RVA: 0x0001E524 File Offset: 0x0001C724
		public TextAutofit TextAutofit
		{
			get
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null)
				{
					if (bodyPr.IsSetNoAutofit())
					{
						return TextAutofit.NONE;
					}
					if (bodyPr.IsSetNormAutofit())
					{
						return TextAutofit.NORMAL;
					}
					if (bodyPr.IsSetSpAutoFit())
					{
						return TextAutofit.SHAPE;
					}
				}
				return TextAutofit.NORMAL;
			}
			set
			{
				CT_TextBodyProperties bodyPr = this.ctShape.txBody.bodyPr;
				if (bodyPr != null)
				{
					if (bodyPr.IsSetSpAutoFit())
					{
						bodyPr.UnsetSpAutoFit();
					}
					if (bodyPr.IsSetNoAutofit())
					{
						bodyPr.UnsetNoAutofit();
					}
					if (bodyPr.IsSetNormAutofit())
					{
						bodyPr.UnsetNormAutofit();
					}
					switch (value)
					{
					case TextAutofit.NONE:
						bodyPr.AddNewNoAutofit();
						return;
					case TextAutofit.NORMAL:
						bodyPr.AddNewNormAutofit();
						return;
					case TextAutofit.SHAPE:
						bodyPr.AddNewSpAutoFit();
						break;
					default:
						return;
					}
				}
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x0001E59B File Offset: 0x0001C79B
		// (set) Token: 0x060007DF RID: 2015 RVA: 0x0001E5B2 File Offset: 0x0001C7B2
		public int ShapeType
		{
			get
			{
				return (int)this.ctShape.spPr.prstGeom.prst;
			}
			set
			{
				this.ctShape.spPr.prstGeom.prst = (ST_ShapeType)value;
			}
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x0001E5CA File Offset: 0x0001C7CA
		protected internal override NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_ShapeProperties GetShapeProperties()
		{
			return this.ctShape.spPr;
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x0001E5D8 File Offset: 0x0001C7D8
		private static void ApplyAttributes(CT_RPrElt pr, CT_TextCharacterProperties rPr)
		{
			if (pr.SizeOfBArray() > 0)
			{
				rPr.b = pr.GetBArray(0).val;
			}
			if (pr.SizeOfUArray() > 0)
			{
				ST_UnderlineValues val = pr.GetUArray(0).val;
				if (val == ST_UnderlineValues.single)
				{
					rPr.u = ST_TextUnderlineType.sng;
				}
				else if (val == ST_UnderlineValues.@double)
				{
					rPr.u = ST_TextUnderlineType.dbl;
				}
				else if (val == ST_UnderlineValues.none)
				{
					rPr.u = ST_TextUnderlineType.none;
				}
			}
			if (pr.SizeOfIArray() > 0)
			{
				rPr.i = pr.GetIArray(0).val;
			}
			if (pr.SizeOfRFontArray() > 0)
			{
				CT_TextFont ct_TextFont = rPr.IsSetLatin() ? rPr.latin : rPr.AddNewLatin();
				ct_TextFont.typeface = pr.GetRFontArray(0).val;
			}
			if (pr.SizeOfSzArray() > 0)
			{
				int sz = (int)(pr.GetSzArray(0).val * 100.0);
				rPr.sz = sz;
			}
			if (pr.SizeOfColorArray() > 0)
			{
				CT_SolidColorFillProperties ct_SolidColorFillProperties = rPr.IsSetSolidFill() ? rPr.solidFill : rPr.AddNewSolidFill();
				NPOI.OpenXmlFormats.Spreadsheet.CT_Color colorArray = pr.GetColorArray(0);
				if (colorArray.IsSetRgb())
				{
					CT_SRgbColor ct_SRgbColor = ct_SolidColorFillProperties.IsSetSrgbClr() ? ct_SolidColorFillProperties.srgbClr : ct_SolidColorFillProperties.AddNewSrgbClr();
					ct_SRgbColor.val = colorArray.rgb;
					return;
				}
				if (colorArray.IsSetIndexed())
				{
					HSSFColor hssfcolor = (HSSFColor)HSSFColor.GetIndexHash()[(int)colorArray.indexed];
					if (hssfcolor != null)
					{
						byte[] val2 = new byte[]
						{
							hssfcolor.GetTriplet()[0],
							hssfcolor.GetTriplet()[1],
							hssfcolor.GetTriplet()[2]
						};
						CT_SRgbColor ct_SRgbColor2 = ct_SolidColorFillProperties.IsSetSrgbClr() ? ct_SolidColorFillProperties.srgbClr : ct_SolidColorFillProperties.AddNewSrgbClr();
						ct_SRgbColor2.val = val2;
					}
				}
			}
		}

		// Token: 0x040001C6 RID: 454
		private List<XSSFTextParagraph> _paragraphs;

		// Token: 0x040001C7 RID: 455
		private static CT_Shape prototype = null;

		// Token: 0x040001C8 RID: 456
		private CT_Shape ctShape;

		// Token: 0x040001C9 RID: 457
		private static string[] _romanChars = new string[]
		{
			"M",
			"CM",
			"D",
			"CD",
			"C",
			"XC",
			"L",
			"XL",
			"X",
			"IX",
			"V",
			"IV",
			"I"
		};

		// Token: 0x040001CA RID: 458
		private static int[] _romanAlphaValues = new int[]
		{
			1000,
			900,
			500,
			400,
			100,
			90,
			50,
			40,
			10,
			9,
			5,
			4,
			1
		};
	}
}
