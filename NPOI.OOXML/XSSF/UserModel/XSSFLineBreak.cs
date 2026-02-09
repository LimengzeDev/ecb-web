using System;
using NPOI.OpenXmlFormats.Dml;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000069 RID: 105
	public class XSSFLineBreak : XSSFTextRun
	{
		// Token: 0x0600068E RID: 1678 RVA: 0x0001917A File Offset: 0x0001737A
		public XSSFLineBreak(CT_RegularTextRun r, XSSFTextParagraph p, CT_TextCharacterProperties brProps) : base(r, p)
		{
			this._brProps = brProps;
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x0001918B File Offset: 0x0001738B
		protected new CT_TextCharacterProperties GetRPr()
		{
			return this._brProps;
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x00019193 File Offset: 0x00017393
		public void SetText(string text)
		{
			throw new InvalidOperationException("You cannot change text of a line break, it is always '\\n'");
		}

		// Token: 0x0400016B RID: 363
		private CT_TextCharacterProperties _brProps;
	}
}
