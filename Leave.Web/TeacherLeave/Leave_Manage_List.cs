using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Aspose.Words;
using Leave.BLL;
using Leave.Common;
using Leave.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace Leave.Web.TeacherLeave
{
	// Token: 0x0200000E RID: 14
	public class Leave_Manage_List : AdminCommonJC
	{
		// Token: 0x06000043 RID: 67 RVA: 0x00009400 File Offset: 0x00007600
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bindddl();
				this.Bind();
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00009428 File Offset: 0x00007628
		public void Bind()
		{
			string where = this.GetWhere();
			string text = "Leave_list c ";
			string showField = " *";
			string orderField = "CreateTime DESC";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000949C File Offset: 0x0000769C
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			stringBuilder.Append(string.Concat(new object[]
			{
				" AND ((StatusCode !='",
				CommonEnum.StatusCode.ToSubmit,
				"' AND StatusCode !='",
				CommonEnum.StatusCode.NotAudit,
				"'"
			}));
			stringBuilder.AppendFormat(" AND DeptId IN (SELECT DeptId FROM dbo.Leave_check_range a LEFT JOIN Leave_check_user b ON a.FlowGroupId=b.FlowGroupId WHERE CheckUserId='{0}'  AND FlowCode = c.CheckFlowCode)) OR c.Id IN (SELECT LeaveId FROM dbo.Leave_check_record WHERE LastEditor='" + base.UserId + "'))", base.UserId);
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

		// Token: 0x06000046 RID: 70 RVA: 0x00009583 File Offset: 0x00007783
		public void Bindddl()
		{
			CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.StatusCode));
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000959C File Offset: 0x0000779C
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
				this.model_Leave = this.bll_Leave.GetModel(id);
				if (this.model_Leave != null)
				{
					if (!string.IsNullOrEmpty(this.model_Leave.Proposer.ToString()))
					{
						this.model_UserInfo = this.bll_UserInfo.GetModelByUserId(this.model_Leave.Proposer);
						if (this.model_UserInfo != null)
						{
							label.Text = this.model_UserInfo.TName;
						}
					}
					if (!string.IsNullOrEmpty(this.model_Leave.SubstituteTeacher.ToString()))
					{
						this.model_UserInfo = this.bll_UserInfo.GetModelByUserId(this.model_Leave.SubstituteTeacher);
						if (this.model_UserInfo != null)
						{
							label2.Text = this.model_UserInfo.TName;
						}
					}
					if (!string.IsNullOrEmpty(this.model_Leave.StatusCode.ToString()))
					{
						label3.Text = CommonEnum.GetStatusCode(this.model_Leave.StatusCode.ToString());
					}
					Leave.Model.Leave_Flow_list model = this.bll_FlowList.GetModel(this.model_Leave.FlowGroupId, this.model_Leave.CheckFlowCode);
					if (model != null)
					{
						hyperLink.Text = model.FlowName;
					}
					if (!string.IsNullOrEmpty(this.model_Leave.LeaveBegin.ToString()))
					{
						label4.Text = string.Format("{0:yyyy-MM-dd }", this.model_Leave.LeaveBegin);
					}
					if (!string.IsNullOrEmpty(this.model_Leave.LeaveEnd.ToString()))
					{
						label5.Text = string.Format("{0:yyyy-MM-dd }", this.model_Leave.LeaveEnd);
					}
					this.model_LeaveCheckUser = this.bll_LeaveCheckUser.GetModelBYFlowGroupId(this.model_Leave.FlowGroupId, this.model_Leave.CheckFlowCode);
					if (this.model_Leave.StatusCode == Convert.ToString(2) && new Guid(base.UserId) == this.model_LeaveCheckUser.CheckUserId)
					{
						hyperLink2.Visible = true;
						hyperLink2.Text = "请假审核";
					}
					if (this.model_Leave.StatusCode == Convert.ToString(5) && new Guid(base.UserId) == this.model_LeaveCheckUser.CheckUserId)
					{
						hyperLink2.Visible = true;
						hyperLink2.Text = "销假审核";
					}
				}
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00009961 File Offset: 0x00007B61
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000996C File Offset: 0x00007B6C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = false;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.model_Leave = this.bll_Leave.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.model_Leave.StatusCode == Convert.ToString(2))
					{
						this.model_LeaveCheck = new Leave.Model.Leave_check_record();
						this.model_LeaveCheck.ColumnId = new int?(base.modelAreaUser.ColumnID);
						this.model_LeaveCheck.ColumnPath = base.modelAreaUser.ColumnPath;
						this.model_LeaveCheck.LeaveId = this.model_Leave.Id;
						this.model_LeaveCheck.LastEditor = new Guid(base.UserId);
						this.model_LeaveCheck.LastEditTime = new DateTime?(DateTime.Now);
						this.model_LeaveCheck.FlowCode = this.model_Leave.CheckFlowCode;
						if (this.rbtnOK.Checked)
						{
							if (!this.bll_FlowList.Exists(this.model_Leave.FlowGroupId, this.model_Leave.CheckFlowCode))
							{
								this.model_Leave.StatusCode = Convert.ToString(3);
							}
							else
							{
								this.model_Leave.CheckFlowCode = Convert.ToString(Convert.ToInt32(this.model_Leave.CheckFlowCode) + 1);
							}
							this.model_LeaveCheck.CheckResult = true;
						}
						else if (this.rbtnNot.Checked)
						{
							this.model_Leave.StatusCode = Convert.ToString(4);
							this.model_LeaveCheck.CheckResult = false;
						}
						if (!string.IsNullOrEmpty(this.txtDesc.Text.Trim()))
						{
							this.model_LeaveCheck.Reason = this.txtDesc.Text.Trim();
						}
						if (!this.bll_LeaveCheck.Add(this.model_LeaveCheck) || !this.bll_Leave.Update(this.model_Leave))
						{
							flag = false;
							break;
						}
						flag = true;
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

		// Token: 0x0600004A RID: 74 RVA: 0x00009C6C File Offset: 0x00007E6C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00009C78 File Offset: 0x00007E78
		protected void btnExcel_Click(object sender, EventArgs e)
		{
			DataSet excel = this.bll_Leave.GetExcel(this.GetWhere());
			if (excel != null && excel.Tables.Count > 0)
			{
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "请假列表.xls";
				DataToExcel.ExportEasy(excel.Tables[0], "", text, base.Server.MapPath("/"));
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("请假列表.xls", Encoding.UTF8));
				string filename = base.Server.MapPath(text);
				base.Response.TransmitFile(filename);
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00009D64 File Offset: 0x00007F64
		protected void btnWord_Click(object sender, EventArgs e)
		{
			int num = 0;
			string text = "";
			string text2 = base.Server.MapPath("/") + "/TeacherLeave/temp/" + DateTime.Now.ToString("MMddHHmmssfff") + "/";
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.model_Leave = this.bll_Leave.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					string text3 = "";
					string text4 = "";
					string text5 = "";
					string text6 = "";
					string text7 = "";
					string text8 = "";
					DateTime dateTime = DateTime.Now;
					if (!string.IsNullOrEmpty(this.model_Leave.Proposer.ToString()))
					{
						this.model_UserInfo = this.bll_UserInfo.GetModelByUserId(this.model_Leave.Proposer);
						if (this.model_UserInfo != null)
						{
							text3 = this.model_UserInfo.TName;
							text4 = ((this.model_UserInfo.Sex.ToString() == "1") ? "男" : "女");
							text5 = this.model_UserInfo.TeachingSubject.ToString();
						}
					}
					if (!string.IsNullOrEmpty(this.model_Leave.SubstituteTeacher.ToString()))
					{
						this.model_UserInfo = this.bll_UserInfo.GetModelByUserId(this.model_Leave.SubstituteTeacher);
						if (this.model_UserInfo != null)
						{
							text8 = this.model_UserInfo.TName;
						}
					}
					if (!string.IsNullOrEmpty(this.model_Leave.LeaveBegin.ToString()))
					{
						text6 = string.Format("{0:yyyy-MM-dd }", this.model_Leave.LeaveBegin);
					}
					if (!string.IsNullOrEmpty(this.model_Leave.LeaveEnd.ToString()))
					{
						text7 = string.Format("{0:yyyy-MM-dd }", this.model_Leave.LeaveEnd);
					}
					Document document = new Document();
					DocumentBuilder documentBuilder = new DocumentBuilder(document);
					documentBuilder.ParagraphFormat.Alignment = ParagraphAlignment.Center;
					documentBuilder.Font.Size = 16.0;
					documentBuilder.Font.Bold = true;
					documentBuilder.Font.Name = "微软雅黑";
					documentBuilder.Write("请假凭证");
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<p></p>");
					stringBuilder.Append("<table  width='100%' border='1' cellspacing='0' cellpadding='0'  style='border-color: #DBE6E3;text-align: center; font-family: 微软雅黑;border-width:1px;'>");
					stringBuilder.Append(string.Concat(new string[]
					{
						"<tr style='height:50px;'><td style='border-bottom: none;border-right: none;'>姓名</td><td style='border-bottom: none;border-right: none; width:100px;'>",
						text3,
						"</td><td style='border-bottom: none;border-right: none;width:80px;'>性别</td><td style='border-bottom: none;border-right: none;width:80px;'>",
						text4,
						"</td><td style='border-bottom: none;border-right: none;'>学科</td><td style='border-bottom: none;border-right: none;width:150px;'>",
						text5,
						"</td></tr>"
					}));
					stringBuilder.Append("<tr style='height:50px;'><td style='border-bottom: none;border-right: none;'>请假原因</td><td colspan='5' style='border-bottom: none;border-right: none;text-align:left;'>" + this.model_Leave.Reason + "</td></tr>");
					int num2 = Convert.ToDateTime(text7).Subtract(Convert.ToDateTime(text6)).Days + 1;
					stringBuilder.Append(string.Concat(new object[]
					{
						"<tr style='height:50px;'><td style='border-bottom: none;border-right: none;'>请假时间</td><td colspan='5' style='border-bottom: none;border-right: none;text-align:left;'>",
						text6,
						" 至 ",
						text7,
						"/\u3000总计",
						num2,
						"天</td></tr>"
					}));
					stringBuilder.Append(string.Concat(new string[]
					{
						"<tr style='height:50px;'><td style='border-bottom: none;border-right: none;'>代课老师</td><td style='border-bottom: none;border-right: none;'>",
						text8,
						"</td><td style='border-bottom: none;border-right: none;'>课节数</td><td colspan='3' style='border-bottom: none;border-right: none;'>",
						this.model_Leave.SubjectNum.ToString(),
						"</td></tr>"
					}));
					stringBuilder.Append("<tr style='height:50px;'><td style='border-bottom: none;border-right: none;'>销假时间</td>");
					if (this.model_Leave.StatusCode == Convert.ToString(6))
					{
						this.model_LeaveCheck = this.bll_LeaveCheck.GetModel(this.model_Leave.Id, "601");
						stringBuilder.Append("<td colspan='5' style='border-bottom: none;border-right: none; text-align:left;'>" + string.Format("{0:yyyy-MM-dd HH:mm}", this.model_LeaveCheck.LastEditTime) + "</td></tr>");
					}
					else
					{
						stringBuilder.Append("<td colspan='5' style='border-bottom: none;border-right: none; text-align:left;'></td></tr>");
					}
					DataTable dataTable = this.bll_FlowList.GetList(" FlowGroupId='" + this.model_Leave.FlowGroupId + "'  AND FlowCode LIKE '2%' ORDER BY FlowCode").Tables[0];
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						stringBuilder.Append("<tr style='height:50px;'><td style='border-bottom: none;border-right: none;'>" + dataRow["FlowName"] + "</td>");
						this.model_LeaveCheck = this.bll_LeaveCheck.GetModel(this.model_Leave.Id, dataRow["FlowCode"].ToString());
						if (this.model_LeaveCheck != null)
						{
							string str = "";
							YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_LeaveCheck.LastEditor);
							if (model != null)
							{
								str = model.CName;
							}
							if (this.model_LeaveCheck.CheckResult)
							{
								stringBuilder.Append("<td colspan='5' style='border-bottom: none;border-right: none;text-align:left;'>同意\u3000\u3000" + str + "</td>");
							}
							else
							{
								stringBuilder.Append("<td colspan='5' style='border-bottom: none;border-right: none;text-align:left;'>不同意\u3000\u3000" + str + "</td>");
							}
							dateTime = Convert.ToDateTime(dataRow["LastEditTime"]);
						}
						else
						{
							stringBuilder.Append("<td colspan='5' style='border-bottom: none;border-right: none;text-align:left;'></td>");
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
							"请假单-",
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
				string text9 = base.Server.MapPath("/") + CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				if (!Directory.Exists(text9))
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(text9);
					directoryInfo.Create();
				}
				string str2 = "请假单" + DateTime.Now.ToString("HHmmss") + ".zip";
				Leave.BLL.ZipHelper.CreateZip(text2, text9 + str2);
				DirectoryInfo directoryInfo2 = new DirectoryInfo(text2);
				directoryInfo2.Delete(true);
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("请假单.zip", Encoding.UTF8));
				base.Response.TransmitFile(text9 + str2);
			}
			else if (num == 1)
			{
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("请假单.doc", Encoding.UTF8));
				base.Response.TransmitFile(text);
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0000A6B0 File Offset: 0x000088B0
		protected void btnXj_Click(object sender, EventArgs e)
		{
			bool flag = false;
			if (this.hidXJ.Value != "false")
			{
				this.model_Leave = this.bll_Leave.GetModel(new Guid(this.hidXJ.Value));
				this.model_Leave.StatusCode = Convert.ToString(6);
				this.model_LeaveCheck = new Leave.Model.Leave_check_record();
				this.model_LeaveCheck.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_LeaveCheck.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_LeaveCheck.LeaveId = this.model_Leave.Id;
				this.model_LeaveCheck.LastEditor = new Guid(base.UserId);
				this.model_LeaveCheck.LastEditTime = new DateTime?(DateTime.Now);
				this.model_LeaveCheck.FlowCode = this.model_Leave.CheckFlowCode;
				this.model_LeaveCheck.CheckResult = true;
				this.model_LeaveCheck.Reason = "销假审核";
				flag = (this.bll_LeaveCheck.Add(this.model_LeaveCheck) && this.bll_Leave.Update(this.model_Leave));
			}
			else
			{
				foreach (object obj in this.gvInfo.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					if (checkBox != null && checkBox.Checked)
					{
						this.model_Leave = this.bll_Leave.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
						if (this.model_Leave.StatusCode == Convert.ToString(5))
						{
							this.model_Leave.StatusCode = Convert.ToString(6);
							this.model_LeaveCheck = new Leave.Model.Leave_check_record();
							this.model_LeaveCheck.ColumnId = new int?(base.modelAreaUser.ColumnID);
							this.model_LeaveCheck.ColumnPath = base.modelAreaUser.ColumnPath;
							this.model_LeaveCheck.LeaveId = this.model_Leave.Id;
							this.model_LeaveCheck.LastEditor = new Guid(base.UserId);
							this.model_LeaveCheck.LastEditTime = new DateTime?(DateTime.Now);
							this.model_LeaveCheck.FlowCode = this.model_Leave.CheckFlowCode;
							this.model_LeaveCheck.CheckResult = true;
							this.model_LeaveCheck.Reason = "销假审核";
							flag = (this.bll_LeaveCheck.Add(this.model_LeaveCheck) && this.bll_Leave.Update(this.model_Leave));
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

		// Token: 0x04000094 RID: 148
		private Leave.BLL.Leave_list bll_Leave = new Leave.BLL.Leave_list();

		// Token: 0x04000095 RID: 149
		private Leave.Model.Leave_list model_Leave = new Leave.Model.Leave_list();

		// Token: 0x04000096 RID: 150
		private Leave.BLL.Leave_check_record bll_LeaveCheck = new Leave.BLL.Leave_check_record();

		// Token: 0x04000097 RID: 151
		private Leave.Model.Leave_check_record model_LeaveCheck = new Leave.Model.Leave_check_record();

		// Token: 0x04000098 RID: 152
		private Leave.BLL.Leave_Flow_list bll_FlowList = new Leave.BLL.Leave_Flow_list();

		// Token: 0x04000099 RID: 153
		private Leave.BLL.Leave_check_user bll_LeaveCheckUser = new Leave.BLL.Leave_check_user();

		// Token: 0x0400009A RID: 154
		private Leave.Model.Leave_check_user model_LeaveCheckUser = new Leave.Model.Leave_check_user();

		// Token: 0x0400009B RID: 155
		private YunEdu.BLL.UserInfos bll_UserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x0400009C RID: 156
		private YunEdu.Model.UserInfos model_UserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x0400009D RID: 157
		protected HtmlForm form1;

		// Token: 0x0400009E RID: 158
		protected Panel PnlButtons;

		// Token: 0x0400009F RID: 159
		protected Label Label1;

		// Token: 0x040000A0 RID: 160
		protected DropDownList ddlStatus;

		// Token: 0x040000A1 RID: 161
		protected TextBox txtSearch;

		// Token: 0x040000A2 RID: 162
		protected Button btnSearch;

		// Token: 0x040000A3 RID: 163
		protected HtmlInputButton btnCheck;

		// Token: 0x040000A4 RID: 164
		protected HtmlInputButton btn_XJ;

		// Token: 0x040000A5 RID: 165
		protected Button btnExcel;

		// Token: 0x040000A6 RID: 166
		protected Button btnWord;

		// Token: 0x040000A7 RID: 167
		protected GridView gvInfo;

		// Token: 0x040000A8 RID: 168
		protected AspNetPager AspNetPager1;

		// Token: 0x040000A9 RID: 169
		protected HiddenField hidXJ;

		// Token: 0x040000AA RID: 170
		protected RadioButton rbtnOK;

		// Token: 0x040000AB RID: 171
		protected RadioButton rbtnNot;

		// Token: 0x040000AC RID: 172
		protected TextBox txtDesc;

		// Token: 0x040000AD RID: 173
		protected Button btnSubmit;

		// Token: 0x040000AE RID: 174
		protected Button btnXj;
	}
}
