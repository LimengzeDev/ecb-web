using System;
using System.Collections.Generic;
using System.Text;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000D1 RID: 209
	public class XWPFSDTContent : ISDTContent
	{
		// Token: 0x06000B0A RID: 2826 RVA: 0x0002B298 File Offset: 0x00029498
		public XWPFSDTContent(CT_SdtContentRun sdtRun, IBody part, IRunBody parent)
		{
			foreach (CT_R r in sdtRun.GetRList())
			{
				XWPFRun item = new XWPFRun(r, parent);
				this.runs.Add(item);
				this.bodyElements.Add(item);
			}
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x0002B33C File Offset: 0x0002953C
		public XWPFSDTContent(CT_SdtContentBlock block, IBody part, IRunBody parent)
		{
			foreach (object obj in block.Items)
			{
				if (obj is CT_P)
				{
					XWPFParagraph item = new XWPFParagraph((CT_P)obj, part);
					this.bodyElements.Add(item);
					this.paragraphs.Add(item);
				}
				else if (obj is CT_Tbl)
				{
					XWPFTable item2 = new XWPFTable((CT_Tbl)obj, part);
					this.bodyElements.Add(item2);
					this.tables.Add(item2);
				}
				else if (obj is CT_SdtBlock)
				{
					XWPFSDT item3 = new XWPFSDT((CT_SdtBlock)obj, part);
					this.bodyElements.Add(item3);
					this.contentControls.Add(item3);
				}
				else if (obj is CT_R)
				{
					XWPFRun item4 = new XWPFRun((CT_R)obj, parent);
					this.runs.Add(item4);
					this.bodyElements.Add(item4);
				}
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000B0C RID: 2828 RVA: 0x0002B494 File Offset: 0x00029694
		public string Text
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = false;
				for (int i = 0; i < this.bodyElements.Count; i++)
				{
					object obj = this.bodyElements[i];
					if (obj is XWPFParagraph)
					{
						this.AppendParagraph((XWPFParagraph)obj, stringBuilder);
						flag = true;
					}
					else if (obj is XWPFTable)
					{
						this.AppendTable((XWPFTable)obj, stringBuilder);
						flag = true;
					}
					else if (obj is XWPFSDT)
					{
						stringBuilder.Append(((XWPFSDT)obj).Content.Text);
						flag = true;
					}
					else if (obj is XWPFRun)
					{
						stringBuilder.Append(((XWPFRun)obj).ToString());
						flag = false;
					}
					if (flag && i < this.bodyElements.Count - 1)
					{
						stringBuilder.Append("\n");
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0002B568 File Offset: 0x00029768
		private void AppendTable(XWPFTable table, StringBuilder text)
		{
			foreach (XWPFTableRow xwpftableRow in table.Rows)
			{
				List<ICell> tableICells = xwpftableRow.GetTableICells();
				for (int i = 0; i < tableICells.Count; i++)
				{
					ICell cell = tableICells[i];
					if (cell is XWPFTableCell)
					{
						text.Append(((XWPFTableCell)cell).GetTextRecursively());
					}
					else if (cell is XWPFSDTCell)
					{
						text.Append(((XWPFSDTCell)cell).Content.Text);
					}
					if (i < tableICells.Count - 1)
					{
						text.Append("\t");
					}
				}
				text.Append('\n');
			}
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0002B638 File Offset: 0x00029838
		private void AppendParagraph(XWPFParagraph paragraph, StringBuilder text)
		{
			foreach (IRunElement runElement in paragraph.Runs)
			{
				text.Append(runElement.ToString());
			}
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0002B68C File Offset: 0x0002988C
		public override string ToString()
		{
			return this.Text;
		}

		// Token: 0x040003DB RID: 987
		private List<XWPFParagraph> paragraphs = new List<XWPFParagraph>();

		// Token: 0x040003DC RID: 988
		private List<XWPFTable> tables = new List<XWPFTable>();

		// Token: 0x040003DD RID: 989
		private List<XWPFRun> runs = new List<XWPFRun>();

		// Token: 0x040003DE RID: 990
		private List<XWPFSDT> contentControls = new List<XWPFSDT>();

		// Token: 0x040003DF RID: 991
		private List<ISDTContents> bodyElements = new List<ISDTContents>();
	}
}
