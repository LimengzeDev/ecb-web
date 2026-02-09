using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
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
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000155 RID: 341
	public class JC_Homeworks_edit : AdminCommonJC
	{
		// Token: 0x0600098C RID: 2444 RVA: 0x000CE1DC File Offset: 0x000CC3DC
		protected void Page_Load(object sender, EventArgs e)
		{
			this._act = base.Request.QueryString["action"].ToString();
			if (base.Request.QueryString["ID"] != null)
			{
				this._id = new Guid(base.Request.QueryString["ID"]);
			}
			else if (base.Request.QueryString["action"] == CodeTable.ActionType.Add.ToString())
			{
				this._UserId = new Guid(base.UserId);
			}
			if (!base.RoleLevel.Contains(6.ToString()))
			{
				throw new Exception("只有教师才可添加作业！");
			}
			if (!base.IsPostBack)
			{
				if (this._id != Guid.Empty)
				{
					this.ShowInfo(this._id);
					return;
				}
				this.ShowInfo(this._UserId);
			}
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x000CE2D0 File Offset: 0x000CC4D0
		private void ShowInfo(Guid ID)
		{
			try
			{
				if (this._act == CodeTable.ActionType.Add.ToString())
				{
					if (this.bllUserInfos.GetList(string.Format("UserID='{0}'", ID)).Tables[0].Rows.Count == 0)
					{
						base.Response.Write("<font size=3 color=\"red\">当前用户不是教师,无权添加作业!</font>");
						base.Response.End();
					}
					string text = this.bllUserInfos.GetList(string.Format("UserID='{0}'", ID)).Tables[0].Rows[0]["ColumnId"].ToString();
					this.hidSchoolId.Value = text;
					this.lblSchool.Text = this.bllArea.GetList("ColumnID=" + text).Tables[0].Rows[0]["AreaName"].ToString();
					this.lblTerm.Text = this.bllTermInfos.GetList("SchoolColumnId=" + text + " and IsCurrentTerm=1").Tables[0].Rows[0]["FullTermName"].ToString();
					DataTable dt = new YunEdu.BLL.JC_Subjects().GetTeachGrade(int.Parse(text), base.UserName).Tables[0];
					GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "GradeName", "ID", "请选择年级", "0");
				}
				else if (this._act == CodeTable.ActionType.Edit.ToString())
				{
					this.modeHomeworks = this.bllHomeworks.GetModel(ID);
					this.hidSchoolId.Value = this.modeHomeworks.SchoolColumnID.ToString();
					this.lblSchool.Text = this.bllArea.GetList("ColumnID=" + this.modeHomeworks.SchoolColumnID).Tables[0].Rows[0]["AreaName"].ToString();
					this.lblTerm.Text = this.bllTermInfos.GetList(string.Format("ID='{0}'", this.modeHomeworks.TermID)).Tables[0].Rows[0]["FullTermName"].ToString();
					this.ddlGrade.Items.Clear();
					this.ddlGrade.Items.Add(new ListItem(this.bllGradeInfos.GetList(string.Format("ID='{0}'", this.modeHomeworks.GradeID)).Tables[0].Rows[0]["GradeName"].ToString()));
					this.ddlGrade.Enabled = false;
					this.ddlClass.Items.Clear();
					this.ddlClass.Items.Add(new ListItem(this.bllClassInfos.GetList(string.Format("ID='{0}'", this.modeHomeworks.ClassID), "*", "OrderId").Tables[0].Rows[0]["ClassName"].ToString()));
					this.ddlClass.Enabled = false;
					this.ddlSubject.Items.Clear();
					this.ddlSubject.Items.Add(GetRecordByPageOrder.GetModel("JC_Homeworks a left join Site_Dictionary b on a.SubjectCode=b.DictValue and b.DictTypeId=28", "b.DictText", "", null).Tables[0].Rows[0]["DictText"].ToString());
					this.ddlSubject.Enabled = false;
					this.txtContents.Text = this.modeHomeworks.Contents;
					this.txtFinishDate.Text = ((this.modeHomeworks.FinishDate == null) ? "" : this.modeHomeworks.FinishDate.Value.ToString("yyyy-MM-dd"));
					this.hidImgList.Value = this.modeHomeworks.Pictures + "|";
				}
			}
			catch (Exception)
			{
				MessageBox.Show(this, "初始化失败");
			}
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x000CE780 File Offset: 0x000CC980
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			List<string> list = new List<string>();
			if (!string.IsNullOrEmpty(this.hidImgList.Value))
			{
				string[] array = this.hidImgList.Value.Split(new char[]
				{
					'|'
				}, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array)
				{
					string path = base.Server.MapPath(text);
					if (File.Exists(path))
					{
						string extension = Path.GetExtension(path);
						if (extension == ".gif" || extension == ".jpg" || extension == ".png")
						{
							list.Add(text);
						}
					}
				}
			}
			if (this._id != Guid.Empty && this._act == CodeTable.ActionType.Edit.ToString())
			{
				this.modeHomeworks = this.bllHomeworks.GetModel(this._id);
				this.modeHomeworks.Contents = this.txtContents.Text;
				this.modeHomeworks.FinishDate = new DateTime?(Convert.ToDateTime(this.txtFinishDate.Text));
				if (list.Count > 0)
				{
					this.modeHomeworks.Pictures = string.Join("|", list);
				}
				if (this.bllHomeworks.Update(this.modeHomeworks))
				{
					MessageBox.ShowAndRedirect(this, "保存成功", "JC_Homeworks_list.aspx?&MenuId=" + base.Request.QueryString["MenuId"]);
					return;
				}
			}
			else if (this._act == CodeTable.ActionType.Add.ToString())
			{
				this.modeHomeworks.ID = Guid.NewGuid();
				this.modeHomeworks.UserID = new Guid(base.UserId);
				this.modeHomeworks.Contents = this.txtContents.Text;
				this.modeHomeworks.NoteDate = new DateTime?(DateTime.Now);
				this.modeHomeworks.FinishDate = new DateTime?(Convert.ToDateTime(this.txtFinishDate.Text));
				if (list.Count > 0)
				{
					this.modeHomeworks.Pictures = string.Join("|", list);
				}
				this.modeHomeworks.TermID = new Guid(this.bllTermInfos.GetList("SchoolColumnId=" + this.hidSchoolId.Value + " and IsCurrentTerm=1").Tables[0].Rows[0]["ID"].ToString());
				this.modeHomeworks.GradeID = new Guid(this.ddlGrade.SelectedValue);
				this.modeHomeworks.ClassID = new Guid(this.ddlClass.SelectedValue);
				this.modeHomeworks.SubjectCode = this.ddlSubject.SelectedValue;
				this.modeHomeworks.SchoolColumnID = new int?(Convert.ToInt32(this.hidSchoolId.Value));
				this.modeHomeworks.SchoolColumnPath = this.bllUserInfos.GetList(string.Format("ColumnId={0}", this.hidSchoolId.Value)).Tables[0].Rows[0]["ColumnPath"].ToString();
				this.modeHomeworks.SchoolYear = base.ModelTermInfos(this.hidSchoolId.Value).SchoolYear;
				YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
				string text2 = site_Dictionary.GetList("DictTypeId=28 and DictValue=" + this.modeHomeworks.SubjectCode).Tables[0].Rows[0]["DictText"].ToString();
				string cname = new YunEdu.BLL.aspnet_Users().GetCName(this.modeHomeworks.UserID);
				if (this.bllHomeworks.Add(this.modeHomeworks))
				{
					new YunEdu.BLL.JC_Message().AddMessageByClass(this.modeHomeworks.ClassID, CodeTable.MessageType.zuo_ye, this.modeHomeworks.ID.ToString());
					StringBuilder stringBuilder = new StringBuilder();
					QySendMessageApi qySendMessageApi = new QySendMessageApi();
					StringBuilder stringBuilder2 = new StringBuilder();
					StringBuilder stringBuilder3 = new StringBuilder();
					DataTable dataTable = new YunEdu.BLL.aspnet_Modules_m().GetModule(CodeTable.AdminRoleLevel.Students.ToString(), base.modelAreaUser.ColumnID, "ModuleUrl like '/m/yun/m_homeworks_stu.html%'").Tables[0];
					string url = string.Empty;
					if (dataTable.Rows.Count > 0)
					{
						url = HttpContext.Current.Request.Url.Host + "/m/yun/m_homeworks_stu.html?MenuId=" + DESEncrypt.Encrypt(dataTable.Rows[0]["ModuleId"].ToString());
					}
					dataTable = new YunEdu.BLL.aspnet_Modules_m().GetModule(CodeTable.AdminRoleLevel.Parents.ToString(), base.modelAreaUser.ColumnID, "ModuleUrl like '/m/yun/m_homeworks_stu.html%'").Tables[0];
					string url2 = string.Empty;
					if (dataTable.Rows.Count > 0)
					{
						url2 = HttpContext.Current.Request.Url.Host + "/m/yun/m_homeworks_stu.html?MenuId=" + DESEncrypt.Encrypt(dataTable.Rows[0]["ModuleId"].ToString());
					}
					int num = 0;
					List<YunEdu.Model.JC_StudentInfos> modelList = new YunEdu.BLL.JC_StudentInfos().GetModelList(string.Format("ClassID='{0}'", this.modeHomeworks.ClassID));
					foreach (YunEdu.Model.JC_StudentInfos jc_StudentInfos in modelList)
					{
						num++;
						stringBuilder2.Append(jc_StudentInfos.UserName);
						stringBuilder2.Append("|");
						stringBuilder.Append("'");
						stringBuilder.Append(jc_StudentInfos.ID);
						stringBuilder.Append("',");
						DataSet list2 = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId='" + jc_StudentInfos.ID + "'");
						for (int j = 0; j < list2.Tables[0].Rows.Count; j++)
						{
							stringBuilder3.Append(list2.Tables[0].Rows[j]["UserName"] + "|");
						}
						if (num % 100 == 0 || num == modelList.Count)
						{
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							new QySendMessageResult();
							if (stringBuilder2.Length > 0)
							{
								qyArticlesNews.title = text2 + "作业";
								qyArticlesNews.description = cname + "发布了" + text2 + "作业。";
								qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/homework.jpg";
								qyArticlesNews.url = url;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId((AgentList)19, "");
								qyNewsMessage.touser = stringBuilder2.ToString().Substring(0, stringBuilder2.Length - 1);
								qySendMessageApi.SendMessage(qyNewsMessage);
							}
							stringBuilder2.Clear();
							if (stringBuilder3.Length > 0)
							{
								qyArticlesNews.url = url2;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.课表, "");
								qyNewsMessage.touser = stringBuilder3.ToString().Substring(0, stringBuilder3.Length - 1);
								qySendMessageApi.SendMessage(qyNewsMessage);
							}
							stringBuilder3.Clear();
						}
					}
					string text3 = string.Empty;
					if (this.rblSms.SelectedValue == "1" && sms_send.IsSmsEnable(base.modelAreaUser))
					{
						string text4 = stringBuilder.ToString();
						if (text4.Length > 0)
						{
							DataSet list3 = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId in (" + text4.Substring(0, text4.Length - 1) + ")");
							list3.Tables[0].Columns["TelPhone"].ColumnName = "Phone";
							string contents = this.modeHomeworks.Contents;
							text3 = sms_send.PrepareSend(CodeTable.PaymentModule.Homeworks, "发送作业", base.modelAreaUser, base.UserId, list3.Tables[0], string.Concat(new string[]
							{
								cname,
								"发布",
								text2,
								"作业：",
								contents
							}), false);
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", string.Concat(new string[]
							{
								"<script>viewSmsSend('",
								base.Request.QueryString["MenuId"],
								"','",
								text3,
								"');</script>"
							}));
							return;
						}
					}
					else
					{
						MessageBox.ShowAndRedirect(this, "保存成功!", "/admin/jc_infos/JC_Homeworks_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
					}
				}
			}
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x000CF0F0 File Offset: 0x000CD2F0
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.ddlGrade.SelectedValue == "")
			{
				return;
			}
			DataTable dt = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join JC_ClassInfos b on a.ClassID=b.ID and a.TeacherNo='{0}' and a.GradeID='{1}'", base.UserName, this.ddlGrade.SelectedValue), "distinct b.ID,b.ClassName", "", null).Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlClass, dt, "", "ClassName", "ID", "请选择班级", "0");
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x000CF171 File Offset: 0x000CD371
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x000CF17C File Offset: 0x000CD37C
		protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.ddlClass.SelectedValue == "")
			{
				return;
			}
			DataTable dt = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join Site_Dictionary b on a.ClassID='{0}' and a.TeacherNo='{1}' and b.DictTypeId=28 and a.SubjectCode=b.DictValue", this.ddlClass.SelectedValue, base.UserName), "SubjectCode,DictText", "", null).Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlSubject, dt, "", "DictText", "SubjectCode", "请选择科目", "0");
		}

		// Token: 0x04001242 RID: 4674
		private YunEdu.BLL.JC_Homeworks bllHomeworks = new YunEdu.BLL.JC_Homeworks();

		// Token: 0x04001243 RID: 4675
		private YunEdu.Model.JC_Homeworks modeHomeworks = new YunEdu.Model.JC_Homeworks();

		// Token: 0x04001244 RID: 4676
		private YunEdu.BLL.JC_GradeSubjectConfig bllSubjctConfig = new YunEdu.BLL.JC_GradeSubjectConfig();

		// Token: 0x04001245 RID: 4677
		private YunEdu.BLL.JC_GradeInfos bllGradeInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001246 RID: 4678
		private YunEdu.Model.JC_GradeInfos modeGradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04001247 RID: 4679
		private YunEdu.BLL.JC_ClassInfos bllClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04001248 RID: 4680
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001249 RID: 4681
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x0400124A RID: 4682
		private YunEdu.BLL.JC_Subjects bllSubjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x0400124B RID: 4683
		private YunEdu.Model.JC_Subjects modeSubjects = new YunEdu.Model.JC_Subjects();

		// Token: 0x0400124C RID: 4684
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x0400124D RID: 4685
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x0400124E RID: 4686
		private Guid _id;

		// Token: 0x0400124F RID: 4687
		private Guid _UserId;

		// Token: 0x04001250 RID: 4688
		protected HtmlForm form1;

		// Token: 0x04001251 RID: 4689
		protected Panel pnlAdminTop;

		// Token: 0x04001252 RID: 4690
		protected Label lblSchool;

		// Token: 0x04001253 RID: 4691
		protected HiddenField hidSchoolId;

		// Token: 0x04001254 RID: 4692
		protected Label lblTerm;

		// Token: 0x04001255 RID: 4693
		protected DropDownList ddlGrade;

		// Token: 0x04001256 RID: 4694
		protected CustomValidator CustomValidator2;

		// Token: 0x04001257 RID: 4695
		protected DropDownList ddlClass;

		// Token: 0x04001258 RID: 4696
		protected CustomValidator CustomValidator3;

		// Token: 0x04001259 RID: 4697
		protected DropDownList ddlSubject;

		// Token: 0x0400125A RID: 4698
		protected CustomValidator CustomValidator1;

		// Token: 0x0400125B RID: 4699
		protected TextBox txtContents;

		// Token: 0x0400125C RID: 4700
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x0400125D RID: 4701
		protected HiddenField hidImgList;

		// Token: 0x0400125E RID: 4702
		protected TextBox txtFinishDate;

		// Token: 0x0400125F RID: 4703
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04001260 RID: 4704
		protected RadioButtonList rblSms;

		// Token: 0x04001261 RID: 4705
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04001262 RID: 4706
		protected Button btnSubmit;
	}
}
