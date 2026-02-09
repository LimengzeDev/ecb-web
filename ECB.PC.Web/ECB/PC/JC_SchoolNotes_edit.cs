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
	// Token: 0x0200008B RID: 139
	public class JC_SchoolNotes_edit : AdminCommonJC
	{
		// Token: 0x06000384 RID: 900 RVA: 0x000444D4 File Offset: 0x000426D4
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

		// Token: 0x06000385 RID: 901 RVA: 0x00044604 File Offset: 0x00042804
		private void InitPage(Guid id = default(Guid))
		{
			DataTable dataTable = this.bllTeacherDept.GetTeacherDepts(base.UserName).Tables[0];
			string cname = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(base.UserId));
			this.ddlCeator.Items.Add(new ListItem(cname));
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.ddlCeator.Items.Add(new ListItem(dataRow["DeptName"].ToString()));
			}
			bool flag = id != Guid.Empty;
			if (flag)
			{
				this.pnlAdd.Visible = false;
			}
			else
			{
				bool flag2 = base.modelAreaUser.IsSchool > 0;
				if (flag2)
				{
					this.pnlCounty.Visible = false;
					this.sendAll.Style.Remove("display");
					this.rblListRole_school.Visible = true;
					this.chkListRole.Visible = false;
				}
				else
				{
					this.pnlCounty.Visible = true;
					this.rblListRole_school.Visible = false;
					this.chkListRole.Visible = true;
					this.sendUser.Style.Remove("display");
					this.txtUser.Text = "所有人员";
					this.hidModel.Value = "dept&self=1";
				}
			}
		}

		// Token: 0x06000386 RID: 902 RVA: 0x000447AC File Offset: 0x000429AC
		private void ShowInfo(Guid id = default(Guid))
		{
			bool flag = id != Guid.Empty;
			if (flag)
			{
				this.modelSchoolNotes = this.bllSchoolNotes.GetModel(id);
				this.lblSchool.Text = this.bllArea.GetModel(this.modelSchoolNotes.SchoolColumnID.Value).AreaName;
				this.txtTitle.Text = this.modelSchoolNotes.NoteTitle;
				this.txtContents.Text = this.modelSchoolNotes.NoteContent;
				this.cbIsEnabled.Checked = this.modelSchoolNotes.IsEnabled;
				this.ddlType.SelectedValue = this.modelSchoolNotes.NoteType.Value.ToString();
				this.ddlCounty.SelectedValue = this.modelSchoolNotes.SendType.ToString();
				ListItem listItem = this.ddlCeator.Items.FindByText(this.modelSchoolNotes.Creator);
				bool flag2 = listItem != null;
				if (flag2)
				{
					listItem.Selected = true;
				}
			}
			else
			{
				this.modeArea = this.bllArea.GetModel(base.modelAreaUser.ColumnID);
				bool flag3 = this.modeArea != null;
				if (flag3)
				{
					this.lblSchool.Text = this.modeArea.AreaName;
				}
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00044918 File Offset: 0x00042B18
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
					this.modelSchoolNotes.NoteType = new int?(Convert.ToInt32(this.ddlType.SelectedValue));
					bool flag3 = this.bllSchoolNotes.Update(this.modelSchoolNotes);
					if (flag3)
					{
						MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','保存失败！',0)");
					}
				}
				else
				{
					bool flag4 = this._act == CodeTable.ActionType.Add.ToString();
					if (flag4)
					{
						string text = "";
						bool flag5 = base.modelAreaUser.IsSchool > 0;
						if (flag5)
						{
							bool flag6 = this.rblListRole_school.SelectedValue == "";
							if (flag6)
							{
								MessageBox.ResponseScript(this, "layer.msg('请选择发送对象')");
								return;
							}
							text = this.rblListRole_school.SelectedValue;
							bool flag7 = this.rblListRole_school.SelectedItem.Value == "6";
							if (flag7)
							{
								text = "1|2|3|";
								this.modelSchoolNotes.Ids = "0";
							}
							else
							{
								bool flag8 = this.hidUser.Value.Length > 0;
								if (!flag8)
								{
									MessageBox.ResponseScript(this, "layer.msg('请选择发送范围')");
									return;
								}
								this.modelSchoolNotes.Ids = this.hidUser.Value;
							}
						}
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
						this.modelSchoolNotes.NoteType = new int?(Convert.ToInt32(this.ddlType.SelectedValue));
						this.modelSchoolNotes.SendArea = text;
						this.modelSchoolNotes.TermID = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
						this.modelSchoolNotes.SchoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
						bool flag9 = this.bllSchoolNotes.Add(this.modelSchoolNotes);
						if (flag9)
						{
							bool flag10 = text != "3";
							if (flag10)
							{
								this.btnSubmit.Enabled = false;
								int num = 0;
								string text2 = "";
								bool flag11 = this.ddlType.SelectedValue == "1";
								if (flag11)
								{
									text2 = "通知";
								}
								else
								{
									bool flag12 = this.ddlType.SelectedValue == "2";
									if (flag12)
									{
										text2 = "公告";
									}
								}
								string msg_content = string.Concat(new string[]
								{
									"{\"content\":\"您收到了一条学校",
									text2,
									"，请查看！\",\"url\":\"/htmls/app-list/school-note-show.html?id=",
									this.modelSchoolNotes.ID.ToString(),
									"\",\"pcUrl\":\"\"}"
								});
								this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
								this.modelxy_app_msg.id = Guid.NewGuid();
								this.modelxy_app_msg.cateId = "02";
								this.modelxy_app_msg.catePath = "02";
								this.modelxy_app_msg.businessId = this.modelSchoolNotes.ID.ToString();
								this.modelxy_app_msg.send_time = new DateTime?(DateTime.Now);
								this.modelxy_app_msg.send_userId = new Guid(base.UserId);
								this.modelxy_app_msg.msg_type = new int?(2);
								this.modelxy_app_msg.receive_type = new int?(3);
								this.modelxy_app_msg.msg_title = "公告通知";
								this.modelxy_app_msg.msg_content = msg_content;
								bool flag13 = this.modelSchoolNotes.IsRemind && this.modelSchoolNotes.IsEnabled;
								if (flag13)
								{
									List<Guid> list = new List<Guid>();
									List<ECB.PC.Model.xy_app_msg> list2 = new List<ECB.PC.Model.xy_app_msg>();
									List<ECB.PC.Model.xy_app_msg_receive> list3 = new List<ECB.PC.Model.xy_app_msg_receive>();
									bool flag14 = base.modelAreaUser.ColumnDepth > 3;
									if (flag14)
									{
										bool flag15 = text.Contains('1');
										if (flag15)
										{
											bool flag16 = this.hidUser.Value != "0" && this.hidUser.Value.Split(new char[]
											{
												','
											}).Length != 0;
											if (flag16)
											{
												foreach (string text3 in this.hidUser.Value.Split(new char[]
												{
													','
												}))
												{
													bool flag17 = text3.Trim() != "";
													if (flag17)
													{
														this.modelTeacher = this.bllTeacher.GetModelByUserId(new Guid(text3));
														bool flag18 = this.modelTeacher != null;
														if (flag18)
														{
															this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
															this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
															this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
															this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
															this.modelxy_app_msg_receive.userId = this.modelTeacher.UserID;
															this.modelxy_app_msg_receive.msg_title = "学校公告";
															this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
															this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
															bool flag19 = !list.Contains(this.modelTeacher.UserID);
															if (flag19)
															{
																list.Add(this.modelTeacher.UserID);
																list3.Add(this.modelxy_app_msg_receive);
																num++;
															}
														}
													}
												}
											}
											else
											{
												List<YunEdu.Model.UserInfos> modelList = new YunEdu.BLL.UserInfos().GetModelList(string.Format("UserStatus=0 AND UserId!='" + base.UserId + "' and IsDelete=0 and ColumnId={0}", this.modelSchoolNotes.SchoolColumnID));
												foreach (YunEdu.Model.UserInfos userInfos in modelList)
												{
													this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
													this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
													this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
													this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
													this.modelxy_app_msg_receive.userId = userInfos.UserID;
													this.modelxy_app_msg_receive.msg_title = "学校公告";
													this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
													this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
													bool flag20 = !list.Contains(userInfos.UserID);
													if (flag20)
													{
														list.Add(userInfos.UserID);
														list3.Add(this.modelxy_app_msg_receive);
														num++;
													}
												}
											}
										}
										bool flag21 = text.Contains('2');
										if (flag21)
										{
											bool flag22 = this.hidUser.Value != "0" && this.hidUser.Value.Split(new char[]
											{
												','
											}).Length != 0;
											if (flag22)
											{
												DataTable dataTable = this.bllStudent.GetList("ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'").Tables[0];
												foreach (string text4 in this.hidUser.Value.Split(new char[]
												{
													','
												}))
												{
													bool flag23 = text4 != "";
													if (flag23)
													{
														DataRow[] array3 = dataTable.Select("GradeID='" + text4 + "'");
														foreach (DataRow dataRow in array3)
														{
															ECB.PC.BLL.JC_SchoolNotes jc_SchoolNotes = this.bllSchoolNotes;
															string[] array5 = new string[5];
															array5[0] = " StudentId='";
															int num2 = 1;
															object obj = dataRow["ID"];
															array5[num2] = ((obj != null) ? obj.ToString() : null);
															array5[2] = "' AND UserId!='";
															array5[3] = base.UserId;
															array5[4] = "'";
															DataTable dataTable2 = jc_SchoolNotes.GetFamilyInfosByStudent(string.Concat(array5)).Tables[0];
															bool flag24 = dataTable2 != null && dataTable2.Rows.Count > 0;
															if (flag24)
															{
																foreach (object obj2 in dataTable2.Rows)
																{
																	DataRow dataRow2 = (DataRow)obj2;
																	this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
																	this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
																	this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
																	this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
																	this.modelxy_app_msg_receive.userId = new Guid(dataRow2["UserId"].ToString());
																	this.modelxy_app_msg_receive.msg_title = "学校公告";
																	this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
																	this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
																	bool flag25 = !list.Contains(new Guid(dataRow2["UserId"].ToString()));
																	if (flag25)
																	{
																		list.Add(new Guid(dataRow2["UserId"].ToString()));
																		list3.Add(this.modelxy_app_msg_receive);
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
												List<YunEdu.Model.JC_FamilyInfos> modelList2 = this.bllFamily.GetModelList(string.Format("ColumnID={0} AND UserId!='" + base.UserId + "'", this.modelSchoolNotes.SchoolColumnID));
												foreach (YunEdu.Model.JC_FamilyInfos jc_FamilyInfos in modelList2)
												{
													this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
													this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
													this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
													this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
													this.modelxy_app_msg_receive.userId = jc_FamilyInfos.UserId;
													this.modelxy_app_msg_receive.msg_title = "学校公告";
													this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
													this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
													bool flag26 = !list.Contains(jc_FamilyInfos.UserId);
													if (flag26)
													{
														list.Add(jc_FamilyInfos.UserId);
														list3.Add(this.modelxy_app_msg_receive);
														num++;
													}
												}
											}
										}
									}
									this.modelxy_app_msg.receive_num = new int?(num);
									list2.Add(this.modelxy_app_msg);
									this.bllxy_app_msg_receive.Addappmsg(list2, list3);
								}
							}
							MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
						}
					}
				}
			}
		}

		// Token: 0x040007BF RID: 1983
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040007C0 RID: 1984
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040007C1 RID: 1985
		private ECB.PC.BLL.JC_SchoolNotes bllSchoolNotes = new ECB.PC.BLL.JC_SchoolNotes();

		// Token: 0x040007C2 RID: 1986
		private ECB.PC.Model.JC_SchoolNotes modelSchoolNotes = new ECB.PC.Model.JC_SchoolNotes();

		// Token: 0x040007C3 RID: 1987
		private YunEdu.BLL.JC_Message bllMsg = new YunEdu.BLL.JC_Message();

		// Token: 0x040007C4 RID: 1988
		private YunEdu.BLL.JC_TeacherDept bllTeacherDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x040007C5 RID: 1989
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040007C6 RID: 1990
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x040007C7 RID: 1991
		private ECB.PC.Model.xy_app_msg modelxy_app_msg = new ECB.PC.Model.xy_app_msg();

		// Token: 0x040007C8 RID: 1992
		private ECB.PC.BLL.xy_app_msg bllxy_app_msg = new ECB.PC.BLL.xy_app_msg();

		// Token: 0x040007C9 RID: 1993
		private ECB.PC.Model.xy_app_msg_receive modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();

		// Token: 0x040007CA RID: 1994
		private ECB.PC.BLL.xy_app_msg_receive bllxy_app_msg_receive = new ECB.PC.BLL.xy_app_msg_receive();

		// Token: 0x040007CB RID: 1995
		private ECB.PC.Model.xy_app_msg_cate modelxy_app_msg_cate = new ECB.PC.Model.xy_app_msg_cate();

		// Token: 0x040007CC RID: 1996
		private ECB.PC.BLL.xy_app_msg_cate bllxy_app_msg_cate = new ECB.PC.BLL.xy_app_msg_cate();

		// Token: 0x040007CD RID: 1997
		private YunEdu.BLL.UserInfos bllTeacher = new YunEdu.BLL.UserInfos();

		// Token: 0x040007CE RID: 1998
		private YunEdu.Model.UserInfos modelTeacher = new YunEdu.Model.UserInfos();

		// Token: 0x040007CF RID: 1999
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x040007D0 RID: 2000
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040007D1 RID: 2001
		public Guid _id;

		// Token: 0x040007D2 RID: 2002
		protected HtmlForm form1;

		// Token: 0x040007D3 RID: 2003
		protected Label lblSchool;

		// Token: 0x040007D4 RID: 2004
		protected HiddenField hidSchoolId;

		// Token: 0x040007D5 RID: 2005
		protected TextBox txtTitle;

		// Token: 0x040007D6 RID: 2006
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040007D7 RID: 2007
		protected TextBox txtContents;

		// Token: 0x040007D8 RID: 2008
		protected DropDownList ddlType;

		// Token: 0x040007D9 RID: 2009
		protected HiddenField hidselectType;

		// Token: 0x040007DA RID: 2010
		protected DropDownList ddlCeator;

		// Token: 0x040007DB RID: 2011
		protected Panel pnlAdd;

		// Token: 0x040007DC RID: 2012
		protected Panel pnlCounty;

		// Token: 0x040007DD RID: 2013
		protected DropDownList ddlCounty;

		// Token: 0x040007DE RID: 2014
		protected CheckBox cbIsRemind;

		// Token: 0x040007DF RID: 2015
		protected CheckBox cbIsEnabled;

		// Token: 0x040007E0 RID: 2016
		protected HtmlTableRow sendAll;

		// Token: 0x040007E1 RID: 2017
		protected CheckBoxList chkListRole;

		// Token: 0x040007E2 RID: 2018
		protected RadioButtonList rblListRole_school;

		// Token: 0x040007E3 RID: 2019
		protected HtmlTableRow sendArea;

		// Token: 0x040007E4 RID: 2020
		protected TextBox txtArea;

		// Token: 0x040007E5 RID: 2021
		protected HiddenField hidArea;

		// Token: 0x040007E6 RID: 2022
		protected HtmlTableRow sendUser;

		// Token: 0x040007E7 RID: 2023
		protected TextBox txtUser;

		// Token: 0x040007E8 RID: 2024
		protected HiddenField hidUser;

		// Token: 0x040007E9 RID: 2025
		protected HiddenField hidModel;

		// Token: 0x040007EA RID: 2026
		protected Button btnSubmit;
	}
}
