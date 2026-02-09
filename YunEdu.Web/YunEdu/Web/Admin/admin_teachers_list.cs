using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;
using YunEdu.Model;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Web.Admin
{
	// Token: 0x020000AF RID: 175
	public class admin_teachers_list : AdminCommonJC
	{
		// Token: 0x0600044E RID: 1102 RVA: 0x0004EDE0 File Offset: 0x0004CFE0
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = DESEncrypt.Encrypt(base.Request.Url.PathAndQuery);
			this._menuId = base.Request.QueryString["MenuId"];
			if (base.Request.QueryString["Id"] != null)
			{
				this._id = base.Request.QueryString["Id"].ToString();
			}
			if (base.Request.QueryString["areaColumnId"] != null)
			{
				this._areaColumnId = base.Request.QueryString["areaColumnId"].ToString();
			}
			if (ConfigurationManager.AppSettings["OpenWebFileServer"].ToString().Equals("1"))
			{
				this._openWebFileServerUrl = ConfigurationManager.AppSettings["OpenWebFileServerUrl"].ToString();
			}
			if (!this.Page.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				if (base.modelAreaUser.ColumnDepth > 3)
				{
					this.ddlXingZhi.Visible = false;
				}
				this.InitControls();
				this.BindGridview(this.GetStrWhere());
			}
			if (base.modelAreaUser.ColumnDepth > 2)
			{
				this.OrgChange.Visible = true;
				new List<object>();
				try
				{
					string strWhere = "ColumnId=" + base.modelAreaUser.ColumnPath.Split(new char[]
					{
						'|'
					})[2];
					DataSet list = this.bllDepartment.GetList(0, strWhere, "ISNULL(OrderId,9999),OrderId");
					if (list != null && list.Tables.Count > 0)
					{
						List<object> list2 = this.GetList(list.Tables[0], "ID", "DeptName", "", "Dept");
						this.strNodes = JsonConvert.SerializeObject(list2);
					}
					goto IL_1E5;
				}
				catch (Exception)
				{
					throw;
				}
			}
			this.OrgChange.Visible = false;
			IL_1E5:
			if (base.RoleLevel.Contains(7.ToString()))
			{
				this.pnlChangeInfo.Visible = false;
				this.btnDel.Visible = false;
				this.pnlCommon.Visible = false;
				this.pnlTips.Visible = false;
				this.btnAdd.Visible = false;
			}
			else
			{
				this.pnlChangeInfo.Visible = true;
				this.btnDel.Visible = true;
				if (base.User.IsInRole(4.ToString()))
				{
					this.pnlTips.Visible = false;
				}
				else
				{
					this.pnlTips.Visible = true;
				}
			}
			if (base.User.IsInRole("Admin") || base.User.IsInRole("Administrator"))
			{
				this.btnResetAll.Visible = true;
				this.btnPassAll.Visible = true;
				this.btnDelAll.Visible = true;
			}
			else
			{
				this.btnResetAll.Visible = true;
				this.btnPassAll.Visible = false;
				this.btnDelAll.Visible = false;
			}
			if (base.User.IsInRole("Administrator") || base.User.IsInRole("admin"))
			{
				this.GridView1.Columns[1].Visible = true;
				this.GridView1.Columns[4].Visible = true;
				this.GridView1.Columns[12].Visible = true;
				this.GridView1.Columns[13].Visible = true;
				return;
			}
			if (base.User.IsInRole("Organizations"))
			{
				this.pnlChangeInfo.Visible = false;
				YunEdu.Model.Train_Organizations train_Organizations = new YunEdu.Model.Train_Organizations();
				YunEdu.BLL.Train_Organizations train_Organizations2 = new YunEdu.BLL.Train_Organizations();
				train_Organizations = train_Organizations2.GetModel(base.UserName);
				if (train_Organizations != null)
				{
					if (train_Organizations.OrgAddress.Contains("北京"))
					{
						this.GridView1.Columns[1].Visible = false;
						this.GridView1.Columns[10].Visible = false;
						this.GridView1.Columns[12].Visible = false;
						this.GridView1.Columns[13].Visible = false;
						return;
					}
					this.GridView1.Columns[1].Visible = true;
					this.GridView1.Columns[4].Visible = true;
					this.GridView1.Columns[12].Visible = false;
					this.GridView1.Columns[13].Visible = false;
					return;
				}
			}
			else
			{
				if (base.modelAreaUser.ColumnDepth <= 1)
				{
					this.GridView1.Columns[1].Visible = true;
					this.GridView1.Columns[4].Visible = true;
					this.GridView1.Columns[12].Visible = false;
					this.GridView1.Columns[13].Visible = false;
					return;
				}
				if (base.modelAreaUser.ColumnDepth <= 4)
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
					return;
				}
				this.GridView1.Columns[1].Visible = false;
				this.GridView1.Columns[4].Visible = false;
				this.GridView1.Columns[12].Visible = false;
				this.GridView1.Columns[13].Visible = false;
			}
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0004F3EC File Offset: 0x0004D5EC
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0004F3F8 File Offset: 0x0004D5F8
		private void InitControls()
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			this.ddlQualificationID.DataSource = site_Dictionary.GetList("DictTypeId=4");
			this.ddlQualificationID.DataBind();
			this.ddlQualificationID.Items.Insert(0, new ListItem("", "-1"));
			this.ddlFirstDegreedID.DataSource = site_Dictionary.GetList("DictTypeId=4");
			this.ddlFirstDegreedID.DataBind();
			this.ddlFirstDegreedID.Items.Insert(0, new ListItem("", "-1"));
			this.bllArea.BindColumnList("(ColumnDepth=2 or ColumnDepth=3)  and IsDelete=0 and IsSub=0", 2, this.ddlAreaCountry, "", true, "请选择县区");
			if (base.modelAreaUser.ColumnDepth == 4 || base.modelAreaUser.ColumnDepth == 3)
			{
				if (base.modelAreaUser.ColumnDepth == 4)
				{
					GetRecordByPageOrder.BindColumnList("bm_areas", "areaName,columnId", "areaName", "columnId", "ColumnDepth>=4 and columnpath like '" + base.modelAreaUser.ColumnPath.Replace("|" + base.modelAreaUser.ColumnID, "") + "|%'  and IsDelete=0", "customOrderId asc,ColumnOrder asc", this.ddlToAreaId, "", true, "请选择目标学校");
				}
				else
				{
					GetRecordByPageOrder.BindColumnList("bm_areas", "areaName,columnId", "areaName", "columnId", "ColumnDepth>=4 and columnpath like '" + base.modelAreaUser.ColumnPath + "|%'  and IsDelete=0", "customOrderId asc,ColumnOrder asc", this.ddlToAreaId, "", true, "请选择目标学校");
				}
				this.spanTransfer.Visible = true;
				this.spanTransfer2.Visible = true;
				return;
			}
			if (base.User.IsInRole("Administrator") || base.User.IsInRole("admin") || base.User.IsInRole("Organizations"))
			{
				this.spanTransfer.Visible = false;
				this.spanTransfer2.Visible = true;
				return;
			}
			this.spanTransfer.Visible = false;
			this.spanTransfer2.Visible = false;
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0004F614 File Offset: 0x0004D814
		private void BindGridview(string strWhere)
		{
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("userinfos", strWhere, null);
			this.AspNetPager1.PageSize = int.Parse(this.ddlPageSize.SelectedValue);
			DataSet list = GetRecordByPageOrder.GetList("userinfos", "UserInfoID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "userinfoId,userid,userno,userpwd,tname,userphoto,idcard,newcardid,sex,ispassSchool,TeachingSubject,columnId,columnpath,userstatus,isminban,mobilephone,IsDelete,StatusTime", strWhere, "IsPassSchool asc,UserNo asc", null);
			this.GridView1.DataSource = list;
			this.GridView1.DataBind();
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0004F69C File Offset: 0x0004D89C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0004F6AC File Offset: 0x0004D8AC
		public string GetStrWhere()
		{
			string text = " IsOrg=0 ";
			new YunEdu.Model.BM_Areas();
			if (!string.IsNullOrEmpty(this.Area_Basic1.CurrentColumnPath))
			{
				text = text + " and  ColumnPath+'|' like '" + this.Area_Basic1.CurrentColumnPath + "|%'";
			}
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
				string selectedValue;
				if ((selectedValue = this.ddlCurrentTeachingPeriod.SelectedValue) != null)
				{
					if (!(selectedValue == "高中"))
					{
						if (!(selectedValue == "初中"))
						{
							if (selectedValue == "小学")
							{
								goto IL_44E;
							}
							if (!(selectedValue == "幼儿园"))
							{
								goto IL_50A;
							}
							goto IL_4AC;
						}
					}
					else
					{
						using (IEnumerator enumerator = this.CheckBoxList4.Items.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								ListItem listItem = (ListItem)obj;
								if (listItem.Selected)
								{
									text3 = text3 + "," + listItem.Value;
								}
							}
							goto IL_50A;
						}
					}
					using (IEnumerator enumerator2 = this.CheckBoxList3.Items.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							ListItem listItem2 = (ListItem)obj2;
							if (listItem2.Selected)
							{
								text3 = text3 + "," + listItem2.Value;
							}
						}
						goto IL_50A;
					}
					IL_44E:
					using (IEnumerator enumerator3 = this.CheckBoxList2.Items.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							object obj3 = enumerator3.Current;
							ListItem listItem3 = (ListItem)obj3;
							if (listItem3.Selected)
							{
								text3 = text3 + "," + listItem3.Value;
							}
						}
						goto IL_50A;
					}
					IL_4AC:
					foreach (object obj4 in this.CheckBoxList1.Items)
					{
						ListItem listItem4 = (ListItem)obj4;
						if (listItem4.Selected)
						{
							text3 = text3 + "," + listItem4.Value;
						}
					}
				}
				IL_50A:
				if (text3.Length > 0)
				{
					text3 = text3.Substring(1);
					text = text + " and TeachingSubject like '%" + text3 + "%'";
				}
			}
			if (this.dllUserTypeID.SelectedValue != "-1")
			{
				string text4 = text;
				text = string.Concat(new string[]
				{
					text4,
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

		// Token: 0x06000454 RID: 1108 RVA: 0x0004FF40 File Offset: 0x0004E140
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0004FF4E File Offset: 0x0004E14E
		protected void ddlHeaderXueKe_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0004FF5C File Offset: 0x0004E15C
		protected void DDLStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0004FF6A File Offset: 0x0004E16A
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0004FF78 File Offset: 0x0004E178
		protected void DDLSex_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0004FF88 File Offset: 0x0004E188
		private string GetUserRole()
		{
			string result = "";
			if (base.User.IsInRole("Visitors"))
			{
				result = "Visitors";
			}
			if (base.User.IsInRole("Teacher"))
			{
				result = "Teacher";
			}
			if (base.User.IsInRole("SchoolAdmin"))
			{
				result = "SchoolAdmin";
			}
			if (base.User.IsInRole("CountyAdmin"))
			{
				result = "CountyAdmin";
			}
			if (base.User.IsInRole("CityAdmin"))
			{
				result = "CityAdmin";
			}
			if (base.User.IsInRole("ProvinceAdmin"))
			{
				result = "ProvinceAdmin";
			}
			if (base.User.IsInRole("Administrator"))
			{
				result = "Administrator";
			}
			return result;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00050044 File Offset: 0x0004E244
		public bool CheckLabelDisplay(string role, string depth)
		{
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
				return false;
			}
			if (role.Equals("CountyAdmin"))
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
				return false;
			}
			if (role.Equals("CityAdmin"))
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
				return false;
			}
			return !role.Equals("Teacher");
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0005012C File Offset: 0x0004E32C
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
					LinkButton linkButton3 = (LinkButton)e.Row.FindControl("lnbDA");
					linkButton3.Attributes.Add("onclick", string.Concat(new object[]
					{
						"javascript:YWDADetail('",
						DataBinder.Eval(e.Row.DataItem, "userid"),
						"','",
						DataBinder.Eval(e.Row.DataItem, "tname"),
						"')"
					}));
					Label label8 = (Label)e.Row.FindControl("lblUserStatus");
					if (label8 != null)
					{
						string text;
						if ((text = label8.Text) != null)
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

		// Token: 0x0600045C RID: 1116 RVA: 0x0005068C File Offset: 0x0004E88C
		protected void btnHMC_Click(object sender, EventArgs e)
		{
			try
			{
				string columnPath = base.modelAreaUser.ColumnPath;
				if (this.GetUserRole() == "CountyAdmin")
				{
					this._strwhere = " IsPassSchool = 1 and IsPassCounty=1 and (EliteTeacher like '4' or SubjectHeader like '4' ) and schoolpath like '" + columnPath + "|%' ";
				}
				else if (this.GetUserRole() == "CityAdmin")
				{
					this._strwhere = " IsPassSchool = 1 and IsPassCounty=1 and IsPassCity = 1 and (EliteTeacher like '3' or SubjectHeader like '3') and countyPath like '" + columnPath + "|%' ";
				}
				else if (this.GetUserRole() == "ProvinceAdmin")
				{
					this._strwhere = " IsPassSchool = 1 and IsPassCounty=1 and IsPassCity = 1 and IsPassProvince = 1 and (EliteTeacher like '2' or SubjectHeader like '2' ) and schoolpath like '" + columnPath + "|%'  ";
				}
				else if (this.GetUserRole() == "SchoolAdmin")
				{
					this._strwhere = " IsPassSchool = 1 and (EliteTeacher like '4' or SubjectHeader like '4' ) and schoolpath = '" + columnPath + "' ";
				}
				DataTable dataTable = GetRecordByPageOrder.GetListByVW("vw_userinfos_GG_XK", 0, "*", this._strwhere, "userno", null).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					dataTable = dataTable.DefaultView.ToTable(false, new string[]
					{
						"UserNo",
						"TName",
						"EliteTeacher",
						"SubjectHeader",
						"SchoolName",
						"CountyName",
						"CityName"
					});
					string str = DESEncrypt.Decrypt(base.Request.Cookies["UserName"].Value);
					string text = ConfigHelper.GetConfigString("FileFolder") + DESEncrypt.Encrypt(str + "骨干教师与学科带头人") + ".xls";
					string strFileName = base.Server.MapPath(text);
					this.excelUrl.NavigateUrl = text;
					this.excelUrl.Text = "骨干教师与学科带头人信息下载，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
					this.ExportHMC(dataTable, strFileName);
					MessageBox.Show(this, "骨干教师与学科带头人信息成成功，请点击按钮下的链接地址下载！");
				}
				else
				{
					MessageBox.Show(this, "本级无骨干教师与学科带头人或未审核通过，此操作无法完成！");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message);
			}
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0005089C File Offset: 0x0004EA9C
		public void ExportHMC(DataTable dtSource, string strFileName)
		{
			HSSFWorkbook hssfworkbook = new HSSFWorkbook();
			HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet();
			HSSFRow hssfrow = (HSSFRow)hssfsheet.CreateRow(0);
			hssfrow.CreateCell(0).SetCellValue("编号");
			hssfrow.CreateCell(1).SetCellValue("姓名");
			hssfrow.CreateCell(2).SetCellValue("地区/学校");
			hssfrow.CreateCell(3).SetCellValue("骨干教师");
			hssfrow.CreateCell(4).SetCellValue("学科带头人");
			this.dicts = this.bllDictionary.GetModelList(" DictTypeId =12 or DictTypeId = 13 ");
			for (int i = 0; i < dtSource.Rows.Count; i++)
			{
				hssfrow = (HSSFRow)hssfsheet.CreateRow(i + 1);
				for (int j = 0; j < 5; j++)
				{
					if (j < 2)
					{
						hssfrow.CreateCell(j).SetCellValue(dtSource.Rows[i][j].ToString());
					}
					else if (j == 2)
					{
						hssfrow.CreateCell(j).SetCellValue(this.GetDict(12, dtSource.Rows[i][j].ToString()));
					}
					else if (j == 3)
					{
						hssfrow.CreateCell(j).SetCellValue(this.GetDict(12, dtSource.Rows[i][j].ToString()));
					}
					else if (j == 4)
					{
						if (this.GetUserRole() == "CountyAdmin")
						{
							hssfrow.CreateCell(j).SetCellValue(dtSource.Rows[i]["SchoolName"].ToString());
						}
						else if (this.GetUserRole() == "CityAdmin")
						{
							hssfrow.CreateCell(j).SetCellValue(dtSource.Rows[i]["CountyName"].ToString());
						}
						else if (this.GetUserRole() == "ProvinceAdmin")
						{
							hssfrow.CreateCell(j).SetCellValue(dtSource.Rows[i]["CityName"].ToString());
						}
					}
				}
			}
			using (new MemoryStream())
			{
				using (FileStream fileStream = new FileStream(strFileName, FileMode.Create, FileAccess.Write))
				{
					hssfworkbook.Write(fileStream);
				}
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00050B1C File Offset: 0x0004ED1C
		private string GetDict(int typeid, string value)
		{
			foreach (YunEdu.Model.Site_Dictionary site_Dictionary in this.dicts)
			{
				if (site_Dictionary.DictTypeId == typeid && site_Dictionary.DictValue == value)
				{
					return site_Dictionary.DictText;
				}
			}
			return "";
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00050B8C File Offset: 0x0004ED8C
		protected void btnExportTeacher_Click(object sender, EventArgs e)
		{
			string strWhere = this.GetStrWhere();
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("省");
			dataTable.Columns.Add("市");
			dataTable.Columns.Add("县区");
			dataTable.Columns.Add("学校");
			dataTable.Columns.Add("教师编号");
			dataTable.Columns.Add("身份证号");
			dataTable.Columns.Add("姓名");
			dataTable.Columns.Add("密码");
			dataTable.Columns.Add("用户邮箱");
			dataTable.Columns.Add("QQ");
			dataTable.Columns.Add("学段");
			dataTable.Columns.Add("学科");
			YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
			YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
			YunEdu.Model.BM_Areas bm_Areas3 = new YunEdu.Model.BM_Areas();
			DataTable dataTable2 = new DataTable();
			if (this.ddlOption.SelectedValue.Equals("1"))
			{
				dataTable2 = GetRecordByPageOrder.GetList("userinfos", "UserInfoID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", strWhere, "IsPassSchool asc,UserNo desc", null).Tables[0];
			}
			dataTable.Columns.Add("电话");
			if (this.ddlOption.SelectedValue.Equals("2"))
			{
				dataTable2 = new YunEdu.BLL.UserInfos().GetList(strWhere + " order by IsPassSchool asc,UserNo desc").Tables[0];
			}
			foreach (object obj in dataTable2.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				bm_Areas = this.bllArea.GetModel(int.Parse(dataRow["columnId"].ToString()));
				dataRow2["省"] = this.bllArea.GetModel(int.Parse(bm_Areas.ColumnPath.Substring(0, 1))).AreaName;
				if (bm_Areas != null)
				{
					dataRow2["学校"] = bm_Areas.AreaName;
					bm_Areas2 = this.bllArea.GetModel(int.Parse(bm_Areas.ParentID.ToString()));
					if (bm_Areas2 != null)
					{
						dataRow2["县区"] = bm_Areas2.AreaName;
						bm_Areas3 = this.bllArea.GetModel(int.Parse(bm_Areas2.ParentID.ToString()));
						if (bm_Areas3 != null)
						{
							dataRow2["市"] = bm_Areas3.AreaName;
						}
						else
						{
							dataRow2["市"] = "";
						}
					}
					else
					{
						dataRow2["县区"] = "";
					}
				}
				else
				{
					dataRow2["学校"] = "";
				}
				dataRow2["教师编号"] = dataRow["userNo"].ToString();
				try
				{
					dataRow2["身份证号"] = DESEncrypt.Decrypt(dataRow["IdCard"].ToString());
				}
				catch (Exception)
				{
					dataRow2["身份证号"] = "";
				}
				dataRow2["姓名"] = dataRow["TName"].ToString();
				try
				{
					dataRow2["电话"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
				}
				catch (Exception)
				{
					dataRow2["电话"] = "";
				}
				dataRow2["学科"] = dataRow["TeachingSubject"].ToString();
				try
				{
					dataRow2["用户邮箱"] = DESEncrypt.Decrypt(dataRow["Email"].ToString());
				}
				catch (Exception)
				{
					dataRow2["用户邮箱"] = "";
				}
				dataRow2["QQ"] = this.modelUserInfo.UserQQ;
				try
				{
					dataRow2["密码"] = DESEncrypt.Decrypt(dataRow["UserPwd"].ToString());
				}
				catch (Exception)
				{
					dataRow2["密码"] = "";
				}
				YunEdu.Model.UserInfos_Teacher userInfos_Teacher = new YunEdu.Model.UserInfos_Teacher();
				YunEdu.BLL.UserInfos_Teacher userInfos_Teacher2 = new YunEdu.BLL.UserInfos_Teacher();
				userInfos_Teacher = userInfos_Teacher2.GetModel(new Guid(dataRow["userid"].ToString()));
				if (userInfos_Teacher != null)
				{
					dataRow2["学段"] = userInfos_Teacher.CurrentTeachingPeriod;
				}
				else
				{
					dataRow2["学段"] = "";
				}
				dataTable.Rows.Add(dataRow2);
			}
			if (dataTable.Rows.Count > 0)
			{
				string text = CodeTable.GetDirectoryTemp(this.strColumnPath, base.UserName, CodeTable.FileType.files) + "/教师信息表" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dataTable, "", text, rootPath);
				this.excelUrl.Text = "教师信息表下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载！";
				this.excelUrl.NavigateUrl = text;
				MessageBox.Show(this, "教师信息表生成成功，请点击按钮下的链接地址下载！");
				return;
			}
			MessageBox.Show(this, "没有教师信息！");
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0005115C File Offset: 0x0004F35C
		protected void btnImportToProject_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00051160 File Offset: 0x0004F360
		protected void btnDaoChu_Click(object sender, EventArgs e)
		{
			string columnPath = base.modelAreaUser.ColumnPath;
			if (columnPath != "" && columnPath != null)
			{
				string strWhere = string.Concat(new string[]
				{
					" (ColumnPath like '",
					columnPath,
					"|%' or ColumnPath='",
					columnPath,
					"') and IsDelete=0"
				});
				DataTable dataTable = new DataTable();
				dataTable = GetRecordByPageOrder.GetListByVW("vw_UserinfoAndTeacher", 0, "*", strWhere, "ColumnPath", null).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					dataTable = dataTable.DefaultView.ToTable(false, new string[]
					{
						"UserNo",
						"TName",
						"Sex",
						"NationalID",
						"Birthday",
						"PoliticalID",
						"NativeID",
						"WorkingTime",
						"IsGetZGZ",
						"ZGZNo",
						"FirstDegreeID",
						"QualificationID",
						"DegreeID",
						"PinJobTtileId",
						"JobTitleID",
						"IsSuperTeacher",
						"SubjectHeader",
						"EliteTeacher",
						"GPNCTeacher",
						"MBZZTeacher",
						"TGTeacher",
						"AreaName"
					});
					string text = DESEncrypt.Decrypt(base.Request.Cookies["UserName"].Value) + "教师花名册" + DateTime.Now.ToShortTimeString();
					string text2 = ConfigHelper.GetConfigString("FileFolder") + DESEncrypt.Encrypt(text) + ".xls";
					string path = base.Server.MapPath(text2);
					this.excelUrl.NavigateUrl = text2;
					this.excelUrl.Text = "导出成功，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
					HSSFWorkbook hssfworkbook = new HSSFWorkbook();
					HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet();
					HSSFRow hssfrow = (HSSFRow)hssfsheet.CreateRow(0);
					hssfrow.CreateCell(0).SetCellValue("编号");
					hssfrow.CreateCell(1).SetCellValue("姓名");
					hssfrow.CreateCell(2).SetCellValue("性别");
					hssfrow.CreateCell(3).SetCellValue("民族");
					hssfrow.CreateCell(4).SetCellValue("出生年月");
					hssfrow.CreateCell(5).SetCellValue("政治面貌");
					hssfrow.CreateCell(6).SetCellValue("籍贯");
					hssfrow.CreateCell(7).SetCellValue("参加工作时间");
					hssfrow.CreateCell(8).SetCellValue("是否取得教师资格");
					hssfrow.CreateCell(9).SetCellValue("教师资格证号码");
					hssfrow.CreateCell(10).SetCellValue("第一学历");
					hssfrow.CreateCell(11).SetCellValue("最高学历");
					hssfrow.CreateCell(12).SetCellValue("最高学位");
					hssfrow.CreateCell(13).SetCellValue("已评职称");
					hssfrow.CreateCell(14).SetCellValue("已聘职称");
					hssfrow.CreateCell(15).SetCellValue("备注");
					hssfrow.CreateCell(16).SetCellValue("学校");
					this.dicts = this.bllDictionary.GetModelList("DictTypeId in(1,2,3,4,5,6,7,8,9,10,11,12,13,14)");
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						hssfrow = (HSSFRow)hssfsheet.CreateRow(i + 1);
						for (int j = 0; j < dataTable.Columns.Count; j++)
						{
							if (j == 3)
							{
								hssfrow.CreateCell(j).SetCellValue(this.GetDict(1, dataTable.Rows[i][j].ToString()));
							}
							else if (j == 5)
							{
								hssfrow.CreateCell(j).SetCellValue(this.GetDict(2, dataTable.Rows[i][j].ToString()));
							}
							else if (j == 7)
							{
								hssfrow.CreateCell(j).SetCellValue(Convert.ToDateTime(dataTable.Rows[i][j].ToString()).ToString("yyyy-MM-dd"));
							}
							else if (j == 8)
							{
								hssfrow.CreateCell(j).SetCellValue((dataTable.Rows[i][j].ToString() == "True") ? "是" : "否");
							}
							else if (j == 9)
							{
								hssfrow.CreateCell(j).SetCellValue(dataTable.Rows[i][j].ToString());
							}
							else if (j == 10)
							{
								hssfrow.CreateCell(j).SetCellValue(this.GetDict(4, dataTable.Rows[i][j].ToString()));
							}
							else if (j == 11)
							{
								hssfrow.CreateCell(j).SetCellValue(this.GetDict(4, dataTable.Rows[i][j].ToString()));
							}
							else if (j == 12)
							{
								hssfrow.CreateCell(j).SetCellValue(this.GetDict(7, dataTable.Rows[i][j].ToString()));
							}
							else if (j == 13)
							{
								hssfrow.CreateCell(j).SetCellValue(this.GetDict(9, dataTable.Rows[i][j].ToString()));
							}
							else if (j == 14)
							{
								hssfrow.CreateCell(j).SetCellValue(this.GetDict(9, dataTable.Rows[i][j].ToString()));
							}
							else if (j == 15)
							{
								string text3 = (dataTable.Rows[i][j].ToString() == "True") ? "特级教师" : "";
								string a;
								if ((a = dataTable.Rows[i][j + 1].ToString()) != null)
								{
									if (!(a == "2"))
									{
										if (!(a == "3"))
										{
											if (!(a == "4"))
											{
												if (a == "5")
												{
													text3 += "，校级学科带头人";
												}
											}
											else
											{
												text3 += "，县级学科带头人";
											}
										}
										else
										{
											text3 += "，市级学科带头人";
										}
									}
									else
									{
										text3 += "，省级学科带头人";
									}
								}
								string a2;
								if ((a2 = dataTable.Rows[i][j + 2].ToString()) != null)
								{
									if (!(a2 == "2"))
									{
										if (!(a2 == "3"))
										{
											if (!(a2 == "4"))
											{
												if (a2 == "5")
												{
													text3 += "，校级骨干教师";
												}
											}
											else
											{
												text3 += "，县级骨干教师";
											}
										}
										else
										{
											text3 += "，市级骨干教师";
										}
									}
									else
									{
										text3 += "，省级骨干教师";
									}
								}
								text3 += ((dataTable.Rows[i][j + 3].ToString() == "True") ? "，国培计划农村骨干教师" : "");
								text3 += ((dataTable.Rows[i][j + 4].ToString() == "True") ? "，民办学校专职教师" : "");
								text3 += ((dataTable.Rows[i][j + 5].ToString() == "True") ? "，特岗教师" : "");
								hssfrow.CreateCell(j).SetCellValue(text3);
							}
							else if (j == 21)
							{
								hssfrow.CreateCell(16).SetCellValue(dataTable.Rows[i][j].ToString());
							}
							else if (j < 15)
							{
								hssfrow.CreateCell(j).SetCellValue(dataTable.Rows[i][j].ToString());
							}
						}
					}
					using (new MemoryStream())
					{
						using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write))
						{
							hssfworkbook.Write(fileStream);
						}
					}
					MessageBox.Show(this, "导出成功，请点击页面下方的链接地址下载！");
				}
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00051A78 File Offset: 0x0004FC78
		protected void btnTransfer_Click(object sender, EventArgs e)
		{
			if (this.ddlToAreaId.SelectedValue.Equals(""))
			{
				MessageBox.Show(this, "请选择目标学校！");
				return;
			}
			this.lblMessage.Text = "";
			this.modelArea = this.bllArea.GetModel(int.Parse(this.ddlToAreaId.SelectedValue));
			if (this.modelArea.ColumnDepth >= 4)
			{
				StringBuilder stringBuilder = new StringBuilder();
				int num = 0;
				foreach (object obj in this.GridView1.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					if (checkBox != null && checkBox.Checked)
					{
						this.modelUserInfo = this.bllUserInfo.GetModelByUserId(new Guid(this.GridView1.DataKeys[gridViewRow.RowIndex][0].ToString()));
						num++;
						bool? flag = this.bllUserInfo.Transfer_Teacher(new Guid(this.GridView1.DataKeys[gridViewRow.RowIndex][0].ToString()), this.modelArea.ColumnID, this.modelArea.ColumnPath);
						if (flag != null && flag.Value)
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"教师编号：",
								this.modelUserInfo.UserNo,
								",姓名：",
								this.modelUserInfo.TName,
								" 成功转移.<br />"
							}));
							this.modelMembership = this.bllMembership.GetModel(this.modelUserInfo.UserID);
						}
						else if (flag == null)
						{
							stringBuilder.Append("调动学校没有教师角色！<br />");
						}
						else
						{
							stringBuilder.Append("调动失败，请联系管理员！<br />");
						}
					}
				}
				if (num == 0)
				{
					MessageBox.Show(this, "请选择要调动的教师信息，请勾选！");
				}
				this.lblMessage.Text = stringBuilder.ToString();
				this.BindGridview(this.GetStrWhere());
				return;
			}
			MessageBox.Show(this, "请选择一个目标学校！");
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00051CD8 File Offset: 0x0004FED8
		protected void btnTransfer2_Click(object sender, EventArgs e)
		{
			if (!this.hfColumnId.Value.Equals("0") && !this.hfColumnId.Value.Equals(""))
			{
				this.lblMessage.Text = "";
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hfColumnId.Value));
				StringBuilder stringBuilder = new StringBuilder();
				int num = 0;
				foreach (object obj in this.GridView1.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					if (checkBox != null && checkBox.Checked)
					{
						num++;
						this.modelUserInfo = this.bllUserInfo.GetModelByUserId(new Guid(this.GridView1.DataKeys[gridViewRow.RowIndex][0].ToString()));
						bool? flag = this.bllUserInfo.Transfer_Teacher(new Guid(this.GridView1.DataKeys[gridViewRow.RowIndex][0].ToString()), this.modelArea.ColumnID, this.modelArea.ColumnPath);
						if (flag != null && flag.Value)
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"教师编号：",
								this.modelUserInfo.UserNo,
								",姓名：",
								this.modelUserInfo.TName,
								" 成功转移.<br />"
							}));
							this.modelMembership = this.bllMembership.GetModel(this.modelUserInfo.UserID);
							this.bllArea.BindColumnList("(ColumnDepth=2 or ColumnDepth=3)  and IsDelete=0 and IsSub=0", 2, this.ddlAreaCountry, "", true, "请选择县区");
						}
						else if (flag == null)
						{
							stringBuilder.Append("调动学校没有教师角色！<br />");
						}
						else
						{
							stringBuilder.Append("调动失败，请联系管理员！<br />");
						}
					}
				}
				if (num == 0)
				{
					MessageBox.Show(this, "请选择要调动的教师信息，请勾选！");
				}
				this.lblMessage.Text = stringBuilder.ToString();
				this.BindGridview(this.GetStrWhere());
				return;
			}
			MessageBox.Show(this, "请选择目标学校！");
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00051F5C File Offset: 0x0005015C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			new YunEdu.BLL.aspnet_Applications().GetApplicationName();
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			StringBuilder stringBuilder = new StringBuilder();
			List<Guid> list = new List<Guid>();
			int num = 0;
			foreach (object obj in this.GridView1.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					this.modelUserInfo = this.bllUserInfo.GetModel(new Guid(this.GridView1.DataKeys[gridViewRow.RowIndex][6].ToString()));
					if (this.modelUserInfo != null)
					{
						if (!this.modelUserInfo.IsPassSchool)
						{
							if (GetRecordByPageOrder.GetCount("train_users", "userid='" + this.GridView1.DataKeys[gridViewRow.RowIndex][0].ToString() + "'", null) == 0)
							{
								aspnet_Users.DeleteTeacher(new Guid(this.GridView1.DataKeys[gridViewRow.RowIndex][0].ToString()));
								list.Add(this.modelUserInfo.UserID);
							}
							else if (GetRecordByPageOrder.GetCount("userInfos", "userid='" + this.GridView1.DataKeys[gridViewRow.RowIndex][0].ToString() + "'", null) >= 2)
							{
								this.bllUserInfo.Delete(new Guid(this.GridView1.DataKeys[gridViewRow.RowIndex][6].ToString()));
								list.Add(this.modelUserInfo.UserID);
							}
							else
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<li>教师编号：",
									this.GridView1.DataKeys[gridViewRow.RowIndex][4].ToString(),
									"姓名：",
									this.GridView1.DataKeys[gridViewRow.RowIndex][5].ToString(),
									",存在培训项目信息不能删除！</li>"
								}));
							}
						}
						else
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"<li>教师编号：",
								this.GridView1.DataKeys[gridViewRow.RowIndex][4].ToString(),
								"姓名：",
								this.GridView1.DataKeys[gridViewRow.RowIndex][5].ToString(),
								",已经通过学校审核不能删除！</li>"
							}));
						}
					}
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			int count = list.Count;
			this.lblMessage.Text = "";
			this.lblMessage.Text = stringBuilder.ToString();
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x000522C8 File Offset: 0x000504C8
		protected void btnUserStatus_Click(object sender, EventArgs e)
		{
			if (!this.ddlUserStatus.SelectedValue.Equals("-1"))
			{
				int num = 0;
				foreach (object obj in this.GridView1.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					if (checkBox != null && checkBox.Checked)
					{
						num++;
						this.modelUserInfo = this.bllUserInfo.GetModelByUserId(new Guid(this.GridView1.DataKeys[gridViewRow.RowIndex][0].ToString()));
						if (this.modelUserInfo != null)
						{
							this.modelUserInfo.UserStatus = new int?(int.Parse(this.ddlUserStatus.SelectedValue));
							if (this.ddlUserStatus.SelectedValue != "0" && this.txtStatusTime.Text != "")
							{
								this.modelUserInfo.StatusTime = new DateTime?(Convert.ToDateTime(this.txtStatusTime.Text));
							}
							else
							{
								this.modelUserInfo.StatusTime = null;
							}
							this.bllUserInfo.Update(this.modelUserInfo);
						}
					}
				}
				if (num == 0)
				{
					Type type = base.GetType();
					base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
				}
				this.BindGridview(this.GetStrWhere());
				return;
			}
			MessageBox.Show(this.Page, "请选择用户状态!");
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00052490 File Offset: 0x00050690
		protected void btnIdCard_Click(object sender, EventArgs e)
		{
			this.lblMessage.Text = "";
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			GridViewRow gridViewRow = null;
			foreach (object obj in this.GridView1.Rows)
			{
				GridViewRow gridViewRow2 = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow2.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					gridViewRow = gridViewRow2;
				}
			}
			if (num == 1)
			{
				new YunEdu.BLL.BM_Areas();
				YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
				YunEdu.Model.UserInfos userInfos2 = new YunEdu.Model.UserInfos();
				Regex regex = new Regex("(^\\d{15}$)|(^\\d{17}([0-9]|X|x)$)");
				string text = this.txtChangeCardId.Text.Trim().ToUpper();
				if (regex.IsMatch(text) && PageValidate.CheckIDCard(text))
				{
					DataTable dataTable = new YunEdu.BLL.aspnet_Membership().GetList("IDCardNo='" + text.ToUpper() + "'").Tables[0];
					if (dataTable.Rows.Count == 0)
					{
						userInfos2 = userInfos.GetModelByUserId(new Guid(this.GridView1.DataKeys[gridViewRow.RowIndex][0].ToString()));
						userInfos2.IdCard = DESEncrypt.Encrypt(text);
						userInfos2.NewCardId = text;
						userInfos.Update(userInfos2);
						YunEdu.Model.aspnet_Membership model = this.bllMembership.GetModel(userInfos2.UserID);
						model.IDCardNo = text;
						this.bllMembership.Update(model);
						MessageBox.Show(this.Page, "修改成功！");
					}
					else
					{
						stringBuilder.Append("<li>该身份证号已经存在</li>");
					}
				}
				else
				{
					stringBuilder.Append("<li>身份证号不符合规范！</li>");
				}
			}
			else
			{
				stringBuilder.Append("<li>只能选择一个！</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00052698 File Offset: 0x00050898
		protected void btnResetAll_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (object obj in this.GridView1.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					this.modelUserInfo = this.bllUserInfo.GetModelByUserId(new Guid(this.GridView1.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelUserInfo != null)
					{
						this.modelUserInfo.IsPassSchool = false;
						this.modelUserInfo.IsPassCounty = false;
						this.modelUserInfo.IsPassCity = false;
						this.modelUserInfo.IsPassProvince = false;
						this.bllUserInfo.Update(this.modelUserInfo);
					}
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.lblMessage.Text = "";
			this.lblMessage.Text = stringBuilder.ToString();
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x000527FC File Offset: 0x000509FC
		protected void btnPassAll_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (object obj in this.GridView1.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					this.modelUserInfo = this.bllUserInfo.GetModelByUserId(new Guid(this.GridView1.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelUserInfo != null)
					{
						this.modelUserInfo.IsPassSchool = true;
						this.modelUserInfo.IsPassCounty = true;
						this.modelUserInfo.IsPassCity = true;
						this.modelUserInfo.IsPassProvince = true;
						this.bllUserInfo.Update(this.modelUserInfo);
					}
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.lblMessage.Text = "";
			this.lblMessage.Text = stringBuilder.ToString();
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00052960 File Offset: 0x00050B60
		protected void btnMinBan_Click(object sender, EventArgs e)
		{
			if (!this.ddlMinBan.SelectedValue.Equals("-1"))
			{
				int num = 0;
				foreach (object obj in this.GridView1.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					if (checkBox != null && checkBox.Checked)
					{
						num++;
						this.modelUserInfo = this.bllUserInfo.GetModelByUserId(new Guid(this.GridView1.DataKeys[gridViewRow.RowIndex][0].ToString()));
						if (this.modelUserInfo != null)
						{
							if (this.ddlMinBan.SelectedValue.Equals("0"))
							{
								this.modelUserInfo.IsMinBan = false;
							}
							else
							{
								this.modelUserInfo.IsMinBan = true;
							}
							this.bllUserInfo.Update(this.modelUserInfo);
						}
					}
				}
				if (num == 0)
				{
					Type type = base.GetType();
					base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
				}
				this.BindGridview(this.GetStrWhere());
				return;
			}
			MessageBox.Show(this.Page, "请选择公办或民办性质！");
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00052AC8 File Offset: 0x00050CC8
		protected void btnUnlock_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (object obj in this.GridView1.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					MembershipUser user = Membership.GetUser(new Guid(this.GridView1.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (user != null)
					{
						user.UnlockUser();
						stringBuilder.Append(string.Concat(new string[]
						{
							"<li>教师编号：",
							this.GridView1.DataKeys[gridViewRow.RowIndex][4].ToString(),
							"姓名：",
							this.GridView1.DataKeys[gridViewRow.RowIndex][5].ToString(),
							",成功解锁！</li>"
						}));
					}
					else
					{
						stringBuilder.Append(string.Concat(new string[]
						{
							"<li>教师编号：",
							this.GridView1.DataKeys[gridViewRow.RowIndex][4].ToString(),
							"姓名：",
							this.GridView1.DataKeys[gridViewRow.RowIndex][5].ToString(),
							",不存在？</li>"
						}));
					}
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.lblMessage.Text = "";
			this.lblMessage.Text = stringBuilder.ToString();
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00052CF0 File Offset: 0x00050EF0
		protected void btnUnDel_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (object obj in this.GridView1.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					this.modelUserInfo = this.bllUserInfo.GetModelByUserId(new Guid(this.GridView1.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelUserInfo != null)
					{
						this.modelUserInfo.IsDelete = false;
						this.bllUserInfo.Update(this.modelUserInfo);
						stringBuilder.Append(string.Concat(new string[]
						{
							"<li>教师编号：",
							this.GridView1.DataKeys[gridViewRow.RowIndex][4].ToString(),
							"姓名：",
							this.GridView1.DataKeys[gridViewRow.RowIndex][5].ToString(),
							",删除标记成功解除！</li>"
						}));
					}
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.lblMessage.Text = "";
			this.lblMessage.Text = stringBuilder.ToString();
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00052EB8 File Offset: 0x000510B8
		protected void btnMergeCert_Click(object sender, EventArgs e)
		{
			this.lblMessage.Text = "";
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			GridViewRow gridViewRow = null;
			foreach (object obj in this.GridView1.Rows)
			{
				GridViewRow gridViewRow2 = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow2.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					gridViewRow = gridViewRow2;
				}
			}
			if (num == 1)
			{
				YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
				YunEdu.Model.UserInfos userInfos2 = new YunEdu.Model.UserInfos();
				userInfos2 = userInfos.GetModelByUserNo(this.txtUserNo.Text);
				if (userInfos2 != null)
				{
					GetRecordByPageOrder.ExeSql(string.Concat(new string[]
					{
						"update userInfos  set isdelete=1 where userid<>'",
						userInfos2.UserID.ToString(),
						"' and UserNo='",
						this.GridView1.DataKeys[gridViewRow.RowIndex][4].ToString(),
						"'"
					}), null);
					GetRecordByPageOrder.ExeSql(string.Concat(new string[]
					{
						"update train_users set userid='",
						userInfos2.UserID.ToString(),
						"',columnpath='",
						userInfos2.ColumnPath,
						"',columnid=",
						userInfos2.ColumnId.ToString(),
						"  where userid in (select userid from userinfos where userid<>'",
						userInfos2.UserID.ToString(),
						"' and userno='",
						this.GridView1.DataKeys[gridViewRow.RowIndex][4].ToString(),
						"')"
					}), null);
					stringBuilder.Append(string.Concat(new string[]
					{
						"<li>合并教师编号：",
						this.GridView1.DataKeys[gridViewRow.RowIndex][4].ToString(),
						",姓名：",
						this.GridView1.DataKeys[gridViewRow.RowIndex][5].ToString(),
						"的证书信息到教师编号:",
						this.txtUserNo.Text,
						"，姓名：",
						userInfos2.TName,
						"成功！</li>"
					}));
					this.BindGridview(this.GetStrWhere());
				}
				else
				{
					stringBuilder.Append("<li>目标编号的教师信息不存在！</li>");
				}
			}
			else
			{
				stringBuilder.Append("<li>只能选择一个！</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x000531A0 File Offset: 0x000513A0
		protected void btnTName_Click(object sender, EventArgs e)
		{
			this.lblMessage.Text = "";
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			GridViewRow gridViewRow = null;
			foreach (object obj in this.GridView1.Rows)
			{
				GridViewRow gridViewRow2 = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow2.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					gridViewRow = gridViewRow2;
				}
			}
			if (num == 1)
			{
				YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
				YunEdu.Model.UserInfos userInfos2 = new YunEdu.Model.UserInfos();
				userInfos2 = userInfos.GetModelByUserId(new Guid(this.GridView1.DataKeys[gridViewRow.RowIndex][0].ToString()));
				if (userInfos2 != null)
				{
					userInfos2.TName = this.txtChangeTName.Text.Trim();
					userInfos.Update(userInfos2);
					YunEdu.Model.aspnet_Membership model = this.bllMembership.GetModel(userInfos2.UserID);
					model.CName = userInfos2.TName;
					this.bllMembership.Update(model);
					MessageBox.Show(this.Page, "修改成功！");
				}
			}
			else
			{
				stringBuilder.Append("<li>只能选择一个！</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00053314 File Offset: 0x00051514
		protected void btnSetMobilePhone_Click(object sender, EventArgs e)
		{
			this.lblMessage.Text = "";
			GridViewRow gridViewRow = null;
			foreach (object obj in this.GridView1.Rows)
			{
				GridViewRow gridViewRow2 = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow2.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					gridViewRow = gridViewRow2;
				}
			}
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			YunEdu.Model.UserInfos userInfos2 = new YunEdu.Model.UserInfos();
			string text = this.txtMobilePhone.Text.Trim().ToUpper();
			userInfos2 = userInfos.GetModelByUserId(new Guid(this.GridView1.DataKeys[gridViewRow.RowIndex][0].ToString()));
			if (userInfos2 != null)
			{
				string text2 = DESEncrypt.Encrypt(text);
				DataTable dataTable = new YunEdu.BLL.aspnet_Membership().GetList("MobilePhone='" + text2 + "'").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					MessageBox.Show(this.Page, "手机号已存在！");
					return;
				}
				this.modelMembership = this.bllMembership.GetModel(userInfos2.UserID);
				this.modelMembership.MobilePhone = text2;
				this.bllMembership.Update(this.modelMembership);
				userInfos2.MobilePhone = text2;
				userInfos.Update(userInfos2);
				MessageBox.Show(this.Page, "修改成功！");
			}
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x000534B4 File Offset: 0x000516B4
		protected void btnDelAll_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.YWDA_Info ywda_Info = new YunEdu.BLL.YWDA_Info();
			int num = 0;
			for (int i = 0; i < this.GridView1.Rows.Count; i++)
			{
				Guid guid = new Guid(this.GridView1.DataKeys[i][0].ToString());
				CheckBox checkBox = (CheckBox)this.GridView1.Rows[i].FindControl("chkItem1");
				if (checkBox.Checked && ywda_Info.DeleteList("select ID from YWDA_Info where Userid='" + guid + "'"))
				{
					num++;
				}
			}
			if (num > 0)
			{
				MessageBox.ResponseScript(this, "alert('删除成功！')");
				return;
			}
			MessageBox.ResponseScript(this, "layer.alert('无数据需要删除！')");
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0005380C File Offset: 0x00051A0C
		public List<object> GetList(DataTable table, string colId, string colName, string parentId, string curType)
		{
			List<object> result;
			try
			{
				int num = 0;
				List<object> list = new List<object>();
				foreach (object obj in table.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string empty = string.Empty;
					bool isParent = this.HasChild(dataRow[colId].ToString(), curType);
					var item = new
					{
						id = dataRow[colId],
						pId = dataRow["ParentId"],
						name = dataRow[colName],
						isParent = isParent,
						curType = curType,
						icon = "/admin/images/Dept.png"
					};
					list.Add(item);
					num++;
				}
				result = list;
			}
			catch (Exception)
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x000538D4 File Offset: 0x00051AD4
		private bool HasChild(string currentId, string curType)
		{
			int num = 0;
			if (curType == "Dept")
			{
				string strWhere = "ParentId=" + currentId;
				num = this.bllDepartment.GetRecordCount(strWhere);
			}
			return num > 0;
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00053910 File Offset: 0x00051B10
		protected void btnOrgChange_Click(object sender, EventArgs e)
		{
			int id;
			if (!int.TryParse(this.hidDeptId.Value, out id))
			{
				this.lblMessage.Text = "请选择部门";
				return;
			}
			this.modelDept = this.bllDepartment.GetModel(id);
			int num = 0;
			new StringBuilder();
			foreach (object obj in this.GridView1.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					string g = this.GridView1.DataKeys[gridViewRow.RowIndex].Values[0].ToString();
					this.modelUserInfo = this.bllUserInfo.GetModelByUserId(new Guid(g));
					if (this.modelUserInfo != null && this.bllUserInfo.ChangeOrgTeacher(this.modelUserInfo.UserID, this.modelDept.ColumnId.Value))
					{
						this.modelTeaDept.DeptId = new int?(this.modelDept.ID);
						this.modelTeaDept.DeptPath = this.modelDept.Columnpath;
						this.modelTeaDept.ID = Guid.NewGuid();
						this.modelTeaDept.LastEditBy = new Guid(base.UserId);
						this.modelTeaDept.LastEditDate = new DateTime?(DateTime.Now);
						this.modelTeaDept.OrderId = 99;
						this.modelTeaDept.SchoolColumnID = this.modelDept.ColumnId;
						this.modelTeaDept.SchoolColumnPath = this.modelDept.Columnpath;
						this.modelTeaDept.TeacherNo = this.modelUserInfo.UserNo;
						this.bllTeaDept.Add(this.modelTeaDept);
					}
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
				return;
			}
			this.lblMessage.Text = "局机关调动成功";
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00053B6C File Offset: 0x00051D6C
		private void SyncUpdateUserToOtherSystem(YunEdu.Model.aspnet_Membership model)
		{
			if (string.IsNullOrEmpty(this.siteApiUrl))
			{
				this.model_oauth_config = this.bll_oauth_config.GetModelByDomain(base.Request.Url.Authority.ToLower());
				if (this.model_oauth_config != null)
				{
					YunEdu.BLL.OAuth_WebSites oauth_WebSites = new YunEdu.BLL.OAuth_WebSites();
					DataSet list = oauth_WebSites.GetList("ConfigID='" + this.model_oauth_config.ConfigID + "' and SiteName='JCJS'");
					if (list.Tables[0].Rows.Count > 0)
					{
						YunEdu.Model.OAuth_WebSites oauth_WebSites2 = oauth_WebSites.DataTableToList(list.Tables[0])[0];
						this.siteApiUrl = oauth_WebSites2.SiteDomain;
						this.siteId = oauth_WebSites2.WebSiteID;
						var value = new
						{
							oauth_WebSites2.AppKey,
							oauth_WebSites2.AppSecret
						};
						this.jcjs_access_token = DESEncrypt.Encrypt(JsonConvert.SerializeObject(value), "Xue@Yun%66");
					}
				}
			}
			if (this.siteApiUrl != "")
			{
				YunEdu.BLL.UserMapping userMapping = new YunEdu.BLL.UserMapping();
				YunEdu.Model.UserMapping modelByUserId = userMapping.GetModelByUserId(model.UserId, this.siteId);
				if (modelByUserId != null)
				{
					string url = this.siteApiUrl + (this.siteApiUrl.EndsWith("/") ? "" : "/") + "api/User.ashx?action=modify&access_token=" + this.jcjs_access_token;
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("ColumnId", model.ColumnID);
					dictionary.Add("ColumnPath", model.ColumnPath);
					dictionary.Add("UnionUserId", modelByUserId.MapUserId);
					dictionary.Add("CName", model.CName);
					dictionary.Add("MobilePhone", (!string.IsNullOrEmpty(model.MobilePhone)) ? DESEncrypt.Decrypt(model.MobilePhone) : "");
					dictionary.Add("Role", CodeTable.AdminRoleLevel.Teacher);
					try
					{
						CommonHttpUtility.HttpPost<ApiResult>(url, JsonConvert.SerializeObject(dictionary));
					}
					catch (Exception)
					{
					}
				}
			}
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00053D7C File Offset: 0x00051F7C
		private void SyncDeleteUserToOtherSystem(List<Guid> idList)
		{
			if (string.IsNullOrEmpty(this.siteApiUrl))
			{
				this.model_oauth_config = this.bll_oauth_config.GetModelByDomain(base.Request.Url.Authority.ToLower());
				if (this.model_oauth_config != null)
				{
					YunEdu.BLL.OAuth_WebSites oauth_WebSites = new YunEdu.BLL.OAuth_WebSites();
					DataSet list = oauth_WebSites.GetList("ConfigID='" + this.model_oauth_config.ConfigID + "' and SiteName='JCJS'");
					if (list.Tables[0].Rows.Count > 0)
					{
						YunEdu.Model.OAuth_WebSites oauth_WebSites2 = oauth_WebSites.DataTableToList(list.Tables[0])[0];
						this.siteApiUrl = oauth_WebSites2.SiteDomain;
						this.siteId = oauth_WebSites2.WebSiteID;
						var value = new
						{
							oauth_WebSites2.AppKey,
							oauth_WebSites2.AppSecret
						};
						this.jcjs_access_token = DESEncrypt.Encrypt(JsonConvert.SerializeObject(value), "Xue@Yun%66");
					}
				}
			}
			if (this.siteApiUrl != "")
			{
				string url = this.siteApiUrl + (this.siteApiUrl.EndsWith("/") ? "" : "/") + "api/User.ashx?action=delete&access_token=" + this.jcjs_access_token;
				YunEdu.BLL.UserMapping userMapping = new YunEdu.BLL.UserMapping();
				List<string> list2 = new List<string>();
				foreach (Guid userId in idList)
				{
					YunEdu.Model.UserMapping modelByUserId = userMapping.GetModelByUserId(userId, this.siteId);
					if (modelByUserId != null)
					{
						list2.Add(modelByUserId.MapUserId);
						userMapping.Delete(this.siteId, modelByUserId.UserId);
					}
				}
				if (list2.Count > 0)
				{
					try
					{
						CommonHttpUtility.HttpPost<ApiResult>(url, JsonConvert.SerializeObject(list2));
					}
					catch (Exception)
					{
					}
				}
			}
		}

		// Token: 0x04000886 RID: 2182
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000887 RID: 2183
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000888 RID: 2184
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000889 RID: 2185
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x0400088A RID: 2186
		private YunEdu.BLL.Other_Users bllother = new YunEdu.BLL.Other_Users();

		// Token: 0x0400088B RID: 2187
		private YunEdu.Model.Other_Users modelother = new YunEdu.Model.Other_Users();

		// Token: 0x0400088C RID: 2188
		private YunEdu.BLL.Train_Infos bllTrainInfo = new YunEdu.BLL.Train_Infos();

		// Token: 0x0400088D RID: 2189
		private YunEdu.Model.Train_Infos modelTrainInfo = new YunEdu.Model.Train_Infos();

		// Token: 0x0400088E RID: 2190
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400088F RID: 2191
		private YunEdu.Model.aspnet_Membership modelMembership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000890 RID: 2192
		private YunEdu.BLL.aspnet_UsersInRoles bllUsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();

		// Token: 0x04000891 RID: 2193
		private YunEdu.Model.aspnet_UsersInRoles modelUsersInRoles = new YunEdu.Model.aspnet_UsersInRoles();

		// Token: 0x04000892 RID: 2194
		private YunEdu.BLL.aspnet_Roles bllRoles = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x04000893 RID: 2195
		private YunEdu.BLL.JC_Department bllDepartment = new YunEdu.BLL.JC_Department();

		// Token: 0x04000894 RID: 2196
		private YunEdu.BLL.Train_Users bllTrainUser = new YunEdu.BLL.Train_Users();

		// Token: 0x04000895 RID: 2197
		private YunEdu.Model.JC_Department modelDept = new YunEdu.Model.JC_Department();

		// Token: 0x04000896 RID: 2198
		private YunEdu.BLL.JC_TeacherDept bllTeaDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x04000897 RID: 2199
		private YunEdu.Model.JC_TeacherDept modelTeaDept = new YunEdu.Model.JC_TeacherDept();

		// Token: 0x04000898 RID: 2200
		public string nomalStr = " and IsDelete=0";

		// Token: 0x04000899 RID: 2201
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400089A RID: 2202
		private IList<YunEdu.Model.Site_Dictionary> dicts;

		// Token: 0x0400089B RID: 2203
		private string _strwhere = "";

		// Token: 0x0400089C RID: 2204
		private string _id = "";

		// Token: 0x0400089D RID: 2205
		private string _openWebFileServerUrl = "";

		// Token: 0x0400089E RID: 2206
		private string _areaColumnId = "0";

		// Token: 0x0400089F RID: 2207
		private string strColumnPath = "";

		// Token: 0x040008A0 RID: 2208
		public string strNodes = "";

		// Token: 0x040008A1 RID: 2209
		public string _purl = string.Empty;

		// Token: 0x040008A2 RID: 2210
		public string _menuId = string.Empty;

		// Token: 0x040008A3 RID: 2211
		private YunEdu.BLL.OAuth_Config bll_oauth_config = new YunEdu.BLL.OAuth_Config();

		// Token: 0x040008A4 RID: 2212
		private YunEdu.Model.OAuth_Config model_oauth_config;

		// Token: 0x040008A5 RID: 2213
		private string siteApiUrl = string.Empty;

		// Token: 0x040008A6 RID: 2214
		private string jcjs_access_token = string.Empty;

		// Token: 0x040008A7 RID: 2215
		private int siteId;

		// Token: 0x040008A8 RID: 2216
		protected HtmlForm form1;

		// Token: 0x040008A9 RID: 2217
		protected Panel pnlTips;

		// Token: 0x040008AA RID: 2218
		protected DropDownList ddlPageSize;

		// Token: 0x040008AB RID: 2219
		protected Area_Basic Area_Basic1;

		// Token: 0x040008AC RID: 2220
		protected TextBox txtAreaName;

		// Token: 0x040008AD RID: 2221
		protected TextBox txtTName;

		// Token: 0x040008AE RID: 2222
		protected TextBox txtIdCard;

		// Token: 0x040008AF RID: 2223
		protected TextBox txtBianHao;

		// Token: 0x040008B0 RID: 2224
		protected Button btnOpen;

		// Token: 0x040008B1 RID: 2225
		protected Button btnSearch;

		// Token: 0x040008B2 RID: 2226
		protected DropDownList ddlHeaderXueKe;

		// Token: 0x040008B3 RID: 2227
		protected DropDownList ddlEliteTeacher;

		// Token: 0x040008B4 RID: 2228
		protected DropDownList DDLSex;

		// Token: 0x040008B5 RID: 2229
		protected DropDownList DDLStatus;

		// Token: 0x040008B6 RID: 2230
		protected TextBox txtAge1;

		// Token: 0x040008B7 RID: 2231
		protected TextBox txtAge2;

		// Token: 0x040008B8 RID: 2232
		protected DropDownList ddlXingZhi;

		// Token: 0x040008B9 RID: 2233
		protected DropDownList ddlCurrentTeachingPeriod;

		// Token: 0x040008BA RID: 2234
		protected DropDownList dllUserTypeID;

		// Token: 0x040008BB RID: 2235
		protected TextBox txtJobEmployTime;

		// Token: 0x040008BC RID: 2236
		protected DropDownList ddljobEmployTime;

		// Token: 0x040008BD RID: 2237
		protected DropDownList ddlIsHeadteacher;

		// Token: 0x040008BE RID: 2238
		protected CheckBoxList CheckBoxList1;

		// Token: 0x040008BF RID: 2239
		protected CheckBoxList CheckBoxList2;

		// Token: 0x040008C0 RID: 2240
		protected CheckBoxList CheckBoxList3;

		// Token: 0x040008C1 RID: 2241
		protected CheckBoxList CheckBoxList4;

		// Token: 0x040008C2 RID: 2242
		protected DropDownList ddlFirstDegreedID;

		// Token: 0x040008C3 RID: 2243
		protected TextBox txtGraduateSchool;

		// Token: 0x040008C4 RID: 2244
		protected TextBox txtMajorName;

		// Token: 0x040008C5 RID: 2245
		protected DropDownList ddlQualificationID;

		// Token: 0x040008C6 RID: 2246
		protected TextBox txtLastGraduateSchool;

		// Token: 0x040008C7 RID: 2247
		protected TextBox txtLastMajorName;

		// Token: 0x040008C8 RID: 2248
		protected DropDownList ddlTj;

		// Token: 0x040008C9 RID: 2249
		protected DropDownList ddlRc;

		// Token: 0x040008CA RID: 2250
		protected DropDownList ddlTg;

		// Token: 0x040008CB RID: 2251
		protected DropDownList ddlMb;

		// Token: 0x040008CC RID: 2252
		protected Button btnS;

		// Token: 0x040008CD RID: 2253
		protected GridView GridView1;

		// Token: 0x040008CE RID: 2254
		protected Panel pnlPage;

		// Token: 0x040008CF RID: 2255
		protected AspNetPager AspNetPager1;

		// Token: 0x040008D0 RID: 2256
		protected Panel pnlCommon;

		// Token: 0x040008D1 RID: 2257
		protected Button btnAdd;

		// Token: 0x040008D2 RID: 2258
		protected Panel pnlExport;

		// Token: 0x040008D3 RID: 2259
		protected DropDownList ddlOption;

		// Token: 0x040008D4 RID: 2260
		protected Button btnExportTeacher;

		// Token: 0x040008D5 RID: 2261
		protected Button btnHMC;

		// Token: 0x040008D6 RID: 2262
		protected Button btnDel;

		// Token: 0x040008D7 RID: 2263
		protected Button btnUnDel;

		// Token: 0x040008D8 RID: 2264
		protected Button btnUnlock;

		// Token: 0x040008D9 RID: 2265
		protected Button btnResetAll;

		// Token: 0x040008DA RID: 2266
		protected Button btnPassAll;

		// Token: 0x040008DB RID: 2267
		protected Button btnDelAll;

		// Token: 0x040008DC RID: 2268
		protected Panel pnlChangeInfo;

		// Token: 0x040008DD RID: 2269
		protected Panel pnlMergeCert;

		// Token: 0x040008DE RID: 2270
		protected TextBox txtUserNo;

		// Token: 0x040008DF RID: 2271
		protected Button btnMergeCert;

		// Token: 0x040008E0 RID: 2272
		protected Panel pnlSet;

		// Token: 0x040008E1 RID: 2273
		protected Panel pnlChangeCardId;

		// Token: 0x040008E2 RID: 2274
		protected TextBox txtChangeCardId;

		// Token: 0x040008E3 RID: 2275
		protected Button btnIdCard;

		// Token: 0x040008E4 RID: 2276
		protected Panel pnlChangeMobilePhone;

		// Token: 0x040008E5 RID: 2277
		protected TextBox txtMobilePhone;

		// Token: 0x040008E6 RID: 2278
		protected Button btnSetMobilePhone;

		// Token: 0x040008E7 RID: 2279
		protected Panel pnlChangeTNmae;

		// Token: 0x040008E8 RID: 2280
		protected TextBox txtChangeTName;

		// Token: 0x040008E9 RID: 2281
		protected Button btnTName;

		// Token: 0x040008EA RID: 2282
		protected Panel pnlSetUserStatus;

		// Token: 0x040008EB RID: 2283
		protected DropDownList ddlUserStatus;

		// Token: 0x040008EC RID: 2284
		protected TextBox txtStatusTime;

		// Token: 0x040008ED RID: 2285
		protected Button btnUserStatus;

		// Token: 0x040008EE RID: 2286
		protected Panel pnlSetMinBan;

		// Token: 0x040008EF RID: 2287
		protected DropDownList ddlMinBan;

		// Token: 0x040008F0 RID: 2288
		protected Button btnMinBan;

		// Token: 0x040008F1 RID: 2289
		protected HtmlGenericControl spanTransfer;

		// Token: 0x040008F2 RID: 2290
		protected DropDownList ddlToAreaId;

		// Token: 0x040008F3 RID: 2291
		protected Button btnTransfer;

		// Token: 0x040008F4 RID: 2292
		protected HtmlGenericControl spanTransfer2;

		// Token: 0x040008F5 RID: 2293
		protected DropDownList ddlAreaCountry;

		// Token: 0x040008F6 RID: 2294
		protected DropDownList ddlAreaSchool;

		// Token: 0x040008F7 RID: 2295
		protected DropDownList ddlAreaChildSchool;

		// Token: 0x040008F8 RID: 2296
		protected HiddenField hfColumnId;

		// Token: 0x040008F9 RID: 2297
		protected Button btnTransfer2;

		// Token: 0x040008FA RID: 2298
		protected HtmlGenericControl OrgChange;

		// Token: 0x040008FB RID: 2299
		protected HtmlInputText DeptSel;

		// Token: 0x040008FC RID: 2300
		protected Button btnDeptChange;

		// Token: 0x040008FD RID: 2301
		protected HiddenField hidDeptId;

		// Token: 0x040008FE RID: 2302
		protected Label lblMessage;

		// Token: 0x040008FF RID: 2303
		protected HyperLink excelUrl;
	}
}
