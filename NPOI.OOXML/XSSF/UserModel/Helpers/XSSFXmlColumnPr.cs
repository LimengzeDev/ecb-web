using System;
using NPOI.OpenXmlFormats.Spreadsheet;

namespace NPOI.XSSF.UserModel.Helpers
{
	// Token: 0x02000039 RID: 57
	public class XSSFXmlColumnPr
	{
		// Token: 0x0600028D RID: 653 RVA: 0x0000C812 File Offset: 0x0000AA12
		public XSSFXmlColumnPr(XSSFTable table, CT_TableColumn ctTableColum, CT_XmlColumnPr CT_XmlColumnPr)
		{
			this.table = table;
			this.ctTableColumn = ctTableColum;
			this.ctXmlColumnPr = CT_XmlColumnPr;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000C82F File Offset: 0x0000AA2F
		public long GetMapId()
		{
			return (long)((ulong)this.ctXmlColumnPr.mapId);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000C83D File Offset: 0x0000AA3D
		public string GetXPath()
		{
			return this.ctXmlColumnPr.xpath;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000C84A File Offset: 0x0000AA4A
		public long GetId()
		{
			return (long)((ulong)this.ctTableColumn.id);
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000C858 File Offset: 0x0000AA58
		public string GetLocalXPath()
		{
			string text = "";
			int num = this.table.GetCommonXpath().Split(new char[]
			{
				'/'
			}).Length - 1;
			string[] array = this.ctXmlColumnPr.xpath.Split(new char[]
			{
				'/'
			});
			for (int i = num; i < array.Length; i++)
			{
				text = text + "/" + array[i];
			}
			return text;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000C8CF File Offset: 0x0000AACF
		public ST_XmlDataType GetXmlDataType()
		{
			return this.ctXmlColumnPr.xmlDataType;
		}

		// Token: 0x040000C6 RID: 198
		private XSSFTable table;

		// Token: 0x040000C7 RID: 199
		private CT_TableColumn ctTableColumn;

		// Token: 0x040000C8 RID: 200
		private CT_XmlColumnPr ctXmlColumnPr;
	}
}
