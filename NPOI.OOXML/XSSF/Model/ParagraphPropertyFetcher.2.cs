using System;
using NPOI.OpenXmlFormats.Dml;
using NPOI.OpenXmlFormats.Dml.Spreadsheet;

namespace NPOI.XSSF.Model
{
	// Token: 0x0200001D RID: 29
	public abstract class ParagraphPropertyFetcher<T> : ParagraphPropertyFetcher
	{
		// Token: 0x0600013F RID: 319 RVA: 0x000080A0 File Offset: 0x000062A0
		public T GetValue()
		{
			return this._value;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000080A8 File Offset: 0x000062A8
		public void SetValue(T val)
		{
			this._value = val;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000080B1 File Offset: 0x000062B1
		public ParagraphPropertyFetcher(int level)
		{
			this._level = level;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000080C0 File Offset: 0x000062C0
		public override bool Fetch(CT_Shape shape)
		{
			if (shape != null && shape.txBody != null && shape.txBody.lstStyle != null)
			{
				CT_TextParagraphProperties ct_TextParagraphProperties;
				switch (this._level + 1)
				{
				case 1:
					ct_TextParagraphProperties = shape.txBody.lstStyle.lvl1pPr;
					break;
				case 2:
					ct_TextParagraphProperties = shape.txBody.lstStyle.lvl2pPr;
					break;
				case 3:
					ct_TextParagraphProperties = shape.txBody.lstStyle.lvl3pPr;
					break;
				case 4:
					ct_TextParagraphProperties = shape.txBody.lstStyle.lvl4pPr;
					break;
				case 5:
					ct_TextParagraphProperties = shape.txBody.lstStyle.lvl5pPr;
					break;
				case 6:
					ct_TextParagraphProperties = shape.txBody.lstStyle.lvl6pPr;
					break;
				case 7:
					ct_TextParagraphProperties = shape.txBody.lstStyle.lvl7pPr;
					break;
				case 8:
					ct_TextParagraphProperties = shape.txBody.lstStyle.lvl8pPr;
					break;
				case 9:
					ct_TextParagraphProperties = shape.txBody.lstStyle.lvl9pPr;
					break;
				default:
					ct_TextParagraphProperties = null;
					break;
				}
				if (ct_TextParagraphProperties != null)
				{
					return this.Fetch(ct_TextParagraphProperties);
				}
			}
			return false;
		}

		// Token: 0x0400007E RID: 126
		private T _value;

		// Token: 0x0400007F RID: 127
		private int _level;
	}
}
