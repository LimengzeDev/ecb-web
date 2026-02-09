using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Web.Admin.sms;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000183 RID: 387
	public class JC_StudentEvaluate_edit : AdminCommonJC
	{
		// Token: 0x06000AEE RID: 2798 RVA: 0x000EB534 File Offset: 0x000E9734
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class1.UserId = base.UserId;
				this.Area_Class1.UserName = base.UserName;
				this.Area_Class1.RoleLevel = base.RoleLevel;
				this.PalComment.Visible = false;
				if (base.modelAreaUser != null && base.modelAreaUser.ColumnDepth > 3 && base.RoleLevel.Contains(6.ToString()) && this.bllTermInfos.GetList("SchoolColumnId=" + base.modelAreaUser.ColumnID + " and IsCurrentTerm=1").Tables[0].Rows.Count < 1)
				{
					MessageBox.Show(this, "该学校没有当前学期!");
					this.btnSubmit.Visible = false;
				}
			}
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x000EB628 File Offset: 0x000E9828
		private void InitData(string ClassId)
		{
			if (ClassId == string.Empty)
			{
				return;
			}
			DataSet list = this.bllStudent.GetList(string.Format("ClassID='{0}'", ClassId));
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				this.PalComment.Visible = true;
				this.cblistStudent.DataSource = list;
				this.cblistStudent.DataBind();
				return;
			}
			this.PalComment.Visible = false;
			this.lblMsg.Text = "无学生数据!";
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x000EB6C4 File Offset: 0x000E98C4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.Area_Class1.CurrentColumnId == null)
			{
				MessageBox.Show(this, "请选择学校!");
				return;
			}
			List<string> list = new List<string>();
			for (int i = 0; i < this.cblistStudent.Items.Count; i++)
			{
				if (this.cblistStudent.Items[i].Selected && this.cblistStudent.Items[i].Value != string.Empty)
				{
					list.Add(this.cblistStudent.Items[i].Value);
				}
			}
			if (list.Count > 0)
			{
				YunEdu.Model.JC_GradeInfos model = this.bllGrade.GetModel(new Guid(this.Area_Class1.GradeId));
				this.Termid = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID.ToString();
				int num = 0;
				QySendMessageApi qySendMessageApi = new QySendMessageApi();
				StringBuilder stringBuilder = new StringBuilder();
				if (!string.IsNullOrEmpty(this.Termid))
				{
					foreach (string g in list)
					{
						this.modeStudentEvaluate.SchoolColumnID = this.Area_Class1.CurrentColumnId;
						this.modeStudentEvaluate.SchoolColumnPath = new YunEdu.BLL.BM_Areas().GetModel(this.Area_Class1.CurrentColumnId.Value).ColumnPath;
						this.modeStudentEvaluate.TermId = new Guid(this.Termid);
						this.modeStudentEvaluate.GradeId = new Guid(this.Area_Class1.GradeId);
						this.modeStudentEvaluate.ClassId = new Guid(this.Area_Class1.ClassId);
						this.modeStudentEvaluate.StudentId = new Guid(g);
						this.modeStudentEvaluate.TeacherId = new Guid(base.UserId);
						this.modeStudentEvaluate.EvaluateTime = new DateTime?(DateTime.Now);
						this.modeStudentEvaluate.TypeCode = new int?(Convert.ToInt32(this.ddlType.SelectedValue));
						this.modeStudentEvaluate.Contents = this.txtComment.Value;
						this.modeStudentEvaluate.SchoolYear = model.SchoolYear;
						this.modeStudentEvaluate.ID = Guid.NewGuid();
						if (this.bllStudentEvaluate.Add(this.modeStudentEvaluate))
						{
							num++;
							stringBuilder.Append("'");
							stringBuilder.Append(this.modeStudentEvaluate.StudentId);
							stringBuilder.Append("',");
							new YunEdu.BLL.JC_Message().AddMessage(this.modeStudentEvaluate.StudentId, CodeTable.MessageType.xuesheng_pingjia, this.modeStudentEvaluate.ID.ToString());
						}
					}
				}
				if (stringBuilder.ToString().Length > 0)
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					StringBuilder stringBuilder3 = new StringBuilder();
					string text = stringBuilder.ToString().Substring(0, stringBuilder.ToString().Length - 1);
					string cname = new YunEdu.BLL.aspnet_Users().GetCName(this.modeStudentEvaluate.TeacherId);
					string url = HttpContext.Current.Request.Url.Authority + "/m/yun/m_StudentEvaluate_detail.html?id=" + this.modeStudentEvaluate.ID;
					int num2 = 0;
					List<YunEdu.Model.aspnet_Users> modelList = new YunEdu.BLL.aspnet_Users().GetModelList(string.Format("UserId in ({0})", text));
					foreach (YunEdu.Model.aspnet_Users aspnet_Users in modelList)
					{
						num2++;
						stringBuilder2.Append(aspnet_Users.UserName);
						stringBuilder2.Append("|");
						DataSet list2 = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId='" + aspnet_Users.UserId + "'");
						if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
						{
							for (int j = 0; j < list2.Tables[0].Rows.Count; j++)
							{
								stringBuilder3.Append(list2.Tables[0].Rows[j]["UserName"] + "|");
							}
							if (num2 % 100 == 0 || num2 == modelList.Count)
							{
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = "学生评价";
								qyArticlesNews.description = cname + "发布了学生评价。";
								qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/evaluate.jpg";
								qyArticlesNews.url = url;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.孩子的档案, "");
								qyNewsMessage.touser = stringBuilder2.ToString().Substring(0, stringBuilder2.Length - 1);
								qySendMessageApi.SendMessage(qyNewsMessage);
								stringBuilder2.Clear();
								if (stringBuilder3.Length > 0)
								{
									qyArticlesNews.url = url;
									qyNewsMessage.news.articles.Add(qyArticlesNews);
									qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.孩子的教师, "");
									qyNewsMessage.touser = stringBuilder3.ToString().Substring(0, stringBuilder3.Length - 1);
									qySendMessageApi.SendMessage(qyNewsMessage);
									stringBuilder3.Clear();
								}
							}
						}
					}
					if (this.rblSms.SelectedValue == "1" && sms_send.IsSmsEnable(base.modelAreaUser))
					{
						DataSet list3 = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId in(" + text + ")");
						if (list3 != null && list3.Tables.Count > 0)
						{
							list3.Tables[0].Columns["TelPhone"].ColumnName = "Phone";
							string text2 = sms_send.PrepareSend(CodeTable.PaymentModule.StudentInfos, "学生评价", base.modelAreaUser, base.UserId, list3.Tables[0], cname + "添加了一条评价：" + this.txtComment.Value, false);
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", string.Concat(new string[]
							{
								"<script>viewSmsSend('",
								base.Request.QueryString["MenuId"],
								"','",
								text2,
								"');</script>"
							}));
						}
					}
				}
				if (num == list.Count && this.rblSms.SelectedValue != "1")
				{
					this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg12", "<script>alert('添加成功');CloseBox();</script>");
				}
			}
			else
			{
				MessageBox.Show(this, "请选择学生!");
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>$('#divLoading').hide();</script>");
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x000EBE54 File Offset: 0x000EA054
		protected void Area_Class1_ClassSelectChanged(object sender, EventArgs e)
		{
			this.lblMsg.Text = "";
			if (this.Area_Class1.ClassId != "")
			{
				this.InitData(this.Area_Class1.ClassId);
			}
		}

		// Token: 0x0400167A RID: 5754
		private string Termid = string.Empty;

		// Token: 0x0400167B RID: 5755
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400167C RID: 5756
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x0400167D RID: 5757
		private YunEdu.Model.JC_GradeInfos modeGradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x0400167E RID: 5758
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0400167F RID: 5759
		private YunEdu.BLL.JC_StudentEvaluate bllStudentEvaluate = new YunEdu.BLL.JC_StudentEvaluate();

		// Token: 0x04001680 RID: 5760
		private YunEdu.Model.JC_StudentEvaluate modeStudentEvaluate = new YunEdu.Model.JC_StudentEvaluate();

		// Token: 0x04001681 RID: 5761
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04001682 RID: 5762
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001683 RID: 5763
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001684 RID: 5764
		protected HtmlForm form1;

		// Token: 0x04001685 RID: 5765
		protected Panel PnlAdminTop;

		// Token: 0x04001686 RID: 5766
		protected Area_Class Area_Class1;

		// Token: 0x04001687 RID: 5767
		protected DropDownList ddlType;

		// Token: 0x04001688 RID: 5768
		protected Label lblMsg;

		// Token: 0x04001689 RID: 5769
		protected Panel PalComment;

		// Token: 0x0400168A RID: 5770
		protected CheckBoxList cblistStudent;

		// Token: 0x0400168B RID: 5771
		protected HtmlTextArea txtComment;

		// Token: 0x0400168C RID: 5772
		protected RadioButtonList rblSms;

		// Token: 0x0400168D RID: 5773
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x0400168E RID: 5774
		protected Button btnSubmit;
	}
}
