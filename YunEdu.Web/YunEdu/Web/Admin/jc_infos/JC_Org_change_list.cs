using System;
using System.Collections;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000054 RID: 84
	public class JC_Org_change_list : AdminCommonJC
	{
		// Token: 0x060001E1 RID: 481 RVA: 0x0001EDFD File Offset: 0x0001CFFD
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!this.Page.IsPostBack)
			{
				this.BindGridview(this.GetStrWhere());
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0001EE18 File Offset: 0x0001D018
		private void BindGridview(string strWhere)
		{
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("UserInfos_History", strWhere, null);
			this.AspNetPager1.PageSize = int.Parse(this.ddlPageSize.SelectedValue);
			DataSet list = GetRecordByPageOrder.GetList("UserInfos_History", "userId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", strWhere, "userno asc", null);
			this.gvData.DataSource = list;
			this.gvData.DataBind();
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0001EEA0 File Offset: 0x0001D0A0
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0001EEB0 File Offset: 0x0001D0B0
		private string GetStrWhere()
		{
			this.strWhere = this.strWhere + " and updatetype='信息变更' and   ColumnPath ='" + base.modelAreaUser.ColumnPath + "'";
			string selectedValue;
			if (!this.ddlSearchOption.SelectedValue.Equals("0") && (selectedValue = this.ddlSearchOption.SelectedValue) != null)
			{
				if (!(selectedValue == "1"))
				{
					if (!(selectedValue == "2"))
					{
						if (selectedValue == "3")
						{
							if (this.txtSearchText.Text.Trim() != "")
							{
								this.strWhere = this.strWhere + " and userid in (select userid from userinfos where UserNo like '%" + this.txtSearchText.Text.Trim() + "%')";
							}
						}
					}
					else if (this.txtSearchText.Text.Trim() != "")
					{
						this.strWhere = this.strWhere + " and userid in (select userid from userinfos where  IdCard = '" + DESEncrypt.Encrypt(this.txtSearchText.Text.Trim()) + "')";
					}
				}
				else if (this.txtSearchText.Text.Trim() != "")
				{
					this.strWhere = this.strWhere + " and userid in (select userid from userinfos where TName like '%" + this.txtSearchText.Text.Trim() + "%')";
				}
			}
			if (!this.ddlsaixuan.SelectedValue.Equals("-1"))
			{
				this.strWhere = this.strWhere + " and updateover=" + this.ddlsaixuan.SelectedValue;
			}
			return this.strWhere;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0001F060 File Offset: 0x0001D260
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0001F06E File Offset: 0x0001D26E
		protected void ddlHeaderXueKe_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0001F07C File Offset: 0x0001D27C
		protected void DDLStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0001F08A File Offset: 0x0001D28A
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0001F098 File Offset: 0x0001D298
		protected void DDLSex_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0001F0A8 File Offset: 0x0001D2A8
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

		// Token: 0x060001EB RID: 491 RVA: 0x0001F190 File Offset: 0x0001D390
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				if (this.gvData.EditIndex == -1)
				{
					Label label = (Label)e.Row.FindControl("lblSchoolName");
					dataRowView["columnPath"].ToString();
					string[] array = dataRowView["columnPath"].ToString().Split(new char[]
					{
						'|'
					});
					this.modelArea = this.bllArea.GetModel(int.Parse(array[array.Length - 1]));
					if (this.modelArea != null)
					{
						label.Text = this.modelArea.AreaName;
						return;
					}
					label.Text = "<font color=\"red\">原单位不存在！</font>";
				}
			}
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0001F25C File Offset: 0x0001D45C
		protected void Button1_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("CheckBox1") as CheckBox;
				if (checkBox != null && checkBox.Checked)
				{
					try
					{
						HiddenField hiddenField = (HiddenField)gridViewRow.FindControl("HiddenField1");
						string value = hiddenField.Value;
						this.modelhistory = this.bllhistory.GetModelList("UserId='" + value + "'")[0];
						this.blltea_history.Delete(this.modelhistory.UserID);
						this.bllhistory.Delete(this.modelhistory.HistoryID);
					}
					catch (Exception ex)
					{
						MessageBox.Show(this, ex.Message);
					}
				}
			}
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0001F37C File Offset: 0x0001D57C
		protected void Button2_Click(object sender, EventArgs e)
		{
			if (!this.chkAllList.Checked)
			{
				using (IEnumerator enumerator = this.gvData.Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						GridViewRow gridViewRow = (GridViewRow)obj;
						CheckBox checkBox = gridViewRow.FindControl("CheckBox1") as CheckBox;
						if (checkBox != null && checkBox.Checked)
						{
							try
							{
								HiddenField hiddenField = (HiddenField)gridViewRow.FindControl("HiddenField1");
								int num = 0;
								int num2 = 0;
								int num3 = 0;
								string value = hiddenField.Value;
								this.modelhistory = this.bllhistory.GetModelByUserId(new Guid(value), false);
								if (this.modelhistory != null && !bool.Parse(this.modelhistory.UpdateOver.ToString()))
								{
									this.ContrastInfomation(value, out num, out num2, out num3);
									bool flag = false;
									if (base.RoleLevel.Contains(4.ToString()))
									{
										this.modelhistory.IsPassSchool = new bool?(true);
										this.modelhistory.SchoolPassComments = "通过";
										this.modelhistory.SchoolPassTime = new DateTime?(DateTime.Now);
										this.modelhistory.SchoolPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
										flag = true;
										if (num < 2 && num2 < 2 && num2 < 2)
										{
											this.modelhistory.IsPassCounty = new bool?(true);
											this.modelhistory.IsPassCity = new bool?(true);
											this.modelhistory.IsPassProvince = new bool?(true);
											this.modelhistory.UpdateOver = new bool?(true);
											this.ChangeInfomation(value);
											this.sb.Append(string.Concat(new string[]
											{
												"<li>学校级对教师编号：",
												this.modelhistory.UserNo,
												"姓名：",
												this.modelhistory.TName,
												" 新信息更新到原信息成功！</li>"
											}));
										}
									}
									else if (base.RoleLevel.Contains(3.ToString()))
									{
										this.modelhistory.IsPassSchool = new bool?(true);
										this.modelhistory.IsPassCounty = new bool?(true);
										this.modelhistory.CountyPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
										this.modelhistory.CountyPassComments = "通过";
										this.modelhistory.CountyPassTime = new DateTime?(DateTime.Now);
										flag = true;
										if (num < 3 && num2 < 3 && num2 < 3)
										{
											this.modelhistory.IsPassCity = new bool?(true);
											this.modelhistory.IsPassProvince = new bool?(true);
											this.modelhistory.UpdateOver = new bool?(true);
											this.ChangeInfomation(value);
											this.sb.Append(string.Concat(new string[]
											{
												"<li>县级对教师编号：",
												this.modelhistory.UserNo,
												"姓名：",
												this.modelhistory.TName,
												" 新信息更新到原信息成功！</li>"
											}));
										}
									}
									else if (base.RoleLevel.Contains(2.ToString()))
									{
										this.modelhistory.IsPassSchool = new bool?(true);
										this.modelhistory.IsPassCounty = new bool?(true);
										this.modelhistory.IsPassCity = new bool?(true);
										this.modelhistory.CityPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
										this.modelhistory.CityPassComments = "通过";
										this.modelhistory.CitylPassTime = new DateTime?(DateTime.Now);
										flag = true;
										if (num < 4 && num2 < 4 && num2 < 4)
										{
											this.modelhistory.IsPassProvince = new bool?(true);
											this.modelhistory.UpdateOver = new bool?(true);
											this.ChangeInfomation(value);
											this.sb.Append(string.Concat(new string[]
											{
												"<li>市级对教师编号：",
												this.modelhistory.UserNo,
												"姓名：",
												this.modelhistory.TName,
												" 新信息更新到原信息成功！</li>"
											}));
										}
									}
									else if (base.RoleLevel.Contains(1.ToString()))
									{
										this.modelhistory.IsPassSchool = new bool?(true);
										this.modelhistory.IsPassCounty = new bool?(true);
										this.modelhistory.IsPassCity = new bool?(true);
										this.modelhistory.IsPassProvince = new bool?(true);
										this.modelhistory.UpdateOver = new bool?(true);
										this.modelhistory.ProvincePassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
										this.modelhistory.ProvincePassComments = "通过";
										this.modelhistory.ProvincePassTime = new DateTime?(DateTime.Now);
										flag = true;
										if (num < 5 && num2 < 5 && num2 < 5)
										{
											this.ChangeInfomation(value);
											this.sb.Append(string.Concat(new string[]
											{
												"<li>省级对教师编号：",
												this.modelhistory.UserNo,
												"姓名：",
												this.modelhistory.TName,
												" 新信息更新到原信息成功！</li>"
											}));
										}
									}
									if (flag)
									{
										this.bllhistory.Update(this.modelhistory);
										this.sb.Append(string.Concat(new string[]
										{
											"<li>对教师编号：",
											this.modelhistory.UserNo,
											"姓名：",
											this.modelhistory.TName,
											" 更新记录审核成功！</li>"
										}));
									}
								}
							}
							catch (Exception ex)
							{
								this.sb.Append("<li><font color=\"red\">" + ex.Message + "</font></li>");
								throw;
							}
						}
					}
					goto IL_CE0;
				}
			}
			this.GetStrWhere();
			foreach (object obj2 in GetRecordByPageOrder.GetListByVW("UserInfos_History", 0, "userId,HistoryID", this.strWhere, "UserNo asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj2;
				this.modelhistory = this.bllhistory.GetModelByUserId(new Guid(dataRow["userid"].ToString()), false);
				if (this.modelhistory != null && !bool.Parse(this.modelhistory.UpdateOver.ToString()))
				{
					try
					{
						int num4 = 0;
						int num5 = 0;
						int num6 = 0;
						string text = dataRow["userid"].ToString();
						this.modelhistory = this.bllhistory.GetModelByUserId(new Guid(text), false);
						if (this.modelhistory != null)
						{
							this.ContrastInfomation(text, out num4, out num5, out num6);
							bool flag2 = false;
							if (base.User.IsInRole("SchoolAdmin"))
							{
								this.modelhistory.IsPassSchool = new bool?(true);
								this.modelhistory.SchoolPassComments = "通过";
								this.modelhistory.SchoolPassTime = new DateTime?(DateTime.Now);
								this.modelhistory.SchoolPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
								flag2 = true;
								if (num4 < 2 && num5 < 2 && num5 < 2)
								{
									this.modelhistory.IsPassCounty = new bool?(true);
									this.modelhistory.IsPassCity = new bool?(true);
									this.modelhistory.IsPassProvince = new bool?(true);
									this.modelhistory.UpdateOver = new bool?(true);
									this.ChangeInfomation(text);
									this.sb.Append(string.Concat(new string[]
									{
										"<li>学校级对教师编号：",
										this.modelhistory.UserNo,
										"姓名：",
										this.modelhistory.TName,
										" 新信息更新到原信息成功！</li>"
									}));
								}
							}
							else if (base.RoleLevel.Contains(3.ToString()) && this.modelhistory.IsPassSchool.Value)
							{
								this.modelhistory.IsPassSchool = new bool?(true);
								this.modelhistory.IsPassCounty = new bool?(true);
								flag2 = true;
								if (num4 < 3 && num5 < 3 && num5 < 3)
								{
									this.modelhistory.IsPassCity = new bool?(true);
									this.modelhistory.IsPassProvince = new bool?(true);
									this.modelhistory.UpdateOver = new bool?(true);
									this.ChangeInfomation(text);
									this.modelhistory.CountyPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
									this.modelhistory.CountyPassComments = "通过";
									this.modelhistory.CountyPassTime = new DateTime?(DateTime.Now);
									this.sb.Append(string.Concat(new string[]
									{
										"<li>县级对教师编号：",
										this.modelhistory.UserNo,
										"姓名：",
										this.modelhistory.TName,
										" 新信息更新到原信息成功！</li>"
									}));
								}
							}
							else if (base.User.IsInRole("CityAdmin") && this.modelhistory.IsPassSchool.Value)
							{
								this.modelhistory.IsPassSchool = new bool?(true);
								this.modelhistory.IsPassCounty = new bool?(true);
								this.modelhistory.IsPassCity = new bool?(true);
								flag2 = true;
								if (num4 < 4 && num5 < 4 && num5 < 4)
								{
									this.modelhistory.IsPassProvince = new bool?(true);
									this.modelhistory.UpdateOver = new bool?(true);
									this.ChangeInfomation(text);
									this.modelhistory.CityPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
									this.modelhistory.CityPassComments = "通过";
									this.modelhistory.CitylPassTime = new DateTime?(DateTime.Now);
									this.sb.Append(string.Concat(new string[]
									{
										"<li>市级对教师编号：",
										this.modelhistory.UserNo,
										"姓名：",
										this.modelhistory.TName,
										" 新信息更新到原信息成功！</li>"
									}));
								}
							}
							else if (base.User.IsInRole("ProvinceAdmin") || (base.User.IsInRole("admin") && this.modelhistory.IsPassSchool.Value))
							{
								this.modelhistory.IsPassSchool = new bool?(true);
								this.modelhistory.IsPassCounty = new bool?(true);
								this.modelhistory.IsPassCity = new bool?(true);
								this.modelhistory.IsPassProvince = new bool?(true);
								this.modelhistory.UpdateOver = new bool?(true);
								this.modelhistory.ProvincePassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
								this.modelhistory.ProvincePassComments = "通过";
								this.modelhistory.ProvincePassTime = new DateTime?(DateTime.Now);
								flag2 = true;
								if (num4 < 5 && num5 < 5 && num5 < 5)
								{
									this.ChangeInfomation(text);
									this.sb.Append(string.Concat(new string[]
									{
										"<li>省级对教师编号：",
										this.modelhistory.UserNo,
										"姓名：",
										this.modelhistory.TName,
										" 新信息更新到原信息成功！</li>"
									}));
								}
							}
							if (flag2)
							{
								this.bllhistory.Update(this.modelhistory);
								this.sb.Append(string.Concat(new string[]
								{
									"<li>对教师编号：",
									this.modelhistory.UserNo,
									"姓名：",
									this.modelhistory.TName,
									" 更新记录审核成功！</li>"
								}));
							}
						}
					}
					catch (Exception ex2)
					{
						this.sb.Append("<li><font color=\"red\">" + ex2.Message + "</font></li>");
						throw;
					}
				}
			}
			IL_CE0:
			this.lblMessage.Text = "";
			this.lblMessage.Text = this.sb.ToString();
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00020100 File Offset: 0x0001E300
		protected void Button3_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("CheckBox1") as CheckBox;
				if (checkBox != null && checkBox.Checked)
				{
					try
					{
						HiddenField hiddenField = (HiddenField)gridViewRow.FindControl("HiddenField1");
						string value = hiddenField.Value;
						this.modelhistory = this.bllhistory.GetModelList("UserId='" + value + "'")[0];
						this.modelhistory.UpdateOver = new bool?(true);
						this.modelhistory.IsPassCounty = new bool?(false);
						this.modelhistory.IsPassSchool = new bool?(false);
						this.bllhistory.Update(this.modelhistory);
					}
					catch (Exception ex)
					{
						MessageBox.Show(this, ex.Message);
					}
				}
			}
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00020238 File Offset: 0x0001E438
		private void ChangeInfomation(string userId)
		{
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			YunEdu.BLL.UserInfos_History userInfos_History = new YunEdu.BLL.UserInfos_History();
			YunEdu.BLL.UserInfos_Teacher userInfos_Teacher = new YunEdu.BLL.UserInfos_Teacher();
			YunEdu.BLL.UserInfos_Teacher_History userInfos_Teacher_History = new YunEdu.BLL.UserInfos_Teacher_History();
			YunEdu.Model.UserInfos userInfos2 = new YunEdu.Model.UserInfos();
			YunEdu.Model.UserInfos_History userInfos_History2 = new YunEdu.Model.UserInfos_History();
			YunEdu.Model.UserInfos_Teacher userInfos_Teacher2 = new YunEdu.Model.UserInfos_Teacher();
			YunEdu.Model.UserInfos_Teacher_History userInfos_Teacher_History2 = new YunEdu.Model.UserInfos_Teacher_History();
			userInfos2 = userInfos.GetModelByUserId(new Guid(userId));
			userInfos_History2 = userInfos_History.GetModelByUserId(new Guid(userId), false);
			userInfos_Teacher2 = userInfos_Teacher.GetModel(new Guid(userId));
			userInfos_Teacher_History2 = userInfos_Teacher_History.GetModel(new Guid(userId));
			if (userInfos_History2 != null && userInfos_Teacher_History2 != null && userInfos2 != null && userInfos_Teacher2 != null)
			{
				YunEdu.Model.UserInfos_History userInfos_History3 = new YunEdu.Model.UserInfos_History();
				YunEdu.Model.UserInfos_Teacher_History userInfos_Teacher_History3 = new YunEdu.Model.UserInfos_Teacher_History();
				userInfos_History3.HistoryID = userInfos_History2.HistoryID;
				userInfos_History3.UserID = userInfos2.UserID;
				userInfos_History3.UserNo = userInfos2.UserNo;
				userInfos_History3.ColumnPath = userInfos2.ColumnPath;
				userInfos_History3.UserPhoto = userInfos2.UserPhoto;
				userInfos_History3.UserPwd = userInfos2.UserPwd;
				userInfos_History3.UserTypeID = new int?(userInfos2.UserTypeID);
				userInfos_History3.TName = userInfos2.TName;
				userInfos_History3.CengYongMing = userInfos2.CengYongMing;
				userInfos_History3.NameQuanPin = userInfos2.NameQuanPin;
				userInfos_History3.Sex = userInfos2.Sex;
				userInfos_History3.Birthday = userInfos2.Birthday;
				userInfos_History3.PoliticalID = new int?(userInfos2.PoliticalID);
				userInfos_History3.NativeID = userInfos2.NativeID;
				userInfos_History3.NationalID = new int?(userInfos2.NationalID);
				userInfos_History3.IdCard = userInfos2.IdCard;
				userInfos_History3.MobilePhone = userInfos2.MobilePhone;
				userInfos_History3.WorkingTime = new DateTime?(userInfos2.WorkingTime.Value);
				userInfos_History3.Telephone = userInfos2.Telephone;
				userInfos_History3.ZGZType = userInfos2.ZGZType;
				userInfos_History3.FirstDegreeID = userInfos2.FirstDegreeID;
				userInfos_History3.GraduateSchool = userInfos2.GraduateSchool;
				userInfos_History3.MajorName = userInfos2.MajorName;
				userInfos_History3.GraduateTime = userInfos2.GraduateTime;
				userInfos_History3.QualificationID = new int?(userInfos2.QualificationID);
				userInfos_History3.OtherQualificationID = userInfos2.OtherQualificationID;
				userInfos_History3.OtherQualificationGetWay = userInfos2.OtherQualificationGetWay;
				userInfos_History3.LastGraduateSchool = userInfos2.LastGraduateSchool;
				userInfos_History3.LastMajorName = userInfos2.LastMajorName;
				userInfos_History3.LastGraduateTime = userInfos2.LastGraduateTime;
				userInfos_History3.StudyQualificationID = userInfos2.StudyQualificationID;
				userInfos_History3.Email = userInfos2.Email;
				userInfos_History3.DegreeID = new int?(userInfos2.DegreeID);
				userInfos_History3.StudyDegreeID = userInfos2.StudyDegreeID;
				userInfos_History3.UserTypeName = userInfos2.UserTypeName;
				userInfos_History3.AsCurrentJobTime = userInfos2.AsCurrentJobTime;
				userInfos_History3.IsGetHeadmasterZGZ = userInfos2.IsGetHeadmasterZGZ;
				userInfos_History3.GetHeadmasterZGZTime = userInfos2.GetHeadmasterZGZTime;
				userInfos_History3.HeadmasterCultivateCollege = userInfos2.HeadmasterCultivateCollege;
				userInfos_History3.IsGetHeadmasterAdvanceCultivateHGZ = userInfos2.IsGetHeadmasterAdvanceCultivateHGZ;
				userInfos_History3.GetHeadmasterAdvanceCultivateHGZTime = userInfos2.GetHeadmasterAdvanceCultivateHGZTime;
				userInfos_History3.HeadmasterAdvanceCultivateCollege = userInfos2.HeadmasterAdvanceCultivateCollege;
				userInfos_History3.IsPassSchool = new bool?(userInfos2.IsPassSchool);
				userInfos_History3.SchoolPassBy = userInfos2.SchoolPassBy;
				userInfos_History3.SchoolPassComments = userInfos2.SchoolPassComments;
				userInfos_History3.SchoolPassTime = userInfos2.SchoolPassTime;
				userInfos_History3.IsPassCounty = new bool?(userInfos2.IsPassCounty);
				userInfos_History3.CountyPassBy = userInfos2.CountyPassBy;
				userInfos_History3.CountyPassComments = userInfos2.CountyPassComments;
				userInfos_History3.CountyPassTime = userInfos2.CountyPassTime;
				userInfos_History3.IsPassCity = new bool?(userInfos2.IsPassCity);
				userInfos_History3.CityPassBy = userInfos2.CityPassBy;
				userInfos_History3.CityPassComments = userInfos2.CityPassComments;
				userInfos_History3.CitylPassTime = userInfos2.CitylPassTime;
				userInfos_History3.IsPassProvince = new bool?(userInfos2.IsPassProvince);
				userInfos_History3.ProvincePassBy = userInfos2.ProvincePassBy;
				userInfos_History3.ProvincePassComments = userInfos2.ProvincePassComments;
				userInfos_History3.ProvincePassTime = userInfos2.ProvincePassTime;
				userInfos_History3.TeachingSubject = userInfos2.TeachingSubject;
				userInfos_History3.SubjectHeader = userInfos2.SubjectHeader;
				userInfos_History3.EliteTeacher = userInfos2.EliteTeacher;
				userInfos_History3.GPNCTeacher = new bool?(userInfos2.GPNCTeacher);
				userInfos_History3.MBZZTeacher = new bool?(userInfos2.MBZZTeacher);
				userInfos_History3.TGTeacher = new bool?(userInfos2.TGTeacher);
				userInfos_History3.IsEnabledEdit = userInfos2.IsEnabledEdit;
				userInfos_History3.UserStatus = userInfos2.UserStatus;
				userInfos_History3.UpdateType = "信息变更";
				userInfos_History3.UpdateTime = new DateTime?(DateTime.Now);
				userInfos_History3.UpdateOver = new bool?(true);
				userInfos_Teacher_History3.HistoryUserID = userInfos_Teacher2.UserID;
				userInfos_Teacher_History3.IsGetZGZ = userInfos_Teacher2.IsGetZGZ;
				userInfos_Teacher_History3.AsHeadteacherTime = userInfos_Teacher2.AsHeadteacherTime;
				if (userInfos_Teacher2.JobEmployTime != null)
				{
					userInfos_Teacher_History3.JobEmployTime = userInfos_Teacher2.JobEmployTime.Value;
				}
				userInfos_Teacher_History3.IsGetZGZ = userInfos_Teacher2.IsGetZGZ;
				userInfos_Teacher_History3.GetZGZTime = userInfos_Teacher2.GetZGZTime;
				userInfos_Teacher_History3.ZGZNo = userInfos_Teacher2.ZGZNo;
				userInfos_Teacher_History3.PinJobTtileId = userInfos_Teacher2.PinJobTtileId;
				userInfos_Teacher_History3.JobTitleID = userInfos_Teacher2.JobTitleID;
				userInfos_Teacher_History3.JobTitleTime = userInfos_Teacher2.JobTitleTime;
				userInfos_Teacher_History3.CurrentTeachingPeriod = userInfos_Teacher2.CurrentTeachingPeriod;
				userInfos_Teacher_History3.IsHeadteacher = userInfos_Teacher2.IsHeadteacher;
				userInfos_Teacher_History3.IsSuperTeacher = userInfos_Teacher2.IsSuperTeacher;
				userInfos_Teacher_History3.AsSuperTeacherTime = userInfos_Teacher2.AsSuperTeacherTime;
				userInfos_Teacher_History3.CurrentTeachingPeriod = userInfos_Teacher2.CurrentTeachingPeriod;
				userInfos_Teacher_History3.MainTeachingSubject = userInfos_Teacher2.MainTeachingSubject;
				userInfos_Teacher_History3.OtherTeachingSubject = userInfos_Teacher2.OtherTeachingSubject;
				userInfos_Teacher_History3.ComputerRank = userInfos_Teacher2.ComputerRank;
				userInfos_Teacher_History3.IsDelete = userInfos_Teacher2.IsDelete;
				userInfos_Teacher_History3.LastEditBy = userInfos_Teacher2.LastEditBy;
				userInfos_Teacher_History3.LastEditDate = userInfos_Teacher2.LastEditDate;
				userInfos_Teacher_History3.PinJobTitleTime = userInfos_Teacher2.PinJobTitleTime;
				userInfos2.TName = userInfos_History2.TName;
				userInfos2.CengYongMing = userInfos_History2.CengYongMing;
				userInfos2.NameQuanPin = userInfos_History2.NameQuanPin;
				userInfos2.Sex = userInfos_History2.Sex;
				userInfos2.Birthday = userInfos_History2.Birthday;
				userInfos2.PoliticalID = userInfos_History2.PoliticalID.Value;
				userInfos2.NativeID = userInfos_History2.NativeID;
				userInfos2.NationalID = userInfos_History2.NationalID.Value;
				userInfos2.UserPhoto = userInfos_History2.UserPhoto;
				userInfos2.IdCard = DESEncrypt.Encrypt(DESEncrypt.Decrypt(userInfos_History2.IdCard).ToUpper());
				userInfos2.NewCardId = DESEncrypt.Decrypt(userInfos_History2.IdCard).ToUpper();
				userInfos2.MobilePhone = userInfos_History2.MobilePhone;
				userInfos2.WorkingTime = new DateTime?(userInfos_History2.WorkingTime.Value);
				userInfos2.Telephone = userInfos_History2.Telephone;
				userInfos2.ZGZType = userInfos_History2.ZGZType;
				userInfos2.FirstDegreeID = userInfos_History2.FirstDegreeID;
				userInfos2.GraduateSchool = userInfos_History2.GraduateSchool;
				userInfos2.MajorName = userInfos_History2.MajorName;
				userInfos2.GraduateTime = userInfos_History2.GraduateTime;
				userInfos2.QualificationID = userInfos_History2.QualificationID.Value;
				userInfos2.LastGraduateSchool = userInfos_History2.LastGraduateSchool;
				userInfos2.LastMajorName = userInfos_History2.LastMajorName;
				userInfos2.LastGraduateTime = userInfos_History2.LastGraduateTime;
				userInfos2.StudyQualificationID = userInfos_History2.StudyQualificationID;
				userInfos2.Email = userInfos_History2.Email;
				userInfos2.DegreeID = userInfos_History2.DegreeID.Value;
				userInfos2.StudyDegreeID = userInfos_History2.StudyDegreeID;
				userInfos2.UserTypeName = userInfos_History2.UserTypeName;
				userInfos2.TeachingSubject = userInfos_History2.TeachingSubject;
				userInfos2.SubjectHeader = userInfos_History2.SubjectHeader;
				userInfos2.EliteTeacher = userInfos_History2.EliteTeacher;
				userInfos2.GPNCTeacher = userInfos_History2.GPNCTeacher.Value;
				userInfos2.MBZZTeacher = userInfos_History2.MBZZTeacher.Value;
				userInfos2.TGTeacher = userInfos_History2.TGTeacher.Value;
				userInfos2.UserStatus = userInfos_History2.UserStatus;
				userInfos_Teacher2.JobEmployTime = new DateTime?(userInfos_Teacher_History2.JobEmployTime);
				userInfos_Teacher2.IsGetZGZ = userInfos_Teacher_History2.IsGetZGZ;
				userInfos_Teacher2.GetZGZTime = userInfos_Teacher_History2.GetZGZTime;
				userInfos_Teacher2.ZGZNo = userInfos_Teacher_History2.ZGZNo;
				userInfos_Teacher2.PinJobTtileId = userInfos_Teacher_History2.PinJobTtileId;
				userInfos_Teacher2.JobTitleID = userInfos_Teacher_History2.JobTitleID;
				userInfos_Teacher2.JobTitleTime = userInfos_Teacher_History2.JobTitleTime;
				userInfos_Teacher2.CurrentTeachingPeriod = userInfos_Teacher_History2.CurrentTeachingPeriod;
				userInfos_Teacher2.IsHeadteacher = userInfos_Teacher_History2.IsHeadteacher;
				userInfos_Teacher2.IsSuperTeacher = userInfos_Teacher_History2.IsSuperTeacher;
				userInfos.UpdateUnique(userInfos2);
				userInfos_Teacher.Update(userInfos_Teacher2);
				userInfos_History.Update(userInfos_History3);
				userInfos_Teacher_History.Update(userInfos_Teacher_History3);
				return;
			}
			userInfos_History2.UpdateOver = new bool?(true);
			userInfos_History2.UpdateType = "信息变更";
			userInfos_History2.UpdateTime = new DateTime?(DateTime.Now);
			userInfos_History.Update(userInfos_History2);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00020B74 File Offset: 0x0001ED74
		private void ContrastInfomation(string userId, out int val1, out int val2, out int val3)
		{
			this.modelhistory = this.bllhistory.GetModelList("UserId='" + userId + "'")[0];
			this.modeltea_history = this.blltea_history.GetModel(new Guid(userId));
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			YunEdu.Model.UserInfos modelByUserId = userInfos.GetModelByUserId(new Guid(userId));
			YunEdu.BLL.UserInfos_Teacher userInfos_Teacher = new YunEdu.BLL.UserInfos_Teacher();
			YunEdu.Model.UserInfos_Teacher model = userInfos_Teacher.GetModel(new Guid(userId));
			val1 = 0;
			val2 = 0;
			val3 = 0;
			if (modelByUserId != null)
			{
				if (!this.modelhistory.SubjectHeader.Equals(modelByUserId.SubjectHeader) && !this.modelhistory.SubjectHeader.Equals(modelByUserId.SubjectHeader + ",") && (!this.modelhistory.SubjectHeader.Equals("1,") || (modelByUserId.SubjectHeader != null && !modelByUserId.SubjectHeader.Equals(""))))
				{
					if (this.modelhistory.SubjectHeader.Contains("5"))
					{
						val1 = 1;
					}
					else if (this.modelhistory.SubjectHeader.Contains("4"))
					{
						val1 = 2;
					}
					else if (this.modelhistory.SubjectHeader.Contains("3"))
					{
						val1 = 3;
					}
					else if (this.modelhistory.SubjectHeader.Contains("2"))
					{
						val1 = 4;
					}
					else
					{
						val1 = 0;
					}
				}
				if (!this.modelhistory.EliteTeacher.Equals(modelByUserId.EliteTeacher) && !this.modelhistory.EliteTeacher.Equals(modelByUserId.EliteTeacher + ",") && (!this.modelhistory.EliteTeacher.Equals("1,") || (modelByUserId.EliteTeacher != null && !modelByUserId.EliteTeacher.Equals(""))))
				{
					if (this.modelhistory.EliteTeacher.Contains("5"))
					{
						val2 = 1;
					}
					else if (this.modelhistory.EliteTeacher.Contains("4"))
					{
						val2 = 2;
					}
					else if (this.modelhistory.EliteTeacher.Contains("3"))
					{
						val2 = 3;
					}
					else if (this.modelhistory.EliteTeacher.Contains("2"))
					{
						val2 = 4;
					}
					else
					{
						val2 = 0;
					}
				}
				if (this.modeltea_history.IsSuperTeacher == model.IsSuperTeacher)
				{
					return;
				}
				if (this.modeltea_history.IsSuperTeacher)
				{
					val3 = 4;
				}
			}
		}

		// Token: 0x04000362 RID: 866
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000363 RID: 867
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000364 RID: 868
		private YunEdu.Model.BM_Areas modelAreaSelect = new YunEdu.Model.BM_Areas();

		// Token: 0x04000365 RID: 869
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000366 RID: 870
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x04000367 RID: 871
		private YunEdu.BLL.UserInfos_History bllhistory = new YunEdu.BLL.UserInfos_History();

		// Token: 0x04000368 RID: 872
		private YunEdu.Model.UserInfos_History modelhistory = new YunEdu.Model.UserInfos_History();

		// Token: 0x04000369 RID: 873
		private YunEdu.BLL.UserInfos_Teacher_History blltea_history = new YunEdu.BLL.UserInfos_Teacher_History();

		// Token: 0x0400036A RID: 874
		private YunEdu.Model.UserInfos_Teacher_History modeltea_history = new YunEdu.Model.UserInfos_Teacher_History();

		// Token: 0x0400036B RID: 875
		private YunEdu.BLL.Train_Users bllTrainUser = new YunEdu.BLL.Train_Users();

		// Token: 0x0400036C RID: 876
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400036D RID: 877
		private string strWhere = " 1=1 ";

		// Token: 0x0400036E RID: 878
		private StringBuilder sb = new StringBuilder();

		// Token: 0x0400036F RID: 879
		protected HtmlForm form1;

		// Token: 0x04000370 RID: 880
		protected DropDownList ddlPageSize;

		// Token: 0x04000371 RID: 881
		protected DropDownList ddlsaixuan;

		// Token: 0x04000372 RID: 882
		protected DropDownList ddlSearchOption;

		// Token: 0x04000373 RID: 883
		protected TextBox txtSearchText;

		// Token: 0x04000374 RID: 884
		protected Button btnSearch;

		// Token: 0x04000375 RID: 885
		protected GridView gvData;

		// Token: 0x04000376 RID: 886
		protected AspNetPager AspNetPager1;

		// Token: 0x04000377 RID: 887
		protected CheckBox chkAllList;

		// Token: 0x04000378 RID: 888
		protected Button Button1;

		// Token: 0x04000379 RID: 889
		protected Button Button2;

		// Token: 0x0400037A RID: 890
		protected Button Button3;

		// Token: 0x0400037B RID: 891
		protected Label lblMessage;
	}
}
