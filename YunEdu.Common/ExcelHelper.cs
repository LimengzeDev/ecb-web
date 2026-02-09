using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using HtmlAgilityPack;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace YunEdu.Common
{
	// Token: 0x02000016 RID: 22
	public class ExcelHelper
	{
		// Token: 0x06000096 RID: 150 RVA: 0x000077A0 File Offset: 0x000067A0
		private HtmlNodeCollection GetHtmlNodeColl(string s_html)
		{
			HtmlDocument htmlDocument = new HtmlDocument();
			HtmlNodeCollection result;
			try
			{
				htmlDocument.LoadHtml(s_html);
				result = htmlDocument.DocumentNode.SelectNodes("//table");
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000077F0 File Offset: 0x000067F0
		private List<ExcelCellInfo> ConvertToCells(int pnStartX, int pnStartY, HtmlNodeCollection phnTables, ref Hashtable htDataType)
		{
			List<ExcelCellInfo> list = new List<ExcelCellInfo>();
			int num = 0;
			foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)phnTables))
			{
				HtmlNodeCollection htmlNodeCollection = new HtmlNodeCollection(null);
				HtmlNode htmlNode2 = htmlNode.SelectSingleNode("thead");
				HtmlNode htmlNode3 = htmlNode.SelectSingleNode("tbody");
				bool flag = htmlNode2 != null;
				if (flag)
				{
					foreach (HtmlNode node in ((IEnumerable<HtmlNode>)htmlNode2.SelectNodes("tr")))
					{
						htmlNodeCollection.Append(node);
					}
				}
				bool flag2 = htmlNode3 != null;
				if (flag2)
				{
					foreach (HtmlNode node2 in ((IEnumerable<HtmlNode>)htmlNode3.SelectNodes("tr")))
					{
						htmlNodeCollection.Append(node2);
					}
				}
				bool flag3 = htmlNode.SelectNodes("tr") != null;
				if (flag3)
				{
					foreach (HtmlNode node3 in ((IEnumerable<HtmlNode>)htmlNode.SelectNodes("tr")))
					{
						htmlNodeCollection.Append(node3);
					}
				}
				for (int i = 0; i < htmlNodeCollection.Count; i++)
				{
					HtmlNodeCollection htmlNodeCollection2 = htmlNodeCollection[i].SelectNodes("td");
					bool flag4 = htmlNodeCollection2 != null;
					if (flag4)
					{
						for (int j = 0; j < htmlNodeCollection2.Count; j++)
						{
							list.Add(new ExcelCellInfo
							{
								_nStartY = pnStartY + num,
								_nStartX = pnStartX + this.HorizontalDeduction(htmlNodeCollection2[j]),
								_nColSpan = htmlNodeCollection2[j].GetAttributeValue("colspan", 1),
								_nRowSpan = htmlNodeCollection2[j].GetAttributeValue("rowspan", 1),
								_sContent = htmlNodeCollection2[j].InnerText.Trim().Replace("&nbsp;", ""),
								_sAlignment = htmlNodeCollection2[j].GetAttributeValue("align", ""),
								_sColType = htmlNodeCollection2[j].GetAttributeValue("TDataType", ""),
								_sRowHeight = int.Parse(htmlNodeCollection[i].GetAttributeValue("TRowHeight", "21")),
								_sCellFontSize = int.Parse(htmlNodeCollection2[j].GetAttributeValue("TFontSize", "10")),
								_sCellFontWeight = bool.Parse(htmlNodeCollection2[j].GetAttributeValue("TFontWeight", "false"))
							});
						}
					}
					HtmlNodeCollection htmlNodeCollection3 = htmlNodeCollection[i].SelectNodes("th");
					bool flag5 = htmlNodeCollection3 != null;
					if (flag5)
					{
						for (int k = 0; k < htmlNodeCollection3.Count; k++)
						{
							list.Add(new ExcelCellInfo
							{
								_nStartY = pnStartY + num,
								_nStartX = pnStartX + this.HorizontalDeduction(htmlNodeCollection3[k]),
								_nColSpan = htmlNodeCollection3[k].GetAttributeValue("colspan", 1),
								_nRowSpan = htmlNodeCollection3[k].GetAttributeValue("rowspan", 1),
								_sContent = htmlNodeCollection3[k].InnerText.Trim().Replace("&nbsp;", ""),
								_sAlignment = htmlNodeCollection3[k].GetAttributeValue("align", ""),
								_sColType = htmlNodeCollection3[k].GetAttributeValue("TDataType", ""),
								_sRowHeight = int.Parse(htmlNodeCollection[i].GetAttributeValue("TRowHeight", "21")),
								_sCellFontSize = int.Parse(htmlNodeCollection3[k].GetAttributeValue("TFontSize", "10")),
								_sCellFontWeight = bool.Parse(htmlNodeCollection3[k].GetAttributeValue("TFontWeight", "false"))
							});
						}
					}
					num++;
				}
				this.VerticalDeduction(list);
			}
			for (int l = 0; l < list.Count; l++)
			{
				ExcelCellInfo excelCellInfo = list[l];
				bool flag6 = excelCellInfo._nColSpan == 1;
				if (flag6)
				{
					string sColType = excelCellInfo._sColType;
					int num2 = Encoding.GetEncoding(936).GetBytes(excelCellInfo._sContent).Length;
					bool flag7 = htDataType[excelCellInfo._nStartX] != null;
					ExcelCellStyle excelCellStyle;
					if (flag7)
					{
						excelCellStyle = (ExcelCellStyle)htDataType[excelCellInfo._nStartX];
						bool flag8 = !string.IsNullOrEmpty(sColType) && string.IsNullOrEmpty(excelCellStyle._sColType);
						if (flag8)
						{
							excelCellStyle._sColType = sColType;
						}
						bool flag9 = num2 > excelCellStyle._nColWidth;
						if (flag9)
						{
							excelCellStyle._nColWidth = num2;
							excelCellStyle._sContent = excelCellInfo._sContent;
						}
					}
					else
					{
						excelCellStyle = new ExcelCellStyle();
						excelCellStyle._nColWidth = num2;
						excelCellStyle._sColType = sColType;
					}
					htDataType[excelCellInfo._nStartX] = excelCellStyle;
				}
			}
			return list;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00007E18 File Offset: 0x00006E18
		private int HorizontalDeduction(HtmlNode phnTd)
		{
			HtmlNode previousSibling = phnTd.PreviousSibling;
			while (previousSibling != null && previousSibling.Name != phnTd.Name)
			{
				previousSibling = previousSibling.PreviousSibling;
			}
			bool flag = previousSibling != null;
			int result;
			if (flag)
			{
				int attributeValue = previousSibling.GetAttributeValue("colspan", 1);
				result = this.HorizontalDeduction(previousSibling) + attributeValue;
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00007E80 File Offset: 0x00006E80
		private void VerticalDeduction(List<ExcelCellInfo> plstCells)
		{
			for (int i = 0; i < plstCells.Count; i++)
			{
				ExcelCellInfo excelCellInfo = plstCells[i];
				bool flag4;
				do
				{
					int num = -1;
					for (int j = i - 1; j >= 0; j--)
					{
						bool flag = plstCells[j]._nStartX == excelCellInfo._nStartX;
						if (flag)
						{
							num = j;
							break;
						}
					}
					bool flag2 = num >= 0;
					if (flag2)
					{
						bool flag3 = plstCells[num]._nRowSpan > excelCellInfo._nStartY - plstCells[num]._nStartY;
						if (flag3)
						{
							excelCellInfo._nStartX += plstCells[num]._nColSpan;
							flag4 = true;
							for (int k = i + 1; k < plstCells.Count; k++)
							{
								bool flag5 = plstCells[k]._nStartY == excelCellInfo._nStartY;
								if (flag5)
								{
									plstCells[k]._nStartX += plstCells[num]._nColSpan;
								}
							}
						}
						else
						{
							flag4 = false;
						}
					}
					else
					{
						flag4 = false;
					}
				}
				while (flag4);
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00007FC4 File Offset: 0x00006FC4
		private ICellStyle GetCellStyle(HSSFWorkbook workbook, string strCellType, string strAlignType, int CellFontSize, bool CellFontWeight, ref Hashtable htCellStyle)
		{
			string text = "1|";
			text = text + ((strCellType == "") ? "1" : "0") + "|";
			text = text + ((strAlignType == "center") ? "1" : ((strAlignType == "right") ? "2" : "0")) + "|";
			text = text + CellFontSize.ToString() + "|";
			text += (CellFontWeight ? "1" : "0|");
			bool flag = htCellStyle[text] == null;
			ICellStyle cellStyle;
			if (flag)
			{
				cellStyle = workbook.CreateCellStyle();
				cellStyle.BorderBottom = BorderStyle.THIN;
				cellStyle.BorderLeft = BorderStyle.THIN;
				cellStyle.BorderRight = BorderStyle.THIN;
				cellStyle.BorderTop = BorderStyle.THIN;
				cellStyle.VerticalAlignment = VerticalAlignment.CENTER;
				IFont font = workbook.CreateFont();
				font.FontHeight = (double)((short)(CellFontSize * 20));
				font.IsBold = CellFontWeight;
				cellStyle.SetFont(font);
				bool flag2 = strCellType == "";
				if (flag2)
				{
					IDataFormat dataFormat = workbook.CreateDataFormat();
					cellStyle.DataFormat = dataFormat.GetFormat("@");
				}
				bool flag3 = strAlignType == "center";
				if (flag3)
				{
					cellStyle.Alignment = HorizontalAlignment.CENTER;
				}
				else
				{
					bool flag4 = strAlignType == "right";
					if (flag4)
					{
						cellStyle.Alignment = HorizontalAlignment.RIGHT;
					}
				}
				short numCellStyles = workbook.NumCellStyles;
				htCellStyle[text] = numCellStyles - 1;
			}
			else
			{
				short num = (short)htCellStyle[text];
				cellStyle = workbook.GetCellStyleAt(num);
			}
			return cellStyle;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000816C File Offset: 0x0000716C
		private Hashtable SetCellIndex(Hashtable htCellStyle)
		{
			ArrayList arrayList = new ArrayList(htCellStyle.Keys);
			arrayList.Sort();
			int num = 0;
			foreach (object obj in arrayList)
			{
				int num2 = (int)obj;
				bool flag = htCellStyle[num2] != null;
				if (flag)
				{
					ExcelCellStyle excelCellStyle = (ExcelCellStyle)htCellStyle[num2];
					excelCellStyle._sStartX = num2.ToString();
					excelCellStyle._nColIndex = num;
					htCellStyle[num2] = excelCellStyle;
					num++;
				}
			}
			return htCellStyle;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00008230 File Offset: 0x00007230
		private MemoryStream ExportMS(string strHtml)
		{
			HtmlNodeCollection htmlNodeColl = this.GetHtmlNodeColl(strHtml);
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			List<ExcelCellInfo> list = this.ConvertToCells(this._nStartX, this._nStartY, htmlNodeColl, ref hashtable);
			bool flag = list != null && list.Count > 0;
			if (flag)
			{
				HSSFWorkbook hssfworkbook = new HSSFWorkbook();
				ISheet sheet = hssfworkbook.CreateSheet("Sheet1");
				sheet.DefaultRowHeight = 420;
				int num = 0;
				for (int i = 0; i < list.Count; i++)
				{
					ExcelCellInfo excelCellInfo = list[i];
					num = ((excelCellInfo._nStartX > num) ? excelCellInfo._nStartX : num);
					for (int j = 0; j < excelCellInfo._nRowSpan; j++)
					{
						for (int k = 0; k < excelCellInfo._nColSpan; k++)
						{
							string text = "";
							int num2 = excelCellInfo._nStartY + j;
							int num3 = excelCellInfo._nStartX + k;
							IRow row = sheet.GetRow(num2);
							bool flag2 = row == null;
							if (flag2)
							{
								row = sheet.CreateRow(num2);
							}
							row.HeightInPoints = (float)((short)excelCellInfo._sRowHeight);
							ICell cell = row.CreateCell(num3);
							bool flag3 = k == 0 && j == 0;
							if (flag3)
							{
								string sContent = excelCellInfo._sContent;
								bool flag4 = hashtable[excelCellInfo._nStartX] != null;
								if (flag4)
								{
									ExcelCellStyle excelCellStyle = (ExcelCellStyle)hashtable[excelCellInfo._nStartX];
									text = excelCellStyle._sColType;
								}
								string text2 = text;
								string a = text2;
								if (!(a == "Int"))
								{
									if (!(a == "Float"))
									{
										text = "";
										cell.SetCellValue(sContent);
									}
									else
									{
										double cellValue = 0.0;
										bool flag5 = double.TryParse(sContent, out cellValue);
										if (flag5)
										{
											cell.SetCellValue(cellValue);
										}
										else
										{
											cell.SetCellValue(sContent);
										}
									}
								}
								else
								{
									int num4 = 0;
									bool flag6 = int.TryParse(sContent, out num4);
									if (flag6)
									{
										cell.SetCellValue((double)num4);
									}
									else
									{
										cell.SetCellValue(sContent);
									}
								}
							}
							else
							{
								cell.SetCellValue("");
							}
							cell.CellStyle = this.GetCellStyle(hssfworkbook, text, excelCellInfo._sAlignment, excelCellInfo._sCellFontSize, excelCellInfo._sCellFontWeight, ref hashtable2);
						}
					}
					int nStartY = excelCellInfo._nStartY;
					int lastRow = excelCellInfo._nStartY + excelCellInfo._nRowSpan - 1;
					int nStartX = excelCellInfo._nStartX;
					int lastCol = excelCellInfo._nStartX + excelCellInfo._nColSpan - 1;
					sheet.AddMergedRegion(new CellRangeAddress(nStartY, lastRow, nStartX, lastCol));
				}
				hashtable = this.SetCellIndex(hashtable);
				foreach (object obj in hashtable.Values)
				{
					ExcelCellStyle excelCellStyle2 = (ExcelCellStyle)obj;
					sheet.SetColumnWidth(excelCellStyle2._nColIndex, (excelCellStyle2._nColWidth + 6) * 256);
				}
				using (MemoryStream memoryStream = new MemoryStream())
				{
					hssfworkbook.Write(memoryStream);
					memoryStream.Flush();
					memoryStream.Position = 0L;
					return memoryStream;
				}
			}
			return null;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000085D0 File Offset: 0x000075D0
		public void ExportByWeb(string strHtml, string strFileName)
		{
			bool flag = strFileName.IndexOf(".xls") == -1;
			if (flag)
			{
				strFileName += ".xls";
			}
			HttpContext httpContext = HttpContext.Current;
			httpContext.Response.ContentType = "application/vnd.ms-excel";
			httpContext.Response.ContentEncoding = Encoding.UTF8;
			httpContext.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(strFileName, Encoding.UTF8));
			httpContext.Response.Clear();
			httpContext.Response.BinaryWrite(this.ExportMS(strHtml).GetBuffer());
			httpContext.Response.End();
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000867C File Offset: 0x0000767C
		public string GetUrlResponse(string psUrl)
		{
			WebRequest webRequest = WebRequest.Create(psUrl);
			HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
			bool flag = httpWebRequest == null;
			string result;
			if (flag)
			{
				result = null;
			}
			else
			{
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				string text = string.Empty;
				bool flag2 = httpWebResponse.StatusCode == HttpStatusCode.OK;
				if (flag2)
				{
					using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.UTF8))
					{
						text = streamReader.ReadToEnd();
						streamReader.Close();
					}
				}
				httpWebResponse.Close();
				text = Regex.Replace(text, "[\n\r\t]", "");
				result = text;
			}
			return result;
		}

		// Token: 0x0400002E RID: 46
		public string _sTableName = "default report name";

		// Token: 0x0400002F RID: 47
		public int _nWhickSheet = 1;

		// Token: 0x04000030 RID: 48
		public int _nStartX = 0;

		// Token: 0x04000031 RID: 49
		public int _nStartY = 0;
	}
}
