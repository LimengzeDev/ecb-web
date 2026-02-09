using System;
using NPOI.HSSF.UserModel;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel.Helpers;

namespace NPOI.XSSF.UserModel.Extensions
{
	// Token: 0x02000032 RID: 50
	public abstract class XSSFHeaderFooter : IHeaderFooter
	{
		// Token: 0x06000241 RID: 577 RVA: 0x0000AF95 File Offset: 0x00009195
		public XSSFHeaderFooter(CT_HeaderFooter headerFooter)
		{
			this.headerFooter = headerFooter;
			this.helper = new HeaderFooterHelper();
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000AFAF File Offset: 0x000091AF
		public CT_HeaderFooter GetHeaderFooter()
		{
			return this.headerFooter;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000AFB8 File Offset: 0x000091B8
		public string GetValue()
		{
			string text = this.Text;
			if (text == null)
			{
				return "";
			}
			return text;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000AFD6 File Offset: 0x000091D6
		public bool AreFieldsStripped()
		{
			return this.stripFields;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000AFDE File Offset: 0x000091DE
		public void SetAreFieldsStripped(bool stripFields)
		{
			this.stripFields = stripFields;
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000246 RID: 582
		// (set) Token: 0x06000247 RID: 583
		public abstract string Text { get; set; }

		// Token: 0x06000248 RID: 584 RVA: 0x0000AFE7 File Offset: 0x000091E7
		public static string StripFields(string text)
		{
			return NPOI.HSSF.UserModel.HeaderFooter.StripFields(text);
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000249 RID: 585 RVA: 0x0000AFF0 File Offset: 0x000091F0
		// (set) Token: 0x0600024A RID: 586 RVA: 0x0000B01F File Offset: 0x0000921F
		public string Center
		{
			get
			{
				string centerSection = this.helper.GetCenterSection(this.Text);
				if (this.stripFields)
				{
					return XSSFHeaderFooter.StripFields(centerSection);
				}
				return centerSection;
			}
			set
			{
				this.Text = this.helper.SetCenterSection(this.Text, value);
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600024B RID: 587 RVA: 0x0000B03C File Offset: 0x0000923C
		// (set) Token: 0x0600024C RID: 588 RVA: 0x0000B06B File Offset: 0x0000926B
		public string Left
		{
			get
			{
				string leftSection = this.helper.GetLeftSection(this.Text);
				if (this.stripFields)
				{
					return XSSFHeaderFooter.StripFields(leftSection);
				}
				return leftSection;
			}
			set
			{
				this.Text = this.helper.SetLeftSection(this.Text, value);
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600024D RID: 589 RVA: 0x0000B088 File Offset: 0x00009288
		// (set) Token: 0x0600024E RID: 590 RVA: 0x0000B0B7 File Offset: 0x000092B7
		public string Right
		{
			get
			{
				string rightSection = this.helper.GetRightSection(this.Text);
				if (this.stripFields)
				{
					return XSSFHeaderFooter.StripFields(rightSection);
				}
				return rightSection;
			}
			set
			{
				this.Text = this.helper.SetRightSection(this.Text, value);
			}
		}

		// Token: 0x040000B5 RID: 181
		private HeaderFooterHelper helper;

		// Token: 0x040000B6 RID: 182
		private CT_HeaderFooter headerFooter;

		// Token: 0x040000B7 RID: 183
		private bool stripFields;
	}
}
