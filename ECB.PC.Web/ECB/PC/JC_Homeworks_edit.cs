using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000082 RID: 130
	public class JC_Homeworks_edit : AdminCommonJC
	{
		// Token: 0x0600034E RID: 846 RVA: 0x0003F808 File Offset: 0x0003DA08
		protected void Page_Load(object sender, EventArgs e)
		{
			this._act = base.Request.QueryString["action"].ToString();
			bool flag = base.Request.QueryString["ID"] != null;
			if (flag)
			{
				this._id = new Guid(base.Request.QueryString["ID"]);
			}
			else
			{
				bool flag2 = base.Request.QueryString["action"] == CodeTable.ActionType.Add.ToString();
				if (flag2)
				{
					this._UserId = new Guid(base.UserId);
				}
			}
			bool flag3 = !base.IsPostBack;
			if (flag3)
			{
				bool flag4 = this._id != Guid.Empty;
				if (flag4)
				{
					ECB.PC.BLL.JC_Homework_NoPost jc_Homework_NoPost = this.bllHomeworkNoPost;
					string str = "HomeworkID='";
					Guid id = this._id;
					bool flag5 = jc_Homework_NoPost.GetRecordCount(str + id.ToString() + "'") > 0;
					if (flag5)
					{
						this.btnSubmit.Visible = false;
					}
					this.ShowInfo(this._id);
				}
				else
				{
					Guid userId = this._UserId;
					bool flag6 = true;
					if (flag6)
					{
						this.ShowInfo(this._UserId);
					}
				}
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0003F954 File Offset: 0x0003DB54
		private void ShowInfo(Guid ID)
		{
			try
			{
				bool flag = this._act == CodeTable.ActionType.Add.ToString();
				if (flag)
				{
					string text = base.modelAreaUser.ColumnID.ToString();
					this.hidSchoolId.Value = text;
					this.lblSchool.Text = this.bllArea.GetList("ColumnID=" + text).Tables[0].Rows[0]["AreaName"].ToString();
					this.lblTerm.Text = this.bllTermInfos.GetList("SchoolColumnId=" + text + " and IsCurrentTerm=1").Tables[0].Rows[0]["FullTermName"].ToString();
					YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
					bool flag2 = curTerm != null;
					if (flag2)
					{
						YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
						string[] array = new string[9];
						array[0] = "(ID IN (SELECT GradeId FROM dbo.ecb_TimeTable WHERE TeacherId='";
						int num = 1;
						Guid guid = this._UserId;
						array[num] = guid.ToString();
						array[2] = "') OR ID IN (SELECT GradeId FROM dbo.JC_ClassInfos WHERE TeacherNo='";
						array[3] = base.UserName;
						array[4] = "') OR ID IN (SELECT GradeID FROM dbo.JC_StudentInfos WHERE  ID='";
						int num2 = 5;
						guid = this._UserId;
						array[num2] = guid.ToString();
						array[6] = "')) and SchoolYear='";
						array[7] = curTerm.SchoolYear;
						array[8] = "'";
						DataTable dt = jc_GradeInfos.GetList(string.Concat(array)).Tables[0];
						GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "GradeName", "ID", "请选择年级", "-1");
					}
				}
				else
				{
					bool flag3 = this._act == CodeTable.ActionType.Edit.ToString();
					if (flag3)
					{
						this.isEdit = "1";
						this.modeHomeworks = this.bllHomeworks.GetModel(ID);
						this.hidSchoolId.Value = this.modeHomeworks.SchoolColumnID.ToString();
						this.lblSchool.Text = this.bllArea.GetList("ColumnID=" + this.modeHomeworks.SchoolColumnID.ToString()).Tables[0].Rows[0]["AreaName"].ToString();
						this.lblTerm.Text = this.bllTermInfos.GetList(string.Format("ID='{0}'", this.modeHomeworks.TermID)).Tables[0].Rows[0]["FullTermName"].ToString();
						this.ddlGrade.Items.Clear();
						this.ddlGrade.Items.Add(new ListItem(this.bllGradeInfos.GetList(string.Format("ID='{0}'", this.modeHomeworks.GradeID)).Tables[0].Rows[0]["GradeName"].ToString()));
						this.ddlGrade.Enabled = false;
						this.ddlClass.Items.Clear();
						this.ddlClass.Items.Add(new ListItem(this.bllClassInfos.GetList(string.Format("ID='{0}'", this.modeHomeworks.ClassID), "*", "OrderId").Tables[0].Rows[0]["ClassName"].ToString()));
						this.ddlClass.Enabled = false;
						this.ddlSubject.Items.Clear();
						this.ddlSubject.Items.Add(GetRecordByPageOrder.GetModel("JC_Homeworks_Check a left join Site_Dictionary b on a.SubjectCode=b.DictValue and b.DictTypeId=28", "b.DictText", "", null).Tables[0].Rows[0]["DictText"].ToString());
						this.ddlSubject.Enabled = false;
						this.txtFinishDate.Text = ((this.modeHomeworks.FinishDate == null) ? "" : this.modeHomeworks.FinishDate.Value.ToString("yyyy-MM-dd"));
						YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
						string str = "ID in (select UserID from JC_Homework_NoPost where HomeworkID='";
						Guid guid = ID;
						DataTable dataTable = jc_StudentInfos.GetList(str + guid.ToString() + "')").Tables[0];
						bool flag4 = dataTable.Rows.Count > 0;
						if (flag4)
						{
							string text2 = "";
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								text2 = text2 + dataRow["StudentName"].ToString() + ",";
							}
							TextBox textBox = this.txtUser;
							textBox.Text += ((text2.Length > 0) ? text2.Substring(0, text2.Length - 1) : "");
						}
					}
				}
			}
			catch (Exception)
			{
				MessageBox.Show(this, "初始化失败");
			}
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0003FF2C File Offset: 0x0003E12C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = this._id != Guid.Empty && this._act == CodeTable.ActionType.Edit.ToString();
			if (flag)
			{
				this.modeHomeworks = this.bllHomeworks.GetModel(this._id);
				this.modeHomeworks.Contents = "";
				this.modeHomeworks.FinishDate = null;
				this.modeHomeworks.Pictures = "";
				bool flag2 = this.bllHomeworks.Update(this.modeHomeworks);
				if (flag2)
				{
					MessageBox.ResponseScript(this, "showMessage('true','编辑成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','编辑失败！',0)");
				}
			}
			else
			{
				bool flag3 = this._act == CodeTable.ActionType.Add.ToString();
				if (flag3)
				{
					this.modeHomeworks.ID = Guid.NewGuid();
					this.modeHomeworks.UserID = new Guid(base.UserId);
					this.modeHomeworks.NoteDate = new DateTime?(DateTime.Now);
					this.modeHomeworks.Contents = "";
					this.modeHomeworks.FinishDate = new DateTime?(Convert.ToDateTime(this.txtFinishDate.Text));
					this.modeHomeworks.Pictures = "";
					this.modeHomeworks.TermID = new Guid(this.bllTermInfos.GetList("SchoolColumnId=" + this.hidSchoolId.Value + " and IsCurrentTerm=1").Tables[0].Rows[0]["ID"].ToString());
					this.modeHomeworks.GradeID = new Guid(this.ddlGrade.SelectedValue);
					this.modeHomeworks.ClassID = new Guid(this.ddlClass.SelectedValue);
					this.modeHomeworks.SubjectCode = this.ddlSubject.SelectedValue;
					this.modeHomeworks.SchoolColumnID = new int?(Convert.ToInt32(this.hidSchoolId.Value));
					this.modeHomeworks.SchoolColumnPath = this.bllUserInfos.GetList(string.Format("ColumnId={0}", this.hidSchoolId.Value)).Tables[0].Rows[0]["ColumnPath"].ToString();
					this.modeHomeworks.SchoolYear = base.ModelTermInfos(this.hidSchoolId.Value).SchoolYear;
					bool flag4 = this.hidUser.Value != "0";
					if (flag4)
					{
						this.modeHomeworks.IsFinished = new int?(0);
					}
					else
					{
						this.modeHomeworks.IsFinished = new int?(1);
					}
					bool flag5 = this.bllHomeworks.Add(this.modeHomeworks);
					if (flag5)
					{
						bool flag6 = this.hidUser.Value != "0";
						if (flag6)
						{
							List<ECB.PC.Model.xy_app_msg> list = new List<ECB.PC.Model.xy_app_msg>();
							List<ECB.PC.Model.xy_app_msg_receive> list2 = new List<ECB.PC.Model.xy_app_msg_receive>();
							for (int i = 0; i < this.hidUser.Value.Split(new char[]
							{
								','
							}).Length; i++)
							{
								ECB.PC.Model.JC_Homework_NoPost jc_Homework_NoPost = new ECB.PC.Model.JC_Homework_NoPost();
								jc_Homework_NoPost.ID = Guid.NewGuid();
								jc_Homework_NoPost.ColumnId = Convert.ToInt32(this.hidSchoolId.Value);
								jc_Homework_NoPost.ColumnPath = this.bllUserInfos.GetList(string.Format("ColumnId={0}", this.hidSchoolId.Value)).Tables[0].Rows[0]["ColumnPath"].ToString();
								jc_Homework_NoPost.GradeId = this.modeHomeworks.GradeID;
								jc_Homework_NoPost.ClassId = this.modeHomeworks.ClassID;
								jc_Homework_NoPost.HomeworkID = this.modeHomeworks.ID;
								jc_Homework_NoPost.UserID = new Guid(this.hidUser.Value.Split(new char[]
								{
									','
								})[i]);
								jc_Homework_NoPost.CreateTime = DateTime.Now;
								jc_Homework_NoPost.Remark = "";
								new ECB.PC.BLL.JC_Homework_NoPost().Add(jc_Homework_NoPost);
								DataTable dataTable = new ECB.PC.BLL.JC_SchoolNotes().GetFamilyInfosByStudent(" StudentId='" + jc_Homework_NoPost.UserID.ToString() + "'").Tables[0];
								string studentName = new YunEdu.BLL.JC_StudentInfos().GetModel(jc_Homework_NoPost.UserID).StudentName;
								int num = 0;
								YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
								string text = site_Dictionary.GetList("DictTypeId=28 and DictValue=" + this.modeHomeworks.SubjectCode).Tables[0].Rows[0]["DictText"].ToString();
								string msg_content = string.Concat(new string[]
								{
									"{\"content\":\"",
									studentName,
									"的",
									text,
									"作业没有交，请知晓！\",\"url\":\"/htmls/app-list/homework_family_view.html?id=",
									this.modeHomeworks.ID.ToString(),
									"\",\"pcUrl\":\"\"}"
								});
								this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
								this.modelxy_app_msg.id = Guid.NewGuid();
								this.modelxy_app_msg.cateId = "03";
								this.modelxy_app_msg.catePath = "03";
								this.modelxy_app_msg.businessId = jc_Homework_NoPost.ID.ToString();
								this.modelxy_app_msg.send_time = new DateTime?(DateTime.Now);
								this.modelxy_app_msg.send_userId = new Guid(base.UserId);
								this.modelxy_app_msg.msg_type = new int?(2);
								this.modelxy_app_msg.receive_type = new int?(2);
								this.modelxy_app_msg.msg_title = "未交推送";
								this.modelxy_app_msg.msg_content = msg_content;
								this.modelxy_app_msg.receive_num = new int?(dataTable.Rows.Count);
								foreach (object obj in dataTable.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
									this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
									this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
									this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
									this.modelxy_app_msg_receive.userId = new Guid(dataRow["UserId"].ToString());
									this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
									this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
									this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
									list2.Add(this.modelxy_app_msg_receive);
									num++;
								}
								this.modelxy_app_msg.receive_num = new int?(num);
								list.Add(this.modelxy_app_msg);
							}
							string text2 = Convert.ToDateTime(this.modeHomeworks.NoteDate).ToString("MM月dd日");
							ECB.PC.BLL.JC_Subjects jc_Subjects = new ECB.PC.BLL.JC_Subjects();
							string g = jc_Subjects.GetTeacher(" ClassID='" + this.modeHomeworks.ClassID.ToString() + "'  AND SubjectCode=" + this.modeHomeworks.SubjectCode).Tables[0].Rows[0]["UserID"].ToString();
							string msg_content2 = string.Concat(new string[]
							{
								"{\"content\":\"",
								text2,
								"发布的作业有（",
								this.hidUser.Value.Split(new char[]
								{
									','
								}).Length.ToString(),
								"）人没有交，请查阅！\",\"url\":\"/htmls/app-list/guest-book.html\",\"pcUrl\":\"\"}"
							});
							this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
							this.modelxy_app_msg.id = Guid.NewGuid();
							this.modelxy_app_msg.cateId = "03";
							this.modelxy_app_msg.catePath = "03";
							this.modelxy_app_msg.businessId = this.modeHomeworks.ID.ToString();
							this.modelxy_app_msg.send_time = new DateTime?(DateTime.Now);
							this.modelxy_app_msg.send_userId = new Guid(base.UserId);
							this.modelxy_app_msg.msg_type = new int?(2);
							this.modelxy_app_msg.receive_type = new int?(2);
							this.modelxy_app_msg.msg_title = "未交推送";
							this.modelxy_app_msg.msg_content = msg_content2;
							this.modelxy_app_msg.receive_num = new int?(1);
							list.Add(this.modelxy_app_msg);
							this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
							this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
							this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
							this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
							this.modelxy_app_msg_receive.userId = new Guid(g);
							this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
							this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
							this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
							list2.Add(this.modelxy_app_msg_receive);
							this.bllxy_app_msg_receive.Addappmsg(list, list2);
						}
						MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','保存失败！',0)");
					}
				}
			}
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00040988 File Offset: 0x0003EB88
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = this.ddlGrade.SelectedValue == "" || this.ddlGrade.SelectedValue == "-1";
			if (!flag)
			{
				YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
				string[] array = new string[9];
				array[0] = "GradeID='";
				array[1] = this.ddlGrade.SelectedValue;
				array[2] = "' and ( ID IN (SELECT ClassID FROM dbo.JC_Subjects WHERE TeacherNo='";
				array[3] = base.UserName;
				array[4] = "') OR ID IN (SELECT ID FROM dbo.JC_ClassInfos WHERE TeacherNo='";
				array[5] = base.UserName;
				array[6] = "') OR ID IN (SELECT ClassID FROM dbo.JC_StudentInfos WHERE  ID='";
				int num = 7;
				Guid userId = this._UserId;
				array[num] = userId.ToString();
				array[8] = "'))";
				DataTable dt = jc_ClassInfos.GetList(string.Concat(array), "*", "OrderId").Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, dt, "", "ClassName", "ID", "请选择班级", "-1");
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00040A80 File Offset: 0x0003EC80
		protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = this.ddlClass.SelectedValue == "" || this.ddlClass.SelectedValue == "-1";
			if (!flag)
			{
				DataTable dt = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join Site_Dictionary b on a.ClassID='{0}' and a.TeacherNo='{1}' and b.DictTypeId=28 and a.SubjectCode=b.DictValue and a.StatusCode=1", this.ddlClass.SelectedValue, base.UserName), " distinct SubjectCode,DictText", "", null).Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlSubject, dt, "", "DictText", "SubjectCode", "请选择科目", "-1");
			}
		}

		// Token: 0x04000703 RID: 1795
		private ECB.PC.BLL.JC_Homeworks_Check bllHomeworks = new ECB.PC.BLL.JC_Homeworks_Check();

		// Token: 0x04000704 RID: 1796
		private ECB.PC.Model.JC_Homeworks_Check modeHomeworks = new ECB.PC.Model.JC_Homeworks_Check();

		// Token: 0x04000705 RID: 1797
		private YunEdu.BLL.JC_GradeSubjectConfig bllSubjctConfig = new YunEdu.BLL.JC_GradeSubjectConfig();

		// Token: 0x04000706 RID: 1798
		private YunEdu.BLL.JC_GradeInfos bllGradeInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000707 RID: 1799
		private YunEdu.Model.JC_GradeInfos modeGradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04000708 RID: 1800
		private YunEdu.BLL.JC_ClassInfos bllClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000709 RID: 1801
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400070A RID: 1802
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x0400070B RID: 1803
		private YunEdu.BLL.JC_Subjects bllSubjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x0400070C RID: 1804
		private YunEdu.Model.JC_Subjects modeSubjects = new YunEdu.Model.JC_Subjects();

		// Token: 0x0400070D RID: 1805
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x0400070E RID: 1806
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x0400070F RID: 1807
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x04000710 RID: 1808
		private ECB.PC.BLL.JC_Homework_NoPost bllHomeworkNoPost = new ECB.PC.BLL.JC_Homework_NoPost();

		// Token: 0x04000711 RID: 1809
		private ECB.PC.Model.xy_app_msg modelxy_app_msg = new ECB.PC.Model.xy_app_msg();

		// Token: 0x04000712 RID: 1810
		private ECB.PC.BLL.xy_app_msg bllxy_app_msg = new ECB.PC.BLL.xy_app_msg();

		// Token: 0x04000713 RID: 1811
		private ECB.PC.Model.xy_app_msg_receive modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();

		// Token: 0x04000714 RID: 1812
		private ECB.PC.BLL.xy_app_msg_receive bllxy_app_msg_receive = new ECB.PC.BLL.xy_app_msg_receive();

		// Token: 0x04000715 RID: 1813
		private Guid _id;

		// Token: 0x04000716 RID: 1814
		private Guid _UserId;

		// Token: 0x04000717 RID: 1815
		public string isEdit = "0";

		// Token: 0x04000718 RID: 1816
		protected HtmlForm form1;

		// Token: 0x04000719 RID: 1817
		protected Label lblSchool;

		// Token: 0x0400071A RID: 1818
		protected HiddenField hidSchoolId;

		// Token: 0x0400071B RID: 1819
		protected Label lblTerm;

		// Token: 0x0400071C RID: 1820
		protected DropDownList ddlGrade;

		// Token: 0x0400071D RID: 1821
		protected DropDownList ddlClass;

		// Token: 0x0400071E RID: 1822
		protected DropDownList ddlSubject;

		// Token: 0x0400071F RID: 1823
		protected TextBox txtFinishDate;

		// Token: 0x04000720 RID: 1824
		protected TextBox txtUser;

		// Token: 0x04000721 RID: 1825
		protected HiddenField hidUser;

		// Token: 0x04000722 RID: 1826
		protected Button btnSubmit;
	}
}
