using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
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
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace Leave.Web.TeacherLeave
{
	// Token: 0x0200000C RID: 12
	public class Leave_list : AdminCommonJC
	{
		// Token: 0x06000031 RID: 49 RVA: 0x00007358 File Offset: 0x00005558
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.StatusCode));
				this.Bind();
				this.BindDept();
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00007398 File Offset: 0x00005598
		private void Bind()
		{
			string where = this.GetWhere();
			string text = " Leave_list a left join Leave_Flow_list b on a.FlowGroupId = b.FlowGroupId and a.CheckFlowCode = b.FlowCode";
			string showField = "a.* ,b.FlowName";
			string orderField = " CreateTime desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00007410 File Offset: 0x00005610
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.ColumnId =" + base.modelAreaUser.ColumnID);
			stringBuilder.Append(" and a.Proposer = '" + base.UserId + "'");
			if (this.txtLeaveTime.Text != "")
			{
				DateTime minValue = DateTime.MinValue;
				if (DateTime.TryParse(this.txtLeaveTime.Text, out minValue))
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						" and a.LeaveBegin < '",
						minValue,
						"' and  '",
						minValue,
						"'  < a.LeaveEnd   "
					}));
				}
			}
			if (this.ddlStatus.SelectedValue != "")
			{
				stringBuilder.AppendFormat(" and a.StatusCode={0}", DataSecurity.FilteSQLStrAll(this.ddlStatus.SelectedValue));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00007522 File Offset: 0x00005722
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000752C File Offset: 0x0000572C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.model_Llist = this.bll_Llist.GetModel(id);
					if (this.model_Llist.StatusCode == Convert.ToString(1))
					{
						this.bll_Llist.Delete(id);
					}
					else
					{
						MessageBox.ResponseScript(this, "alert('不能删除进行审核的请假！');CloseBox();");
					}
				}
			}
			this.Bind();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00007648 File Offset: 0x00005848
		protected void gvInfo_RowCommand(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = (Label)e.Row.FindControl("lblProposer");
				Label label2 = (Label)e.Row.FindControl("lblLeaveTime");
				Label label3 = (Label)e.Row.FindControl("lblSubstituteTeacher");
				Label label4 = (Label)e.Row.FindControl("lblStatus");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("hplCheckFlowCode");
				HyperLink hyperLink2 = (HyperLink)e.Row.FindControl("btnEdit");
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnCannel");
				HyperLink hyperLink3 = (HyperLink)e.Row.FindControl("btnSubmit");
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("btnAnnul");
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_Llist = this.bll_Llist.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_Llist != null)
				{
					this.model_membership = this.bll_membership.GetModel(this.model_Llist.Proposer);
					if (this.model_membership != null)
					{
						label.Text = this.model_membership.CName;
						label2.Text = " " + string.Format("{0:yyyy-MM-dd }", this.model_Llist.LeaveBegin) + "  到  " + string.Format("{0:yyyy-MM-dd }", this.model_Llist.LeaveEnd);
					}
					this.model_membership = this.bll_membership.GetModel(this.model_Llist.SubstituteTeacher);
					if (this.model_membership != null)
					{
						label3.Text = this.model_membership.CName;
					}
					if (this.model_Llist.StatusCode != Convert.ToString(1))
					{
						hyperLink2.Text = "查看";
						hyperLink3.Visible = false;
					}
					if (this.model_Llist.StatusCode == Convert.ToString(3))
					{
						linkButton2.Visible = true;
					}
					if (this.model_Llist.StatusCode == Convert.ToString(2) || this.model_Llist.StatusCode == Convert.ToString(4))
					{
						linkButton.Visible = true;
					}
					if (!string.IsNullOrEmpty(this.model_Llist.StatusCode.ToString()))
					{
						label4.Text = CommonEnum.GetStatusCode(this.model_Llist.StatusCode.ToString());
						hyperLink.Style.Add("cursor", "pointer");
						if (this.model_Llist.StatusCode == Convert.ToString(4))
						{
							label4.ForeColor = Color.Red;
							hyperLink.ForeColor = Color.Red;
						}
					}
				}
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00007983 File Offset: 0x00005B83
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00007990 File Offset: 0x00005B90
		protected void gvInfo_RowCommand1(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "btnAnnul")
			{
				LinkButton linkButton = (LinkButton)e.CommandSource;
				Guid id = new Guid(linkButton.CommandArgument);
				this.model_Llist = this.bll_Llist.GetModel(id);
				this.model_Llist.StatusCode = 5.ToString();
				this.model_Llist.CheckFlowCode = "601";
				if (this.bll_Llist.Update(this.model_Llist))
				{
					MessageBox.ResponseScript(this, "alert('操作成功');CloseBox();");
				}
			}
			if (e.CommandName == "btnCannel")
			{
				LinkButton linkButton2 = (LinkButton)e.CommandSource;
				Guid id = new Guid(linkButton2.CommandArgument);
				this.model_Llist = this.bll_Llist.GetModel(id);
				this.model_Llist.StatusCode = 1.ToString();
				this.model_Llist.CheckFlowCode = "";
				if (this.bll_Llist.Update(this.model_Llist))
				{
					MessageBox.ResponseScript(this, "alert('操作成功');CloseBox();");
				}
			}
			this.Bind();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00007AC9 File Offset: 0x00005CC9
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00007AD4 File Offset: 0x00005CD4
		private void BindDept()
		{
			DataSet deptList = this.bll_Llist.GetDeptList("a.TeacherNo ='" + base.UserName + "'");
			if (deptList != null && deptList.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in deptList.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.ddlDept.Items.Add(new ListItem(dataRow["DeptName"].ToString(), dataRow["DeptId"].ToString()));
				}
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00007BC4 File Offset: 0x00005DC4
		protected void btnCheckSubmit_Click(object sender, EventArgs e)
		{
			Guid id = new Guid(this.hfd_id.Value);
			this.model_Llist = this.bll_Llist.GetModel(id);
			string selectedValue = this.ddlDept.SelectedValue;
			List<YunEdu.Model.JC_TeacherDept> modelList = this.bll_dept.GetModelList("DeptId=" + selectedValue);
			this.model_range = this.bll_range.GetModelBDeptIdy(selectedValue);
			if (modelList.Count > 0 && this.model_range != null && this.bll_flowlist.ExistsFlowCode(this.model_range.FlowGroupId, "201"))
			{
				string text = modelList[0].DeptPath.Split(new char[]
				{
					'|'
				})[0];
				this.model_Llist.FlowGroupId = this.model_range.FlowGroupId;
				this.model_Llist.DeptId = text;
				this.model_Llist.DeptPath = text;
				this.model_Llist.CheckFlowCode = "201";
				this.model_Llist.StatusCode = 2.ToString();
				this.model_flow = this.bll_flow.GetModel(this.model_range.FlowGroupId);
				if (this.model_flow != null)
				{
					if (this.model_flow.IsEnable)
					{
						if (this.bll_Llist.Update(this.model_Llist))
						{
							string cname = new YunEdu.BLL.aspnet_Users().GetCName(this.model_Llist.Proposer);
							List<string> list = new List<string>();
							DataSet list2 = this.bll_checkUser.GetList(this.model_Llist.FlowGroupId, this.model_Llist.CheckFlowCode);
							if (list2 != null && list2.Tables[0].Rows.Count > 0)
							{
								foreach (object obj in list2.Tables[0].Rows)
								{
									DataRow dataRow = (DataRow)obj;
									list.Add(dataRow["UserName"].ToString());
								}
								QySendMessageApi qySendMessageApi = new QySendMessageApi();
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = cname + "申请请假";
								qyArticlesNews.description = string.Concat(new string[]
								{
									cname,
									"申请请假，请假时间为：",
									this.model_Llist.LeaveBegin.Value.ToString("yyyy-MM-dd "),
									"至",
									this.model_Llist.LeaveEnd.Value.ToString("yyyy-MM-dd ")
								});
								qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/leave.png";
								qyArticlesNews.url = string.Concat(new object[]
								{
									"http://",
									HttpContext.Current.Request.Url.Authority,
									"/m/teacherleave/m_leave_check_edit.html?id=",
									this.model_Llist.Id
								});
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的请假, "");
								qyNewsMessage.touser = string.Join("|", list);
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
							}
							MessageBox.ResponseScript(this, "alert('操作成功');CloseBox();");
						}
					}
					else
					{
						MessageBox.ResponseScript(this, "alert('请假流程未启用！');CloseBox();");
					}
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "alert('抱歉，您不能向该部门请假！');CloseBox();");
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00007FEC File Offset: 0x000061EC
		protected void ddlDept_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindDept();
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00007FF8 File Offset: 0x000061F8
		protected void btnWord_Click(object sender, EventArgs e)
		{
			Leave.BLL.Leave_list leave_list = new Leave.BLL.Leave_list();
			Leave.Model.Leave_list leave_list2 = new Leave.Model.Leave_list();
			Leave.BLL.Leave_check_record leave_check_record = new Leave.BLL.Leave_check_record();
			Leave.Model.Leave_check_record leave_check_record2 = new Leave.Model.Leave_check_record();
			Leave.BLL.Leave_Flow_list leave_Flow_list = new Leave.BLL.Leave_Flow_list();
			Leave.BLL.Leave_check_user leave_check_user = new Leave.BLL.Leave_check_user();
			Leave.Model.Leave_check_user leave_check_user2 = new Leave.Model.Leave_check_user();
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			YunEdu.Model.UserInfos userInfos2 = new YunEdu.Model.UserInfos();
			int num = 0;
			string text = "";
			string text2 = base.Server.MapPath("/") + "/TeacherLeave/temp/" + DateTime.Now.ToString("MMddHHmmssfff") + "/";
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					leave_list2 = leave_list.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					string text3 = "";
					string text4 = "";
					string text5 = "";
					string text6 = "";
					string text7 = "";
					string text8 = "";
					DateTime dateTime = DateTime.Now;
					if (!string.IsNullOrEmpty(leave_list2.Proposer.ToString()))
					{
						userInfos2 = userInfos.GetModelByUserId(leave_list2.Proposer);
						if (userInfos2 != null)
						{
							text3 = userInfos2.TName;
							text4 = ((userInfos2.Sex.ToString() == "1") ? "男" : "女");
							text5 = userInfos2.TeachingSubject.ToString();
						}
					}
					if (!string.IsNullOrEmpty(leave_list2.SubstituteTeacher.ToString()))
					{
						userInfos2 = userInfos.GetModelByUserId(leave_list2.SubstituteTeacher);
						if (userInfos2 != null)
						{
							text8 = userInfos2.TName;
						}
					}
					if (!string.IsNullOrEmpty(leave_list2.LeaveBegin.ToString()))
					{
						text6 = string.Format("{0:yyyy-MM-dd}", leave_list2.LeaveBegin);
					}
					if (!string.IsNullOrEmpty(leave_list2.LeaveEnd.ToString()))
					{
						text7 = string.Format("{0:yyyy-MM-dd}", leave_list2.LeaveEnd);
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
					stringBuilder.Append("<tr style='height:50px;'><td style='border-bottom: none;border-right: none;'>请假原因</td><td colspan='5' style='border-bottom: none;border-right: none;text-align:left;'>" + leave_list2.Reason + "</td></tr>");
					int num2 = Convert.ToDateTime(text7).Subtract(Convert.ToDateTime(text6)).Days + 1;
					stringBuilder.Append(string.Concat(new object[]
					{
						"<tr style='height:50px;'><td style='border-bottom: none;border-right: none;'>请假时间</td><td colspan='5' style='border-bottom: none;border-right: none;text-align:left;'>",
						text6,
						" 至 ",
						text7,
						"/\u3000总计 ",
						num2,
						"天</td></tr>"
					}));
					stringBuilder.Append(string.Concat(new string[]
					{
						"<tr style='height:50px;'><td style='border-bottom: none;border-right: none;'>代课老师</td><td style='border-bottom: none;border-right: none;'>",
						text8,
						"</td><td style='border-bottom: none;border-right: none;'>课节数</td><td colspan='3' style='border-bottom: none;border-right: none;'>",
						leave_list2.SubjectNum.ToString(),
						"</td></tr>"
					}));
					stringBuilder.Append("<tr style='height:50px;'><td style='border-bottom: none;border-right: none;'>销假时间</td>");
					if (leave_list2.StatusCode == Convert.ToString(6))
					{
						leave_check_record2 = leave_check_record.GetModel(leave_list2.Id, "601");
						stringBuilder.Append("<td colspan='5' style='border-bottom: none;border-right: none; text-align:left;'>" + string.Format("{0:yyyy-MM-dd}", leave_check_record2.LastEditTime) + "</td></tr>");
					}
					else
					{
						stringBuilder.Append("<td colspan='5' style='border-bottom: none;border-right: none; text-align:left;'></td></tr>");
					}
					DataTable dataTable = leave_Flow_list.GetList(" FlowGroupId='" + leave_list2.FlowGroupId + "'  AND FlowCode LIKE '2%' ORDER BY FlowCode").Tables[0];
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						stringBuilder.Append("<tr style='height:50px;'><td style='border-bottom: none;border-right: none;'>" + dataRow["FlowName"] + "</td>");
						leave_check_record2 = leave_check_record.GetModel(leave_list2.Id, dataRow["FlowCode"].ToString());
						if (leave_check_record2 != null)
						{
							string str = "";
							YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(leave_check_record2.LastEditor);
							if (model != null)
							{
								str = model.CName;
							}
							if (leave_check_record2.CheckResult)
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
					documentBuilder.Write(string.Format("{0:yyyy年MM月dd日}", dateTime));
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

		// Token: 0x0400005D RID: 93
		private Leave.BLL.Leave_list bll_Llist = new Leave.BLL.Leave_list();

		// Token: 0x0400005E RID: 94
		private Leave.Model.Leave_list model_Llist = new Leave.Model.Leave_list();

		// Token: 0x0400005F RID: 95
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000060 RID: 96
		private YunEdu.Model.aspnet_Membership model_membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000061 RID: 97
		private Leave.Model.Leave_check_record model_check_record = new Leave.Model.Leave_check_record();

		// Token: 0x04000062 RID: 98
		private Leave.BLL.Leave_check_record bll_check_record = new Leave.BLL.Leave_check_record();

		// Token: 0x04000063 RID: 99
		private YunEdu.BLL.JC_TeacherDept bll_dept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x04000064 RID: 100
		private Leave.Model.Leave_check_range model_range = new Leave.Model.Leave_check_range();

		// Token: 0x04000065 RID: 101
		private Leave.BLL.Leave_check_range bll_range = new Leave.BLL.Leave_check_range();

		// Token: 0x04000066 RID: 102
		private Leave.Model.Leave_check_user model_checkUser = new Leave.Model.Leave_check_user();

		// Token: 0x04000067 RID: 103
		private Leave.BLL.Leave_check_user bll_checkUser = new Leave.BLL.Leave_check_user();

		// Token: 0x04000068 RID: 104
		private Leave.BLL.Leave_Flow_list bll_flowlist = new Leave.BLL.Leave_Flow_list();

		// Token: 0x04000069 RID: 105
		private Leave.Model.Leave_Flow model_flow = new Leave.Model.Leave_Flow();

		// Token: 0x0400006A RID: 106
		private Leave.BLL.Leave_Flow bll_flow = new Leave.BLL.Leave_Flow();

		// Token: 0x0400006B RID: 107
		protected HtmlForm form1;

		// Token: 0x0400006C RID: 108
		protected Panel pnlSearch;

		// Token: 0x0400006D RID: 109
		protected TextBox txtLeaveTime;

		// Token: 0x0400006E RID: 110
		protected TextBox txtEnd;

		// Token: 0x0400006F RID: 111
		protected Label lblStatus;

		// Token: 0x04000070 RID: 112
		protected DropDownList ddlStatus;

		// Token: 0x04000071 RID: 113
		protected Button btnSearch;

		// Token: 0x04000072 RID: 114
		protected Button btnAdd;

		// Token: 0x04000073 RID: 115
		protected Button btnDel;

		// Token: 0x04000074 RID: 116
		protected Button btnWord;

		// Token: 0x04000075 RID: 117
		protected GridView gvInfo;

		// Token: 0x04000076 RID: 118
		protected Panel pnlPage;

		// Token: 0x04000077 RID: 119
		protected AspNetPager AspNetPager1;

		// Token: 0x04000078 RID: 120
		protected DropDownList ddlDept;

		// Token: 0x04000079 RID: 121
		protected Button btnCheckSubmit;

		// Token: 0x0400007A RID: 122
		protected HiddenField hfd_id;
	}
}
