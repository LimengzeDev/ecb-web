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

namespace XueYun.Common
{
	// Token: 0x02000027 RID: 39
	public class ExcelHelper
	{
		// Token: 0x060000CB RID: 203 RVA: 0x00007788 File Offset: 0x00005988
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

		// Token: 0x060000CC RID: 204 RVA: 0x000077D8 File Offset: 0x000059D8
		private List<ExcelCellInfo> ConvertToCells(int pnStartX, int pnStartY, HtmlNodeCollection phnTables, ref Hashtable htDataType)
		{
			List<ExcelCellInfo> list = new List<ExcelCellInfo>();
			int num = 0;
			foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)phnTables))
			{
				HtmlNodeCollection htmlNodeCollection = new HtmlNodeCollection(null);
				HtmlNode htmlNode2 = htmlNode.SelectSingleNode("thead");
				HtmlNode htmlNode3 = htmlNode.SelectSingleNode("tbody");
				if (htmlNode2 != null)
				{
					foreach (HtmlNode node in ((IEnumerable<HtmlNode>)htmlNode2.SelectNodes("tr")))
					{
						htmlNodeCollection.Append(node);
					}
				}
				if (htmlNode3 != null)
				{
					foreach (HtmlNode node in ((IEnumerable<HtmlNode>)htmlNode3.SelectNodes("tr")))
					{
						htmlNodeCollection.Append(node);
					}
				}
				if (htmlNode.SelectNodes("tr") != null)
				{
					foreach (HtmlNode node in ((IEnumerable<HtmlNode>)htmlNode.SelectNodes("tr")))
					{
						htmlNodeCollection.Append(node);
					}
				}
				for (int i = 0; i < htmlNodeCollection.Count; i++)
				{
					HtmlNodeCollection htmlNodeCollection2 = htmlNodeCollection[i].SelectNodes("td");
					if (htmlNodeCollection2 != null)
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
					if (htmlNodeCollection3 != null)
					{
						for (int j = 0; j < htmlNodeCollection3.Count; j++)
						{
							list.Add(new ExcelCellInfo
							{
								_nStartY = pnStartY + num,
								_nStartX = pnStartX + this.HorizontalDeduction(htmlNodeCollection3[j]),
								_nColSpan = htmlNodeCollection3[j].GetAttributeValue("colspan", 1),
								_nRowSpan = htmlNodeCollection3[j].GetAttributeValue("rowspan", 1),
								_sContent = htmlNodeCollection3[j].InnerText.Trim().Replace("&nbsp;", ""),
								_sAlignment = htmlNodeCollection3[j].GetAttributeValue("align", ""),
								_sColType = htmlNodeCollection3[j].GetAttributeValue("TDataType", ""),
								_sRowHeight = int.Parse(htmlNodeCollection[i].GetAttributeValue("TRowHeight", "21")),
								_sCellFontSize = int.Parse(htmlNodeCollection3[j].GetAttributeValue("TFontSize", "10")),
								_sCellFontWeight = bool.Parse(htmlNodeCollection3[j].GetAttributeValue("TFontWeight", "false"))
							});
						}
					}
					num++;
				}
				this.VerticalDeduction(list);
			}
			for (int k = 0; k < list.Count; k++)
			{
				ExcelCellInfo excelCellInfo = list[k];
				if (excelCellInfo._nColSpan == 1)
				{
					string sColType = excelCellInfo._sColType;
					int num2 = Encoding.GetEncoding(936).GetBytes(excelCellInfo._sContent).Length;
					ExcelCellStyle excelCellStyle;
					if (htDataType[excelCellInfo._nStartX] != null)
					{
						excelCellStyle = (ExcelCellStyle)htDataType[excelCellInfo._nStartX];
						if (!string.IsNullOrEmpty(sColType) && string.IsNullOrEmpty(excelCellStyle._sColType))
						{
							excelCellStyle._sColType = sColType;
						}
						if (num2 > excelCellStyle._nColWidth)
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

		// Token: 0x060000CD RID: 205 RVA: 0x00007E38 File Offset: 0x00006038
		private int HorizontalDeduction(HtmlNode phnTd)
		{
			HtmlNode previousSibling = phnTd.PreviousSibling;
			while (previousSibling != null && previousSibling.Name != phnTd.Name)
			{
				previousSibling = previousSibling.PreviousSibling;
			}
			int result;
			if (previousSibling != null)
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

		// Token: 0x060000CE RID: 206 RVA: 0x00007E9C File Offset: 0x0000609C
		private void VerticalDeduction(List<ExcelCellInfo> plstCells)
		{
			for (int i = 0; i < plstCells.Count; i++)
			{
				ExcelCellInfo excelCellInfo = plstCells[i];
				bool flag;
				do
				{
					int num = -1;
					for (int j = i - 1; j >= 0; j--)
					{
						if (plstCells[j]._nStartX == excelCellInfo._nStartX)
						{
							num = j;
							break;
						}
					}
					if (num >= 0)
					{
						if (plstCells[num]._nRowSpan > excelCellInfo._nStartY - plstCells[num]._nStartY)
						{
							excelCellInfo._nStartX += plstCells[num]._nColSpan;
							flag = true;
							for (int k = i + 1; k < plstCells.Count; k++)
							{
								if (plstCells[k]._nStartY == excelCellInfo._nStartY)
								{
									plstCells[k]._nStartX += plstCells[num]._nColSpan;
								}
							}
						}
						else
						{
							flag = false;
						}
					}
					else
					{
						flag = false;
					}
				}
				while (flag);
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00007FE4 File Offset: 0x000061E4
		private ICellStyle GetCellStyle(HSSFWorkbook workbook, string strCellType, string strAlignType, int CellFontSize, bool CellFontWeight, ref Hashtable htCellStyle)
		{
			string text = "1|";
			text = text + ((strCellType == "") ? "1" : "0") + "|";
			text = text + ((strAlignType == "center") ? "1" : ((strAlignType == "right") ? "2" : "0")) + "|";
			text = text + CellFontSize.ToString() + "|";
			text += (CellFontWeight ? "1" : "0|");
			ICellStyle cellStyle;
			if (htCellStyle[text] == null)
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
				if (strCellType == "")
				{
					IDataFormat dataFormat = workbook.CreateDataFormat();
					cellStyle.DataFormat = dataFormat.GetFormat("@");
				}
				if (strAlignType == "center")
				{
					cellStyle.Alignment = HorizontalAlignment.CENTER;
				}
				else if (strAlignType == "right")
				{
					cellStyle.Alignment = HorizontalAlignment.RIGHT;
				}
				short num = workbook.NumCellStyles;
				htCellStyle[text] = num - 1;
			}
			else
			{
				short num = (short)htCellStyle[text];
				cellStyle = workbook.GetCellStyleAt(num);
			}
			return cellStyle;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000819C File Offset: 0x0000639C
		private Hashtable SetCellIndex(Hashtable htCellStyle)
		{
			ArrayList arrayList = new ArrayList(htCellStyle.Keys);
			arrayList.Sort();
			int num = 0;
			foreach (object obj in arrayList)
			{
				int num2 = (int)obj;
				if (htCellStyle[num2] != null)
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

		// Token: 0x060000D1 RID: 209 RVA: 0x0000826C File Offset: 0x0000646C
		private MemoryStream ExportMS(string strHtml)
		{
			HtmlNodeCollection htmlNodeColl = this.GetHtmlNodeColl(strHtml);
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			List<ExcelCellInfo> list = this.ConvertToCells(this._nStartX, this._nStartY, htmlNodeColl, ref hashtable);
			if (list != null && list.Count > 0)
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
							if (row == null)
							{
								row = sheet.CreateRow(num2);
							}
							row.HeightInPoints = (float)((short)excelCellInfo._sRowHeight);
							ICell cell = row.CreateCell(num3);
							if (k == 0 && j == 0)
							{
								string sContent = excelCellInfo._sContent;
								if (hashtable[excelCellInfo._nStartX] != null)
								{
									ExcelCellStyle excelCellStyle = (ExcelCellStyle)hashtable[excelCellInfo._nStartX];
									text = excelCellStyle._sColType;
								}
								string text2 = text;
								if (text2 == null)
								{
									goto IL_1F8;
								}
								if (!(text2 == "Int"))
								{
									if (!(text2 == "Float"))
									{
										goto IL_1F8;
									}
									double cellValue = 0.0;
									if (double.TryParse(sContent, out cellValue))
									{
										cell.SetCellValue(cellValue);
									}
									else
									{
										cell.SetCellValue(sContent);
									}
								}
								else
								{
									int num4 = 0;
									if (int.TryParse(sContent, out num4))
									{
										cell.SetCellValue((double)num4);
									}
									else
									{
										cell.SetCellValue(sContent);
									}
								}
								goto IL_21B;
								IL_1F8:
								text = "";
								cell.SetCellValue(sContent);
							}
							else
							{
								cell.SetCellValue("");
							}
							IL_21B:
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
					ExcelCellStyle excelCellStyle = (ExcelCellStyle)obj;
					sheet.SetColumnWidth(excelCellStyle._nColIndex, (excelCellStyle._nColWidth + 6) * 256);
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

		// Token: 0x060000D2 RID: 210 RVA: 0x00008634 File Offset: 0x00006834
		public void ExportByWeb(string strHtml, string strFileName)
		{
			if (strFileName.IndexOf(".xls") == -1)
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

		// Token: 0x060000D3 RID: 211 RVA: 0x000086E4 File Offset: 0x000068E4
		public string GetUrlResponse(string psUrl)
		{
			WebRequest webRequest = WebRequest.Create(psUrl);
			HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
			string result;
			if (null == httpWebRequest)
			{
				result = null;
			}
			else
			{
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				string text = string.Empty;
				if (httpWebResponse.StatusCode == HttpStatusCode.OK)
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

		// Token: 0x040000A0 RID: 160
		public string _sTableName = "default report name";

		// Token: 0x040000A1 RID: 161
		public int _nWhickSheet = 1;

		// Token: 0x040000A2 RID: 162
		public int _nStartX = 0;

		// Token: 0x040000A3 RID: 163
		public int _nStartY = 0;
	}
}
