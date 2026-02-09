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

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000086 RID: 134
	public class JC_Homework_Post_edit : AdminCommonJC
	{
		// Token: 0x06000369 RID: 873 RVA: 0x00041AEC File Offset: 0x0003FCEC
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = base.Request.QueryString["ID"] != null;
			if (flag)
			{
				this._id = new Guid(base.Request.QueryString["ID"]);
				this.modelHomeworks = this.bllHomeworks.GetModel(this._id);
				bool flag2 = this.modelHomeworks != null;
				if (flag2)
				{
					this._clssId = this.modelHomeworks.ClassID;
				}
			}
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00041B70 File Offset: 0x0003FD70
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.modelHomeworks = this.bllHomeworks.GetModel(this._id);
			bool flag = this.modelHomeworks != null;
			if (flag)
			{
				bool flag2 = this.hidUser.Value == "0";
				if (flag2)
				{
					this.modelHomeworks.IsFinished = new int?(1);
					bool flag3 = this.bllHomeworks.Update(this.modelHomeworks);
					if (flag3)
					{
						MessageBox.ResponseScript(this, "showMessage('true','提交成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','提交失败！',0)");
					}
				}
				else
				{
					try
					{
						List<ECB.PC.Model.xy_app_msg> list = new List<ECB.PC.Model.xy_app_msg>();
						List<ECB.PC.Model.xy_app_msg_receive> list2 = new List<ECB.PC.Model.xy_app_msg_receive>();
						DateTime now = DateTime.Now;
						string text = this.hidUser.Value;
						text = text.Substring(0, text.Length - 1);
						string[] array = text.Split(new char[]
						{
							','
						});
						string remark = StringHelper.FilterIllegalWords(this.txtRemk.Text.Trim());
						for (int i = 0; i < array.Length; i++)
						{
							this.modelHomeworkNoPost.ID = Guid.NewGuid();
							this.modelHomeworkNoPost = new ECB.PC.Model.JC_Homework_NoPost();
							this.modelHomeworkNoPost.ColumnId = this.modelHomeworks.SchoolColumnID.Value;
							this.modelHomeworkNoPost.ColumnPath = this.modelHomeworks.SchoolColumnPath;
							this.modelHomeworkNoPost.GradeId = this.modelHomeworks.GradeID;
							this.modelHomeworkNoPost.ClassId = this.modelHomeworks.ClassID;
							this.modelHomeworkNoPost.HomeworkID = this.modelHomeworks.ID;
							this.modelHomeworkNoPost.UserID = new Guid(array[i]);
							this.modelHomeworkNoPost.Remark = remark;
							this.modelHomeworkNoPost.CreateTime = now;
							bool flag4 = this.bllHomeworkNoPost.Add(this.modelHomeworkNoPost);
							if (flag4)
							{
								DataTable dataTable = new ECB.PC.BLL.JC_SchoolNotes().GetFamilyInfosByStudent(" StudentId='" + this.modelHomeworkNoPost.UserID.ToString() + "'").Tables[0];
								string studentName = new JC_StudentInfos().GetModel(this.modelHomeworkNoPost.UserID).StudentName;
								int num = 0;
								Site_Dictionary site_Dictionary = new Site_Dictionary();
								string text2 = site_Dictionary.GetList("DictTypeId=28 and DictValue=" + this.modelHomeworks.SubjectCode).Tables[0].Rows[0]["DictText"].ToString();
								string msg_content = string.Concat(new string[]
								{
									"{\"content\":\"",
									studentName,
									"的",
									text2,
									"作业没有交，请知晓！\",\"url\":\"/htmls/app-list/homework_family_view.html?id=",
									this.modelHomeworks.ID.ToString(),
									"\",\"pcUrl\":\"\"}"
								});
								this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
								this.modelxy_app_msg.id = Guid.NewGuid();
								this.modelxy_app_msg.cateId = "03";
								this.modelxy_app_msg.catePath = "03";
								this.modelxy_app_msg.businessId = this.modelHomeworkNoPost.ID.ToString();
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
						}
						this.modelHomeworks.IsFinished = new int?(0);
						bool flag5 = this.bllHomeworks.Update(this.modelHomeworks);
						if (flag5)
						{
							string text3 = Convert.ToDateTime(this.modelHomeworks.NoteDate).ToString("MM月dd日");
							ECB.PC.BLL.JC_Subjects jc_Subjects = new ECB.PC.BLL.JC_Subjects();
							string g = jc_Subjects.GetTeacher(" ClassID='" + this.modelHomeworks.ClassID.ToString() + "'  AND SubjectCode=" + this.modelHomeworks.SubjectCode).Tables[0].Rows[0]["UserID"].ToString();
							string msg_content2 = string.Concat(new string[]
							{
								"{\"content\":\"",
								text3,
								"发布的作业有（",
								array.Length.ToString(),
								"）人没有交，请查阅！\",\"url\":\"/htmls/app-list/guest-book.html\",\"pcUrl\":\"\"}"
							});
							this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
							this.modelxy_app_msg.id = Guid.NewGuid();
							this.modelxy_app_msg.cateId = "03";
							this.modelxy_app_msg.catePath = "03";
							this.modelxy_app_msg.businessId = this.modelHomeworks.ID.ToString();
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
						}
						this.bllxy_app_msg_receive.Addappmsg(list, list2);
						MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
					}
					catch (Exception)
					{
						MessageBox.ResponseScript(this, "showMessage('false','保存失败！',0)");
					}
				}
			}
		}

		// Token: 0x04000753 RID: 1875
		private ECB.PC.Model.JC_Homework_NoPost modelHomeworkNoPost = new ECB.PC.Model.JC_Homework_NoPost();

		// Token: 0x04000754 RID: 1876
		private ECB.PC.BLL.JC_Homework_NoPost bllHomeworkNoPost = new ECB.PC.BLL.JC_Homework_NoPost();

		// Token: 0x04000755 RID: 1877
		private ECB.PC.Model.JC_Homeworks modelHomeworks = new ECB.PC.Model.JC_Homeworks();

		// Token: 0x04000756 RID: 1878
		private ECB.PC.BLL.JC_Homeworks bllHomeworks = new ECB.PC.BLL.JC_Homeworks();

		// Token: 0x04000757 RID: 1879
		private ECB.PC.Model.xy_app_msg modelxy_app_msg = new ECB.PC.Model.xy_app_msg();

		// Token: 0x04000758 RID: 1880
		private ECB.PC.BLL.xy_app_msg bllxy_app_msg = new ECB.PC.BLL.xy_app_msg();

		// Token: 0x04000759 RID: 1881
		private ECB.PC.Model.xy_app_msg_receive modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();

		// Token: 0x0400075A RID: 1882
		private ECB.PC.BLL.xy_app_msg_receive bllxy_app_msg_receive = new ECB.PC.BLL.xy_app_msg_receive();

		// Token: 0x0400075B RID: 1883
		private Guid _id;

		// Token: 0x0400075C RID: 1884
		public Guid _clssId;

		// Token: 0x0400075D RID: 1885
		protected HtmlForm form1;

		// Token: 0x0400075E RID: 1886
		protected TextBox txtUser;

		// Token: 0x0400075F RID: 1887
		protected HiddenField hidUser;

		// Token: 0x04000760 RID: 1888
		protected HiddenField hidModel;

		// Token: 0x04000761 RID: 1889
		protected TextBox txtRemk;

		// Token: 0x04000762 RID: 1890
		protected Button btnSubmit;
	}
}
