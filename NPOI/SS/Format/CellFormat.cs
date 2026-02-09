using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.SS.Format
{
	// Token: 0x0200021C RID: 540
	public class CellFormat
	{
		// Token: 0x060013E6 RID: 5094 RVA: 0x000488BC File Offset: 0x00046ABC
		public static CellFormat GetInstance(string format)
		{
			CellFormat cellFormat = null;
			if (CellFormat.formatCache.ContainsKey(format))
			{
				cellFormat = CellFormat.formatCache[format];
			}
			if (cellFormat == null)
			{
				if (format.Equals("General") || format.Equals("@"))
				{
					cellFormat = CellFormat.GENERAL_FORMAT;
				}
				else
				{
					cellFormat = new CellFormat(format);
				}
				CellFormat.formatCache.Add(format, cellFormat);
			}
			return cellFormat;
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x00048920 File Offset: 0x00046B20
		private CellFormat(string format)
		{
			this.format = format;
			MatchCollection matchCollection = CellFormat.ONE_PART.Matches(format);
			List<CellFormatPart> list = new List<CellFormatPart>();
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				try
				{
					string text = match.Groups[0].Value;
					if (text.EndsWith(";"))
					{
						text = text.Substring(0, text.Length - 1);
					}
					list.Add(new CellFormatPart(text));
				}
				catch (Exception)
				{
					list.Add(null);
				}
			}
			this.formatPartCount = list.Count;
			switch (this.formatPartCount)
			{
			case 1:
				this.posNumFmt = list[0];
				this.negNumFmt = null;
				this.zeroNumFmt = null;
				this.textFmt = CellFormat.DEFAULT_TEXT_FORMAT;
				return;
			case 2:
				this.posNumFmt = list[0];
				this.negNumFmt = list[1];
				this.zeroNumFmt = null;
				this.textFmt = CellFormat.DEFAULT_TEXT_FORMAT;
				return;
			case 3:
				this.posNumFmt = list[0];
				this.negNumFmt = list[1];
				this.zeroNumFmt = list[2];
				this.textFmt = CellFormat.DEFAULT_TEXT_FORMAT;
				return;
			}
			this.posNumFmt = list[0];
			this.negNumFmt = list[1];
			this.zeroNumFmt = list[2];
			this.textFmt = list[3];
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x00048AD4 File Offset: 0x00046CD4
		public virtual CellFormatResult Apply(object value)
		{
			if (Number.IsNumber(value))
			{
				double num;
				double.TryParse(value.ToString(), out num);
				if (num < 0.0 && ((this.formatPartCount == 2 && !this.posNumFmt.HasCondition && !this.negNumFmt.HasCondition) || (this.formatPartCount == 3 && !this.negNumFmt.HasCondition) || (this.formatPartCount == 4 && !this.negNumFmt.HasCondition)))
				{
					return this.negNumFmt.Apply(-num);
				}
				return this.GetApplicableFormatPart(num).Apply(num);
			}
			else
			{
				if (!(value is DateTime))
				{
					return this.textFmt.Apply(value);
				}
				double excelDate = DateUtil.GetExcelDate((DateTime)value);
				if (DateUtil.IsValidExcelDate(excelDate))
				{
					return this.GetApplicableFormatPart(excelDate).Apply(value);
				}
				throw new ArgumentException("value not a valid Excel date");
			}
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x00048BC6 File Offset: 0x00046DC6
		private CellFormatResult Apply(DateTime date, double numericValue)
		{
			return this.GetApplicableFormatPart(numericValue).Apply(date);
		}

		// Token: 0x060013EA RID: 5098 RVA: 0x00048BE0 File Offset: 0x00046DE0
		public CellFormatResult Apply(ICell c)
		{
			switch (CellFormat.UltimateType(c))
			{
			case CellType.Numeric:
			{
				double numericCellValue = c.NumericCellValue;
				if (this.GetApplicableFormatPart(numericCellValue).CellFormatType != CellFormatType.DATE)
				{
					return this.Apply(numericCellValue);
				}
				if (DateUtil.IsValidExcelDate(numericCellValue))
				{
					return this.Apply(c.DateCellValue, numericCellValue);
				}
				return this.Apply("###############################################################################################################################################################################################################################################################");
			}
			case CellType.String:
				return this.Apply(c.StringCellValue);
			case CellType.Blank:
				return this.Apply("");
			case CellType.Boolean:
				return this.Apply(c.BooleanCellValue);
			}
			return this.Apply("?");
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x00048C94 File Offset: 0x00046E94
		public CellFormatResult Apply(Label label, object value)
		{
			CellFormatResult cellFormatResult = this.Apply(value);
			label.Text = cellFormatResult.Text;
			if (cellFormatResult.TextColor != Color.Empty)
			{
				label.ForeColor = cellFormatResult.TextColor;
			}
			return cellFormatResult;
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x00048CD4 File Offset: 0x00046ED4
		private CellFormatResult Apply(Label label, DateTime date, double numericValue)
		{
			CellFormatResult cellFormatResult = this.Apply(date, numericValue);
			label.Text = cellFormatResult.Text;
			if (cellFormatResult.TextColor != Color.Empty)
			{
				label.ForeColor = cellFormatResult.TextColor;
			}
			return cellFormatResult;
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x00048D18 File Offset: 0x00046F18
		public CellFormatResult Apply(Label label, ICell c)
		{
			switch (CellFormat.UltimateType(c))
			{
			case CellType.Numeric:
			{
				double numericCellValue = c.NumericCellValue;
				if (this.GetApplicableFormatPart(numericCellValue).CellFormatType != CellFormatType.DATE)
				{
					return this.Apply(label, numericCellValue);
				}
				if (DateUtil.IsValidExcelDate(numericCellValue))
				{
					return this.Apply(label, c.DateCellValue, numericCellValue);
				}
				return this.Apply(label, "###############################################################################################################################################################################################################################################################");
			}
			case CellType.String:
				return this.Apply(label, c.StringCellValue);
			case CellType.Blank:
				return this.Apply(label, "");
			case CellType.Boolean:
				return this.Apply(label, c.BooleanCellValue);
			}
			return this.Apply(label, "?");
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x00048DD4 File Offset: 0x00046FD4
		private CellFormatPart GetApplicableFormatPart(object value)
		{
			if (!Number.IsNumber(value))
			{
				throw new ArgumentException("value must be a Number");
			}
			double num;
			double.TryParse(value.ToString(), out num);
			if (this.formatPartCount == 1)
			{
				if (!this.posNumFmt.HasCondition || (this.posNumFmt.HasCondition && this.posNumFmt.Applies(num)))
				{
					return this.posNumFmt;
				}
				return new CellFormatPart("General");
			}
			else if (this.formatPartCount == 2)
			{
				if ((!this.posNumFmt.HasCondition && num >= 0.0) || (this.posNumFmt.HasCondition && this.posNumFmt.Applies(num)))
				{
					return this.posNumFmt;
				}
				if (!this.negNumFmt.HasCondition || (this.negNumFmt.HasCondition && this.negNumFmt.Applies(num)))
				{
					return this.negNumFmt;
				}
				return new CellFormatPart("\"###############################################################################################################################################################################################################################################################\"");
			}
			else
			{
				if ((!this.posNumFmt.HasCondition && num > 0.0) || (this.posNumFmt.HasCondition && this.posNumFmt.Applies(num)))
				{
					return this.posNumFmt;
				}
				if ((!this.negNumFmt.HasCondition && num < 0.0) || (this.negNumFmt.HasCondition && this.negNumFmt.Applies(num)))
				{
					return this.negNumFmt;
				}
				return this.zeroNumFmt;
			}
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x00048F5C File Offset: 0x0004715C
		public static CellType UltimateType(ICell cell)
		{
			CellType cellType = cell.CellType;
			if (cellType == CellType.Formula)
			{
				return cell.CachedFormulaResultType;
			}
			return cellType;
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x00048F7C File Offset: 0x0004717C
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			if (obj is CellFormat)
			{
				CellFormat cellFormat = (CellFormat)obj;
				return this.format.Equals(cellFormat.format);
			}
			return false;
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x00048FB1 File Offset: 0x000471B1
		public override int GetHashCode()
		{
			return this.format.GetHashCode();
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x00048FBE File Offset: 0x000471BE
		public override string ToString()
		{
			return this.format;
		}

		// Token: 0x04000B2E RID: 2862
		private const string INVALID_VALUE_FOR_FORMAT = "###############################################################################################################################################################################################################################################################";

		// Token: 0x04000B2F RID: 2863
		private const string QUOTE = "\"";

		// Token: 0x04000B30 RID: 2864
		private string format;

		// Token: 0x04000B31 RID: 2865
		private CellFormatPart posNumFmt;

		// Token: 0x04000B32 RID: 2866
		private CellFormatPart zeroNumFmt;

		// Token: 0x04000B33 RID: 2867
		private CellFormatPart negNumFmt;

		// Token: 0x04000B34 RID: 2868
		private CellFormatPart textFmt;

		// Token: 0x04000B35 RID: 2869
		private int formatPartCount;

		// Token: 0x04000B36 RID: 2870
		private static readonly Regex ONE_PART = new Regex(CellFormatPart.FORMAT_PAT.ToString() + "(;|$)", RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace);

		// Token: 0x04000B37 RID: 2871
		private static readonly CellFormatPart DEFAULT_TEXT_FORMAT = new CellFormatPart("@");

		// Token: 0x04000B38 RID: 2872
		private static readonly CellFormat GENERAL_FORMAT = new CellFormat.GeneralCellFormat();

		// Token: 0x04000B39 RID: 2873
		private static Dictionary<string, CellFormat> formatCache = new Dictionary<string, CellFormat>();

		// Token: 0x0200021D RID: 541
		public class GeneralCellFormat : CellFormat
		{
			// Token: 0x060013F4 RID: 5108 RVA: 0x00049018 File Offset: 0x00047218
			public GeneralCellFormat() : base("General")
			{
			}

			// Token: 0x060013F5 RID: 5109 RVA: 0x00049028 File Offset: 0x00047228
			public override CellFormatResult Apply(object value)
			{
				string text = new CellGeneralFormatter().Format(value);
				return new CellFormatResult(true, text, Color.Empty);
			}
		}
	}
}
