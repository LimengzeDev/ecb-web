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
	// Token: 0x02000025 RID: 37
	public class ecb_GradeNotes_edit : AdminCommonJC
	{
		// Token: 0x060000C9 RID: 201 RVA: 0x00010AF4 File Offset: 0x0000ECF4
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

		// Token: 0x060000CA RID: 202 RVA: 0x00010C24 File Offset: 0x0000EE24
		private void InitPage(Guid id = default(Guid))
		{
			string cname = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(base.UserId));
			this.ddlCeator.Items.Add(new ListItem(cname));
			YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
			bool flag = curTerm != null;
			if (flag)
			{
				YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
				YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
				bool flag2 = base.RoleLevel.Contains(4.ToString());
				DataSet dataSet;
				if (flag2)
				{
					dataSet = jc_GradeInfos.GetGradeBySchoolId(base.modelAreaUser.ColumnID.ToString().ToString());
				}
				else
				{
					dataSet = new ECB.PC.BLL.JC_GradeLeader().GetGrades(base.modelAreaUser.ColumnID, new Guid(base.UserId));
				}
				bool flag3 = dataSet != null && dataSet.Tables[0].Rows.Count > 0;
				if (flag3)
				{
					this.ddlGrade.DataSource = dataSet.Tables[0];
					this.ddlGrade.DataTextField = "GradeName";
					this.ddlGrade.DataValueField = "ID";
					this.ddlGrade.DataBind();
				}
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00010D68 File Offset: 0x0000EF68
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
				this.trClass.Visible = false;
				this.divGrade.Visible = false;
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00010E60 File Offset: 0x0000F060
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
					this.modelSchoolNotes.NoteType = new int?(4);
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
						List<string> list = this.hidClassIds.Value.Trim().Split(new char[]
						{
							','
						}, StringSplitOptions.RemoveEmptyEntries).ToList<string>();
						bool flag5 = list.Count == 0;
						if (flag5)
						{
							MessageBox.ResponseScript(this, "layer.msg('请选择要发送的班级')");
						}
						else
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
							this.modelSchoolNotes.NoteType = new int?(4);
							string text = this.rblListRole_school.SelectedValue;
							bool flag6 = this.rblListRole_school.SelectedItem.Value == "6";
							if (flag6)
							{
								text = "1|2|3|";
								YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
								bool flag7 = curTerm != null;
								if (!flag7)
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
								bool flag8 = text2.Length > 0;
								if (flag8)
								{
									text2 = text2.Substring(0, text2.Length - 1);
								}
								this.modelSchoolNotes.Ids = text2;
							}
							this.modelSchoolNotes.SendArea = text;
							this.modelSchoolNotes.TermID = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
							this.modelSchoolNotes.SchoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
							bool flag9 = this.bllSchoolNotes.Add(this.modelSchoolNotes);
							if (flag9)
							{
								this.btnSubmit.Enabled = false;
								bool flag10 = text != "3";
								if (flag10)
								{
									List<ECB.PC.Model.xy_app_msg> list2 = new List<ECB.PC.Model.xy_app_msg>();
									List<ECB.PC.Model.xy_app_msg_receive> list3 = new List<ECB.PC.Model.xy_app_msg_receive>();
									int num = 0;
									bool flag11 = this.modelSchoolNotes.IsRemind && this.modelSchoolNotes.IsEnabled;
									if (flag11)
									{
										string msg_content = "{\"content\":\"您收到了一条年级公告，请查看！\",\"url\":\"/htmls/app-list/classnote-detail.html?id=" + this.modelSchoolNotes.ID.ToString() + "\",\"pcUrl\":\"\"}";
										this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
										this.modelxy_app_msg.id = Guid.NewGuid();
										this.modelxy_app_msg.cateId = "02";
										this.modelxy_app_msg.catePath = "02";
										this.modelxy_app_msg.businessId = this.modelSchoolNotes.ID.ToString();
										this.modelxy_app_msg.send_time = new DateTime?(DateTime.Now);
										this.modelxy_app_msg.send_userId = new Guid(base.UserId);
										this.modelxy_app_msg.msg_type = new int?(2);
										this.modelxy_app_msg.receive_type = new int?(3);
										this.modelxy_app_msg.msg_title = "年级公告";
										this.modelxy_app_msg.msg_content = msg_content;
										List<Guid> list4 = new List<Guid>();
										bool flag12 = text.Contains('1');
										if (flag12)
										{
											foreach (string input in list)
											{
												Guid empty = Guid.Empty;
												bool flag13 = Guid.TryParse(input, out empty);
												if (flag13)
												{
													DataTable dataTable = this.bllSubject.GetTeacher(string.Concat(new string[]
													{
														" ClassId='",
														empty.ToString(),
														"' AND UserID!='",
														base.UserId,
														"'"
													})).Tables[0];
													foreach (object obj3 in dataTable.Rows)
													{
														DataRow dataRow3 = (DataRow)obj3;
														this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
														this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
														this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
														this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
														this.modelxy_app_msg_receive.userId = new Guid(dataRow3["UserID"].ToString());
														this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
														this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
														this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
														bool flag14 = !list4.Contains(new Guid(dataRow3["UserID"].ToString()));
														if (flag14)
														{
															list4.Add(new Guid(dataRow3["UserID"].ToString()));
															list3.Add(this.modelxy_app_msg_receive);
															num++;
														}
													}
												}
											}
										}
										bool flag15 = text.Contains('2');
										if (flag15)
										{
											foreach (string input2 in list)
											{
												Guid empty2 = Guid.Empty;
												bool flag16 = Guid.TryParse(input2, out empty2);
												if (flag16)
												{
													DataTable dataTable2 = this.bllSchoolNotes.GetFamilyInfosByStudent(string.Concat(new string[]
													{
														"UserId IS NOT NULL  AND UserId!='",
														base.UserId,
														"' AND a.UserName !='' AND StudentId IN (SELECT ID FROM dbo.JC_StudentInfos WHERE ClassID='",
														empty2.ToString(),
														"')"
													})).Tables[0];
													foreach (object obj4 in dataTable2.Rows)
													{
														DataRow dataRow4 = (DataRow)obj4;
														this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
														this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
														this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
														this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
														this.modelxy_app_msg_receive.userId = new Guid(dataRow4["UserId"].ToString());
														this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
														this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
														this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
														bool flag17 = !list4.Contains(new Guid(dataRow4["UserId"].ToString()));
														if (flag17)
														{
															list4.Add(new Guid(dataRow4["UserId"].ToString()));
															list3.Add(this.modelxy_app_msg_receive);
															num++;
														}
													}
												}
											}
										}
										this.modelxy_app_msg.receive_num = new int?(num);
										list2.Add(this.modelxy_app_msg);
									}
									this.bllxy_app_msg_receive.Addappmsg(list2, list3);
								}
								MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
							}
						}
					}
				}
			}
		}

		// Token: 0x040001F3 RID: 499
		private ECB.PC.BLL.JC_SchoolNotes bllSchoolNotes = new ECB.PC.BLL.JC_SchoolNotes();

		// Token: 0x040001F4 RID: 500
		private ECB.PC.Model.JC_SchoolNotes modelSchoolNotes = new ECB.PC.Model.JC_SchoolNotes();

		// Token: 0x040001F5 RID: 501
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x040001F6 RID: 502
		private ECB.PC.Model.xy_app_msg modelxy_app_msg = new ECB.PC.Model.xy_app_msg();

		// Token: 0x040001F7 RID: 503
		private ECB.PC.Model.xy_app_msg_receive modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();

		// Token: 0x040001F8 RID: 504
		private ECB.PC.BLL.xy_app_msg_receive bllxy_app_msg_receive = new ECB.PC.BLL.xy_app_msg_receive();

		// Token: 0x040001F9 RID: 505
		private ECB.PC.BLL.JC_Subjects bllSubject = new ECB.PC.BLL.JC_Subjects();

		// Token: 0x040001FA RID: 506
		public Guid _id;

		// Token: 0x040001FB RID: 507
		protected HtmlForm form1;

		// Token: 0x040001FC RID: 508
		protected TextBox txtTitle;

		// Token: 0x040001FD RID: 509
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040001FE RID: 510
		protected TextBox txtContents;

		// Token: 0x040001FF RID: 511
		protected DropDownList ddlType;

		// Token: 0x04000200 RID: 512
		protected HiddenField hidselectType;

		// Token: 0x04000201 RID: 513
		protected DropDownList ddlCeator;

		// Token: 0x04000202 RID: 514
		protected CheckBox cbIsRemind;

		// Token: 0x04000203 RID: 515
		protected CheckBox cbIsEnabled;

		// Token: 0x04000204 RID: 516
		protected HtmlGenericControl divGrade;

		// Token: 0x04000205 RID: 517
		protected DropDownList ddlGrade;

		// Token: 0x04000206 RID: 518
		protected HtmlTableRow trClass;

		// Token: 0x04000207 RID: 519
		protected HiddenField hidClassIds;

		// Token: 0x04000208 RID: 520
		protected HtmlTableRow sendAll;

		// Token: 0x04000209 RID: 521
		protected RadioButtonList rblListRole_school;

		// Token: 0x0400020A RID: 522
		protected Button btnSubmit;
	}
}
