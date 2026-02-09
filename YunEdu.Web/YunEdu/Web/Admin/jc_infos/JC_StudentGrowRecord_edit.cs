using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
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
	// Token: 0x02000185 RID: 389
	public class JC_StudentGrowRecord_edit : AdminCommonJC
	{
		// Token: 0x06000AFD RID: 2813 RVA: 0x000EC7A4 File Offset: 0x000EA9A4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["act"] != null)
			{
				this._action = base.Request.QueryString["act"].ToString();
			}
			if (base.Request.QueryString["ID"] != null)
			{
				this._stuGrowRecordId = base.Request.QueryString["ID"].ToString();
			}
			this.GetArea(false);
			if (!base.IsPostBack && !string.IsNullOrEmpty(this._stuGrowRecordId))
			{
				this.ShowEditInfos(this._stuGrowRecordId);
			}
			this.BindTypeCode();
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x000EC84D File Offset: 0x000EAA4D
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x000EC858 File Offset: 0x000EAA58
		private void BindGradeInfos(string schoolId, string selectedValue = "")
		{
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			DataSet dataSet = new DataSet();
			if (base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString()))
			{
				dataSet = jc_GradeInfos.GetGradeBySchoolYear(schoolId, base.ModelTermInfos(schoolId).SchoolYear);
			}
			else if (base.RoleLevel.Contains(6.ToString()))
			{
				dataSet = new YunEdu.BLL.JC_Subjects().GetTeachGrade(int.Parse(schoolId), base.UserName);
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				string text = base.UserName;
				text = text.Substring(0, text.Length - 1);
				YunEdu.Model.JC_StudentInfos modelByUserName = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(text);
				if (modelByUserName != null)
				{
					selectedValue = modelByUserName.GradeID.ToString();
					dataSet = jc_GradeInfos.GetList("ID='" + modelByUserName.GradeID.ToString() + "'");
				}
			}
			else if (base.RoleLevel.Contains(7.ToString()))
			{
				YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId));
				if (model != null)
				{
					selectedValue = model.GradeID.ToString();
					dataSet = jc_GradeInfos.GetList("ID='" + model.GradeID.ToString() + "'");
				}
			}
			else
			{
				dataSet = jc_GradeInfos.GetGradeBySchoolYear(schoolId, base.ModelTermInfos(schoolId).SchoolYear);
			}
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dataSet.Tables[0], "", "GradeName", "ID", "请选择", "");
				if (!string.IsNullOrEmpty(selectedValue))
				{
					this.ddlGrade.SelectedValue = selectedValue;
					this.hidGradeId.Value = selectedValue;
					this.BindClassInfos(new Guid(selectedValue), this.hidClassId.Value);
				}
			}
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x000ECAA4 File Offset: 0x000EACA4
		private void BindClassInfos(Guid gradeId, string selectedValue = "")
		{
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			DataSet dataSet = new DataSet();
			if (base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString()))
			{
				dataSet = jc_ClassInfos.GetList(0, string.Format("GradeId='{0}'", gradeId.ToString()), "OrderId");
			}
			else if (base.RoleLevel.Contains(6.ToString()))
			{
				dataSet = new YunEdu.BLL.JC_Subjects().GetTeachClass(base.modelAreaUser.ColumnID, base.UserName, gradeId.ToString());
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				string text = base.UserName;
				text = text.Substring(0, text.Length - 1);
				YunEdu.Model.JC_StudentInfos modelByUserName = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(text);
				if (modelByUserName != null)
				{
					dataSet = jc_ClassInfos.GetList("ID='" + modelByUserName.ClassID + "'", "*", "OrderId");
				}
			}
			else if (base.RoleLevel.Contains(7.ToString()))
			{
				YunEdu.Model.JC_StudentInfos modelByUserName2 = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(base.UserName);
				if (modelByUserName2 != null)
				{
					dataSet = jc_ClassInfos.GetList("ID='" + modelByUserName2.ClassID + "'", "*", "OrderId");
				}
			}
			else
			{
				dataSet = jc_ClassInfos.GetList(0, string.Format("GradeId='{0}'", gradeId.ToString()), "OrderId");
			}
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, dataSet.Tables[0], "", "ClassName", "ID", "请选择", "");
				if (!string.IsNullOrEmpty(selectedValue))
				{
					this.ddlClass.SelectedValue = selectedValue;
				}
			}
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x000ECCC8 File Offset: 0x000EAEC8
		private void BindTypeCode()
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataSet list = site_Dictionary.GetList("DictTypeId=67");
			GetRecordByPageOrder.BindDropDownList(this.ddlContentCode, null, 67, "请选择", "");
			if (list != null && list.Tables.Count > 0)
			{
				if (!base.IsPostBack)
				{
					GetRecordByPageOrder.BindDropDownList(this.ddlTypeCode, list.Tables[0], "DictParentValue IS NULL", "DictText", "DictValue", "请选择", "");
				}
				if (!string.IsNullOrEmpty(this.ddlTypeCode.SelectedValue))
				{
					GetRecordByPageOrder.BindDropDownList(this.ddlContentCode, list.Tables[0], "DictParentValue=" + this.ddlTypeCode.SelectedValue, "DictText", "DictValue", "请选择", "");
					if (!string.IsNullOrEmpty(this.hidContentCode.Value))
					{
						this.ddlContentCode.SelectedValue = this.hidContentCode.Value;
					}
				}
			}
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x000ECDC8 File Offset: 0x000EAFC8
		private void ShowEditInfos(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return;
			}
			Guid id2 = new Guid(id);
			this.modelGrowRecord = this.bllGrowRecord.GetModel(id2);
			if (this.modelGrowRecord == null)
			{
				this.btnSubmit.Enabled = false;
				return;
			}
			this.hidSchoolId.Value = this.modelGrowRecord.SchoolColumnID.ToString();
			this.ddlGrade.SelectedValue = this.modelGrowRecord.GradeId.ToString();
			this.hidGradeId.Value = this.modelGrowRecord.GradeId.ToString();
			this.ddlClass.SelectedValue = this.modelGrowRecord.ClassId.ToString();
			this.hidClassId.Value = this.modelGrowRecord.ClassId.ToString();
			this.GetArea(true);
			this.modelStudent = this.bllStudent.GetModel(this.modelGrowRecord.StudentId);
			if (this.modelStudent != null)
			{
				this.lblStudentName.Text = this.modelStudent.StudentName;
				this.lblStudentName.Visible = true;
				this.lblTips.Visible = false;
				this.cblStudent.Visible = false;
				this.hidStudentId.Value = this.modelStudent.ID.ToString();
			}
			this.ddlTypeCode.SelectedValue = this.modelGrowRecord.TypeCode;
			this.ddlContentCode.SelectedValue = this.modelGrowRecord.ContentCode;
			this.hidContentCode.Value = this.modelGrowRecord.ContentCode;
			this.txtFilePath.Text = this.modelGrowRecord.Attachment;
			this.hidFilePath.Value = this.modelGrowRecord.Attachment;
			this.txtMark.Text = this.modelGrowRecord.Comments;
			this.ddlGrade.Enabled = false;
			this.ddlClass.Enabled = false;
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x000ECFEC File Offset: 0x000EB1EC
		private void GetArea(bool setPostBack = false)
		{
			if (!base.IsPostBack && !setPostBack)
			{
				this.strColumnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				string text = string.Empty;
				if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
				{
					text = this.hidChildSchool.Value;
				}
				else if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
				{
					text = this.hidSchoolId.Value;
				}
				if (!string.IsNullOrEmpty(text))
				{
					this.modelArea = this.bllArea.GetModel(int.Parse(text));
					if (this.modelArea == null)
					{
						return;
					}
					this.strColumnPath = this.modelArea.ColumnPath;
				}
				else
				{
					this.strColumnPath = base.modelAreaUser.ColumnPath;
					this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				}
			}
			if (string.IsNullOrEmpty(this.strColumnPath))
			{
				return;
			}
			bool isEdit = true;
			string[] array = this.strColumnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", isEdit);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择市", "", isEdit);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择市", "", isEdit);
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择市", "", isEdit);
			GetRecordByPageOrder.BindDropDownList(this.ddlGrade, null, "", "GradeName", "ID", "请选择年级", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlClass, null, "", "ClassName", "ID", "请选择班级", "");
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", isEdit);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", isEdit);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", isEdit);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", isEdit);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择附属学校", "", isEdit);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidChildSchool.Value;
					}
				}
				if (!string.IsNullOrEmpty(this._stuGrowRecordId))
				{
					this.ddlChildSchool.Enabled = false;
				}
				this.BindGradeInfos(array[3], this.hidGradeId.Value);
				return;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", isEdit);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", isEdit);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				this.BindGradeInfos(array[4], this.hidGradeId.Value);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x000ED53C File Offset: 0x000EB73C
		protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hidClassId.Value))
			{
				DataSet list = this.bllStudent.GetList("ClassID='" + this.hidClassId.Value + "'");
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					GetRecordByPageOrder.BindCheckBoxList(this.cblStudent, list.Tables[0], "", "StudentName", "ID", "请选择", "");
					this.lblTips.Visible = false;
					return;
				}
				GetRecordByPageOrder.BindCheckBoxList(this.cblStudent, null, "", "StudentName", "ID", "请选择", "");
				this.lblTips.Text = "当前选择班级没有学生，请重新选择班级！";
				this.lblTips.Visible = true;
			}
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x000ED62C File Offset: 0x000EB82C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
			{
				text = this.hidChildSchool.Value;
			}
			else if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				text = this.hidSchoolId.Value;
			}
			if (string.IsNullOrEmpty(text))
			{
				MessageBox.Show(this, "请选择学校！");
				return;
			}
			this.modelArea = this.bllArea.GetModel(int.Parse(text));
			if (this.modelArea == null)
			{
				MessageBox.Show(this, "当前选择的学校不存在！");
				return;
			}
			YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(this.hidClassId.Value));
			YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(model.GradeId);
			DateTime now = DateTime.Now;
			string selectedValue = this.ddlTypeCode.SelectedValue;
			string selectedValue2 = this.ddlContentCode.SelectedValue;
			string comments = DataSecurity.FilteSQLStrAll(this.txtMark.Text.Trim());
			string text2 = this.hidFilePath.Value;
			if (this._action == CodeTable.ActionType.Edit.ToString())
			{
				this.modelGrowRecord = this.bllGrowRecord.GetModel(new Guid(this._stuGrowRecordId));
				if (!this.hidFilePath.Value.Equals(this.modelGrowRecord.Attachment) && !string.IsNullOrEmpty(text2))
				{
					text2 = IO.UploadMoveFile(base.Server.MapPath("/"), text2, CodeTable.GetDirectory(this.strColumnPath, base.UserName, CodeTable.FileType.images));
				}
			}
			else
			{
				this.modelGrowRecord.ID = default(Guid);
				if (!string.IsNullOrEmpty(text2))
				{
					text2 = IO.UploadMoveFile(base.Server.MapPath("/"), text2, CodeTable.GetDirectory(this.strColumnPath, base.UserName, CodeTable.FileType.images));
				}
			}
			this.modelGrowRecord.SchoolColumnID = new int?(this.modelArea.ColumnID);
			this.modelGrowRecord.SchoolColumnPath = this.modelArea.ColumnPath;
			this.modelGrowRecord.TermId = base.ModelTermInfos(this.modelArea.ColumnID.ToString()).ID;
			this.modelGrowRecord.GradeId = model2.ID;
			this.modelGrowRecord.ClassId = model.ID;
			this.modelGrowRecord.TeacherId = new Guid(base.UserId);
			this.modelGrowRecord.RecordTime = new DateTime?(now);
			this.modelGrowRecord.TypeCode = selectedValue;
			this.modelGrowRecord.ContentCode = selectedValue2;
			this.modelGrowRecord.Attachment = this.hidFilePath.Value;
			this.modelGrowRecord.Comments = comments;
			this.modelGrowRecord.SchoolYear = model2.SchoolYear;
			int num = 0;
			if (this._action == CodeTable.ActionType.Add.ToString())
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < this.cblStudent.Items.Count; i++)
				{
					if (this.cblStudent.Items[i].Selected)
					{
						this.modelGrowRecord.ID = Guid.NewGuid();
						this.modelGrowRecord.StudentId = new Guid(this.cblStudent.Items[i].Value);
						if (!this.bllGrowRecord.Add(this.modelGrowRecord))
						{
							num++;
						}
						else
						{
							stringBuilder.Append("'");
							stringBuilder.Append(this.modelGrowRecord.StudentId);
							stringBuilder.Append("',");
							new YunEdu.BLL.JC_Message().AddMessage(this.modelGrowRecord.StudentId, CodeTable.MessageType.xuesheng_chengzhang, this.modelGrowRecord.ID.ToString());
						}
					}
				}
				string text3 = stringBuilder.ToString().Substring(0, stringBuilder.ToString().Length - 1);
				string cname = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(base.UserId));
				QySendMessageApi qySendMessageApi = new QySendMessageApi();
				StringBuilder stringBuilder2 = new StringBuilder();
				StringBuilder stringBuilder3 = new StringBuilder();
				string url = HttpContext.Current.Request.Url.Host + "/m/yun/m_studentGrowRecord_detail.html?id=" + this.modelGrowRecord.ID;
				int num2 = 0;
				List<YunEdu.Model.aspnet_Users> modelList = new YunEdu.BLL.aspnet_Users().GetModelList(string.Format("UserId in ({0})", text3));
				foreach (YunEdu.Model.aspnet_Users aspnet_Users in modelList)
				{
					num2++;
					stringBuilder2.Append(aspnet_Users.UserName);
					stringBuilder2.Append("|");
					DataSet list = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId='" + aspnet_Users.UserId + "'");
					for (int j = 0; j < list.Tables[0].Rows.Count; j++)
					{
						stringBuilder3.Append(list.Tables[0].Rows[j]["UserName"] + "|");
					}
					if (num2 % 100 == 0 || num2 == modelList.Count)
					{
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						qyArticlesNews.title = "成长档案";
						qyArticlesNews.description = cname + "发布了成长档案。";
						qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/gorwRecord.jpg";
						qyArticlesNews.url = url;
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						try
						{
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.孩子的档案, "");
						}
						catch
						{
						}
						qyNewsMessage.touser = stringBuilder2.ToString().Substring(0, stringBuilder2.Length - 1);
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						qySendMessageApi.SendMessage(qyNewsMessage);
						stringBuilder2.Clear();
						if (stringBuilder3.Length > 0)
						{
							qyArticlesNews.url = url;
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							try
							{
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.孩子的教师, "");
							}
							catch
							{
							}
							qyNewsMessage.touser = stringBuilder3.ToString().Substring(0, stringBuilder3.Length - 1);
							qySendMessageApi.SendMessage(qyNewsMessage);
							stringBuilder3.Clear();
						}
					}
				}
				if (this.rblSms.SelectedValue == "1" && sms_send.IsSmsEnable(base.modelAreaUser))
				{
					DataSet list2 = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId in(" + text3 + ")");
					list2.Tables[0].Columns["TelPhone"].ColumnName = "Phone";
					string text4 = sms_send.PrepareSend(CodeTable.PaymentModule.StudentInfos, "学生成长记录", base.modelAreaUser, base.UserId, list2.Tables[0], cname + "添加了一条成长记录：" + selectedValue2, false);
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", string.Concat(new string[]
					{
						"<script>viewSmsSend('",
						base.Request.QueryString["MenuId"],
						"','",
						text4,
						"');</script>"
					}));
				}
				else
				{
					MessageBox.ShowAndRedirect(this, "添加成功", "JC_StudentGrowRecord_list.ASPX?MenuId=" + base.Request.QueryString["MenuId"]);
				}
			}
			else
			{
				this.modelGrowRecord.StudentId = new Guid(this.hidStudentId.Value);
				if (!this.bllGrowRecord.Update(this.modelGrowRecord))
				{
					num++;
				}
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>$('#divLoading').hide();</script>");
			if (num > 0)
			{
				MessageBox.Show(this, "保存失败！");
				return;
			}
			MessageBox.Show(this, "保存成功！");
			if (this.rblSms.SelectedValue != "1")
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>CloseEidt('1');</script>");
			}
		}

		// Token: 0x040016AE RID: 5806
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040016AF RID: 5807
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040016B0 RID: 5808
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040016B1 RID: 5809
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040016B2 RID: 5810
		private YunEdu.BLL.JC_StudentGrowRecord bllGrowRecord = new YunEdu.BLL.JC_StudentGrowRecord();

		// Token: 0x040016B3 RID: 5811
		private YunEdu.Model.JC_StudentGrowRecord modelGrowRecord = new YunEdu.Model.JC_StudentGrowRecord();

		// Token: 0x040016B4 RID: 5812
		private string _action = CodeTable.ActionType.Add.ToString();

		// Token: 0x040016B5 RID: 5813
		private string _stuGrowRecordId = string.Empty;

		// Token: 0x040016B6 RID: 5814
		public string strColumnPath = "";

		// Token: 0x040016B7 RID: 5815
		protected HtmlForm form1;

		// Token: 0x040016B8 RID: 5816
		protected Panel pnlSchool;

		// Token: 0x040016B9 RID: 5817
		protected DropDownList S1;

		// Token: 0x040016BA RID: 5818
		protected DropDownList S2;

		// Token: 0x040016BB RID: 5819
		protected DropDownList S3;

		// Token: 0x040016BC RID: 5820
		protected DropDownList ddlChildSchool;

		// Token: 0x040016BD RID: 5821
		protected DropDownList ddlGrade;

		// Token: 0x040016BE RID: 5822
		protected DropDownList ddlClass;

		// Token: 0x040016BF RID: 5823
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040016C0 RID: 5824
		protected Label lblTips;

		// Token: 0x040016C1 RID: 5825
		protected Label lblStudentName;

		// Token: 0x040016C2 RID: 5826
		protected HiddenField hidStudentId;

		// Token: 0x040016C3 RID: 5827
		protected CheckBoxList cblStudent;

		// Token: 0x040016C4 RID: 5828
		protected DropDownList ddlTypeCode;

		// Token: 0x040016C5 RID: 5829
		protected DropDownList ddlContentCode;

		// Token: 0x040016C6 RID: 5830
		protected HiddenField hidFilePath;

		// Token: 0x040016C7 RID: 5831
		protected TextBox txtFilePath;

		// Token: 0x040016C8 RID: 5832
		protected TextBox txtMark;

		// Token: 0x040016C9 RID: 5833
		protected RadioButtonList rblSms;

		// Token: 0x040016CA RID: 5834
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x040016CB RID: 5835
		protected Button btnSubmit;

		// Token: 0x040016CC RID: 5836
		protected HiddenField hidSchoolId;

		// Token: 0x040016CD RID: 5837
		protected HiddenField hidChildSchool;

		// Token: 0x040016CE RID: 5838
		protected HiddenField hidGradeId;

		// Token: 0x040016CF RID: 5839
		protected HiddenField hidClassId;

		// Token: 0x040016D0 RID: 5840
		protected HiddenField hidContentCode;
	}
}
