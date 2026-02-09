using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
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
	// Token: 0x02000049 RID: 73
	public class ecb_Praise_edit : AdminCommonJC
	{
		// Token: 0x060001C7 RID: 455 RVA: 0x00021A5C File Offset: 0x0001FC5C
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
				this.BindDDL(Guid.Empty);
				bool flag4 = this._id != Guid.Empty;
				if (flag4)
				{
					this.ShowInfo(this._id);
				}
				else
				{
					Guid userId = this._UserId;
					bool flag5 = true;
					if (flag5)
					{
						this.ShowInfo(this._UserId);
					}
				}
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00021B6C File Offset: 0x0001FD6C
		public void BindDDL(Guid pId)
		{
			ECB.PC.BLL.Ecb_PraiseType ecb_PraiseType = this.bllPraiseType;
			string[] array = new string[5];
			array[0] = " ColumnId=";
			array[1] = base.modelAreaUser.ColumnID.ToString();
			array[2] = " and ParentId='";
			int num = 3;
			Guid guid = pId;
			array[num] = guid.ToString();
			array[4] = "' ORDER BY OrderId ";
			DataTable dataTable = ecb_PraiseType.GetList(string.Concat(array)).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				bool flag = new Guid(dataRow["ParentId"].ToString()) != Guid.Empty;
				if (flag)
				{
					this.ddlPraiseType.Items.Add(new ListItem("---" + dataRow["Name"].ToString(), dataRow["ID"].ToString()));
				}
				else
				{
					this.ddlPraiseType.Items.Add(new ListItem(dataRow["Name"].ToString(), dataRow["ID"].ToString()));
				}
				this.BindDDL(new Guid(dataRow["ID"].ToString()));
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00021CF4 File Offset: 0x0001FEF4
		private void ShowInfo(Guid ID)
		{
			try
			{
				YunEdu.Model.JC_TermInfos curTerm = this.bllTermInfos.GetCurTerm(base.modelAreaUser.ColumnID);
				bool flag = curTerm != null;
				if (flag)
				{
					this.lblLevel.Text = "班级";
					bool flag2 = base.RoleLevel.Contains(4.ToString());
					if (flag2)
					{
						this.lblLevel.Text = "校级";
					}
					bool flag3 = this._act == CodeTable.ActionType.Add.ToString();
					if (flag3)
					{
						this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
						this.lblSchool.Text = this.bllArea.GetList("ColumnID=" + base.modelAreaUser.ColumnID.ToString()).Tables[0].Rows[0]["AreaName"].ToString();
						DataTable dataTable = this.bllTermInfos.GetList("SchoolColumnId=" + base.modelAreaUser.ColumnID.ToString() + " and IsCurrentTerm=1").Tables[0];
						this.lblTerm.Text = dataTable.Rows[0]["FullTermName"].ToString();
						string tbName = "JC_GradeInfos";
						string fldName = "ID,GradeName";
						string[] array = new string[5];
						array[0] = "SchoolColumnId=";
						array[1] = base.modelAreaUser.ColumnID.ToString();
						array[2] = " and SchoolYear='";
						int num = 3;
						object obj = dataTable.Rows[0]["SchoolYear"];
						array[num] = ((obj != null) ? obj.ToString() : null);
						array[4] = "' ORDER BY OrderId ";
						DataTable dt = GetRecordByPageOrder.GetModel(tbName, fldName, string.Concat(array), null).Tables[0];
						GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "GradeName", "ID", "请选择年级", "0");
					}
					else
					{
						this.modelPraise = this.bllPraise.GetModel(ID);
						this.hidSchoolId.Value = this.modelPraise.ColumnId.ToString();
						this.lblSchool.Text = this.bllArea.GetList("ColumnID=" + this.modelPraise.ColumnId.ToString()).Tables[0].Rows[0]["AreaName"].ToString();
						this.lblTerm.Text = this.bllTermInfos.GetList(string.Format("ID='{0}'", this.modelPraise.TermId)).Tables[0].Rows[0]["FullTermName"].ToString();
						this.ddlGrade.Items.Clear();
						this.ddlGrade.Items.Add(new ListItem(this.bllGradeInfos.GetList(string.Format("ID='{0}'", this.modelPraise.GradeId)).Tables[0].Rows[0]["GradeName"].ToString()));
						this.ddlGrade.Enabled = false;
						this.ddlClass.Items.Clear();
						this.ddlClass.Items.Add(new ListItem(this.bllClassInfos.GetList(string.Format("ID='{0}'", this.modelPraise.ClassId), "*", "OrderId").Tables[0].Rows[0]["ClassName"].ToString()));
						this.ddlClass.Enabled = false;
						this.ddlPraiseType.Items.Clear();
						this.ddlPraiseType.Items.Add(new ListItem(this.bllPraiseType.GetList(string.Format("ID='{0}'", this.modelPraise.TypeId)).Tables[0].Rows[0]["Name"].ToString()));
						this.ddlPraiseType.Enabled = false;
						this.txtStudentName.Text = new YunEdu.BLL.JC_StudentInfos().GetModel(this.modelPraise.StudentId).StudentName;
						this.btnUser.Visible = false;
						this.txtContents.Text = this.modelPraise.PraiseDesc;
						this.hidImgList.Value = this.modelPraise.ImgPath + "|";
						bool flag4 = this._act == CodeTable.ActionType.View.ToString();
						if (flag4)
						{
							this.txtContents.Enabled = false;
							this.btnSubmit.Visible = false;
							this.hidImgList.Value = this.modelPraise.ImgPath + "|";
							this.lblLevel.Text = ((this.modelPraise.PraiseLevel == 0) ? "班级" : "校级");
						}
					}
				}
				else
				{
					MessageBox.Show(this, "没有学期设置！");
				}
			}
			catch (Exception)
			{
				MessageBox.Show(this, "初始化失败");
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x000222A0 File Offset: 0x000204A0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			List<string> list = new List<string>();
			bool flag = !string.IsNullOrEmpty(this.hidImgList.Value);
			if (flag)
			{
				string[] array = this.hidImgList.Value.Split(new char[]
				{
					'|'
				}, StringSplitOptions.RemoveEmptyEntries);
				bool flag2 = array.Length > 3;
				if (flag2)
				{
					MessageBox.ResponseScript(this, "showMessage('false','最多只能上传3张图片，请删除多余图片！',0)");
				}
				else
				{
					foreach (string text in array)
					{
						string path = base.Server.MapPath(text);
						bool flag3 = File.Exists(path);
						if (flag3)
						{
							string extension = Path.GetExtension(path);
							bool flag4 = extension == ".gif" || extension == ".jpg" || extension == ".png";
							if (flag4)
							{
								list.Add(text);
							}
						}
					}
				}
			}
			bool flag5 = this._id != Guid.Empty && this._act == CodeTable.ActionType.Edit.ToString();
			if (flag5)
			{
				this.modelPraise = this.bllPraise.GetModel(this._id);
				this.modelPraise.PraiseDesc = this.txtContents.Text;
				bool flag6 = list.Count > 0;
				if (flag6)
				{
					this.modelPraise.ImgPath = string.Join("|", list);
				}
				bool flag7 = this.bllPraise.Update(this.modelPraise);
				if (flag7)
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
				bool flag8 = this._act == CodeTable.ActionType.Add.ToString();
				if (flag8)
				{
					string[] array3 = null;
					bool flag9 = this.hidStudentId.Value != "";
					if (flag9)
					{
						bool flag10 = this.hidStudentId.Value == "0" && !string.IsNullOrEmpty(this.ddlClass.SelectedValue);
						if (flag10)
						{
							DataTable dataTable = new YunEdu.BLL.JC_StudentInfos().GetList(" ClassID='" + this.ddlClass.SelectedValue + "'").Tables[0];
							array3 = new string[dataTable.Rows.Count];
							for (int j = 0; j < dataTable.Rows.Count; j++)
							{
								array3[j] = Convert.ToString(dataTable.Rows[j]["ID"]);
							}
						}
						else
						{
							array3 = this.hidStudentId.Value.Replace(",", "|").Split(new char[]
							{
								'|'
							}, StringSplitOptions.RemoveEmptyEntries);
						}
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','最多只能上传3张图片，请删除多余图片！',0)");
					}
					string praiseDesc = StringHelper.FilterIllegalWords(this.txtContents.Text);
					bool flag11 = array3.Length != 0;
					if (flag11)
					{
						List<ECB.PC.Model.xy_app_msg> list2 = new List<ECB.PC.Model.xy_app_msg>();
						List<ECB.PC.Model.xy_app_msg_receive> list3 = new List<ECB.PC.Model.xy_app_msg_receive>();
						foreach (string g in array3)
						{
							this.modelPraise = new ECB.PC.Model.ecb_Praise();
							this.modelPraise.ID = Guid.NewGuid();
							this.modelPraise.TypeId = new Guid(this.ddlPraiseType.SelectedValue);
							this.modelPraise.StudentId = new Guid(g);
							this.modelPraise.CreateUserId = new Guid(base.UserId);
							this.modelPraise.PraiseDesc = praiseDesc;
							this.modelPraise.CreateTime = DateTime.Now;
							bool flag12 = list.Count > 0;
							if (flag12)
							{
								this.modelPraise.ImgPath = string.Join("|", list);
							}
							this.modelPraise.TermId = new Guid(this.bllTermInfos.GetList("SchoolColumnId=" + this.hidSchoolId.Value + " and IsCurrentTerm=1").Tables[0].Rows[0]["ID"].ToString());
							this.modelPraise.GradeId = new Guid(this.ddlGrade.SelectedValue);
							this.modelPraise.ClassId = new Guid(this.ddlClass.SelectedValue);
							this.modelPraise.ColumnId = Convert.ToInt32(this.hidSchoolId.Value);
							this.modelPraise.ColumnPath = this.bllUserInfos.GetList(string.Format("ColumnId={0}", this.hidSchoolId.Value)).Tables[0].Rows[0]["ColumnPath"].ToString();
							this.modelPraise.PraiseLevel = 0;
							bool flag13 = base.RoleLevel.Contains(4.ToString());
							if (flag13)
							{
								this.modelPraise.PraiseLevel = 1;
							}
							bool flag14 = this.bllPraise.Add(this.modelPraise);
							if (flag14)
							{
								string cname = new YunEdu.BLL.aspnet_Users().GetCName(this.modelPraise.CreateUserId);
								string studentName = new YunEdu.BLL.JC_StudentInfos().GetModel(this.modelPraise.StudentId).StudentName;
								int num = 0;
								string msg_content = string.Concat(new string[]
								{
									"{\"content\":\"",
									studentName,
									"得到",
									cname,
									"老师的表扬啦！请查看！\",\"url\":\"/htmls/app-list/Praise-view.html?id=",
									this.modelPraise.ID.ToString(),
									"\",\"pcUrl\":\"\"}"
								});
								this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
								this.modelxy_app_msg.id = Guid.NewGuid();
								this.modelxy_app_msg.cateId = "07";
								this.modelxy_app_msg.catePath = "07";
								this.modelxy_app_msg.businessId = this.modelPraise.ID.ToString();
								this.modelxy_app_msg.send_time = new DateTime?(DateTime.Now);
								this.modelxy_app_msg.send_userId = new Guid(base.UserId);
								this.modelxy_app_msg.msg_type = new int?(2);
								this.modelxy_app_msg.receive_type = new int?(3);
								this.modelxy_app_msg.msg_title = "学生表扬";
								this.modelxy_app_msg.msg_content = msg_content;
								DataTable dataTable2 = new ECB.PC.BLL.JC_SchoolNotes().GetFamilyInfosByStudent(string.Concat(new string[]
								{
									" StudentId='",
									this.modelPraise.StudentId.ToString(),
									"' AND UserId!='",
									base.UserId,
									"'"
								})).Tables[0];
								foreach (object obj in dataTable2.Rows)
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
									list3.Add(this.modelxy_app_msg_receive);
									num++;
								}
								this.modelxy_app_msg.receive_num = new int?(num);
								list2.Add(this.modelxy_app_msg);
								ECB.PC.Model.ecb_Active_School ecb_Active_School = new ECB.PC.Model.ecb_Active_School();
								ecb_Active_School.ColumnId = new int?(this.modelPraise.ColumnId);
								ecb_Active_School.ColumnPath = this.modelPraise.ColumnPath;
								ecb_Active_School.ScoreType = new int?(4);
								ecb_Active_School.Score = new decimal?(1);
								ecb_Active_School.ContinueDays = new int?(0);
								ecb_Active_School.RecordDate = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
								ECB.PC.BLL.ecb_Active_School ecb_Active_School2 = new ECB.PC.BLL.ecb_Active_School();
								ecb_Active_School2.addActiveScore(ecb_Active_School);
								ECB.PC.Model.ecb_Active_Class ecb_Active_Class = new ECB.PC.Model.ecb_Active_Class();
								ecb_Active_Class.ClassId = Guid.Parse(this.ddlClass.SelectedValue);
								ecb_Active_Class.ColumnId = this.modelPraise.ColumnId;
								ecb_Active_Class.ColumnPath = this.modelPraise.ColumnPath;
								ecb_Active_Class.ScoreType = new int?(4);
								ecb_Active_Class.Score = new decimal?(1);
								ecb_Active_Class.ContinueDays = new int?(0);
								ecb_Active_Class.RecordDate = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
								new ECB.PC.BLL.ecb_Active_Class().addActiveScore(ecb_Active_Class);
								MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
							}
							else
							{
								MessageBox.ResponseScript(this, "showMessage('false','保存失败！',0)");
							}
						}
						this.bllxy_app_msg_receive.Addappmsg(list2, list3);
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','该班级没有学生，请进入学生信息管理添加！',0)");
					}
				}
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00022C74 File Offset: 0x00020E74
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = this.ddlGrade.SelectedValue == "";
			if (!flag)
			{
				DataTable dt = GetRecordByPageOrder.GetModel("JC_ClassInfos", "ID,ClassName", "GradeID='" + this.ddlGrade.SelectedValue + "' ORDER BY ClassName", null).Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, dt, "", "ClassName", "ID", "请选择班级", "0");
				this.txtStudentName.Text = "";
				this.hidStudentId.Value = "";
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00022D1C File Offset: 0x00020F1C
		protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = this.ddlGrade.SelectedValue != "";
			if (flag)
			{
				this.txtStudentName.Text = "全班同学";
				this.hidStudentId.Value = "0";
			}
		}

		// Token: 0x040003E8 RID: 1000
		private YunEdu.BLL.JC_GradeInfos bllGradeInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x040003E9 RID: 1001
		private YunEdu.Model.JC_GradeInfos modeGradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x040003EA RID: 1002
		private YunEdu.BLL.JC_ClassInfos bllClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040003EB RID: 1003
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040003EC RID: 1004
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x040003ED RID: 1005
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040003EE RID: 1006
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x040003EF RID: 1007
		private ECB.PC.Model.xy_app_msg modelxy_app_msg = new ECB.PC.Model.xy_app_msg();

		// Token: 0x040003F0 RID: 1008
		private ECB.PC.BLL.xy_app_msg bllxy_app_msg = new ECB.PC.BLL.xy_app_msg();

		// Token: 0x040003F1 RID: 1009
		private ECB.PC.Model.xy_app_msg_receive modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();

		// Token: 0x040003F2 RID: 1010
		private ECB.PC.BLL.xy_app_msg_receive bllxy_app_msg_receive = new ECB.PC.BLL.xy_app_msg_receive();

		// Token: 0x040003F3 RID: 1011
		private ECB.PC.Model.xy_app_msg_cate modelxy_app_msg_cate = new ECB.PC.Model.xy_app_msg_cate();

		// Token: 0x040003F4 RID: 1012
		private ECB.PC.BLL.xy_app_msg_cate bllxy_app_msg_cate = new ECB.PC.BLL.xy_app_msg_cate();

		// Token: 0x040003F5 RID: 1013
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x040003F6 RID: 1014
		private ECB.PC.BLL.ecb_Praise bllPraise = new ECB.PC.BLL.ecb_Praise();

		// Token: 0x040003F7 RID: 1015
		private ECB.PC.Model.ecb_Praise modelPraise = new ECB.PC.Model.ecb_Praise();

		// Token: 0x040003F8 RID: 1016
		private ECB.PC.BLL.Ecb_PraiseType bllPraiseType = new ECB.PC.BLL.Ecb_PraiseType();

		// Token: 0x040003F9 RID: 1017
		private Guid _id;

		// Token: 0x040003FA RID: 1018
		private Guid _UserId;

		// Token: 0x040003FB RID: 1019
		protected HtmlForm form1;

		// Token: 0x040003FC RID: 1020
		protected Label lblSchool;

		// Token: 0x040003FD RID: 1021
		protected HiddenField hidSchoolId;

		// Token: 0x040003FE RID: 1022
		protected Label lblTerm;

		// Token: 0x040003FF RID: 1023
		protected Label lblLevel;

		// Token: 0x04000400 RID: 1024
		protected DropDownList ddlGrade;

		// Token: 0x04000401 RID: 1025
		protected CustomValidator CustomValidator2;

		// Token: 0x04000402 RID: 1026
		protected DropDownList ddlClass;

		// Token: 0x04000403 RID: 1027
		protected CustomValidator CustomValidator3;

		// Token: 0x04000404 RID: 1028
		protected DropDownList ddlPraiseType;

		// Token: 0x04000405 RID: 1029
		protected CustomValidator CustomValidator4;

		// Token: 0x04000406 RID: 1030
		protected TextBox txtStudentName;

		// Token: 0x04000407 RID: 1031
		protected HtmlInputButton btnUser;

		// Token: 0x04000408 RID: 1032
		protected HiddenField hidStudentId;

		// Token: 0x04000409 RID: 1033
		protected TextBox txtContents;

		// Token: 0x0400040A RID: 1034
		protected HtmlInputFile file_upload;

		// Token: 0x0400040B RID: 1035
		protected HiddenField hidImgList;

		// Token: 0x0400040C RID: 1036
		protected Button btnSubmit;
	}
}
