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
using Trip.BLL;
using Trip.Common;
using Trip.Model;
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

namespace Trip.Web.TeacherTrip
{
	// Token: 0x0200000D RID: 13
	public class Trip_list : AdminCommonJC
	{
		// Token: 0x06000035 RID: 53 RVA: 0x0000778C File Offset: 0x0000598C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.StatusCode));
				this.Bind();
				this.BindDept();
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000077CC File Offset: 0x000059CC
		private void Bind()
		{
			string where = this.GetWhere();
			string text = " Trip_list a left join Trip_Flow_list b on a.FlowGroupId = b.FlowGroupId and a.CheckFlowCode = b.FlowCode";
			string showField = "a.* ,b.FlowName";
			string orderField = " CreateTime desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00007844 File Offset: 0x00005A44
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.ColumnId =" + base.modelAreaUser.ColumnID);
			stringBuilder.Append(" and a.Proposer = '" + base.UserId + "'");
			if (this.txtTripTime.Text != "")
			{
				DateTime minValue = DateTime.MinValue;
				if (DateTime.TryParse(this.txtTripTime.Text, out minValue))
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						" and a.TripBegin < '",
						minValue,
						"' and  '",
						minValue,
						"'  < a.TripEnd   "
					}));
				}
			}
			if (this.ddlStatus.SelectedValue != "")
			{
				stringBuilder.AppendFormat(" and a.StatusCode={0}", DataSecurity.FilteSQLStrAll(this.ddlStatus.SelectedValue));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00007956 File Offset: 0x00005B56
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00007960 File Offset: 0x00005B60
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
						MessageBox.ResponseScript(this, "alert('不能删除进行审核的出差！');CloseBox();");
					}
				}
			}
			this.Bind();
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00007A7C File Offset: 0x00005C7C
		protected void gvInfo_RowCommand(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = (Label)e.Row.FindControl("lblProposer");
				Label label2 = (Label)e.Row.FindControl("lblTripTime");
				Label label3 = (Label)e.Row.FindControl("lblSubstituteTeacher");
				Label label4 = (Label)e.Row.FindControl("lblStatus");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("hplCheckFlowCode");
				HyperLink hyperLink2 = (HyperLink)e.Row.FindControl("btnEdit");
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnCannel");
				HyperLink hyperLink3 = (HyperLink)e.Row.FindControl("btnSubmit");
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_Llist = this.bll_Llist.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_Llist != null)
				{
					this.model_membership = this.bll_membership.GetModel(this.model_Llist.Proposer);
					if (this.model_membership != null)
					{
						label.Text = this.model_membership.CName;
						label2.Text = " " + string.Format("{0:yyyy-MM-dd }", this.model_Llist.TripBegin) + "  到  " + string.Format("{0:yyyy-MM-dd }", this.model_Llist.TripEnd);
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

		// Token: 0x0600003B RID: 59 RVA: 0x00007D97 File Offset: 0x00005F97
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00007DA4 File Offset: 0x00005FA4
		protected void gvInfo_RowCommand1(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "btnCannel")
			{
				LinkButton linkButton = (LinkButton)e.CommandSource;
				Guid id = new Guid(linkButton.CommandArgument);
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

		// Token: 0x0600003D RID: 61 RVA: 0x00007E4A File Offset: 0x0000604A
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00007E54 File Offset: 0x00006054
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

		// Token: 0x0600003F RID: 63 RVA: 0x00007F44 File Offset: 0x00006144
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
								qyArticlesNews.title = cname + "申请出差";
								qyArticlesNews.description = string.Concat(new string[]
								{
									cname,
									"申请出差，出差时间为：",
									this.model_Llist.TripBegin.Value.ToString("yyyy-MM-dd "),
									"至",
									this.model_Llist.TripEnd.Value.ToString("yyyy-MM-dd ")
								});
								qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/Trip.png";
								qyArticlesNews.url = string.Concat(new object[]
								{
									"http://",
									HttpContext.Current.Request.Url.Authority,
									"/m/teacherTrip/m_Trip_check_edit.html?id=",
									this.model_Llist.Id
								});
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.孩子的教师, "");
								qyNewsMessage.touser = string.Join("|", list);
								QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
							}
							MessageBox.ResponseScript(this, "alert('操作成功');CloseBox();");
						}
					}
					else
					{
						MessageBox.ResponseScript(this, "alert('出差流程未启用！');CloseBox();");
					}
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "alert('抱歉，您不能向该部门出差！');CloseBox();");
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000835C File Offset: 0x0000655C
		protected void ddlDept_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindDept();
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00008368 File Offset: 0x00006568
		protected void btnWord_Click(object sender, EventArgs e)
		{
			Trip.BLL.Trip_list trip_list = new Trip.BLL.Trip_list();
			Trip.Model.Trip_list trip_list2 = new Trip.Model.Trip_list();
			Trip.BLL.Trip_check_record trip_check_record = new Trip.BLL.Trip_check_record();
			Trip.Model.Trip_check_record trip_check_record2 = new Trip.Model.Trip_check_record();
			Trip.BLL.Trip_Flow_list trip_Flow_list = new Trip.BLL.Trip_Flow_list();
			Trip.BLL.Trip_check_user trip_check_user = new Trip.BLL.Trip_check_user();
			Trip.Model.Trip_check_user trip_check_user2 = new Trip.Model.Trip_check_user();
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			YunEdu.Model.UserInfos userInfos2 = new YunEdu.Model.UserInfos();
			int num = 0;
			string text = "";
			string text2 = base.Server.MapPath("/") + "/TeacherTrip/temp/" + DateTime.Now.ToString("MMddHHmmssfff") + "/";
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					trip_list2 = trip_list.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					string text3 = "";
					string text4 = "";
					string text5 = "";
					DateTime dateTime = DateTime.Now;
					if (!string.IsNullOrEmpty(trip_list2.Proposer.ToString()))
					{
						userInfos2 = userInfos.GetModelByUserId(trip_list2.Proposer);
						if (userInfos2 != null)
						{
							text3 = userInfos2.TName;
							string text6 = (userInfos2.Sex.ToString() == "1") ? "男" : "女";
							string text7 = userInfos2.TeachingSubject.ToString();
						}
					}
					if (!string.IsNullOrEmpty(trip_list2.SubstituteTeacher.ToString()))
					{
						userInfos2 = userInfos.GetModelByUserId(trip_list2.SubstituteTeacher);
						if (userInfos2 != null)
						{
							string tname = userInfos2.TName;
						}
					}
					if (!string.IsNullOrEmpty(trip_list2.TripBegin.ToString()))
					{
						text4 = string.Format("{0:yyyy-MM-dd}", trip_list2.TripBegin);
					}
					if (!string.IsNullOrEmpty(trip_list2.TripEnd.ToString()))
					{
						text5 = string.Format("{0:yyyy-MM-dd}", trip_list2.TripEnd);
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
					stringBuilder.Append("<tr style='height:50px;'><td style='border-bottom: none;border-right: none;'>事由</td><td style='border-bottom: none;border-right: none; text-align:left;'>" + trip_list2.Reason + "</td></tr>");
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
						trip_list2.Address,
						"</td></tr>"
					}));
					DataTable dataTable = trip_Flow_list.GetList(" FlowGroupId='" + trip_list2.FlowGroupId + "'  AND FlowCode LIKE '2%' ORDER BY FlowCode").Tables[0];
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						stringBuilder.Append("<tr style='height:50px;'><td style='border-bottom: none;border-right: none;'>" + dataRow["FlowName"] + "意见</td>");
						trip_check_record2 = trip_check_record.GetModel(trip_list2.Id, dataRow["FlowCode"].ToString());
						if (trip_check_record2 != null)
						{
							string str = "";
							YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(trip_check_record2.LastEditor);
							if (model != null)
							{
								str = model.CName;
							}
							if (trip_check_record2.CheckResult)
							{
								stringBuilder.Append("<td style='border-bottom: none;border-right: none;text-align:left;'> 同意\u3000 " + str + "</td>");
							}
							else
							{
								stringBuilder.Append("<td style='border-bottom: none;border-right: none;text-align:left;'> 不同意\u3000 " + str + " </td>");
							}
							dateTime = Convert.ToDateTime(dataRow["LastEditTime"]);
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
					documentBuilder.Write(string.Format("{0:yyyy年MM月dd日}", dateTime));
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

		// Token: 0x04000071 RID: 113
		private Trip.BLL.Trip_list bll_Llist = new Trip.BLL.Trip_list();

		// Token: 0x04000072 RID: 114
		private Trip.Model.Trip_list model_Llist = new Trip.Model.Trip_list();

		// Token: 0x04000073 RID: 115
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000074 RID: 116
		private YunEdu.Model.aspnet_Membership model_membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000075 RID: 117
		private Trip.Model.Trip_check_record model_check_record = new Trip.Model.Trip_check_record();

		// Token: 0x04000076 RID: 118
		private Trip.BLL.Trip_check_record bll_check_record = new Trip.BLL.Trip_check_record();

		// Token: 0x04000077 RID: 119
		private YunEdu.BLL.JC_TeacherDept bll_dept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x04000078 RID: 120
		private Trip.Model.Trip_check_range model_range = new Trip.Model.Trip_check_range();

		// Token: 0x04000079 RID: 121
		private Trip.BLL.Trip_check_range bll_range = new Trip.BLL.Trip_check_range();

		// Token: 0x0400007A RID: 122
		private Trip.Model.Trip_check_user model_checkUser = new Trip.Model.Trip_check_user();

		// Token: 0x0400007B RID: 123
		private Trip.BLL.Trip_check_user bll_checkUser = new Trip.BLL.Trip_check_user();

		// Token: 0x0400007C RID: 124
		private Trip.BLL.Trip_Flow_list bll_flowlist = new Trip.BLL.Trip_Flow_list();

		// Token: 0x0400007D RID: 125
		private Trip.Model.Trip_Flow model_flow = new Trip.Model.Trip_Flow();

		// Token: 0x0400007E RID: 126
		private Trip.BLL.Trip_Flow bll_flow = new Trip.BLL.Trip_Flow();

		// Token: 0x0400007F RID: 127
		protected HtmlForm form1;

		// Token: 0x04000080 RID: 128
		protected Panel pnlSearch;

		// Token: 0x04000081 RID: 129
		protected TextBox txtTripTime;

		// Token: 0x04000082 RID: 130
		protected TextBox txtEnd;

		// Token: 0x04000083 RID: 131
		protected Label lblStatus;

		// Token: 0x04000084 RID: 132
		protected DropDownList ddlStatus;

		// Token: 0x04000085 RID: 133
		protected Button btnSearch;

		// Token: 0x04000086 RID: 134
		protected Button btnAdd;

		// Token: 0x04000087 RID: 135
		protected Button btnDel;

		// Token: 0x04000088 RID: 136
		protected Button btnWord;

		// Token: 0x04000089 RID: 137
		protected GridView gvInfo;

		// Token: 0x0400008A RID: 138
		protected Panel pnlPage;

		// Token: 0x0400008B RID: 139
		protected AspNetPager AspNetPager1;

		// Token: 0x0400008C RID: 140
		protected DropDownList ddlDept;

		// Token: 0x0400008D RID: 141
		protected Button btnCheckSubmit;

		// Token: 0x0400008E RID: 142
		protected HiddenField hfd_id;
	}
}
