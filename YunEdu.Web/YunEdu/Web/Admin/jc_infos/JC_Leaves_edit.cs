using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Web.Admin.sms;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000157 RID: 343
	public class JC_Leaves_edit : AdminCommonJC
	{
		// Token: 0x0600099D RID: 2461 RVA: 0x000CF9A4 File Offset: 0x000CDBA4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(7.ToString()))
			{
				throw new Exception("此功能仅限学生使用！");
			}
			if (base.Request.QueryString["action"] != null && base.Request.QueryString["ID"] != null)
			{
				this._act = base.Request.QueryString["action"].ToString();
				this._id = new Guid(base.Request.QueryString["ID"]);
			}
			if (!base.IsPostBack)
			{
				DataTable dt = this.bllDic.GetList("DictTypeId=64 and DictValue<>'3'").Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlLeaveType, dt, "", "DictText", "DictValue", "请假类型", "0");
				if (this._id != Guid.Empty)
				{
					this.ShowEditInfo(this._id);
					return;
				}
				this.ShowAddInfo();
			}
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x000CFAB0 File Offset: 0x000CDCB0
		private void ShowEditInfo(Guid id)
		{
			this.modeLeaves = this.bllLeaves.GetModel(id);
			if (this.modeLeaves != null)
			{
				YunEdu.Model.BM_Areas model = this.bllArea.GetModel(this.modeLeaves.SchoolColumnID.Value);
				if (model != null)
				{
					this.hidSchoolId.Value = this.modeLeaves.SchoolColumnID.ToString();
					this.lblSchool.Text = this.bllArea.GetModel(this.modeLeaves.SchoolColumnID.Value).AreaName;
				}
				YunEdu.Model.JC_TermInfos model2 = this.bllTermInfos.GetModel(this.modeLeaves.TermID);
				if (model2 != null)
				{
					this.lblTerm.Text = "[" + model2.SchoolYear + "]" + model2.TermName;
				}
				YunEdu.Model.JC_GradeInfos model3 = this.bllGradeInfos.GetModel(this.modeLeaves.GradeID);
				if (model3 != null)
				{
					this.lblGrade.Text = model3.GradeName;
				}
				YunEdu.Model.JC_ClassInfos model4 = this.bllClassInfos.GetModel(this.modeLeaves.ClassID);
				if (model4 != null)
				{
					this.lblClass.Text = model4.ClassName;
				}
				this.txtContents.Text = this.modeLeaves.LeaveReason;
				this.ddlLeaveType.SelectedValue = this.modeLeaves.LeaveTypeCode;
				this.txtBeginDate.Text = Convert.ToDateTime(this.modeLeaves.BeginTime).ToString("yyyy-MM-dd hh:mm");
				this.txtEndDate.Text = Convert.ToDateTime(this.modeLeaves.EndTime).ToString("yyyy-MM-dd hh:mm");
			}
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x000CFC70 File Offset: 0x000CDE70
		private void ShowAddInfo()
		{
			this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			this.lblSchool.Text = base.modelAreaUser.AreaName;
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			this.lblTerm.Text = "[" + jc_TermInfos.SchoolYear + "]" + jc_TermInfos.TermName;
			this.modeStudentInfos = this.bllStudentInfos.GetModel(new Guid(base.UserId));
			YunEdu.Model.JC_GradeInfos model = this.bllGradeInfos.GetModel(this.modeStudentInfos.GradeID);
			if (model != null)
			{
				this.lblGrade.Text = model.GradeName;
			}
			YunEdu.Model.JC_ClassInfos model2 = this.bllClassInfos.GetModel(this.modeStudentInfos.ClassID);
			if (model2 != null)
			{
				this.lblClass.Text = model2.ClassName;
			}
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x000CFD64 File Offset: 0x000CDF64
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (!(this._id != Guid.Empty) || !(this._act == CodeTable.ActionType.Edit.ToString()))
			{
				if (this._act == CodeTable.ActionType.Add.ToString())
				{
					this.modeStudentInfos = this.bllStudentInfos.GetModel(new Guid(base.UserId));
					YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
					this.modeLeaves.ID = Guid.NewGuid();
					this.modeLeaves.GradeID = this.modeStudentInfos.GradeID;
					this.modeLeaves.ClassID = this.modeStudentInfos.ClassID;
					this.modeLeaves.UserTypeCode = "4";
					this.modeLeaves.UserID = new Guid(base.UserId);
					this.modeLeaves.TermID = jc_TermInfos.ID;
					this.modeLeaves.SchoolColumnID = new int?(base.modelAreaUser.ColumnID);
					this.modeLeaves.SchoolColumnPath = base.modelAreaUser.ColumnPath;
					this.modeLeaves.LeaveTypeCode = this.ddlLeaveType.SelectedValue;
					this.modeLeaves.LeaveReason = this.txtContents.Text;
					this.modeLeaves.IsPass = false;
					this.modeLeaves.IsInnerNote = this.cbInner.Checked;
					this.modeLeaves.IsSmsNote = (this.rblSms.SelectedValue == "1");
					this.modeLeaves.BeginTime = new DateTime?(Convert.ToDateTime(this.txtBeginDate.Text));
					this.modeLeaves.EndTime = new DateTime?(Convert.ToDateTime(this.txtEndDate.Text));
					this.modeLeaves.SchoolYear = jc_TermInfos.SchoolYear;
					string text = string.Empty;
					if (this.bllLeaves.AddStudent(this.modeLeaves))
					{
						text = "alert('添加成功!');";
						YunEdu.Model.JC_ClassInfos model = this.bllClassInfos.GetModel(this.modeLeaves.ClassID);
						if (model != null && !string.IsNullOrEmpty(model.TeacherNo))
						{
							if (this.modeLeaves.IsInnerNote)
							{
								YunEdu.BLL.JC_Message jc_Message = new YunEdu.BLL.JC_Message();
								YunEdu.Model.UserInfos modelByUserNo = this.bllUserInfos.GetModelByUserNo(model.TeacherNo);
								if (modelByUserNo != null)
								{
									jc_Message.AddMessage(modelByUserNo.UserID, CodeTable.MessageType.qing_jia, this.modeLeaves.ID.ToString());
								}
							}
							QySendMessageApi qySendMessageApi = new QySendMessageApi();
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							DataTable dataTable = new YunEdu.BLL.aspnet_Modules_m().GetModule(CodeTable.AdminRoleLevel.Teacher.ToString(), base.modelAreaUser.ColumnID, "ModuleUrl like '/m/yun/m_Leaves_pass.html%'").Tables[0];
							if (dataTable.Rows.Count > 0)
							{
								qyArticlesNews.title = "请假申请";
								qyArticlesNews.description = model.ClassName + " " + this.modeStudentInfos.StudentName + "的请假申请。";
								qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/leave.jpg";
								string text2 = dataTable.Rows[0]["ParentModuleId"].ToString();
								string text3 = DESEncrypt.Encrypt(text2);
								qyArticlesNews.url = string.Concat(new object[]
								{
									HttpContext.Current.Request.Url.Authority,
									"/m/yun/m_Leaves_pass.html?t=",
									text3,
									"&MenuId=",
									text3,
									"&category=yun&ctlId=btnPass&id=",
									this.modeLeaves.ID
								});
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的请假, "");
								qyNewsMessage.touser = model.TeacherNo;
								qySendMessageApi.SendMessage(qyNewsMessage);
							}
							DataTable dataTable2 = new YunEdu.BLL.aspnet_Modules_m().GetModule(CodeTable.AdminRoleLevel.Parents.ToString(), base.modelAreaUser.ColumnID, "ModuleUrl like '/m/yun/m_Leaves_detail.html%'").Tables[0];
							if (dataTable2.Rows.Count > 0)
							{
								List<string> list = new List<string>();
								DataTable dataTable3 = this.bllFamily.GetListByStudentId(this.modeLeaves.UserID).Tables[0];
								if (dataTable3 != null && dataTable3.Rows.Count > 0)
								{
									foreach (object obj in dataTable3.Rows)
									{
										DataRow dataRow = (DataRow)obj;
										list.Add(dataRow["UserName"].ToString());
									}
								}
								qyArticlesNews.title = "请假申请";
								qyArticlesNews.description = model.ClassName + " " + this.modeStudentInfos.StudentName + "的请假申请。";
								qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/leave.jpg";
								string text4 = dataTable2.Rows[0]["ParentModuleId"].ToString();
								string text5 = DESEncrypt.Encrypt(text4);
								qyArticlesNews.url = string.Concat(new object[]
								{
									HttpContext.Current.Request.Url.Authority,
									"/m/yun/m_Leaves_detail.html?t=",
									text5,
									"&MenuId=",
									text5,
									"&category=yun&ctlId=btnDetail&id=",
									this.modeLeaves.ID
								});
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的请假, "");
								qyNewsMessage.touser = string.Join("|", list);
								qySendMessageApi.SendMessage(qyNewsMessage);
							}
							if (this.modeLeaves.IsSmsNote)
							{
								YunEdu.Model.UserInfos modelByUserNo2 = this.bllUserInfos.GetModelByUserNo(model.TeacherNo);
								if (modelByUserNo2.MobilePhone != "" && PageValidate.IsMobilePhone(DESEncrypt.Decrypt(modelByUserNo2.MobilePhone)))
								{
									string text6 = sms_send.PrepareSend(CodeTable.PaymentModule.Leave, "请假申请", base.modelAreaUser, base.UserId, modelByUserNo2.UserID.ToString(), modelByUserNo2.TName, DESEncrypt.Decrypt(modelByUserNo2.MobilePhone), this.modeStudentInfos.StudentName + "添加了一条请假申请：" + this.txtContents.Text);
									string text7 = text;
									text = string.Concat(new string[]
									{
										text7,
										"viewSmsSend('",
										base.Request.QueryString["MenuId"],
										"','",
										text6,
										"');"
									});
								}
								else
								{
									text += "closeEdit('refresh');";
								}
							}
							else
							{
								text += "closeEdit('refresh');";
							}
							MessageBox.ResponseScript(this, text);
							return;
						}
					}
					else
					{
						MessageBox.Show(this, "添加失败!");
					}
				}
				return;
			}
			this.modeLeaves = this.bllLeaves.GetModel(this._id);
			if (this.modeLeaves.IsPass)
			{
				MessageBox.ResponseScript(this, "alert('当前请假申请已经审核通过，不可修改!');closeEdit('refresh');");
				return;
			}
			this.modeLeaves.LeaveReason = this.txtContents.Text;
			this.modeLeaves.LeaveTypeCode = this.ddlLeaveType.SelectedValue;
			this.modeLeaves.BeginTime = new DateTime?(Convert.ToDateTime(this.txtBeginDate.Text));
			this.modeLeaves.EndTime = new DateTime?(Convert.ToDateTime(this.txtEndDate.Text));
			if (this.bllLeaves.UpdateLeaves(this.modeLeaves))
			{
				MessageBox.ResponseScript(this, "alert('修改成功!');closeEdit('refresh');");
				return;
			}
			MessageBox.ResponseScript(this, "alert('修改失败!');");
		}

		// Token: 0x0400127A RID: 4730
		private YunEdu.BLL.JC_Leaves bllLeaves = new YunEdu.BLL.JC_Leaves();

		// Token: 0x0400127B RID: 4731
		private YunEdu.BLL.JC_ClassInfos bllClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400127C RID: 4732
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400127D RID: 4733
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x0400127E RID: 4734
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x0400127F RID: 4735
		private YunEdu.BLL.JC_GradeInfos bllGradeInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001280 RID: 4736
		private YunEdu.BLL.JC_StudentInfos bllStudentInfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04001281 RID: 4737
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x04001282 RID: 4738
		private YunEdu.BLL.Site_Dictionary bllDic = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04001283 RID: 4739
		private YunEdu.Model.JC_Leaves modeLeaves = new YunEdu.Model.JC_Leaves();

		// Token: 0x04001284 RID: 4740
		private YunEdu.Model.JC_StudentInfos modeStudentInfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04001285 RID: 4741
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x04001286 RID: 4742
		private Guid _id;

		// Token: 0x04001287 RID: 4743
		protected HtmlForm form1;

		// Token: 0x04001288 RID: 4744
		protected Label lblSchool;

		// Token: 0x04001289 RID: 4745
		protected HiddenField hidSchoolId;

		// Token: 0x0400128A RID: 4746
		protected Label lblTerm;

		// Token: 0x0400128B RID: 4747
		protected Label lblGrade;

		// Token: 0x0400128C RID: 4748
		protected Label lblClass;

		// Token: 0x0400128D RID: 4749
		protected DropDownList ddlLeaveType;

		// Token: 0x0400128E RID: 4750
		protected CustomValidator CustomValidator1;

		// Token: 0x0400128F RID: 4751
		protected TextBox txtContents;

		// Token: 0x04001290 RID: 4752
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04001291 RID: 4753
		protected TextBox txtBeginDate;

		// Token: 0x04001292 RID: 4754
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04001293 RID: 4755
		protected TextBox txtEndDate;

		// Token: 0x04001294 RID: 4756
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04001295 RID: 4757
		protected RadioButtonList rblSms;

		// Token: 0x04001296 RID: 4758
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04001297 RID: 4759
		protected CheckBox cbInner;

		// Token: 0x04001298 RID: 4760
		protected Button btnSubmit;
	}
}
