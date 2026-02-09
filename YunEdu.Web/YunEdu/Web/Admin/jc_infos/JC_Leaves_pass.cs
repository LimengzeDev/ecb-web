using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000159 RID: 345
	public class JC_Leaves_pass : AdminCommonJC
	{
		// Token: 0x060009AC RID: 2476 RVA: 0x000D0D54 File Offset: 0x000CEF54
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				this.id = base.Request.QueryString["ID"];
				string a = base.Request.QueryString["action"];
				if (!base.IsPostBack)
				{
					this.modelLeaves = this.bllLeaves.GetModel(new Guid(this.id));
					if (this.modelLeaves != null)
					{
						if (a == CodeTable.ActionType.View.ToString())
						{
							this.InitViewPage(this.modelLeaves);
							return;
						}
						this.InitAuditPage(this.modelLeaves);
						return;
					}
				}
				return;
			}
			throw new Exception("参数错误！");
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x000D0E18 File Offset: 0x000CF018
		private void InitViewPage(YunEdu.Model.JC_Leaves model)
		{
			this.trAction.Visible = false;
			this.lblName.Text = this.bllUser.GetCName(model.UserID);
			YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(model.GradeID);
			if (model2 != null)
			{
				this.lblGrade.Text = model2.GradeName;
			}
			YunEdu.Model.JC_ClassInfos model3 = new YunEdu.BLL.JC_ClassInfos().GetModel(model.ClassID);
			if (model3 != null)
			{
				this.lblClass.Text = model3.ClassName;
			}
			DataTable dataTable = this.bllDic.GetList("DictTypeId=64").Tables[0];
			DataRow[] array = dataTable.Select(string.Format("DictTypeId=64 and DictValue='{0}'", model.LeaveTypeCode));
			this.lblLeaveType.Text = array[0]["DictText"].ToString();
			this.lblReason.Text = model.LeaveReason;
			this.lblBegin.Text = model.BeginTime.Value.ToString("yyyy-MM-dd hh:mm");
			this.lblEnd.Text = model.EndTime.Value.ToString("yyyy-MM-dd hh:mm");
			if (model.IsPassBy != Guid.Empty)
			{
				this.lblResult.Text = (model.IsPass ? "通过" : "不通过");
				this.lblPassBy.Text = this.bllUser.GetCName(model.IsPassBy);
				this.lblPassDate.Text = model.IsPassDate.Value.ToString("yyyy-MM-dd hh:mm");
			}
			this.bllRead.ReadMessage(CodeTable.MessageType.qing_jia, model.ID.ToString(), new Guid(base.UserId));
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x000D0FEC File Offset: 0x000CF1EC
		private void InitAuditPage(YunEdu.Model.JC_Leaves model)
		{
			this.trResult.Visible = false;
			this.trPassBy.Visible = false;
			this.trPassDate.Visible = false;
			YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(model.GradeID);
			if (model2 != null)
			{
				this.lblGrade.Text = model2.GradeName;
			}
			YunEdu.Model.JC_ClassInfos model3 = new YunEdu.BLL.JC_ClassInfos().GetModel(model.ClassID);
			if (model3 != null)
			{
				this.lblClass.Text = model3.ClassName;
			}
			DataTable dataTable = this.bllDic.GetList("DictTypeId=64").Tables[0];
			DataRow[] array = dataTable.Select(string.Format("DictTypeId=64 and DictValue='{0}'", model.LeaveTypeCode));
			this.lblLeaveType.Text = array[0]["DictText"].ToString();
			this.lblReason.Text = model.LeaveReason;
			this.lblBegin.Text = model.BeginTime.Value.ToString("yyyy-MM-dd hh:mm");
			this.lblEnd.Text = model.EndTime.Value.ToString("yyyy-MM-dd hh:mm");
			if (model.IsPassBy != Guid.Empty)
			{
				this.trAction.Visible = false;
			}
			this.bllRead.ReadMessage(CodeTable.MessageType.qing_jia, model.ID.ToString(), new Guid(base.UserId));
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x000D1164 File Offset: 0x000CF364
		private void SendWeiXinMessage(YunEdu.Model.JC_Leaves model)
		{
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			YunEdu.BLL.aspnet_Modules_m aspnet_Modules_m = new YunEdu.BLL.aspnet_Modules_m();
			QyNewsMessage qyNewsMessage = new QyNewsMessage();
			QyArticlesNews qyArticlesNews = new QyArticlesNews();
			YunEdu.BLL.JC_FamilyInfos jc_FamilyInfos = new YunEdu.BLL.JC_FamilyInfos();
			DataTable dataTable = aspnet_Modules_m.GetModule(CodeTable.AdminRoleLevel.Students.ToString(), base.modelAreaUser.ColumnID, "ModuleUrl like '/m/yun/m_Leaves_detail.html%'").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				string text = dataTable.Rows[0]["ParentModuleId"].ToString();
				string text2 = DESEncrypt.Encrypt(text);
				string userName = this.bllUser.GetModel(model.UserID).UserName;
				qyArticlesNews.title = (model.IsPass ? "请假审核通过!" : "请假审核不通过");
				qyArticlesNews.description = "你的请假申请已审核，审核结果为" + (model.IsPass ? "通过" : "不通过") + "。";
				qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/leave.jpg";
				qyArticlesNews.url = string.Concat(new object[]
				{
					base.Request.Url.Authority,
					"/m/yun/m_Leaves_detail.html?t=",
					text2,
					"&MenuId=",
					text2,
					"&category=yun&ctlId=btnDetail&id=",
					model.ID
				});
				qyNewsMessage.news.articles.Add(qyArticlesNews);
				qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的请假, "");
				qyNewsMessage.touser = userName;
				qyNewsMessage.toparty = null;
				qyNewsMessage.totag = null;
				qySendMessageApi.SendMessage(qyNewsMessage);
			}
			DataTable dataTable2 = aspnet_Modules_m.GetModule(CodeTable.AdminRoleLevel.Parents.ToString(), base.modelAreaUser.ColumnID, "ModuleUrl like '/m/yun/m_Leaves_detail.html%'").Tables[0];
			if (dataTable2.Rows.Count > 0)
			{
				List<string> list = new List<string>();
				DataTable dataTable3 = jc_FamilyInfos.GetListByStudentId(model.UserID).Tables[0];
				if (dataTable3 != null && dataTable3.Rows.Count > 0)
				{
					foreach (object obj in dataTable3.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						list.Add(dataRow["UserName"].ToString());
					}
				}
				qyArticlesNews.title = (model.IsPass ? "请假审核通过!" : "请假审核不通过");
				qyArticlesNews.description = string.Concat(new string[]
				{
					"您的小孩",
					this.bllUser.GetCName(model.UserID),
					"的请假申请已审核，审核结果为",
					model.IsPass ? "通过" : "不通过",
					"。"
				});
				qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/leave.jpg";
				string text3 = dataTable2.Rows[0]["ParentModuleId"].ToString();
				string text4 = DESEncrypt.Encrypt(text3);
				qyArticlesNews.url = string.Concat(new object[]
				{
					base.Request.Url.Authority,
					"/m/yun/m_Leaves_detail.html?t=",
					text4,
					"&MenuId=",
					text4,
					"&category=yun&ctlId=btnDetail&id=",
					model.ID
				});
				qyNewsMessage.news.articles.Add(qyArticlesNews);
				qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的请假, "");
				qyNewsMessage.touser = string.Join("|", list);
				qySendMessageApi.SendMessage(qyNewsMessage);
			}
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x000D1550 File Offset: 0x000CF750
		protected void btnPass_Click(object sender, EventArgs e)
		{
			this.modelLeaves = this.bllLeaves.GetModel(new Guid(this.id));
			if (this.modelLeaves == null)
			{
				MessageBox.ResponseScript(this, "alert('要审核的信息不存在!');closeEdit('refresh');");
				return;
			}
			this.modelLeaves.IsPass = true;
			this.modelLeaves.IsPassBy = new Guid(base.UserId);
			this.modelLeaves.IsPassDate = new DateTime?(DateTime.Now);
			if (this.bllLeaves.Update(this.modelLeaves))
			{
				this.bllMsg.AddMessage(this.modelLeaves.UserID, CodeTable.MessageType.qing_jia, this.modelLeaves.ID.ToString());
				this.SendWeiXinMessage(this.modelLeaves);
				MessageBox.ResponseScript(this, "alert('审核成功!');closeEdit('refresh');");
				return;
			}
			MessageBox.ResponseScript(this, "alert('审核失败!');");
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x000D1630 File Offset: 0x000CF830
		protected void btnUnPassed_Click(object sender, EventArgs e)
		{
			this.modelLeaves = this.bllLeaves.GetModel(new Guid(this.id));
			if (this.modelLeaves == null)
			{
				MessageBox.ResponseScript(this, "alert('要审核的信息不存在!');closeEdit('refresh');");
				return;
			}
			this.modelLeaves.IsPass = false;
			this.modelLeaves.IsPassBy = new Guid(base.UserId);
			this.modelLeaves.IsPassDate = new DateTime?(DateTime.Now);
			if (this.bllLeaves.Update(this.modelLeaves))
			{
				this.bllMsg.AddMessage(this.modelLeaves.UserID, CodeTable.MessageType.qing_jia, this.modelLeaves.ID.ToString());
				this.SendWeiXinMessage(this.modelLeaves);
				MessageBox.ResponseScript(this, "alert('审核成功!');closeEdit('refresh');");
				return;
			}
			MessageBox.ResponseScript(this, "alert('审核失败!');");
		}

		// Token: 0x040012B1 RID: 4785
		private YunEdu.BLL.JC_Leaves bllLeaves = new YunEdu.BLL.JC_Leaves();

		// Token: 0x040012B2 RID: 4786
		private YunEdu.Model.JC_Leaves modelLeaves = new YunEdu.Model.JC_Leaves();

		// Token: 0x040012B3 RID: 4787
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x040012B4 RID: 4788
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040012B5 RID: 4789
		private YunEdu.BLL.Site_Dictionary bllDic = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040012B6 RID: 4790
		private YunEdu.BLL.JC_Message bllMsg = new YunEdu.BLL.JC_Message();

		// Token: 0x040012B7 RID: 4791
		private YunEdu.BLL.JC_MessageRead bllRead = new YunEdu.BLL.JC_MessageRead();

		// Token: 0x040012B8 RID: 4792
		private string id;

		// Token: 0x040012B9 RID: 4793
		protected HtmlForm form1;

		// Token: 0x040012BA RID: 4794
		protected Label lblName;

		// Token: 0x040012BB RID: 4795
		protected Label lblGrade;

		// Token: 0x040012BC RID: 4796
		protected Label lblClass;

		// Token: 0x040012BD RID: 4797
		protected Label lblLeaveType;

		// Token: 0x040012BE RID: 4798
		protected Label lblBegin;

		// Token: 0x040012BF RID: 4799
		protected Label lblEnd;

		// Token: 0x040012C0 RID: 4800
		protected Label lblReason;

		// Token: 0x040012C1 RID: 4801
		protected HtmlTableRow trResult;

		// Token: 0x040012C2 RID: 4802
		protected Label lblResult;

		// Token: 0x040012C3 RID: 4803
		protected HtmlTableRow trPassBy;

		// Token: 0x040012C4 RID: 4804
		protected Label lblPassBy;

		// Token: 0x040012C5 RID: 4805
		protected HtmlTableRow trPassDate;

		// Token: 0x040012C6 RID: 4806
		protected Label lblPassDate;

		// Token: 0x040012C7 RID: 4807
		protected HtmlTableRow trAction;

		// Token: 0x040012C8 RID: 4808
		protected Button btnPassed;

		// Token: 0x040012C9 RID: 4809
		protected Button btnUnPassed;
	}
}
