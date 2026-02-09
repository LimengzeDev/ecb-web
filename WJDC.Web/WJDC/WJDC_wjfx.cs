using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Aspose.Words;
using Aspose.Words.Tables;
using FusionCharts.Charts;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using WJDC.BLL;
using WJDC.Common;
using WJDC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace WJDC.Web.WJDC
{
	// Token: 0x0200000F RID: 15
	public class WJDC_wjfx : AdminCommonJC
	{
		// Token: 0x06000070 RID: 112 RVA: 0x0000AD34 File Offset: 0x00008F34
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlSurveys.SelectedValue))
			{
				this.modelSurveys = this.bllSurveys.GetModel(new Guid(this.ddlSurveys.SelectedValue));
				if (this.modelSurveys != null)
				{
					if (!this.modelSurveys.IsAnonymity)
					{
						if (this.modelSurveys.RoelObjects == 7.ToString() && this.modelSurveys.ColumnPath.Split(new char[]
						{
							'|'
						}).Length >= 3)
						{
							if (!string.IsNullOrEmpty(this.ddlClass.SelectedValue))
							{
								this.STRWHERE = " AND WJDC_ResponseOptions.UserID IN(SELECT JC_StudentInfos.ID FROM JC_StudentInfos INNER JOIN WJDC_ResponseUsers ON WJDC_ResponseUsers.SuerveryId=WJDC_ResponseOptions.SuerveryId AND UserId=JC_StudentInfos.ID WHERE ClassID='" + this.ddlClass.SelectedValue + "')";
							}
						}
					}
				}
				else
				{
					this.btnExportAll.Visible = false;
				}
				this.pnlItems.Visible = true;
			}
			if (!base.IsPostBack)
			{
				this.BindSurveys();
				this.BindItem();
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000AE54 File Offset: 0x00009054
		private void BindItem()
		{
			base.CheckIsHistory(false);
			this.lblTitle.Text = this.modelSurveys.Title;
			this.dtOptions = new WJDC.BLL.WJDC_Options().GetList("SuerveryId='" + this.modelSurveys.Id + "' order by SortId").Tables[0];
			this.dtResponseOptions = new WJDC.BLL.WJDC_ResponseOptions().GetList(string.Concat(new object[]
			{
				"SuerveryId='",
				this.modelSurveys.Id,
				"'",
				string.IsNullOrEmpty(this.ddlClass.SelectedValue) ? string.Empty : string.Concat(new object[]
				{
					"AND UserID IN(SELECT ID FROM dbo.JC_StudentInfos WHERE JC_StudentInfos.ID IN(SELECT UserId FROM WJDC_RangeUsers WHERE SuerveryId='",
					this.modelSurveys.Id,
					"')AND ClassID='",
					this.ddlClass.SelectedValue,
					"')"
				})
			})).Tables[0];
			this.rptList.DataSource = this.bllItems.GetList("SuerveryId='" + this.modelSurveys.Id + "'order by SortId");
			this.rptList.DataBind();
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000AFAC File Offset: 0x000091AC
		private void BindSurveys()
		{
			DataTable dataTable = new WJDC.BLL.WJDC_Surveys().GetList(string.Concat(new object[]
			{
				"ColumnId=",
				base.modelAreaUser.ColumnID,
				" and TermId='",
				base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID,
				"'"
			})).Tables[0];
			if (dataTable.Rows.Count == 0)
			{
				this.lblMsg.Text = "没有可选的调查问卷";
			}
			else
			{
				this.ddlSurveys.Items.Clear();
				this.ddlSurveys.DataSource = dataTable;
				this.ddlSurveys.DataTextField = "Title";
				this.ddlSurveys.DataValueField = "id";
				this.ddlSurveys.DataBind();
				this.modelSurveys = this.bllSurveys.GetModel(new Guid(this.ddlSurveys.SelectedValue));
			}
			this.BindClass();
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000B0D0 File Offset: 0x000092D0
		private void BindClass()
		{
			if (this.modelSurveys != null)
			{
				this.ddlClass.Items.Clear();
				this.ddlClass.Visible = false;
				if (!this.modelSurveys.IsAnonymity && this.modelSurveys.RoelObjects == 7.ToString() && this.modelSurveys.ColumnPath.Split(new char[]
				{
					'|'
				}).Length >= 3)
				{
					this.ddlClass.DataSource = new YunEdu.BLL.JC_ClassInfos().GetList("ID IN(SELECT ClassID FROM dbo.JC_StudentInfos WHERE JC_StudentInfos.ID IN(SELECT UserId FROM WJDC_ResponseUsers WHERE PostTime is not null and SuerveryId='" + this.ddlSurveys.SelectedValue + "'))", "classname,id", "orderId");
					this.ddlClass.DataTextField = "classname";
					this.ddlClass.DataValueField = "id";
					this.ddlClass.DataBind();
					this.ddlClass.Visible = true;
					if (this.ddlClass.Items.Count == 0)
					{
						this.ddlClass.Items.Insert(0, new ListItem("暂无班级", ""));
					}
					else
					{
						this.ddlClass.Items.Insert(0, new ListItem("==班级==", ""));
					}
				}
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000B23C File Offset: 0x0000943C
		protected void ddlSurveys_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindClass();
			this.BindItem();
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000B250 File Offset: 0x00009450
		protected void rptList_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
			{
				DataRowView dataRowView = e.Item.DataItem as DataRowView;
				Literal literal = e.Item.FindControl("liTable") as Literal;
				Literal literal2 = e.Item.FindControl("liCharts") as Literal;
				StringBuilder stringBuilder = new StringBuilder();
				if ((int)dataRowView["ItemType"] == 1)
				{
					stringBuilder.Append("<div align=\"left\">【<a id=\"aDaxx\" href=\"javascript:void(0);\" onclick=\"checkda('" + dataRowView["id"] + "')\" class=\"link-U00a6e6\">查看本题答案详细信息</a>】</div>");
				}
				else
				{
					LinkButton linkButton = (LinkButton)e.Item.FindControl("lbtnExport");
					if (linkButton != null && !this.modelSurveys.IsAnonymity)
					{
						linkButton.Visible = true;
						linkButton.CommandArgument = dataRowView["id"].ToString();
					}
					stringBuilder.Append("<div>");
					StringBuilder stringBuilder2 = new StringBuilder();
					stringBuilder.Append(string.Concat(new object[]
					{
						"<table class=\"itemTable\" border=\"1\" id=\"",
						e.Item.ItemIndex,
						"_",
						e.Item.ItemIndex,
						"_table\""
					}));
					stringBuilder.Append("<tr><th>选项</th><th>小计</th><th>比例</th></tr>");
					int num = 0;
					int recordCount = this.bllResponseOptions.GetRecordCount(string.Concat(new object[]
					{
						"ItemId='",
						dataRowView["Id"],
						"'",
						this.STRWHERE
					}));
					foreach (DataRow dataRow in this.dtOptions.Select("ItemId='" + dataRowView["id"] + "'"))
					{
						num++;
						if (!string.IsNullOrEmpty(this.STRWHERE))
						{
							dataRow["selectedNum"] = this.bllResponseOptions.GetRecordCount(string.Concat(new object[]
							{
								"OptionId='",
								dataRow["id"],
								"'",
								this.STRWHERE
							}));
						}
						double num2 = double.Parse(dataRow["selectedNum"].ToString()) / double.Parse(recordCount.ToString()) * 100.0;
						if (double.IsNaN(num2))
						{
							num2 = 0.0;
						}
						else
						{
							num2 = Math.Round(num2, 2);
						}
						stringBuilder.Append(string.Concat(new object[]
						{
							"<tr align=\"center\"><td align=\"left\">",
							dataRow["OptionTitle"],
							"</td><td>",
							dataRow["selectedNum"],
							"</td><td>",
							num2,
							"%</td></tr>"
						}));
						stringBuilder2.Append(string.Concat(new object[]
						{
							"{\"label\":\"",
							(!string.IsNullOrEmpty(dataRow["OptionTitle"].ToString())) ? dataRow["OptionTitle"].ToString() : ("选项1" + num),
							"\",\"value\":\"",
							dataRow["selectedNum"],
							"\"},"
						}));
					}
					stringBuilder.Append("<tr><th align=\"left\">本题有效填写人次</th><th>" + this.bllResponseOptions.GetResponseUsersCount((Guid)dataRowView["id"], this.STRWHERE) + "</th><th></th></tr>");
					stringBuilder.Append("</table>");
					literal2.Text = "<script>$(\"#" + e.Item.ItemIndex + "_divResult\").show()</script>";
					if (stringBuilder2.Length > 0)
					{
						stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
					}
					Literal literal3 = literal2;
					string text = literal3.Text;
					literal3.Text = string.Concat(new string[]
					{
						text,
						new Chart().Render("Pie2D", string.Concat(new object[]
						{
							e.Item.ItemIndex,
							"_",
							e.Item.ItemIndex,
							"_pie"
						}), "395", "350", Chart.DataFormat.json.ToString(), "{\"chart\":{\"ExportEnabled\":\"1\",\"theme\":\"fint\"},\"data\":[" + stringBuilder2.ToString() + "]}"),
						new Chart().Render("column2d", string.Concat(new object[]
						{
							e.Item.ItemIndex,
							"_",
							e.Item.ItemIndex,
							"_column"
						}), "395", "350", Chart.DataFormat.json.ToString(), "{\"chart\":{\"ExportEnabled\":\"1\",\"theme\":\"fint\"},\"data\":[" + stringBuilder2.ToString() + "]}"),
						new Chart().Render("line", string.Concat(new object[]
						{
							e.Item.ItemIndex,
							"_",
							e.Item.ItemIndex,
							"_line"
						}), "395", "350", Chart.DataFormat.json.ToString(), "{\"chart\":{\"ExportEnabled\":\"1\",\"theme\":\"fint\"},\"data\":[" + stringBuilder2.ToString() + "]}"),
						new Chart().Render("bar2d", string.Concat(new object[]
						{
							e.Item.ItemIndex,
							"_",
							e.Item.ItemIndex,
							"_bar"
						}), "395", "350", Chart.DataFormat.json.ToString(), "{\"chart\":{\"ExportEnabled\":\"1\",\"theme\":\"fint\"},\"data\":[" + stringBuilder2.ToString() + "]}")
					});
					stringBuilder.Append("</div>");
				}
				literal.Text = stringBuilder.ToString();
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000B915 File Offset: 0x00009B15
		public override void VerifyRenderingInServerForm(Control control)
		{
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000B918 File Offset: 0x00009B18
		protected void btnStatistical_Click(object sender, EventArgs e)
		{
			MessageBox.ResponseScript(this, string.Concat(new string[]
			{
				"top.topManager.openPage({ id: 'eduRecord_Shows',href: '/WJDC/WJDC_wjfx_detail.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&CtlId=btnStatistical&MenuId=",
				base.Request.QueryString["MenuId"],
				"&SuerveryId=",
				this.ddlSurveys.SelectedValue,
				"',title: '查看详情'});"
			}));
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000B9A0 File Offset: 0x00009BA0
		protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlClass.SelectedValue))
			{
				this.STRWHERE = " AND WJDC_ResponseOptions.UserID in(SELECT ID FROM dbo.JC_StudentInfos WHERE JC_StudentInfos.ID IN(SELECT UserId FROM WJDC_ResponseUsers WHERE WJDC_ResponseUsers.SuerveryId=WJDC_ResponseOptions.SuerveryId)AND ClassID='" + this.ddlClass.SelectedValue + "')";
			}
			this.BindItem();
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000B9EC File Offset: 0x00009BEC
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			if (this.btnStatistical.Visible && base.modelAreaUser.ColumnDepth <= 3)
			{
				this.btnStatistical.Visible = false;
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000BA34 File Offset: 0x00009C34
		protected void lbtnExport_Command(object sender, CommandEventArgs e)
		{
			string str = "";
			if (!string.IsNullOrEmpty(this.ddlClass.SelectedValue))
			{
				str = " AND UserId IN(SELECT ID FROM JC_StudentInfos WHERE ClassID='" + this.ddlClass.SelectedValue + "')";
			}
			DataTable dataTable = new WJDC.BLL.WJDC_ResponseOptions().GetList("ItemId='" + e.CommandArgument.ToString() + "'" + str).Tables[0];
			HSSFWorkbook hssfworkbook = new HSSFWorkbook();
			ISheet sheet = hssfworkbook.CreateSheet("Sheet1");
			IRow row = sheet.CreateRow(0);
			row.CreateCell(1).SetCellValue("姓名");
			row.CreateCell(2).SetCellValue("选项");
			ICellStyle cellStyle = hssfworkbook.CreateCellStyle();
			IFont font = hssfworkbook.CreateFont();
			font.IsBold = true;
			cellStyle.SetFont(font);
			row.GetCell(1).CellStyle = cellStyle;
			row.GetCell(2).CellStyle = cellStyle;
			sheet.SetColumnWidth(0, 3000);
			DataTable dataTable2 = dataTable.DefaultView.ToTable(true, new string[]
			{
				"UserId"
			});
			foreach (object obj in dataTable2.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				IRow row2 = sheet.CreateRow(sheet.PhysicalNumberOfRows);
				YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(dataRow["UserId"].ToString()));
				if (model != null)
				{
					YunEdu.Model.JC_ClassInfos model2 = new YunEdu.BLL.JC_ClassInfos().GetModel(model.ClassID);
					if (model2 != null)
					{
						row2.CreateCell(0).SetCellValue(model2.ClassName);
					}
					row2.CreateCell(1).SetCellValue(model.StudentName);
				}
				else
				{
					YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(dataRow["UserId"].ToString()));
					if (modelByUserId != null)
					{
						row2.CreateCell(0).SetCellValue("教师");
						row2.CreateCell(1).SetCellValue(modelByUserId.TName);
					}
					else
					{
						YunEdu.Model.aspnet_Membership model3 = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(dataRow["UserId"].ToString()));
						if (model3 != null)
						{
							row2.CreateCell(1).SetCellValue(model3.CName);
						}
					}
				}
				string text = "";
				dataTable.DefaultView.RowFilter = "UserId='" + dataRow["UserId"] + "'";
				DataTable dataTable3 = dataTable.DefaultView.ToTable();
				for (int i = 0; i < dataTable3.Rows.Count; i++)
				{
					WJDC.Model.WJDC_Options model4 = new WJDC.BLL.WJDC_Options().GetModel(new Guid(dataTable3.Rows[i]["OptionId"].ToString()));
					if (model4 != null)
					{
						text = text + "“" + model4.OptionTitle + "”,";
					}
				}
				if (text.Length > 0)
				{
					text = text.Remove(text.Length - 1);
				}
				row2.CreateCell(2).SetCellValue(text);
			}
			MemoryStream memoryStream = new MemoryStream();
			hssfworkbook.Write(memoryStream);
			string s = this.modelSurveys.Title + "第" + e.CommandName + "题用户答案.xls";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(s));
			base.Response.BinaryWrite(memoryStream.ToArray());
			base.Response.End();
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000BE60 File Offset: 0x0000A060
		protected void btnExportAll_Click(object sender, EventArgs e)
		{
			Document document = new Document();
			DocumentBuilder documentBuilder = new DocumentBuilder(document);
			documentBuilder.InsertHtml("<h2 style=\"text-align:center;\">" + this.modelSurveys.Title + "</h2>");
			DataTable dataTable = new WJDC.BLL.WJDC_Items().GetList("SuerveryId='" + this.modelSurveys.Id + "'order by SortId").Tables[0];
			this.dtOptions = new WJDC.BLL.WJDC_Options().GetList("SuerveryId='" + this.modelSurveys.Id + "' order by SortId").Tables[0];
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				if (dataTable.Rows[i]["ItemType"].ToString() != 1.ToString())
				{
					documentBuilder.ParagraphFormat.Alignment = ParagraphAlignment.Left;
					documentBuilder.Font.Size = 11.0;
					documentBuilder.Font.Bold = true;
					documentBuilder.Write("第" + (i + 1) + "题：");
					documentBuilder.Font.Bold = false;
					documentBuilder.Write(dataTable.Rows[i]["ItemTitle"].ToString());
					documentBuilder.Font.Color = Color.FromArgb(26367);
					if ((bool)dataTable.Rows[i]["IsRequired"])
					{
						documentBuilder.Write("[" + this.bllItems.GetItemTypeName(int.Parse(dataTable.Rows[i]["ItemType"].ToString())) + "]");
						documentBuilder.Font.Color = Color.Red;
						documentBuilder.Writeln("*");
					}
					else
					{
						documentBuilder.Writeln("[" + this.bllItems.GetItemTypeName(int.Parse(dataTable.Rows[i]["ItemType"].ToString())) + "]");
					}
					documentBuilder.Writeln();
					documentBuilder.StartTable();
					documentBuilder.Font.Bold = true;
					documentBuilder.Font.Size = 10.0;
					documentBuilder.Font.Color = Color.Black;
					documentBuilder.CellFormat.Shading.BackgroundPatternColor = Color.FromArgb(15726591);
					documentBuilder.CellFormat.Borders.Color = Color.FromArgb(146, 164, 190);
					documentBuilder.CellFormat.Borders.LineStyle = LineStyle.Single;
					documentBuilder.CellFormat.VerticalAlignment = CellVerticalAlignment.Center;
					documentBuilder.ParagraphFormat.Alignment = ParagraphAlignment.Center;
					documentBuilder.InsertCell();
					documentBuilder.Write("选项");
					documentBuilder.InsertCell();
					documentBuilder.Write("小计");
					documentBuilder.InsertCell();
					documentBuilder.Write("比例");
					documentBuilder.EndRow();
					int recordCount = this.bllResponseOptions.GetRecordCount(string.Concat(new object[]
					{
						"ItemId='",
						dataTable.Rows[i]["Id"],
						"'",
						this.STRWHERE
					}));
					foreach (DataRow dataRow in this.dtOptions.Select("ItemId='" + dataTable.Rows[i]["id"] + "'"))
					{
						if (!string.IsNullOrEmpty(this.STRWHERE))
						{
							dataRow["selectedNum"] = this.bllResponseOptions.GetRecordCount(string.Concat(new object[]
							{
								"OptionId='",
								dataRow["Id"],
								"'",
								this.STRWHERE
							}));
						}
						double num = double.Parse(dataRow["selectedNum"].ToString()) / double.Parse(recordCount.ToString()) * 100.0;
						if (double.IsNaN(num))
						{
							num = 0.0;
						}
						else
						{
							num = Math.Round(num, 2);
						}
						documentBuilder.Font.Bold = false;
						documentBuilder.ParagraphFormat.Alignment = ParagraphAlignment.Left;
						documentBuilder.CellFormat.Shading.BackgroundPatternColor = Color.White;
						documentBuilder.InsertCell();
						documentBuilder.Write(dataRow["OptionTitle"].ToString());
						documentBuilder.InsertCell();
						documentBuilder.ParagraphFormat.Alignment = ParagraphAlignment.Center;
						documentBuilder.Write(dataRow["selectedNum"].ToString());
						documentBuilder.InsertCell();
						documentBuilder.Write(num + "%");
						documentBuilder.EndRow();
					}
					documentBuilder.Font.Bold = true;
					documentBuilder.ParagraphFormat.Alignment = ParagraphAlignment.Left;
					documentBuilder.CellFormat.Shading.BackgroundPatternColor = Color.FromArgb(15726591);
					documentBuilder.InsertCell();
					documentBuilder.Write("本题有效填写人次");
					documentBuilder.InsertCell();
					documentBuilder.ParagraphFormat.Alignment = ParagraphAlignment.Center;
					documentBuilder.Write(this.bllResponseOptions.GetResponseUsersCount(new Guid(dataTable.Rows[i]["Id"].ToString()), this.STRWHERE).ToString());
					documentBuilder.InsertCell();
					documentBuilder.EndRow();
					documentBuilder.EndTable();
					documentBuilder.Writeln();
					documentBuilder.Writeln();
				}
			}
			using (MemoryStream memoryStream = new MemoryStream())
			{
				document.Save(memoryStream, SaveFormat.Doc);
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(this.ddlSurveys.SelectedItem.Text + ".doc", Encoding.UTF8));
				base.Response.BinaryWrite(memoryStream.GetBuffer());
				base.Response.Flush();
				base.Response.End();
			}
		}

		// Token: 0x040000AB RID: 171
		private WJDC.Model.WJDC_Surveys modelSurveys = new WJDC.Model.WJDC_Surveys();

		// Token: 0x040000AC RID: 172
		private WJDC.BLL.WJDC_Surveys bllSurveys = new WJDC.BLL.WJDC_Surveys();

		// Token: 0x040000AD RID: 173
		private WJDC.BLL.WJDC_ResponseUsers bllResponseUsers = new WJDC.BLL.WJDC_ResponseUsers();

		// Token: 0x040000AE RID: 174
		private WJDC.BLL.WJDC_ResponseOptions bllResponseOptions = new WJDC.BLL.WJDC_ResponseOptions();

		// Token: 0x040000AF RID: 175
		private WJDC.BLL.WJDC_Items bllItems = new WJDC.BLL.WJDC_Items();

		// Token: 0x040000B0 RID: 176
		private DataTable dtOptions = new DataTable();

		// Token: 0x040000B1 RID: 177
		private DataTable dtResponseOptions = new DataTable();

		// Token: 0x040000B2 RID: 178
		private string STRWHERE = string.Empty;

		// Token: 0x040000B3 RID: 179
		protected HtmlForm form1;

		// Token: 0x040000B4 RID: 180
		protected Panel pnlSearch;

		// Token: 0x040000B5 RID: 181
		protected Label lblMsg;

		// Token: 0x040000B6 RID: 182
		protected DropDownList ddlSurveys;

		// Token: 0x040000B7 RID: 183
		protected DropDownList ddlClass;

		// Token: 0x040000B8 RID: 184
		protected Button btnStatistical;

		// Token: 0x040000B9 RID: 185
		protected Button btnExportAll;

		// Token: 0x040000BA RID: 186
		protected Panel pnlItems;

		// Token: 0x040000BB RID: 187
		protected Label lblTitle;

		// Token: 0x040000BC RID: 188
		protected Repeater rptList;
	}
}
