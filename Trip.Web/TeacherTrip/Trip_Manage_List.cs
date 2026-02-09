using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Aspose.Words;
using Trip.BLL;
using Trip.Common;
using Trip.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace Trip.Web.TeacherTrip
{
	// Token: 0x0200000F RID: 15
	public class Trip_Manage_List : AdminCommonJC
	{
		// Token: 0x06000047 RID: 71 RVA: 0x000096AC File Offset: 0x000078AC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bindddl();
				this.Bind();
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000096D4 File Offset: 0x000078D4
		public void Bind()
		{
			string where = this.GetWhere();
			string text = "Trip_list c ";
			string showField = " *";
			string orderField = "CreateTime DESC";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00009748 File Offset: 0x00007948
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (!string.IsNullOrEmpty(this.ddlStatus.SelectedValue))
			{
				stringBuilder.AppendFormat(" AND StatusCode ='{0}'", this.ddlStatus.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.txtSearch.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND Proposer IN ( SELECT UserId FROM dbo.aspnet_Membership WHERE CName LIKE '{0}%')", this.txtSearch.Text.Trim());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000097CF File Offset: 0x000079CF
		public void Bindddl()
		{
			CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.StatusCode));
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000097E8 File Offset: 0x000079E8
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblProposer");
				Label label2 = (Label)e.Row.FindControl("lblSubstitute");
				Label label3 = (Label)e.Row.FindControl("lblStatus");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("lblSection");
				Label label4 = (Label)e.Row.FindControl("lblBeginTime");
				Label label5 = (Label)e.Row.FindControl("lblEndTime");
				HyperLink hyperLink2 = (HyperLink)e.Row.FindControl("btnEdit");
				Guid id = new Guid(dataRowView["Id"].ToString());
				this.model_Trip = this.bll_Trip.GetModel(id);
				if (this.model_Trip != null)
				{
					if (!string.IsNullOrEmpty(this.model_Trip.Proposer.ToString()))
					{
						this.model_UserInfo = this.bll_UserInfo.GetModelByUserId(this.model_Trip.Proposer);
						if (this.model_UserInfo != null)
						{
							label.Text = this.model_UserInfo.TName;
						}
					}
					if (!string.IsNullOrEmpty(this.model_Trip.SubstituteTeacher.ToString()))
					{
						this.model_UserInfo = this.bll_UserInfo.GetModelByUserId(this.model_Trip.SubstituteTeacher);
						if (this.model_UserInfo != null)
						{
							label2.Text = this.model_UserInfo.TName;
						}
					}
					if (!string.IsNullOrEmpty(this.model_Trip.StatusCode.ToString()))
					{
						label3.Text = CommonEnum.GetStatusCode(this.model_Trip.StatusCode.ToString());
					}
					Trip.Model.Trip_Flow_list model = this.bll_FlowList.GetModel(this.model_Trip.FlowGroupId, this.model_Trip.CheckFlowCode);
					if (model != null)
					{
						hyperLink.Text = model.FlowName;
					}
					if (!string.IsNullOrEmpty(this.model_Trip.TripBegin.ToString()))
					{
						label4.Text = string.Format("{0:yyyy-MM-dd}", this.model_Trip.TripBegin);
					}
					if (!string.IsNullOrEmpty(this.model_Trip.TripEnd.ToString()))
					{
						label5.Text = string.Format("{0:yyyy-MM-dd}", this.model_Trip.TripEnd);
					}
					this.model_TripCheckUser = this.bll_TripCheckUser.GetModelBYFlowGroupId(this.model_Trip.FlowGroupId, this.model_Trip.CheckFlowCode);
					if (this.model_TripCheckUser != null)
					{
						if (this.model_Trip.StatusCode == Convert.ToString(2) && new Guid(base.UserId) == this.model_TripCheckUser.CheckUserId)
						{
							hyperLink2.Visible = true;
							hyperLink2.Text = "出差审核";
						}
					}
				}
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00009B66 File Offset: 0x00007D66
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00009B70 File Offset: 0x00007D70
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = false;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.model_Trip = this.bll_Trip.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					this.model_TripCheckUser = this.bll_TripCheckUser.GetModelBYFlowGroupId(this.model_Trip.FlowGroupId, this.model_Trip.CheckFlowCode);
					if (this.model_TripCheckUser != null)
					{
						if (this.model_Trip.StatusCode == Convert.ToString(2) && new Guid(base.UserId) == this.model_TripCheckUser.CheckUserId)
						{
							this.model_TripCheck = new Trip.Model.Trip_check_record();
							this.model_TripCheck.ColumnId = new int?(base.modelAreaUser.ColumnID);
							this.model_TripCheck.ColumnPath = base.modelAreaUser.ColumnPath;
							this.model_TripCheck.TripId = this.model_Trip.Id;
							this.model_TripCheck.LastEditor = new Guid(base.UserId);
							this.model_TripCheck.LastEditTime = new DateTime?(DateTime.Now);
							this.model_TripCheck.FlowCode = this.model_Trip.CheckFlowCode;
							if (this.rbtnOK.Checked)
							{
								if (!this.bll_FlowList.Exists(this.model_Trip.FlowGroupId, this.model_Trip.CheckFlowCode))
								{
									this.model_Trip.StatusCode = Convert.ToString(3);
								}
								else
								{
									this.model_Trip.CheckFlowCode = Convert.ToString(Convert.ToInt32(this.model_Trip.CheckFlowCode) + 1);
								}
								this.model_TripCheck.CheckResult = true;
							}
							else if (this.rbtnNot.Checked)
							{
								this.model_Trip.StatusCode = Convert.ToString(4);
								this.model_TripCheck.CheckResult = false;
							}
							if (!string.IsNullOrEmpty(this.txtDesc.Text.Trim()))
							{
								this.model_TripCheck.Reason = this.txtDesc.Text.Trim();
							}
							if (!this.bll_TripCheck.Add(this.model_TripCheck) || !this.bll_Trip.Update(this.model_Trip))
							{
								flag = false;
								break;
							}
							flag = true;
						}
					}
				}
			}
			if (flag)
			{
				MessageBox.ResponseScript(this, "layer.msg(\"审核完成.\",{ icon: 6 });");
			}
			else
			{
				MessageBox.ResponseScript(this, "layer.msg(\"审核未完成.\",{ icon: 5});");
			}
			this.Bind();
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00009ECC File Offset: 0x000080CC
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00009ED8 File Offset: 0x000080D8
		protected void btnExcel_Click(object sender, EventArgs e)
		{
			DataSet excel = this.bll_Trip.GetExcel(this.GetWhere());
			if (excel != null && excel.Tables.Count > 0)
			{
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "出差列表.xls";
				DataToExcel.ExportEasy(excel.Tables[0], "", text, base.Server.MapPath("/"));
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("出差列表.xls", Encoding.UTF8));
				string filename = base.Server.MapPath(text);
				base.Response.TransmitFile(filename);
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00009FC4 File Offset: 0x000081C4
		protected void btnWord_Click(object sender, EventArgs e)
		{
			int num = 0;
			string text = "";
			string text2 = base.Server.MapPath("/") + "/TeacherTrip/temp/" + DateTime.Now.ToString("MMddHHmmssfff") + "/";
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.model_Trip = this.bll_Trip.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					string text3 = "";
					string text4 = "";
					string text5 = "";
					if (!string.IsNullOrEmpty(this.model_Trip.Proposer.ToString()))
					{
						this.model_UserInfo = this.bll_UserInfo.GetModelByUserId(this.model_Trip.Proposer);
						if (this.model_UserInfo != null)
						{
							text3 = this.model_UserInfo.TName;
							string text6 = (this.model_UserInfo.Sex.ToString() == "1") ? "男" : "女";
							string text7 = this.model_UserInfo.TeachingSubject.ToString();
						}
					}
					if (!string.IsNullOrEmpty(this.model_Trip.SubstituteTeacher.ToString()))
					{
						this.model_UserInfo = this.bll_UserInfo.GetModelByUserId(this.model_Trip.SubstituteTeacher);
						if (this.model_UserInfo != null)
						{
							string tname = this.model_UserInfo.TName;
						}
					}
					if (!string.IsNullOrEmpty(this.model_Trip.TripBegin.ToString()))
					{
						text4 = string.Format("{0:yyyy-MM-dd }", this.model_Trip.TripBegin);
					}
					if (!string.IsNullOrEmpty(this.model_Trip.TripEnd.ToString()))
					{
						text5 = string.Format("{0:yyyy-MM-dd }", this.model_Trip.TripEnd);
					}
					Document document = new Document();
					DocumentBuilder documentBuilder = new DocumentBuilder(document);
					documentBuilder.ParagraphFormat.Alignment = ParagraphAlignment.Center;
					documentBuilder.Font.Size = 16.0;
					documentBuilder.Font.Bold = true;
					documentBuilder.Font.Name = "微软雅黑";
					documentBuilder.Write("出差凭证");
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<p></p>");
					stringBuilder.Append("<table  width='100%' border='1' cellspacing='0' cellpadding='0'  style='border-color: #DBE6E3;text-align: center; font-family: 微软雅黑;border-width:1px;'>");
					stringBuilder.Append("<tr style='height:50px;'><td style='border-bottom: none;border-right: none;'>姓名</td><td style='border-bottom: none;border-right: none; text-align:left;'>" + text3 + "</td></tr>");
					stringBuilder.Append("<tr style='height:50px;'><td style='border-bottom: none;border-right: none;'>事由</td><td style='border-bottom: none;border-right: none; text-align:left;'>" + this.model_Trip.Reason + "</td></tr>");
					int num2 = Convert.ToDateTime(text5).Subtract(Convert.ToDateTime(text4)).Days + 1;
					stringBuilder.Append(string.Concat(new object[]
					{
						"<tr style='height:50px;'><td style='border-bottom: none;border-right: none;'>时间/地点</td><td style='border-bottom: none;border-right: none;text-align:left;'>",
						text4,
						" 至 ",
						text5,
						"\u3000/\u3000总计",
						num2,
						"天  /",
						this.model_Trip.Address,
						"</td></tr>"
					}));
					DataTable dataTable = this.bll_FlowList.GetList(" FlowGroupId='" + this.model_Trip.FlowGroupId + "'  AND FlowCode LIKE '2%' ORDER BY FlowCode").Tables[0];
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						stringBuilder.Append("<tr style='height:50px;'><td style='border-bottom: none;border-right: none;'>" + dataRow["FlowName"] + "意见</td>");
						this.model_TripCheck = this.bll_TripCheck.GetModel(this.model_Trip.Id, dataRow["FlowCode"].ToString());
						if (this.model_TripCheck != null)
						{
							string str = "";
							YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_TripCheck.LastEditor);
							if (model != null)
							{
								str = model.CName;
							}
							if (this.model_TripCheck.CheckResult)
							{
								stringBuilder.Append("<td style='border-bottom: none;border-right: none;text-align:left;'>同意\u3000 " + str + string.Format("{0:yyyy-MM-dd }", Convert.ToDateTime(dataRow["LastEditTime"])) + "</td>");
							}
							else
							{
								stringBuilder.Append("<td style='border-bottom: none;border-right: none;text-align:left;'>不同意\u3000 " + str + string.Format("{0:yyyy-MM-dd }", Convert.ToDateTime(dataRow["LastEditTime"])) + "</td>");
							}
						}
						else
						{
							stringBuilder.Append("<td  style='border-bottom: none;border-right: none;text-align:left;'></td>");
						}
						stringBuilder.Append("</tr>");
					}
					stringBuilder.Append("</table>");
					documentBuilder.InsertHtml(stringBuilder.ToString());
					documentBuilder.ParagraphFormat.Alignment = ParagraphAlignment.Right;
					documentBuilder.Font.Size = 14.0;
					documentBuilder.Font.Bold = true;
					documentBuilder.Font.Name = "微软雅黑";
					documentBuilder.Write(string.Format("{0:yyyy年MM月dd日}", DateTime.Now));
					using (new MemoryStream())
					{
						num++;
						text = string.Concat(new string[]
						{
							text2,
							"出差单-",
							text3,
							DateTime.Now.ToString("yyyyMMddHHmmssfff"),
							".doc"
						});
						document.Save(text);
					}
				}
			}
			if (num > 1)
			{
				string text8 = base.Server.MapPath("/") + CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				if (!Directory.Exists(text8))
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(text8);
					directoryInfo.Create();
				}
				string str2 = "出差单" + DateTime.Now.ToString("HHmmss") + ".zip";
				Trip.BLL.ZipHelper.CreateZip(text2, text8 + str2);
				DirectoryInfo directoryInfo2 = new DirectoryInfo(text2);
				directoryInfo2.Delete(true);
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("出差单.zip", Encoding.UTF8));
				base.Response.TransmitFile(text8 + str2);
			}
			else if (num == 1)
			{
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("出差单.doc", Encoding.UTF8));
				base.Response.TransmitFile(text);
			}
		}

		// Token: 0x040000AA RID: 170
		private Trip.BLL.Trip_list bll_Trip = new Trip.BLL.Trip_list();

		// Token: 0x040000AB RID: 171
		private Trip.Model.Trip_list model_Trip = new Trip.Model.Trip_list();

		// Token: 0x040000AC RID: 172
		private Trip.BLL.Trip_check_record bll_TripCheck = new Trip.BLL.Trip_check_record();

		// Token: 0x040000AD RID: 173
		private Trip.Model.Trip_check_record model_TripCheck = new Trip.Model.Trip_check_record();

		// Token: 0x040000AE RID: 174
		private Trip.BLL.Trip_Flow_list bll_FlowList = new Trip.BLL.Trip_Flow_list();

		// Token: 0x040000AF RID: 175
		private Trip.BLL.Trip_check_user bll_TripCheckUser = new Trip.BLL.Trip_check_user();

		// Token: 0x040000B0 RID: 176
		private Trip.Model.Trip_check_user model_TripCheckUser = new Trip.Model.Trip_check_user();

		// Token: 0x040000B1 RID: 177
		private YunEdu.BLL.UserInfos bll_UserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x040000B2 RID: 178
		private YunEdu.Model.UserInfos model_UserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x040000B3 RID: 179
		protected HtmlForm form1;

		// Token: 0x040000B4 RID: 180
		protected Panel PnlButtons;

		// Token: 0x040000B5 RID: 181
		protected Label Label1;

		// Token: 0x040000B6 RID: 182
		protected DropDownList ddlStatus;

		// Token: 0x040000B7 RID: 183
		protected TextBox txtSearch;

		// Token: 0x040000B8 RID: 184
		protected Button btnSearch;

		// Token: 0x040000B9 RID: 185
		protected HtmlInputButton btnCheck;

		// Token: 0x040000BA RID: 186
		protected Button btnExcel;

		// Token: 0x040000BB RID: 187
		protected Button btnWord;

		// Token: 0x040000BC RID: 188
		protected GridView gvInfo;

		// Token: 0x040000BD RID: 189
		protected AspNetPager AspNetPager1;

		// Token: 0x040000BE RID: 190
		protected HiddenField hidXJ;

		// Token: 0x040000BF RID: 191
		protected RadioButton rbtnOK;

		// Token: 0x040000C0 RID: 192
		protected RadioButton rbtnNot;

		// Token: 0x040000C1 RID: 193
		protected TextBox txtDesc;

		// Token: 0x040000C2 RID: 194
		protected Button btnSubmit;
	}
}
