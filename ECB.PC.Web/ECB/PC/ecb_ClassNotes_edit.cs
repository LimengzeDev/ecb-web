using System;
using System.Collections.Generic;
using System.Data;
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
	// Token: 0x0200000E RID: 14
	public class ecb_ClassNotes_edit : AdminCommonJC
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00005E20 File Offset: 0x00004020
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = base.Request.QueryString["action"] != null && base.Request.QueryString["ID"] != null;
			if (flag)
			{
				this._act = base.Request.QueryString["action"].ToString();
				this._id = new Guid(base.Request.QueryString["ID"]);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				bool flag3 = this._id != Guid.Empty;
				if (flag3)
				{
					this.InitPage(this._id);
					this.ShowInfo(this._id);
				}
				else
				{
					bool flag4 = base.modelAreaUser != null;
					if (!flag4)
					{
						throw new Exception("当前用户没有权限!");
					}
					this.InitPage(default(Guid));
					this.ShowInfo(default(Guid));
				}
			}
			this.Session["path"] = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00005F50 File Offset: 0x00004150
		private void InitPage(Guid id = default(Guid))
		{
			DataTable dataTable = this.bllTeacherDept.GetTeacherDepts(base.UserName).Tables[0];
			string cname = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(base.UserId));
			this.ddlCeator.Items.Add(new ListItem(cname));
			YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
			bool flag = curTerm != null;
			if (flag)
			{
				DataTable dataSource = new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new string[]
				{
					"(ID IN (select  ClassID  from ecb_TimeTable where TermID='",
					curTerm.ID.ToString(),
					"' and TeacherId='",
					base.UserId,
					"') OR TeacherNo='",
					base.UserName,
					"') and SchoolYear='",
					curTerm.SchoolYear,
					"'"
				}), "*", "OrderId").Tables[0];
				this.ddlClass.DataSource = dataSource;
				this.ddlClass.DataTextField = "ClassName";
				this.ddlClass.DataValueField = "ID";
				this.ddlClass.DataBind();
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00006090 File Offset: 0x00004290
		private void ShowInfo(Guid id = default(Guid))
		{
			bool flag = id != Guid.Empty;
			if (flag)
			{
				this.modelSchoolNotes = this.bllSchoolNotes.GetModel(id);
				this.txtTitle.Text = this.modelSchoolNotes.NoteTitle;
				this.txtContents.Text = this.modelSchoolNotes.NoteContent;
				this.cbIsEnabled.Checked = this.modelSchoolNotes.IsEnabled;
				this.ddlType.SelectedValue = this.modelSchoolNotes.NoteType.Value.ToString();
				this.ddlCeator.Items.Add(new ListItem(this.modelSchoolNotes.Creator));
				this.sendAll.Style.Add("display", "none");
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000616C File Offset: 0x0000436C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = string.IsNullOrEmpty(this.txtContents.Text.Trim());
			if (flag)
			{
				MessageBox.ResponseScript(this, "layer.msg('请填写公告内容')");
			}
			else
			{
				bool flag2 = this._id != Guid.Empty && this._act == CodeTable.ActionType.Edit.ToString();
				if (flag2)
				{
					this.modelSchoolNotes = this.bllSchoolNotes.GetModel(this._id);
					this.modelSchoolNotes.NoteTitle = StringHelper.FilterIllegalWords(this.txtTitle.Text);
					this.modelSchoolNotes.NoteContent = StringHelper.FilterIllegalWords(this.txtContents.Text);
					this.modelSchoolNotes.Creator = this.ddlCeator.SelectedItem.Text;
					this.modelSchoolNotes.IsEnabled = this.cbIsEnabled.Checked;
					this.modelSchoolNotes.NoteType = new int?(3);
					bool flag3 = this.bllSchoolNotes.Update(this.modelSchoolNotes);
					if (flag3)
					{
						MessageBox.ResponseScript(this, "showMessage('true','编辑成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('true','编辑失败！',0)");
					}
				}
				else
				{
					bool flag4 = this._act == CodeTable.ActionType.Add.ToString();
					if (flag4)
					{
						this.modelSchoolNotes.ID = Guid.NewGuid();
						this.modelSchoolNotes.UserID = new Guid(base.UserId);
						this.modelSchoolNotes.NoteContent = StringHelper.FilterIllegalWords(this.txtContents.Text);
						this.modelSchoolNotes.NoteTitle = StringHelper.FilterIllegalWords(this.txtTitle.Text);
						this.modelSchoolNotes.NoteDate = new DateTime?(DateTime.Now);
						this.modelSchoolNotes.SchoolColumnID = new int?(base.modelAreaUser.ColumnID);
						this.modelSchoolNotes.SchoolColumnPath = base.modelAreaUser.ColumnPath;
						this.modelSchoolNotes.IsEnabled = this.cbIsEnabled.Checked;
						this.modelSchoolNotes.IsRemind = this.cbIsRemind.Checked;
						this.modelSchoolNotes.SendType = new int?(1);
						this.modelSchoolNotes.Creator = this.ddlCeator.SelectedItem.Text;
						this.modelSchoolNotes.NoteType = new int?(3);
						string text = this.rblListRole_school.SelectedValue;
						bool flag5 = this.rblListRole_school.SelectedItem.Value == "6";
						if (flag5)
						{
							text = "1|2|3|";
							YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
							bool flag6 = curTerm != null;
							if (!flag6)
							{
								MessageBox.ResponseScript(this, "layer.msg('该学校没有设置学期')");
								return;
							}
							string text2 = "";
							foreach (object obj in this.bllSubject.GetGradeList(curTerm.SchoolYear, base.UserName).Tables[0].Rows)
							{
								DataRow dataRow = (DataRow)obj;
								foreach (object obj2 in this.bllSubject.GetClassList(dataRow["ID"].ToString(), base.UserName).Tables[0].Rows)
								{
									DataRow dataRow2 = (DataRow)obj2;
									text2 = text2 + dataRow2["ID"].ToString() + ",";
								}
							}
							bool flag7 = text2.Length > 0;
							if (flag7)
							{
								text2 = text2.Substring(0, text2.Length - 1);
							}
							this.modelSchoolNotes.Ids = text2;
						}
						else
						{
							bool flag8 = this.hidUser.Value.Length > 0;
							if (!flag8)
							{
								MessageBox.ResponseScript(this, "layer.msg('请选择发送范围')");
								return;
							}
							bool flag9 = this.hidUser.Value == "0";
							if (flag9)
							{
								YunEdu.Model.JC_TermInfos curTerm2 = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
								bool flag10 = curTerm2 != null;
								if (!flag10)
								{
									MessageBox.ResponseScript(this, "layer.msg('该学校没有设置学期')");
									return;
								}
								string text3 = "";
								foreach (object obj3 in this.bllSubject.GetGradeList(curTerm2.SchoolYear, base.UserName).Tables[0].Rows)
								{
									DataRow dataRow3 = (DataRow)obj3;
									foreach (object obj4 in this.bllSubject.GetClassList(dataRow3["ID"].ToString(), base.UserName).Tables[0].Rows)
									{
										DataRow dataRow4 = (DataRow)obj4;
										text3 = text3 + dataRow4["ID"].ToString() + ",";
									}
								}
								bool flag11 = text3.Length > 0;
								if (flag11)
								{
									text3 = text3.Substring(0, text3.Length - 1);
								}
								this.modelSchoolNotes.Ids = text3;
							}
						}
						this.modelSchoolNotes.SendArea = text;
						this.modelSchoolNotes.TermID = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
						this.modelSchoolNotes.SchoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
						bool flag12 = this.bllSchoolNotes.Add(this.modelSchoolNotes);
						if (flag12)
						{
							this.btnSubmit.Enabled = false;
							bool flag13 = text != "3";
							if (flag13)
							{
								List<ECB.PC.Model.xy_app_msg> list = new List<ECB.PC.Model.xy_app_msg>();
								List<ECB.PC.Model.xy_app_msg_receive> list2 = new List<ECB.PC.Model.xy_app_msg_receive>();
								int num = 0;
								bool flag14 = this.modelSchoolNotes.IsRemind && this.modelSchoolNotes.IsEnabled;
								if (flag14)
								{
									string msg_content = "{\"content\":\"您收到了一条班级公告，请查看！\",\"url\":\"/htmls/app-list/classnote-detail.html?id=" + this.modelSchoolNotes.ID.ToString() + "\",\"pcUrl\":\"\"}";
									this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
									this.modelxy_app_msg.id = Guid.NewGuid();
									this.modelxy_app_msg.cateId = "02";
									this.modelxy_app_msg.catePath = "02";
									this.modelxy_app_msg.businessId = this.modelSchoolNotes.ID.ToString();
									this.modelxy_app_msg.send_time = new DateTime?(DateTime.Now);
									this.modelxy_app_msg.send_userId = new Guid(base.UserId);
									this.modelxy_app_msg.msg_type = new int?(2);
									this.modelxy_app_msg.receive_type = new int?(3);
									this.modelxy_app_msg.msg_title = "班级公告";
									this.modelxy_app_msg.msg_content = msg_content;
									List<Guid> list3 = new List<Guid>();
									bool flag15 = text.Contains('1');
									if (flag15)
									{
										bool flag16 = this.hidUser.Value != "0" && this.hidUser.Value.Split(new char[]
										{
											','
										}).Length != 0;
										if (flag16)
										{
											foreach (string text4 in this.hidUser.Value.Split(new char[]
											{
												','
											}))
											{
												bool flag17 = text4.Trim() != "";
												if (flag17)
												{
													this.modelTeacher = this.bllTeacher.GetModelByUserId(new Guid(text4));
													bool flag18 = this.modelTeacher != null;
													if (flag18)
													{
														this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
														this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
														this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
														this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
														this.modelxy_app_msg_receive.userId = this.modelTeacher.UserID;
														this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
														this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
														this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
														bool flag19 = !list3.Contains(this.modelTeacher.UserID);
														if (flag19)
														{
															list3.Add(this.modelTeacher.UserID);
															list2.Add(this.modelxy_app_msg_receive);
															num++;
														}
													}
												}
											}
										}
										else
										{
											bool flag20 = !string.IsNullOrEmpty(this.ddlClass.SelectedValue);
											if (flag20)
											{
												DataTable dataTable = this.bllSubject.GetTeacher(string.Concat(new string[]
												{
													" ClassId='",
													this.ddlClass.SelectedValue,
													"' AND UserID!='",
													base.UserId,
													"'"
												})).Tables[0];
												foreach (object obj5 in dataTable.Rows)
												{
													DataRow dataRow5 = (DataRow)obj5;
													this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
													this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
													this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
													this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
													this.modelxy_app_msg_receive.userId = new Guid(dataRow5["UserID"].ToString());
													this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
													this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
													this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
													bool flag21 = !list3.Contains(new Guid(dataRow5["UserID"].ToString()));
													if (flag21)
													{
														list3.Add(new Guid(dataRow5["UserID"].ToString()));
														list2.Add(this.modelxy_app_msg_receive);
														num++;
													}
												}
											}
										}
									}
									bool flag22 = text.Contains('2');
									if (flag22)
									{
										bool flag23 = this.hidUser.Value != "0" && this.hidUser.Value.Split(new char[]
										{
											','
										}).Length != 0;
										if (flag23)
										{
											DataTable dataTable2 = this.bllStudent.GetList("ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'").Tables[0];
											foreach (string text5 in this.hidUser.Value.Split(new char[]
											{
												','
											}))
											{
												bool flag24 = text5 != "";
												if (flag24)
												{
													DataRow[] array3 = dataTable2.Select("ClassID='" + text5 + "'");
													foreach (DataRow dataRow6 in array3)
													{
														ECB.PC.BLL.JC_SchoolNotes jc_SchoolNotes = this.bllSchoolNotes;
														string[] array5 = new string[5];
														array5[0] = " StudentId='";
														int num2 = 1;
														object obj6 = dataRow6["ID"];
														array5[num2] = ((obj6 != null) ? obj6.ToString() : null);
														array5[2] = "' AND a.UserId!='";
														array5[3] = base.UserId;
														array5[4] = "'";
														DataTable dataTable3 = jc_SchoolNotes.GetFamilyInfosByStudent(string.Concat(array5)).Tables[0];
														bool flag25 = dataTable3 != null && dataTable3.Rows.Count > 0;
														if (flag25)
														{
															foreach (object obj7 in dataTable3.Rows)
															{
																DataRow dataRow7 = (DataRow)obj7;
																this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
																this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
																this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
																this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
																this.modelxy_app_msg_receive.userId = new Guid(dataRow7["UserId"].ToString());
																this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
																this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
																this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
																bool flag26 = !list3.Contains(new Guid(dataRow7["UserId"].ToString()));
																if (flag26)
																{
																	list3.Add(new Guid(dataRow7["UserId"].ToString()));
																	list2.Add(this.modelxy_app_msg_receive);
																	num++;
																}
															}
														}
													}
												}
											}
										}
										else
										{
											bool flag27 = !string.IsNullOrEmpty(this.ddlClass.SelectedValue);
											if (flag27)
											{
												DataTable dataTable4 = this.bllSchoolNotes.GetFamilyInfosByStudent(string.Concat(new string[]
												{
													"UserId IS NOT NULL  AND UserId!='",
													base.UserId,
													"' AND a.UserName !='' AND StudentId IN (SELECT ID FROM dbo.JC_StudentInfos WHERE ClassID='",
													this.ddlClass.SelectedValue,
													"')"
												})).Tables[0];
												foreach (object obj8 in dataTable4.Rows)
												{
													DataRow dataRow8 = (DataRow)obj8;
													this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
													this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
													this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
													this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
													this.modelxy_app_msg_receive.userId = new Guid(dataRow8["UserId"].ToString());
													this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
													this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
													this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
													bool flag28 = !list3.Contains(new Guid(dataRow8["UserId"].ToString()));
													if (flag28)
													{
														list3.Add(new Guid(dataRow8["UserId"].ToString()));
														list2.Add(this.modelxy_app_msg_receive);
														num++;
													}
												}
											}
										}
									}
									this.modelxy_app_msg.receive_num = new int?(num);
									list.Add(this.modelxy_app_msg);
								}
								this.bllxy_app_msg_receive.Addappmsg(list, list2);
							}
							MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
						}
					}
				}
			}
		}

		// Token: 0x04000097 RID: 151
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000098 RID: 152
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000099 RID: 153
		private ECB.PC.BLL.JC_SchoolNotes bllSchoolNotes = new ECB.PC.BLL.JC_SchoolNotes();

		// Token: 0x0400009A RID: 154
		private ECB.PC.Model.JC_SchoolNotes modelSchoolNotes = new ECB.PC.Model.JC_SchoolNotes();

		// Token: 0x0400009B RID: 155
		private YunEdu.BLL.JC_Message bllMsg = new YunEdu.BLL.JC_Message();

		// Token: 0x0400009C RID: 156
		private YunEdu.BLL.JC_TeacherDept bllTeacherDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x0400009D RID: 157
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400009E RID: 158
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x0400009F RID: 159
		private ECB.PC.Model.xy_app_msg modelxy_app_msg = new ECB.PC.Model.xy_app_msg();

		// Token: 0x040000A0 RID: 160
		private ECB.PC.BLL.xy_app_msg bllxy_app_msg = new ECB.PC.BLL.xy_app_msg();

		// Token: 0x040000A1 RID: 161
		private ECB.PC.Model.xy_app_msg_receive modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();

		// Token: 0x040000A2 RID: 162
		private ECB.PC.BLL.xy_app_msg_receive bllxy_app_msg_receive = new ECB.PC.BLL.xy_app_msg_receive();

		// Token: 0x040000A3 RID: 163
		private ECB.PC.Model.xy_app_msg_cate modelxy_app_msg_cate = new ECB.PC.Model.xy_app_msg_cate();

		// Token: 0x040000A4 RID: 164
		private ECB.PC.BLL.xy_app_msg_cate bllxy_app_msg_cate = new ECB.PC.BLL.xy_app_msg_cate();

		// Token: 0x040000A5 RID: 165
		private YunEdu.BLL.UserInfos bllTeacher = new YunEdu.BLL.UserInfos();

		// Token: 0x040000A6 RID: 166
		private YunEdu.Model.UserInfos modelTeacher = new YunEdu.Model.UserInfos();

		// Token: 0x040000A7 RID: 167
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x040000A8 RID: 168
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040000A9 RID: 169
		private ECB.PC.BLL.JC_Subjects bllSubject = new ECB.PC.BLL.JC_Subjects();

		// Token: 0x040000AA RID: 170
		public Guid _id;

		// Token: 0x040000AB RID: 171
		protected HtmlForm form1;

		// Token: 0x040000AC RID: 172
		protected TextBox txtTitle;

		// Token: 0x040000AD RID: 173
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040000AE RID: 174
		protected TextBox txtContents;

		// Token: 0x040000AF RID: 175
		protected DropDownList ddlType;

		// Token: 0x040000B0 RID: 176
		protected HiddenField hidselectType;

		// Token: 0x040000B1 RID: 177
		protected DropDownList ddlCeator;

		// Token: 0x040000B2 RID: 178
		protected DropDownList ddlClass;

		// Token: 0x040000B3 RID: 179
		protected CheckBox cbIsRemind;

		// Token: 0x040000B4 RID: 180
		protected CheckBox cbIsEnabled;

		// Token: 0x040000B5 RID: 181
		protected HtmlTableRow sendAll;

		// Token: 0x040000B6 RID: 182
		protected RadioButtonList rblListRole_school;

		// Token: 0x040000B7 RID: 183
		protected HtmlTableRow sendUser;

		// Token: 0x040000B8 RID: 184
		protected TextBox txtUser;

		// Token: 0x040000B9 RID: 185
		protected HiddenField hidUser;

		// Token: 0x040000BA RID: 186
		protected HiddenField hidModel;

		// Token: 0x040000BB RID: 187
		protected Button btnSubmit;
	}
}
