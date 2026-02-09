using System;
using System.Data;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.TeacherQuery
{
	// Token: 0x0200003A RID: 58
	public class Teacher_list : AdminCommonJC
	{
		// Token: 0x0600011B RID: 283 RVA: 0x00014E54 File Offset: 0x00013054
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["schoolId"];
			this._purl = base.Request.QueryString["purl"];
			this._menuId = base.Request.QueryString["MenuId"];
			if (!string.IsNullOrEmpty(text))
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(text));
				if (!this.Page.IsPostBack)
				{
					if (base.modelAreaUser.ColumnDepth > 3)
					{
						this.ddlXingZhi.Visible = false;
					}
					this.InitControls();
					this.BindGridview(this.GetStrWhere());
				}
				if (base.User.IsInRole("Administrator") || base.User.IsInRole("admin"))
				{
					this.GridView1.Columns[1].Visible = true;
					this.GridView1.Columns[4].Visible = true;
					this.GridView1.Columns[12].Visible = true;
					this.GridView1.Columns[13].Visible = true;
				}
				else if (base.modelAreaUser.ColumnDepth <= 1)
				{
					this.GridView1.Columns[1].Visible = true;
					this.GridView1.Columns[4].Visible = true;
					this.GridView1.Columns[12].Visible = false;
					this.GridView1.Columns[13].Visible = false;
				}
				else if (base.modelAreaUser.ColumnDepth <= 4)
				{
					this.GridView1.Columns[1].Visible = false;
					if (base.User.IsInRole("Teacher"))
					{
						this.GridView1.Columns[4].Visible = false;
					}
					else
					{
						this.GridView1.Columns[4].Visible = true;
					}
					this.GridView1.Columns[12].Visible = false;
					this.GridView1.Columns[13].Visible = false;
				}
				else
				{
					this.GridView1.Columns[1].Visible = false;
					this.GridView1.Columns[4].Visible = false;
					this.GridView1.Columns[12].Visible = false;
					this.GridView1.Columns[13].Visible = false;
				}
				return;
			}
			throw new Exception("参数错误！");
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00015152 File Offset: 0x00013352
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00015160 File Offset: 0x00013360
		private void InitControls()
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			this.ddlQualificationID.DataSource = site_Dictionary.GetList("DictTypeId=4");
			this.ddlQualificationID.DataBind();
			this.ddlQualificationID.Items.Insert(0, new ListItem("", "-1"));
			this.ddlFirstDegreedID.DataSource = site_Dictionary.GetList("DictTypeId=4");
			this.ddlFirstDegreedID.DataBind();
			this.ddlFirstDegreedID.Items.Insert(0, new ListItem("", "-1"));
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000151FC File Offset: 0x000133FC
		private void BindGridview(string strWhere)
		{
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("userinfos", strWhere, null);
			this.AspNetPager1.PageSize = int.Parse(this.ddlPageSize.SelectedValue);
			DataSet list = GetRecordByPageOrder.GetList("userinfos", "UserInfoID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "userinfoId,userid,userno,userpwd,tname,userphoto,idcard,newcardid,sex,ispassSchool,TeachingSubject,columnId,columnpath,userstatus,isminban,mobilephone,IsDelete,StatusTime", strWhere, "IsPassSchool asc,UserNo asc", null);
			this.GridView1.DataSource = list;
			this.GridView1.DataBind();
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00015289 File Offset: 0x00013489
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0001529C File Offset: 0x0001349C
		public string GetStrWhere()
		{
			string text = " IsOrg=0 ";
			text = text + " and ColumnPath+'|' like '" + base.modelAreaUser.ColumnPath + "|%'";
			text = text + " and  columnId=" + this.modelArea.ColumnID;
			if (this.ddlTg.SelectedValue != "-1")
			{
				text = text + " and TGTeacher=" + this.ddlTg.SelectedValue;
			}
			if (this.ddlRc.SelectedValue != "-1")
			{
				text = text + " and GPNCTeacher=" + this.ddlRc.SelectedValue;
			}
			if (this.ddlMb.SelectedValue != "-1")
			{
				text = text + " and MBZZTeacher=" + this.ddlMb.SelectedValue;
			}
			if (this.ddlTj.SelectedValue != "-1")
			{
				text = text + " and IsPassCounty=1 and userid in (select userid from userinfos_teacher where IsSuperTeacher=" + this.ddlTj.SelectedValue + ")";
			}
			if (this.ddlHeaderXueKe.SelectedValue != "-1")
			{
				text = text + " and SubjectHeader like '%" + this.ddlHeaderXueKe.SelectedValue + "%'";
			}
			if (this.ddlEliteTeacher.SelectedValue != "-1")
			{
				text = text + " and EliteTeacher like '%" + this.ddlEliteTeacher.SelectedValue + "%'";
			}
			if (this.txtTName.Text != "")
			{
				text = text + " and TName like '%" + this.txtTName.Text.Trim() + "%'";
			}
			if (this.DDLSex.SelectedValue != "-1")
			{
				text = text + " and Sex = '" + this.DDLSex.SelectedValue + "'";
			}
			if (this.DDLStatus.SelectedValue != "-1")
			{
				text = text + " and UserStatus='" + this.DDLStatus.SelectedValue + "'";
			}
			if (this.txtAge1.Text.Trim() != "" && this.txtAge2.Text.Trim() != "")
			{
				string text2 = text;
				text = string.Concat(new string[]
				{
					text2,
					" and Birthday between '",
					DateTime.Now.AddYears(-int.Parse(this.txtAge2.Text)).ToShortDateString(),
					"' and '",
					DateTime.Now.AddYears(-int.Parse(this.txtAge1.Text)).ToShortDateString(),
					"'"
				});
			}
			if (this.txtTName.Text != "")
			{
				text = text + " and TName like '%" + this.txtTName.Text.Trim() + "%'";
			}
			if (this.ddlCurrentTeachingPeriod.SelectedValue != "-1")
			{
				text = text + " and userid in (select userid from UserInfos_Teacher where CurrentTeachingPeriod = '" + this.ddlCurrentTeachingPeriod.SelectedValue + "')";
				string text3 = "";
				string selectedValue = this.ddlCurrentTeachingPeriod.SelectedValue;
				if (selectedValue != null)
				{
					if (!(selectedValue == "高中"))
					{
						if (!(selectedValue == "初中"))
						{
							if (!(selectedValue == "小学"))
							{
								if (selectedValue == "幼儿园")
								{
									foreach (object obj in this.CheckBoxList1.Items)
									{
										ListItem listItem = (ListItem)obj;
										if (listItem.Selected)
										{
											text3 = text3 + "," + listItem.Value;
										}
									}
								}
							}
							else
							{
								foreach (object obj2 in this.CheckBoxList2.Items)
								{
									ListItem listItem = (ListItem)obj2;
									if (listItem.Selected)
									{
										text3 = text3 + "," + listItem.Value;
									}
								}
							}
						}
						else
						{
							foreach (object obj3 in this.CheckBoxList3.Items)
							{
								ListItem listItem = (ListItem)obj3;
								if (listItem.Selected)
								{
									text3 = text3 + "," + listItem.Value;
								}
							}
						}
					}
					else
					{
						foreach (object obj4 in this.CheckBoxList4.Items)
						{
							ListItem listItem = (ListItem)obj4;
							if (listItem.Selected)
							{
								text3 = text3 + "," + listItem.Value;
							}
						}
					}
				}
				if (text3.Length > 0)
				{
					text3 = text3.Substring(1);
					text = text + " and TeachingSubject like '%" + text3 + "%'";
				}
			}
			if (this.dllUserTypeID.SelectedValue != "-1")
			{
				string text2 = text;
				text = string.Concat(new string[]
				{
					text2,
					" and UserTypeID=",
					this.dllUserTypeID.SelectedValue.Substring(0, 1),
					" and UserTypeName='",
					this.dllUserTypeID.SelectedValue.Substring(1, this.dllUserTypeID.SelectedValue.Length - 1),
					"'"
				});
			}
			if (this.txtJobEmployTime.Text.Trim() != "")
			{
				if (this.ddljobEmployTime.SelectedValue == "1")
				{
					text = text + " and WorkingTime > '" + this.txtJobEmployTime.Text + "'";
				}
				else
				{
					text = text + " and WorkingTime < '" + this.txtJobEmployTime.Text + "'";
				}
			}
			if (this.ddlIsHeadteacher.SelectedValue != "-1")
			{
				text = text + " and userid in (select userid from UserInfos_Teacher where IsHeadteacher=" + this.ddlIsHeadteacher.SelectedValue + ")";
			}
			if (this.txtIdCard.Text.Trim() != "")
			{
				text = text + " and IdCard = '" + DESEncrypt.Encrypt(this.txtIdCard.Text.Trim()) + "'";
			}
			if (this.txtBianHao.Text.Trim() != "")
			{
				text = text + " and UserNo like '%" + this.txtBianHao.Text.Trim() + "%'";
			}
			if (this.ddlXingZhi.SelectedValue != "-1")
			{
				text = text + " and IsMinBan=" + this.ddlXingZhi.SelectedValue;
			}
			if (this.ddlFirstDegreedID.SelectedValue != "-1")
			{
				text = text + " and FirstDegreeID=" + this.ddlFirstDegreedID.SelectedValue;
			}
			if (this.ddlQualificationID.SelectedValue != "-1")
			{
				text = text + " and QualificationID=" + this.ddlQualificationID.SelectedValue;
			}
			if (this.txtGraduateSchool.Text.Trim() != "")
			{
				text = text + " and GraduateSchool like '%" + this.txtGraduateSchool.Text.Trim() + "%'";
			}
			if (this.txtLastGraduateSchool.Text.Trim() != "")
			{
				text = text + " and LastGraduateSchool like '%" + this.txtLastGraduateSchool.Text.Trim() + "%'";
			}
			if (this.txtMajorName.Text.Trim() != "")
			{
				text = text + " and MajorName like '%" + this.txtMajorName.Text.Trim() + "%'";
			}
			if (this.txtLastMajorName.Text.Trim() != "")
			{
				text = text + " and LastMajorName like '%" + this.txtLastMajorName.Text.Trim() + "%'";
			}
			return text;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00015C6C File Offset: 0x00013E6C
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00015C7C File Offset: 0x00013E7C
		protected void ddlHeaderXueKe_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00015C8C File Offset: 0x00013E8C
		protected void DDLStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00015C9C File Offset: 0x00013E9C
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00015CAC File Offset: 0x00013EAC
		protected void DDLSex_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00015CBC File Offset: 0x00013EBC
		public bool CheckLabelDisplay(string role, string depth)
		{
			bool result;
			if (role.Equals("SchoolAdmin"))
			{
				if (depth != null)
				{
					if (depth == "1")
					{
						return false;
					}
					if (depth == "2")
					{
						return false;
					}
					if (depth == "3")
					{
						return false;
					}
				}
				result = false;
			}
			else if (role.Equals("CountyAdmin"))
			{
				if (depth != null)
				{
					if (depth == "1")
					{
						return false;
					}
					if (depth == "2")
					{
						return false;
					}
					if (depth == "3")
					{
						return true;
					}
				}
				result = false;
			}
			else if (role.Equals("CityAdmin"))
			{
				if (depth != null)
				{
					if (depth == "1")
					{
						return false;
					}
					if (depth == "2")
					{
						return true;
					}
					if (depth == "3")
					{
						return true;
					}
				}
				result = false;
			}
			else
			{
				result = !role.Equals("Teacher");
			}
			return result;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00015DE8 File Offset: 0x00013FE8
		protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				if (this.GridView1.EditIndex == -1)
				{
					Label label = (Label)e.Row.FindControl("Label1");
					Label label2 = (Label)e.Row.FindControl("Label2");
					Label label3 = (Label)e.Row.FindControl("lblPwd");
					Label label4 = (Label)e.Row.FindControl("lblLock");
					Label label5 = (Label)e.Row.FindControl("lblSchoolName");
					Label label6 = (Label)e.Row.FindControl("lblEmail");
					Image image = (Image)e.Row.FindControl("imgUserPhoto");
					Label label7 = (Label)e.Row.FindControl("lblMobilePhone");
					LinkButton linkButton = (LinkButton)e.Row.FindControl("lnbDetail");
					LinkButton linkButton2 = (LinkButton)e.Row.FindControl("lnbChangeRecord");
					linkButton.Attributes.Add("onclick", string.Concat(new object[]
					{
						"javascript:Detail('",
						DataBinder.Eval(e.Row.DataItem, "UserId"),
						"','",
						dataRowView["TName"].ToString(),
						"')"
					}));
					try
					{
						label7.Text = DESEncrypt.Decrypt(dataRowView["MobilePhone"].ToString());
					}
					catch (Exception ex)
					{
						label7.Text = ex.Message + "已经自动重置为空密码了";
						GetRecordByPageOrder.ExeSql(string.Concat(new string[]
						{
							"update userinfos set MobilePhone='",
							DESEncrypt.Encrypt(""),
							"' where userid='",
							dataRowView["userid"].ToString(),
							"'"
						}), null);
					}
					if (image != null)
					{
						image.ImageUrl = dataRowView["UserPhoto"].ToString();
					}
					if (label6 != null)
					{
						MembershipUser user = Membership.GetUser(new Guid(this.GridView1.DataKeys[e.Row.RowIndex][0].ToString()));
						if (user != null)
						{
							label6.Text = user.Email;
						}
					}
					if (label5 != null)
					{
						this.modelArea = this.bllArea.GetModel(int.Parse(this.GridView1.DataKeys[e.Row.RowIndex][2].ToString()));
						if (this.modelArea != null)
						{
							label5.Text = this.modelArea.AreaName;
						}
					}
					try
					{
						if (label3 != null && label3.Text != "")
						{
							if (base.User.IsInRole("Admin") || base.User.IsInRole("Administrator"))
							{
								label3.Text = DESEncrypt.Decrypt(label3.Text);
							}
							else if (base.modelAreaUser.ColumnDepth <= 3)
							{
								label3.Text = DESEncrypt.Decrypt(label3.Text);
							}
							else
							{
								label3.Text = "保密";
							}
						}
					}
					catch (Exception ex2)
					{
						label3.Text = ex2.Message;
					}
					if (GetRecordByPageOrder.GetCount("aspnet_Membership", "IsLockedOut=1 and UserId='" + dataRowView["UserId"].ToString() + "'", DbHelperSQL.CommonConnection) == 1)
					{
						label4.Text = "锁定";
					}
					else
					{
						label4.Text = "";
					}
					Label label8 = (Label)e.Row.FindControl("lblUserStatus");
					if (label8 != null)
					{
						string text = label8.Text;
						if (text != null)
						{
							if (!(text == "0"))
							{
								if (!(text == "1"))
								{
									if (!(text == "2"))
									{
										if (text == "3")
										{
											label8.Text = "死亡";
										}
									}
									else
									{
										label8.Text = "退休";
									}
								}
								else
								{
									label8.Text = "离职";
								}
							}
							else
							{
								label8.Text = "在职";
							}
						}
						if (label8.Text != "0" && DataBinder.Eval(e.Row.DataItem, "StatusTime").ToString() != "")
						{
							Label label9 = label8;
							label9.Text = label9.Text + "(" + Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "StatusTime")).ToString("yyyy-MM-dd") + ")";
						}
					}
				}
			}
		}

		// Token: 0x04000293 RID: 659
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000294 RID: 660
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000295 RID: 661
		public string _purl = string.Empty;

		// Token: 0x04000296 RID: 662
		public string _menuId = string.Empty;

		// Token: 0x04000297 RID: 663
		protected HtmlForm form1;

		// Token: 0x04000298 RID: 664
		protected DropDownList ddlPageSize;

		// Token: 0x04000299 RID: 665
		protected DropDownList ddlHeaderXueKe;

		// Token: 0x0400029A RID: 666
		protected DropDownList ddlEliteTeacher;

		// Token: 0x0400029B RID: 667
		protected DropDownList DDLSex;

		// Token: 0x0400029C RID: 668
		protected DropDownList DDLStatus;

		// Token: 0x0400029D RID: 669
		protected TextBox txtAge1;

		// Token: 0x0400029E RID: 670
		protected TextBox txtAge2;

		// Token: 0x0400029F RID: 671
		protected DropDownList ddlCurrentTeachingPeriod;

		// Token: 0x040002A0 RID: 672
		protected DropDownList dllUserTypeID;

		// Token: 0x040002A1 RID: 673
		protected TextBox txtJobEmployTime;

		// Token: 0x040002A2 RID: 674
		protected DropDownList ddljobEmployTime;

		// Token: 0x040002A3 RID: 675
		protected DropDownList ddlIsHeadteacher;

		// Token: 0x040002A4 RID: 676
		protected CheckBoxList CheckBoxList1;

		// Token: 0x040002A5 RID: 677
		protected CheckBoxList CheckBoxList2;

		// Token: 0x040002A6 RID: 678
		protected CheckBoxList CheckBoxList3;

		// Token: 0x040002A7 RID: 679
		protected CheckBoxList CheckBoxList4;

		// Token: 0x040002A8 RID: 680
		protected DropDownList ddlFirstDegreedID;

		// Token: 0x040002A9 RID: 681
		protected TextBox txtGraduateSchool;

		// Token: 0x040002AA RID: 682
		protected TextBox txtMajorName;

		// Token: 0x040002AB RID: 683
		protected DropDownList ddlQualificationID;

		// Token: 0x040002AC RID: 684
		protected TextBox txtLastGraduateSchool;

		// Token: 0x040002AD RID: 685
		protected TextBox txtLastMajorName;

		// Token: 0x040002AE RID: 686
		protected DropDownList ddlTj;

		// Token: 0x040002AF RID: 687
		protected DropDownList ddlRc;

		// Token: 0x040002B0 RID: 688
		protected DropDownList ddlTg;

		// Token: 0x040002B1 RID: 689
		protected DropDownList ddlMb;

		// Token: 0x040002B2 RID: 690
		protected TextBox txtTName;

		// Token: 0x040002B3 RID: 691
		protected TextBox txtIdCard;

		// Token: 0x040002B4 RID: 692
		protected TextBox txtBianHao;

		// Token: 0x040002B5 RID: 693
		protected DropDownList ddlXingZhi;

		// Token: 0x040002B6 RID: 694
		protected Button btnSearch;

		// Token: 0x040002B7 RID: 695
		protected GridView GridView1;

		// Token: 0x040002B8 RID: 696
		protected Panel pnlPage;

		// Token: 0x040002B9 RID: 697
		protected AspNetPager AspNetPager1;
	}
}
