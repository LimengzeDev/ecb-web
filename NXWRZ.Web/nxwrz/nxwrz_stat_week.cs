using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NXWRZ.BLL;
using NXWRZ.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x0200001F RID: 31
	public class nxwrz_stat_week : AdminCommonJC
	{
		// Token: 0x060000BE RID: 190 RVA: 0x00012188 File Offset: 0x00010388
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			this._techerClass = this.bll_subject.GetTeachClassIds(base.modelAreaUser.ColumnID, base.UserName, "").Split(new char[]
			{
				','
			}).ToList<string>();
			if (!base.IsPostBack)
			{
				this.BindGrade();
				this.ddlDutys.Items.Add(new ListItem("==请选择==", ""));
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00012207 File Offset: 0x00010407
		protected override void OnLoadComplete(EventArgs e)
		{
			base.OnLoadComplete(e);
			base.InitControlAuthority(this);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00012218 File Offset: 0x00010418
		private void BindGrade()
		{
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			DataSet gradeBySchoolId = jc_GradeInfos.GetGradeBySchoolId(base.modelAreaUser.ColumnID.ToString());
			this.ddlGrade.Items.Add(new ListItem("==请选择==", ""));
			if (gradeBySchoolId != null && gradeBySchoolId.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in gradeBySchoolId.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.ddlGrade.Items.Add(new ListItem(dataRow["GradeName"].ToString(), dataRow["GradeCode"].ToString() + "|" + dataRow["Id"].ToString()));
				}
				DataSet gradeByTeacher = this.bll_subject.GetGradeByTeacher(base.modelAreaUser.ColumnID, base.UserName);
				if (gradeByTeacher != null && gradeByTeacher.Tables[0].Rows.Count > 0)
				{
					DataRow dataRow2 = gradeByTeacher.Tables[0].Rows[0];
					this.ddlGrade.SelectedValue = dataRow2["GradeCode"].ToString() + "|" + dataRow2["Id"].ToString();
					this.BindDutys(new Guid(dataRow2["Id"].ToString()));
					this.BindData();
				}
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000123DC File Offset: 0x000105DC
		private void BindDutys(Guid gradeId)
		{
			this.ddlDutys.Items.Clear();
			this.ddlDutys.Items.Add(new ListItem("==请选择==", ""));
			DateTime now = DateTime.Now;
			if (gradeId != Guid.Empty)
			{
				DataSet list = this.bll_dutys.GetList(base.modelAreaUser.ColumnID, base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID, gradeId);
				if (list != null && list.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						ListItem listItem = new ListItem();
						DateTime t = DateTime.Parse(dataRow["StartTime"].ToString());
						DateTime t2 = DateTime.Parse(dataRow["EndTime"].ToString());
						listItem.Text = string.Concat(new string[]
						{
							"第",
							dataRow["WeekNum"].ToString(),
							"周[",
							t.ToString("yyyy-MM-dd"),
							"-",
							t2.ToString("yyyy-MM-dd"),
							"]"
						});
						listItem.Value = dataRow["Id"].ToString();
						listItem.Selected = (now >= t && now < t2);
						this.ddlDutys.Items.Add(listItem);
					}
				}
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000125D4 File Offset: 0x000107D4
		private void BindData()
		{
			DataSet dataSet = null;
			if (!string.IsNullOrEmpty(this.ddlGrade.SelectedValue) && !string.IsNullOrEmpty(this.ddlDutys.SelectedValue))
			{
				dataSet = this.bll_nxwrz_records.GetStatWeek(base.modelAreaUser.ColumnID, this.ddlGrade.SelectedValue.Split(new char[]
				{
					'|'
				})[0], new Guid(this.ddlDutys.SelectedValue), "");
			}
			if (dataSet != null)
			{
				this.gvStats.DataSource = dataSet;
				this.gvStats.DataBind();
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0001266C File Offset: 0x0001086C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00012674 File Offset: 0x00010874
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlGrade.SelectedValue))
			{
				Guid gradeId = new Guid(this.ddlGrade.SelectedValue.Split(new char[]
				{
					'|'
				})[1]);
				this.BindDutys(gradeId);
			}
			this.BindData();
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000126C6 File Offset: 0x000108C6
		protected void ddlDutys_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000126D0 File Offset: 0x000108D0
		protected void btnPushWx_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.ddlGrade.SelectedValue) || string.IsNullOrEmpty(this.ddlDutys.SelectedValue))
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择要推送的年级和值周！');");
				return;
			}
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			NXWRZ.BLL.nxwrz_push_users nxwrz_push_users = new NXWRZ.BLL.nxwrz_push_users();
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			YunEdu.Model.JC_GradeInfos model = jc_GradeInfos.GetModel(new Guid(this.ddlGrade.SelectedValue.Split(new char[]
			{
				'|'
			})[1]));
			NXWRZ.Model.nxwrz_dutys model2 = this.bll_dutys.GetModel(new Guid(this.ddlDutys.SelectedValue));
			DataSet pushUsers = nxwrz_push_users.GetPushUsers(base.modelAreaUser.ColumnID, "0", "2");
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				string url = string.Concat(new string[]
				{
					HttpContext.Current.Request.Url.Authority,
					"/m/nxwrz/m_nxwrz_stat_week.html?gradecode=",
					model.GradeCode,
					"&dutyId=",
					model2.Id.ToString()
				});
				int num = 0;
				int num2 = pushUsers.Tables[0].Rows.Count;
				foreach (object obj in pushUsers.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string roleLevel = new YunEdu.BLL.aspnet_Roles().GetRoleLevel(AdminCommonJC.ApplicationId, new Guid(dataRow["UserId"].ToString()));
					string text = dataRow["UserName"].ToString();
					DataSet gradeByTeacher = this.bll_subject.GetGradeByTeacher(base.modelAreaUser.ColumnID, text);
					if ((gradeByTeacher != null && gradeByTeacher.Tables[0].Rows.Count > 0 && gradeByTeacher.Tables[0].Select("ID='" + model.ID + "'").Count<DataRow>() > 0) || roleLevel.Contains(4.ToString()))
					{
						num++;
						stringBuilder.Append(text);
						stringBuilder.Append("|");
					}
					else
					{
						num2--;
					}
					if (num != 0 && (num % 100 == 0 || num == num2))
					{
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						qyArticlesNews.title = model.GradeName + "校务日志周统计报表";
						qyArticlesNews.description = string.Concat(new string[]
						{
							"第",
							model2.WeekNum.ToString(),
							"周[",
							model2.StartTime.Value.ToString("yyyy-MM-dd"),
							"至",
							model2.EndTime.Value.ToString("yyyy-MM-dd"),
							"] 点击查看详情"
						});
						qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/classlog.jpg";
						qyArticlesNews.url = url;
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
						qyNewsMessage.touser = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						qySendMessageApi.SendMessage(qyNewsMessage);
						stringBuilder.Clear();
					}
				}
				if (num > 0)
				{
					MessageBox.ResponseScript(this, "layer.msg('推送成功！');");
				}
				else
				{
					MessageBox.ResponseScript(this, "layer.msg('未找到需要推送的用户，请确认是否有相关配置！');");
				}
			}
			catch (Exception)
			{
				MessageBox.ResponseScript(this, "layer.msg('推送失败！');");
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00012B04 File Offset: 0x00010D04
		protected void gvStats_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.Cells.Count > 1)
			{
				e.Row.Cells[1].Visible = false;
			}
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				if (this._techerClass.Contains("'" + dataRowView["Id"].ToString() + "'"))
				{
					e.Row.Attributes["class"] = "t-c";
				}
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00012BA0 File Offset: 0x00010DA0
		protected void btnXE_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.ddlDutys.SelectedValue))
			{
				MessageBox.Show(this, "请选择值周！");
				return;
			}
			NXWRZ.Model.nxwrz_dutys model = new NXWRZ.BLL.nxwrz_dutys().GetModel(new Guid(this.ddlDutys.SelectedValue));
			if (model == null)
			{
				MessageBox.Show(this, "请选择值周！");
				return;
			}
			DataTable dataTable = new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolId(base.modelAreaUser.ColumnID.ToString()).Tables[0];
			DataTable dataTable2 = this.bll_nxwrz_records.GetList(" Week=" + model.WeekNum).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0 && dataTable2.Rows.Count > 0)
			{
				string text = string.Concat(new object[]
				{
					CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files),
					"第",
					model.WeekNum,
					"周校务日志周统计表.xls"
				});
				HSSFWorkbook hssfworkbook = new HSSFWorkbook();
				IDataFormat dataFormat = hssfworkbook.CreateDataFormat();
				HSSFCellStyle hssfcellStyle = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
				hssfcellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
				hssfcellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
				hssfcellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
				hssfcellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
				hssfcellStyle.VerticalAlignment = VerticalAlignment.CENTER;
				hssfcellStyle.Alignment = HorizontalAlignment.CENTER;
				hssfcellStyle.WrapText = true;
				hssfcellStyle.DataFormat = dataFormat.GetFormat("@");
				HSSFFont hssffont = (HSSFFont)hssfworkbook.CreateFont();
				hssffont.FontHeight = 200.0;
				hssfcellStyle.SetFont(hssffont);
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					DataRow[] array = dataTable2.Select(string.Concat(new object[]
					{
						"GradeId='",
						dataRow["ID"],
						"' and Week=",
						model.WeekNum
					}));
					if (array.Length > 0)
					{
						model = this.bll_dutys.GetModel(new Guid(array[0]["DutyId"].ToString()));
						string str = string.Concat(new object[]
						{
							"第",
							model.WeekNum,
							"周[",
							Convert.ToDateTime(model.StartTime).ToString("yyyy-MM-dd"),
							"-",
							Convert.ToDateTime(model.EndTime).ToString("yyyy-MM-dd"),
							"]"
						});
						string text2 = dataRow["GradeName"].ToString();
						DataTable dataTable3 = this.bll_nxwrz_records.GetStatWeek(base.modelAreaUser.ColumnID, dataRow["GradeCode"].ToString(), model.Id, "").Tables[0];
						ISheet sheet = hssfworkbook.CreateSheet(text2);
						int count = dataTable3.Columns.Count;
						for (int i = 0; i < count; i++)
						{
							sheet.SetColumnWidth(i, 5120);
						}
						HSSFRow hssfrow = (HSSFRow)sheet.CreateRow(0);
						for (int j = 0; j < count; j++)
						{
							HSSFCell hssfcell = (HSSFCell)hssfrow.CreateCell(j);
						}
						hssfrow.GetCell(0).SetCellValue(text2 + str + "校务日志周统计");
						hssfrow.Height = 700;
						sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, count - 1));
						HSSFCellStyle hssfcellStyle2 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
						hssfcellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
						hssfcellStyle2.Alignment = HorizontalAlignment.CENTER;
						HSSFFont hssffont2 = (HSSFFont)hssfworkbook.CreateFont();
						hssffont2.FontHeight = 400.0;
						hssfcellStyle2.SetFont(hssffont2);
						hssfrow.GetCell(0).CellStyle = hssfcellStyle2;
						HSSFRow hssfrow2 = (HSSFRow)sheet.CreateRow(1);
						hssfrow2.Height = 630;
						for (int k = 0; k < count; k++)
						{
							HSSFCell hssfcell2 = (HSSFCell)hssfrow2.CreateCell(k);
							hssfcell2.SetCellValue(dataTable3.Columns[k].ColumnName);
							hssfcell2.CellStyle = hssfcellStyle;
						}
						for (int l = 0; l < dataTable3.Rows.Count; l++)
						{
							DataRow dataRow2 = dataTable3.Rows[l];
							HSSFRow hssfrow3 = (HSSFRow)sheet.CreateRow(l + 2);
							hssfrow3.Height = 360;
							if (this._techerClass.Contains("'" + dataRow2["Id"].ToString() + "'"))
							{
								HSSFCellStyle hssfcellStyle3 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
								hssfcellStyle3.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
								hssfcellStyle3.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
								hssfcellStyle3.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
								hssfcellStyle3.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
								hssfcellStyle3.VerticalAlignment = VerticalAlignment.CENTER;
								hssfcellStyle3.Alignment = HorizontalAlignment.CENTER;
								hssfcellStyle3.WrapText = true;
								hssfcellStyle3.DataFormat = dataFormat.GetFormat("@");
								HSSFFont hssffont3 = (HSSFFont)hssfworkbook.CreateFont();
								hssffont3.FontHeight = 200.0;
								hssfcellStyle3.SetFont(hssffont3);
								hssfcellStyle3.FillPattern = 1;
								hssfcellStyle3.FillForegroundColor = 42;
								this.CreateCellCustom(hssfrow3, hssfcellStyle3, count);
							}
							else
							{
								this.CreateCellCustom(hssfrow3, hssfcellStyle, count);
							}
							for (int m = 0; m < count; m++)
							{
								hssfrow3.GetCell(m).SetCellValue(dataRow2[m].ToString());
							}
						}
						sheet.SetColumnHidden(1, true);
					}
				}
				string text3 = base.Server.MapPath("/");
				foreach (string text4 in text.Split(new char[]
				{
					'/'
				}))
				{
					if (!text4.Equals("") && !text4.Contains(".") && !text4.Contains(":"))
					{
						text3 = text3 + "\\" + text4;
						if (!Directory.Exists(text3.Replace("\\\\", "\\")))
						{
							Directory.CreateDirectory(text3);
						}
					}
				}
				using (new MemoryStream())
				{
					using (FileStream fileStream = new FileStream((base.Server.MapPath("/") + text.Replace("/", "\\")).Replace("\\\\", "\\"), FileMode.Create, FileAccess.Write))
					{
						hssfworkbook.Write(fileStream);
					}
				}
				MessageBox.ResponseScript(this, string.Concat(new string[]
				{
					"window.document.location.href='/Admin/download.aspx?path=",
					DESEncrypt.Encrypt(text),
					"&name=",
					DESEncrypt.Encrypt("第" + model.WeekNum + "周校务日志周统计表.xls"),
					"';layer.close();"
				}));
				return;
			}
			MessageBox.Show(this, "当前值周没有打分数据！");
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00013358 File Offset: 0x00011558
		private void CreateCellCustom(HSSFRow dr, HSSFCellStyle cellStyle, int num)
		{
			for (int i = 0; i < num; i++)
			{
				HSSFCell hssfcell = (HSSFCell)dr.CreateCell(i);
				hssfcell.SetCellType(CellType.STRING);
				hssfcell.CellStyle = cellStyle;
			}
		}

		// Token: 0x04000150 RID: 336
		private NXWRZ.BLL.nxwrz_dutys bll_dutys = new NXWRZ.BLL.nxwrz_dutys();

		// Token: 0x04000151 RID: 337
		private NXWRZ.BLL.nxwrz_records bll_nxwrz_records = new NXWRZ.BLL.nxwrz_records();

		// Token: 0x04000152 RID: 338
		private YunEdu.BLL.JC_Subjects bll_subject = new YunEdu.BLL.JC_Subjects();

		// Token: 0x04000153 RID: 339
		private List<string> _techerClass = new List<string>();

		// Token: 0x04000154 RID: 340
		protected HtmlForm form1;

		// Token: 0x04000155 RID: 341
		protected Panel pnlSearch;

		// Token: 0x04000156 RID: 342
		protected DropDownList ddlGrade;

		// Token: 0x04000157 RID: 343
		protected DropDownList ddlDutys;

		// Token: 0x04000158 RID: 344
		protected Button btnXE;

		// Token: 0x04000159 RID: 345
		protected GridView gvStats;
	}
}
