using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using WPSL.BLL;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000027 RID: 39
	public class wpsl_goods_stock_edit : AdminCommonJC
	{
		// Token: 0x06000120 RID: 288 RVA: 0x000199A0 File Offset: 0x00017BA0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitBind();
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x000199C4 File Offset: 0x00017BC4
		private void InitBind()
		{
			this.rptPurchase.DataSource = new WPSL.BLL.wpsl_purchase().GetList(0, string.Concat(new object[]
			{
				"ColumnId=",
				base.modelAreaUser.ColumnID,
				" AND StatusCode='",
				6,
				"'"
			}), "CreateTime");
			this.rptPurchase.DataBind();
			string text = base.Request.QueryString["Type"];
			if (text != null)
			{
				if (!(text == "0"))
				{
					if (!(text == "1"))
					{
						if (text == "2")
						{
							this.pnlImport.Visible = true;
						}
					}
					else
					{
						this.pnlFoot.Visible = (this.pnlGoods.Visible = true);
					}
				}
				else
				{
					this.pnlFoot.Visible = (this.pnlPurchase.Visible = true);
				}
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00019ACC File Offset: 0x00017CCC
		protected void btnTemplate_Click(object sender, EventArgs e)
		{
			HSSFWorkbook hssfworkbook = new HSSFWorkbook();
			HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet("Sheet1");
			ICellStyle cellStyle = hssfworkbook.CreateCellStyle();
			cellStyle.VerticalAlignment = VerticalAlignment.CENTER;
			cellStyle.Alignment = HorizontalAlignment.CENTER;
			IFont font = hssfworkbook.CreateFont();
			font.IsBold = true;
			cellStyle.SetFont(font);
			ICellStyle cellStyle2 = hssfworkbook.CreateCellStyle();
			cellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
			cellStyle2.Alignment = HorizontalAlignment.CENTER;
			hssfsheet.SetColumnWidth(0, 4500);
			hssfsheet.SetColumnWidth(1, 10000);
			IRow row = hssfsheet.CreateRow(0);
			row.CreateCell(0).SetCellValue("编号");
			row.GetCell(0).CellStyle = cellStyle;
			row.CreateCell(1).SetCellValue("名称");
			row.GetCell(1).CellStyle = cellStyle;
			row.CreateCell(2).SetCellValue("采购数量");
			row.GetCell(2).CellStyle = cellStyle;
			row.CreateCell(3).SetCellValue("采购单价");
			row.GetCell(3).CellStyle = cellStyle;
			DataTable dataTable = GetRecordByPageOrder.GetModel("wpsl_goods_stock LEFT JOIN wpsl_goods ON wpsl_goods.SerialNo=wpsl_goods_stock.SerialNo", "wpsl_goods_stock.SerialNo,wpsl_goods.Name", "wpsl_goods_stock.ColumnId=" + base.modelAreaUser.ColumnID + " ORDER BY wpsl_goods_stock.SerialNo", null).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				IRow row2 = hssfsheet.CreateRow(hssfsheet.PhysicalNumberOfRows);
				row2.CreateCell(0).SetCellValue(dataRow["SerialNo"].ToString());
				row2.GetCell(0).CellStyle = cellStyle2;
				row2.CreateCell(1).SetCellValue(dataRow["Name"].ToString());
			}
			MemoryStream memoryStream = new MemoryStream();
			hssfworkbook.Write(memoryStream);
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode("入库模板" + DateTime.Now.ToString("yyyyMMdd") + ".xls"));
			base.Response.ContentType = "application/vnd.ms-excel";
			base.Response.BinaryWrite(memoryStream.ToArray());
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00019D58 File Offset: 0x00017F58
		protected void btnImport_Click(object sender, EventArgs e)
		{
			if (this.fupGoods.PostedFile.FileName.Length == 0 || this.fupGoods.PostedFile.ContentLength == 0)
			{
				MessageBox.ResponseScript(this, "layer.alert(\"请选择Excel文件导入！\",{icon:5})");
			}
			else if (!this.fupGoods.PostedFile.ContentType.Contains("application/vnd.ms-excel"))
			{
				MessageBox.ResponseScript(this, "layer.alert(\"上传文件格式不正确!请使用正确的模板\",{icon:5})");
			}
			else
			{
				UpLoad.UploadFileInfo uploadFileInfo = new UpLoad().UpLoadFileTemp(this.fupGoods, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
				if (excelData.Rows.Count == 0)
				{
					MessageBox.ResponseScript(this, "layer.alert(\"导入的excel没有数据！\",{icon:5})");
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = new StringBuilder();
					decimal num = 0m;
					List<WPSL.Model.wpsl_entry_detail> list = new List<WPSL.Model.wpsl_entry_detail>();
					DataTable dataTable = this.bll_goods_stock.GetList("ColumnId=" + base.modelAreaUser.ColumnID, "SerialNo").Tables[0];
					dataTable.PrimaryKey = new DataColumn[]
					{
						dataTable.Columns["SerialNo"]
					};
					bool flag = true;
					if (!excelData.Columns.Contains("编号"))
					{
						stringBuilder.Append("<li class=\"error\">未找到“编号”列</li>");
						flag = false;
					}
					if (!excelData.Columns.Contains("采购数量"))
					{
						stringBuilder.Append("<li class=\"error\">未找到“采购数量”列</li>");
						flag = false;
					}
					if (!excelData.Columns.Contains("采购单价"))
					{
						stringBuilder.Append("<li class=\"error\">未找到“采购单价”列</li>");
						flag = false;
					}
					int num2 = 1;
					if (flag)
					{
						foreach (object obj in excelData.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							num2++;
							string text = dataRow["编号"].ToString().Trim();
							if (string.IsNullOrEmpty(text))
							{
								stringBuilder.Append("<li class=\"error\">excel第" + num2 + "行：编号不能为空</li>");
							}
							else if (!dataTable.Rows.Contains(text))
							{
								stringBuilder.Append("<li class=\"error\">excel第" + num2 + "行：编号错误不存在</li>");
							}
							else
							{
								int num3 = 0;
								if (string.IsNullOrEmpty(dataRow["采购数量"].ToString().Trim()))
								{
									stringBuilder.Append("<li class=\"error\">excel第" + num2 + "行：采购数量不能为空</li>");
								}
								else if (!int.TryParse(dataRow["采购数量"].ToString().Trim(), out num3))
								{
									stringBuilder.Append("<li class=\"error\">excel第" + num2 + "行：采购数量格式不正确</li>");
								}
								else
								{
									string text2 = dataRow["采购单价"].ToString().Trim();
									if (string.IsNullOrEmpty(text2))
									{
										stringBuilder.Append("<li class=\"error\">excel第" + num2 + "行：采购单价不能为空</li>");
									}
									else if (!DataValidator.IsDecimal(text2))
									{
										stringBuilder.Append("<li class=\"error\">excel第" + num2 + "行：采购单价格式不正确</li>");
									}
									else if (num3 > 0)
									{
										WPSL.Model.wpsl_entry_detail wpsl_entry_detail = new WPSL.Model.wpsl_entry_detail();
										wpsl_entry_detail.ColumnId = base.modelAreaUser.ColumnID;
										wpsl_entry_detail.ColumnPath = base.modelAreaUser.ColumnPath;
										wpsl_entry_detail.SerialNo = text;
										wpsl_entry_detail.Num = new int?(num3);
										wpsl_entry_detail.Price = new decimal?(decimal.Parse(text2));
										decimal d = num;
										WPSL.Model.wpsl_entry_detail wpsl_entry_detail2 = wpsl_entry_detail;
										int? num4 = wpsl_entry_detail.Num;
										decimal? price = wpsl_entry_detail.Price;
										num = d + (wpsl_entry_detail2.TotalPrice = ((num4 != null & price != null) ? new decimal?(num4.GetValueOrDefault() * price.GetValueOrDefault()) : null)).Value;
										list.Add(wpsl_entry_detail);
										stringBuilder2.Append(string.Concat(new object[]
										{
											"<li>excel第",
											num2,
											"行：编号[",
											dataRow["编号"],
											"],\"采购数量[",
											dataRow["采购数量"],
											"],采购单价[",
											dataRow["采购单价"],
											"] 导入成功！</li>"
										}));
									}
								}
							}
						}
					}
					if (stringBuilder.Length == 0)
					{
						WPSL.Model.wpsl_entry wpsl_entry = new WPSL.Model.wpsl_entry();
						wpsl_entry.EntryTime = new DateTime?(DateTime.Now);
						wpsl_entry.EntryUser = new Guid(base.UserId);
						wpsl_entry.ColumnId = base.modelAreaUser.ColumnID;
						wpsl_entry.ColumnPath = base.modelAreaUser.ColumnPath;
						wpsl_entry.TotalPrice = new decimal?(num);
						wpsl_entry.PurchaseNos = "";
						wpsl_entry.GoodsList = list;
						if (this.bll_entry.Add(wpsl_entry))
						{
							stringBuilder.Append(stringBuilder2.ToString());
							MessageBox.ResponseScript(this, "layer.alert('导入成功！');");
						}
					}
					this.litMsg.Text = stringBuilder.ToString();
				}
			}
		}

		// Token: 0x04000196 RID: 406
		private WPSL.BLL.wpsl_entry bll_entry = new WPSL.BLL.wpsl_entry();

		// Token: 0x04000197 RID: 407
		private WPSL.BLL.wpsl_goods_stock bll_goods_stock = new WPSL.BLL.wpsl_goods_stock();

		// Token: 0x04000198 RID: 408
		protected HtmlForm form1;

		// Token: 0x04000199 RID: 409
		protected Panel pnlPurchase;

		// Token: 0x0400019A RID: 410
		protected Repeater rptPurchase;

		// Token: 0x0400019B RID: 411
		protected Panel pnlGoods;

		// Token: 0x0400019C RID: 412
		protected Panel pnlImport;

		// Token: 0x0400019D RID: 413
		protected Button btnTemplate;

		// Token: 0x0400019E RID: 414
		protected FileUpload fupGoods;

		// Token: 0x0400019F RID: 415
		protected Button btnImport;

		// Token: 0x040001A0 RID: 416
		protected Literal litMsg;

		// Token: 0x040001A1 RID: 417
		protected Panel pnlFoot;
	}
}
