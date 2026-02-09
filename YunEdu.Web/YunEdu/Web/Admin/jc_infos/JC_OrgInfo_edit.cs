using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000056 RID: 86
	public class JC_OrgInfo_edit : AdminCommonJC
	{
		// Token: 0x06000203 RID: 515 RVA: 0x00021B38 File Offset: 0x0001FD38
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!this._userNo.Equals("") && base.Request.UrlReferrer != null)
			{
				this._returnUrl = base.Request.UrlReferrer.ToString();
			}
			if (!this.Page.IsPostBack)
			{
				if (base.Request.QueryString["id"] != null)
				{
					this.hdUserId.Value = base.Request.QueryString["id"].ToString();
				}
				else
				{
					this.hdUserId.Value = base.UserId;
				}
			}
			try
			{
				if (base.Request.QueryString["ajax"] == "1")
				{
					string a;
					if ((a = base.Request.QueryString["action"]) != null)
					{
						if (!(a == "StringToPinying"))
						{
							if (!(a == "SaveUserInfo"))
							{
								if (a == "IdCardInspect")
								{
									this.IdCardInspect();
								}
							}
							else
							{
								this.SaveUserInfo();
							}
						}
						else
						{
							this.StringtoPinYing();
						}
					}
				}
				else
				{
					string userName = base.UserName;
					if (base.RoleLevel.Contains(3.ToString()))
					{
						this._userid = new Guid(base.UserId);
						this.hdUserId.Value = this._userid.ToString();
					}
					this._loginuserid = new Guid(base.UserId);
					this.modelUserInfo = this.bllUserInfo.GetModelByUserId(this._userid);
					if (this.modelUserInfo == null)
					{
						this.trButtonArea.Visible = false;
						MessageBox.Show(this, "当前不是局机关人员");
					}
					else
					{
						if (this.modelUserInfo.IsDelete)
						{
							MessageBox.ShowAndRedirect(this, "该用户暂时无法修改信息！", "JC_OrgInfo_show.aspx");
						}
						if ((base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString())) && this.modelUserInfo.ColumnPath.StartsWith(base.modelAreaUser.ColumnPath))
						{
							this.lblUserNo.Text = this.modelUserInfo.UserNo;
							this._userNo = this.modelUserInfo.UserNo;
							if (base.Request.QueryString["tp"] != null && base.Request.QueryString["tp"] == "bg")
							{
								if (!base.IsPostBack)
								{
									this.CheckBiangeng(this._userid.ToString());
									this._type = "bg";
								}
							}
							else if (!this.modelUserInfo.IsPassCounty)
							{
								this.lblsave.Visible = true;
								if (!base.IsPostBack)
								{
									this.IntiControls();
								}
							}
							else
							{
								this.lblsave.Visible = false;
								base.Response.Write("<script>alert('已经通过县级审核，只可查看，不允许再修改！可使用信息变更功能！');location.href='JC_OrgInfo_show.aspx?id=" + this.modelUserInfo.UserID + "'</script>");
							}
						}
						else
						{
							MessageBox.ShowAndRedirect(this, "您不是局机关人员，没有此操作权限！", "JC_OrgInfo_show.aspx");
						}
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00021E94 File Offset: 0x00020094
		private void IdCardInspect()
		{
			string text = base.Request.Form["uid"];
			string text2 = base.Request.Form["tid"].ToString().ToUpper();
			int count = new YunEdu.BLL.aspnet_Membership().GetList(string.Concat(new string[]
			{
				"IDCardNo='",
				text2,
				"' and UserID<>'",
				text,
				"'"
			})).Tables[0].Rows.Count;
			if (count > 0)
			{
				base.Response.Write("0");
			}
			else
			{
				base.Response.Write("1");
			}
			base.Response.End();
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00021F58 File Offset: 0x00020158
		private void CheckBiangeng(string userId)
		{
			YunEdu.BLL.UserInfos_History userInfos_History = new YunEdu.BLL.UserInfos_History();
			YunEdu.Model.UserInfos_History userInfos_History2 = new YunEdu.Model.UserInfos_History();
			YunEdu.BLL.UserInfos_Teacher_History userInfos_Teacher_History = new YunEdu.BLL.UserInfos_Teacher_History();
			YunEdu.Model.UserInfos_Teacher_History userInfos_Teacher_History2 = new YunEdu.Model.UserInfos_Teacher_History();
			IList<YunEdu.Model.UserInfos_History> modelList = userInfos_History.GetModelList("UserId='" + userId + "'");
			if (modelList.Count == 1)
			{
				userInfos_History2 = modelList[0];
				if (userInfos_History2.UpdateOver.Value)
				{
					this.IntiControls();
					return;
				}
				if (userInfos_History2.IsPassCounty.Value && !userInfos_History2.IsEnabledEdit.Value)
				{
					MessageBox.ShowAndRedirect(this, "该教师已经提交过变更信息，正在县级审核中,暂时无法再次变更！请耐心等待校级管理员审核", "/admin/jc_infos/JC_OrgInfo_show.aspx?id=" + userId);
					return;
				}
				if (base.Request.QueryString["returnurl"] != null && base.Request.QueryString["returnurl"] != "")
				{
					this.HyperLink1.Visible = true;
					this.HyperLink1.NavigateUrl = DESEncrypt.Decrypt(base.Request.QueryString["returnurl"]);
					this.HyperLink1.Text = "返回前一页";
				}
				else
				{
					this.HyperLink1.Visible = false;
				}
				this.GetDictionary();
				if (!bool.Parse(userInfos_History2.IsEnabledEdit.ToString()))
				{
					this.lblTiJiao.Visible = false;
				}
				else
				{
					this.lblTiJiao.Visible = true;
				}
				this.txttname.Text = userInfos_History2.TName;
				this.txtcname.Text = userInfos_History2.CengYongMing;
				if (userInfos_History2.TName != "" && userInfos_History2.NameQuanPin == "")
				{
					this.txtquanping.Text = StringToPinyin.Convert(userInfos_History2.TName);
				}
				else
				{
					this.txtquanping.Text = userInfos_History2.NameQuanPin;
				}
				this.ddlUserStatus.SelectedValue = userInfos_History2.UserStatus.ToString();
				this.dllsex.SelectedValue = ((userInfos_History2.Sex == "") ? "-1" : userInfos_History2.Sex);
				this.txtbirth.Text = ((userInfos_History2.Birthday == "1753-1-1 0:00:00") ? "" : userInfos_History2.Birthday);
				this.txtnativeid.Text = userInfos_History2.NativeID;
				this.dllpoliticalid.SelectedValue = ((userInfos_History2.PoliticalID == 0) ? "0" : userInfos_History2.PoliticalID.ToString());
				this.dllnationalid.SelectedValue = ((userInfos_History2.NationalID == 0) ? "0" : userInfos_History2.NationalID.ToString());
				this.txtidcard.Text = (string.IsNullOrEmpty(userInfos_History2.IdCard) ? string.Empty : DESEncrypt.Decrypt(userInfos_History2.IdCard));
				if (userInfos_History2.WorkingTime != null)
				{
					this.txtWorkingTime.Text = ((userInfos_History2.WorkingTime.ToString() == "1753-1-1 0:00:00") ? "" : Convert.ToDateTime(userInfos_History2.WorkingTime).ToString("yyyy-MM-dd"));
				}
				this.txtGraduateTime.Text = ((userInfos_History2.GraduateTime.ToString() == "1753-1-1 0:00:00") ? "" : userInfos_History2.GraduateTime.Value.ToString("yyyy-MM-dd"));
				this.txtGraduateSchool.Text = userInfos_History2.GraduateSchool;
				this.txtMajorName.Text = userInfos_History2.MajorName;
				this.ddlUserStatus.SelectedValue = userInfos_History2.UserStatus.ToString();
				if (userInfos_History2.UserStatus.ToString() != "0")
				{
					this.txtStatusTime.Text = ((userInfos_History2.StatusTime == null) ? "" : userInfos_History2.StatusTime.Value.ToString("yyyy-MM-dd"));
				}
				if (userInfos_History2.QualificationID != 0)
				{
					this.dllQualificationID.SelectedValue = userInfos_History2.QualificationID.ToString();
				}
				if (userInfos_History2.DegreeID != 0)
				{
					this.dllDegreeID.SelectedValue = userInfos_History2.DegreeID.ToString();
				}
				if (userInfos_History2.StudyDegreeID != 0)
				{
					this.dllStudyDegreeID.SelectedValue = userInfos_History2.StudyDegreeID.ToString();
				}
				if (userInfos_History2.StudyQualificationID != 0)
				{
					this.dllStudyQualificationID.SelectedValue = this.modelUserInfo.StudyQualificationID.ToString();
				}
				if (userInfos_History2.UserTypeName != "")
				{
					foreach (object obj in this.dllUserTypeID.Items)
					{
						ListItem listItem = (ListItem)obj;
						if (userInfos_History2.UserTypeName == listItem.Value.Substring(1))
						{
							listItem.Selected = true;
						}
					}
				}
				this.rblIsSuperTeacher.SelectedValue = userInfos_Teacher_History2.IsSuperTeacher.ToString();
				this.ckbSubjectHeader.ClearSelection();
				this.ckbEliteTeacher.ClearSelection();
				foreach (string text in userInfos_History2.SubjectHeader.Split(new char[]
				{
					','
				}))
				{
					foreach (object obj2 in this.ckbSubjectHeader.Items)
					{
						ListItem listItem2 = (ListItem)obj2;
						if (text != "" && text != null && listItem2.Value == text)
						{
							listItem2.Selected = true;
						}
					}
				}
				foreach (string text2 in userInfos_History2.EliteTeacher.Split(new char[]
				{
					','
				}))
				{
					foreach (object obj3 in this.ckbEliteTeacher.Items)
					{
						ListItem listItem3 = (ListItem)obj3;
						if (text2 != "" && text2 != null && listItem3.Value == text2)
						{
							listItem3.Selected = true;
						}
					}
				}
				this.rblGPNCTeacher.SelectedValue = userInfos_History2.GPNCTeacher.ToString();
				this.rblMBZZTeacher.SelectedValue = userInfos_History2.MBZZTeacher.ToString();
				this.rblTGTeacher.SelectedValue = userInfos_History2.TGTeacher.ToString();
				this.txtTelephone.Text = (string.IsNullOrEmpty(userInfos_History2.Telephone) ? string.Empty : DESEncrypt.Decrypt(userInfos_History2.Telephone));
				this.txtMobilePhone.Text = (string.IsNullOrEmpty(userInfos_History2.MobilePhone) ? string.Empty : DESEncrypt.Decrypt(userInfos_History2.MobilePhone));
				this.txtLastGraduateSchool.Text = userInfos_History2.LastGraduateSchool;
				this.txtLastMajorName.Text = userInfos_History2.LastMajorName.ToString();
				this.txtLastGraduateTime.Text = ((userInfos_History2.LastGraduateTime.ToString() == "1753-1-1 0:00:00") ? "" : userInfos_History2.LastGraduateTime.Value.ToString("yyyy-MM-dd"));
				this.imgPhotoPath.ImageUrl = userInfos_History2.UserPhoto;
				this.txtPhotoPath.Value = userInfos_History2.UserPhoto;
				this.txtEmail.Text = (string.IsNullOrEmpty(userInfos_History2.Email) ? string.Empty : userInfos_History2.Email);
				IList<YunEdu.Model.UserInfos_Teacher_History> modelList2 = userInfos_Teacher_History.GetModelList("HistoryUserId='" + userInfos_History2.UserID + "'");
				userInfos_Teacher_History2 = modelList2[0];
				this.rblIsGetZGZ.SelectedValue = userInfos_Teacher_History2.IsGetZGZ.ToString();
				this.hidZGZTime.Value = userInfos_Teacher_History2.GetZGZTime;
				this.hidZGZNo.Value = userInfos_Teacher_History2.ZGZNo;
				this.rblIsHeadteacher.SelectedValue = userInfos_Teacher_History2.IsHeadteacher.ToString();
				this.dllPinJobTtileId.SelectedValue = userInfos_Teacher_History2.PinJobTtileId.ToString();
				this.txtJobTitleTime.Text = ((userInfos_Teacher_History2.JobTitleTime.ToString() == "1753-1-1 0:00:00") ? "" : userInfos_Teacher_History2.JobTitleTime.Value.ToString("yyyy-MM-dd"));
				this.PinJobTitleTime.Text = ((userInfos_Teacher_History2.PinJobTitleTime.ToString() == "1753-1-1 0:00:00") ? "" : userInfos_Teacher_History2.PinJobTitleTime.Value.ToString("yyyy-MM-dd"));
				this.rblIsSuperTeacher.SelectedValue = userInfos_Teacher_History2.IsSuperTeacher.ToString();
				if (userInfos_Teacher_History2.CurrentTeachingPeriod != "" && userInfos_Teacher_History2.CurrentTeachingPeriod != null)
				{
					this.dllCurrentTeachingPeriod.SelectedValue = userInfos_Teacher_History2.CurrentTeachingPeriod.ToString();
				}
				string[] array3 = userInfos_History2.TeachingSubject.Split(new char[]
				{
					','
				});
				foreach (string b in array3)
				{
					string currentTeachingPeriod;
					if ((currentTeachingPeriod = userInfos_Teacher_History2.CurrentTeachingPeriod) != null)
					{
						if (!(currentTeachingPeriod == "高中"))
						{
							if (!(currentTeachingPeriod == "初中"))
							{
								if (currentTeachingPeriod == "小学")
								{
									goto IL_B7F;
								}
								if (!(currentTeachingPeriod == "幼儿园"))
								{
									goto IL_C33;
								}
								goto IL_BD9;
							}
						}
						else
						{
							using (IEnumerator enumerator = this.CheckBoxList4.Items.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									object obj4 = enumerator.Current;
									ListItem listItem4 = (ListItem)obj4;
									if (listItem4.Value == b)
									{
										listItem4.Selected = true;
									}
								}
								goto IL_C33;
							}
						}
						using (IEnumerator enumerator = this.CheckBoxList3.Items.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj5 = enumerator.Current;
								ListItem listItem5 = (ListItem)obj5;
								if (listItem5.Value == b)
								{
									listItem5.Selected = true;
								}
							}
							goto IL_C33;
						}
						IL_B7F:
						using (IEnumerator enumerator = this.CheckBoxList2.Items.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj6 = enumerator.Current;
								ListItem listItem6 = (ListItem)obj6;
								if (listItem6.Value == b)
								{
									listItem6.Selected = true;
								}
							}
							goto IL_C33;
						}
						IL_BD9:
						foreach (object obj7 in this.CheckBoxList1.Items)
						{
							ListItem listItem7 = (ListItem)obj7;
							if (listItem7.Value == b)
							{
								listItem7.Selected = true;
							}
						}
					}
					IL_C33:;
				}
				this.dllJobTitleID.SelectedValue = userInfos_Teacher_History2.JobTitleID.ToString();
				this.ddlFirstDegreedID.SelectedValue = userInfos_History2.FirstDegreeID.ToString();
				this.hidZGZType.Value = userInfos_History2.ZGZType;
				this.txtWorkingTime.Text = ((userInfos_History2.WorkingTime.ToString() == "1753-1-1 0:00:00") ? "" : userInfos_History2.WorkingTime.Value.ToString("yyyy-MM-dd"));
				this.txtJobEmployTime.Text = ((userInfos_Teacher_History2.JobEmployTime.ToString() == "1753-1-1 0:00:00") ? "" : userInfos_Teacher_History2.JobEmployTime.ToString("yyyy-MM-dd"));
				return;
			}
			else
			{
				if (modelList.Count > 1)
				{
					MessageBox.ShowAndRedirect(this, "存在异常数据,请与管理员联系", "index.aspx");
					return;
				}
				this.IntiControls();
				return;
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00022D08 File Offset: 0x00020F08
		private void IntiControls()
		{
			if (base.Request.QueryString["returnurl"] != null && base.Request.QueryString["returnurl"] != "")
			{
				this.HyperLink1.Visible = true;
				this.HyperLink1.NavigateUrl = DESEncrypt.Decrypt(base.Request.QueryString["returnurl"]);
				this.HyperLink1.Text = "返回前一页";
			}
			else
			{
				this.HyperLink1.Visible = false;
			}
			this.GetDictionary();
			if (!bool.Parse(this.modelUserInfo.IsEnabledEdit.ToString()))
			{
				this.lblTiJiao.Visible = false;
			}
			else
			{
				this.lblTiJiao.Visible = true;
			}
			this.txttname.Text = this.modelUserInfo.TName;
			this.txtcname.Text = this.modelUserInfo.CengYongMing;
			if (this.modelUserInfo.TName != "" && this.modelUserInfo.NameQuanPin == "")
			{
				this.txtquanping.Text = StringToPinyin.Convert(this.modelUserInfo.TName);
			}
			else
			{
				this.txtquanping.Text = this.modelUserInfo.NameQuanPin;
			}
			this.dllsex.SelectedValue = ((this.modelUserInfo.Sex == "") ? "-1" : this.modelUserInfo.Sex);
			this.txtbirth.Text = ((this.modelUserInfo.Birthday == "1753-1-1 0:00:00") ? "" : this.modelUserInfo.Birthday);
			this.txtnativeid.Text = this.modelUserInfo.NativeID;
			this.dllpoliticalid.SelectedValue = ((this.modelUserInfo.PoliticalID == 0) ? "0" : this.modelUserInfo.PoliticalID.ToString());
			this.dllnationalid.SelectedValue = ((this.modelUserInfo.NationalID == 0) ? "0" : this.modelUserInfo.NationalID.ToString());
			this.txtidcard.Text = this.modelUserInfo.NewCardId;
			DateTime dateTime;
			if (this.modelUserInfo.WorkingTime != null && DateTime.TryParse(this.modelUserInfo.WorkingTime.ToString(), out dateTime))
			{
				this.txtWorkingTime.Text = ((dateTime.ToString() == "1753-1-1 0:00:00") ? "" : dateTime.ToString("yyyy-MM-dd"));
			}
			if (this.modelUserInfo.GraduateTime != null)
			{
				this.txtGraduateTime.Text = ((this.modelUserInfo.GraduateTime.ToString() == "1753-1-1 0:00:00") ? "" : this.modelUserInfo.GraduateTime.Value.ToString("yyyy-MM-dd"));
			}
			this.txtGraduateSchool.Text = this.modelUserInfo.GraduateSchool;
			this.txtMajorName.Text = this.modelUserInfo.MajorName;
			this.ddlUserStatus.SelectedValue = this.modelUserInfo.UserStatus.ToString();
			if (this.modelUserInfo.UserStatus.ToString() != "0")
			{
				this.txtStatusTime.Text = ((this.modelUserInfo.StatusTime == null) ? "" : this.modelUserInfo.StatusTime.Value.ToString("yyyy-MM-dd"));
			}
			if (this.modelUserInfo.QualificationID != 0)
			{
				this.dllQualificationID.SelectedValue = this.modelUserInfo.QualificationID.ToString();
			}
			if (this.modelUserInfo.DegreeID != 0)
			{
				this.dllDegreeID.SelectedValue = this.modelUserInfo.DegreeID.ToString();
			}
			if (this.modelUserInfo.StudyDegreeID != 0)
			{
				this.dllStudyDegreeID.SelectedValue = this.modelUserInfo.StudyDegreeID.ToString();
			}
			if (this.modelUserInfo.StudyQualificationID != 0)
			{
				this.dllStudyQualificationID.SelectedValue = this.modelUserInfo.StudyQualificationID.ToString();
			}
			if (this.modelUserInfo.UserTypeName != "")
			{
				foreach (object obj in this.dllUserTypeID.Items)
				{
					ListItem listItem = (ListItem)obj;
					if (this.modelUserInfo.UserTypeName == listItem.Value.Substring(1))
					{
						listItem.Selected = true;
					}
				}
			}
			this.rblIsSuperTeacher.SelectedValue = this.usrinfos_teacher.IsSuperTeacher.ToString();
			this.ckbSubjectHeader.ClearSelection();
			this.ckbEliteTeacher.ClearSelection();
			if (this.modelUserInfo.SubjectHeader != null)
			{
				foreach (string text in this.modelUserInfo.SubjectHeader.Split(new char[]
				{
					','
				}))
				{
					foreach (object obj2 in this.ckbSubjectHeader.Items)
					{
						ListItem listItem2 = (ListItem)obj2;
						if (text != "" && text != null && listItem2.Value == text)
						{
							listItem2.Selected = true;
						}
					}
				}
			}
			if (this.modelUserInfo.EliteTeacher != null)
			{
				foreach (string text2 in this.modelUserInfo.EliteTeacher.Split(new char[]
				{
					','
				}))
				{
					foreach (object obj3 in this.ckbEliteTeacher.Items)
					{
						ListItem listItem3 = (ListItem)obj3;
						if (text2 != "" && text2 != null && listItem3.Value == text2)
						{
							listItem3.Selected = true;
						}
					}
				}
			}
			this.rblGPNCTeacher.SelectedValue = this.modelUserInfo.GPNCTeacher.ToString();
			this.rblMBZZTeacher.SelectedValue = this.modelUserInfo.MBZZTeacher.ToString();
			this.rblTGTeacher.SelectedValue = this.modelUserInfo.TGTeacher.ToString();
			this.txtTelephone.Text = (string.IsNullOrEmpty(this.modelUserInfo.Telephone) ? string.Empty : DESEncrypt.Decrypt(this.modelUserInfo.Telephone));
			this.txtMobilePhone.Text = (string.IsNullOrEmpty(this.modelUserInfo.MobilePhone) ? string.Empty : DESEncrypt.Decrypt(this.modelUserInfo.MobilePhone));
			this.txtLastGraduateSchool.Text = this.modelUserInfo.LastGraduateSchool;
			this.txtLastMajorName.Text = this.modelUserInfo.LastMajorName.ToString();
			if (this.modelUserInfo.LastGraduateTime != null)
			{
				this.txtLastGraduateTime.Text = ((this.modelUserInfo.LastGraduateTime.ToString() == "1753-1-1 0:00:00") ? "" : this.modelUserInfo.LastGraduateTime.Value.ToString("yyyy-MM-dd"));
			}
			this.imgPhotoPath.ImageUrl = this.modelUserInfo.UserPhoto;
			this.txtPhotoPath.Value = this.modelUserInfo.UserPhoto;
			this.txtEmail.Text = (string.IsNullOrEmpty(this.modelUserInfo.Email) ? string.Empty : this.modelUserInfo.Email);
			IList<YunEdu.Model.UserInfos_Teacher> modelList = this.blluserinfos_teacher.GetModelList("UserId='" + this.modelUserInfo.UserID + "'");
			if (modelList.Count == 0)
			{
				this.usrinfos_teacher = new YunEdu.Model.UserInfos_Teacher();
				this.usrinfos_teacher.UserID = this.modelUserInfo.UserID;
				this.usrinfos_teacher.GetZGZTime = "1753-1-1";
				this.usrinfos_teacher.JobTitleTime = new DateTime?(DateTime.Parse("1753-1-1 0:00:00"));
				this.usrinfos_teacher.PinJobTitleTime = new DateTime?(DateTime.Parse("1753-1-1 0:00:00"));
			}
			else
			{
				this.usrinfos_teacher = modelList[0];
			}
			this.rblIsGetZGZ.SelectedValue = this.usrinfos_teacher.IsGetZGZ.ToString();
			this.hidZGZTime.Value = this.usrinfos_teacher.GetZGZTime;
			this.hidZGZNo.Value = this.usrinfos_teacher.ZGZNo;
			this.rblIsHeadteacher.SelectedValue = this.usrinfos_teacher.IsHeadteacher.ToString();
			this.dllPinJobTtileId.SelectedValue = this.usrinfos_teacher.PinJobTtileId.ToString();
			if (this.usrinfos_teacher.JobTitleTime != null)
			{
				this.txtJobTitleTime.Text = ((this.usrinfos_teacher.JobTitleTime.ToString() == "1753-1-1 0:00:00") ? "" : this.usrinfos_teacher.JobTitleTime.Value.ToString("yyyy-MM-dd"));
			}
			if (this.usrinfos_teacher.PinJobTitleTime != null)
			{
				this.PinJobTitleTime.Text = ((this.usrinfos_teacher.PinJobTitleTime.ToString() == "1753-1-1 0:00:00") ? "" : this.usrinfos_teacher.PinJobTitleTime.Value.ToString("yyyy-MM-dd"));
			}
			this.rblIsSuperTeacher.SelectedValue = this.usrinfos_teacher.IsSuperTeacher.ToString();
			if (this.usrinfos_teacher.CurrentTeachingPeriod != "" && this.usrinfos_teacher.CurrentTeachingPeriod != null)
			{
				this.dllCurrentTeachingPeriod.SelectedValue = this.usrinfos_teacher.CurrentTeachingPeriod.ToString();
			}
			string[] array3 = this.modelUserInfo.TeachingSubject.Split(new char[]
			{
				','
			});
			foreach (string b in array3)
			{
				string currentTeachingPeriod;
				if ((currentTeachingPeriod = this.usrinfos_teacher.CurrentTeachingPeriod) != null)
				{
					if (!(currentTeachingPeriod == "高中"))
					{
						if (!(currentTeachingPeriod == "初中"))
						{
							if (currentTeachingPeriod == "小学")
							{
								goto IL_C7A;
							}
							if (!(currentTeachingPeriod == "幼儿园"))
							{
								goto IL_D2E;
							}
							goto IL_CD4;
						}
					}
					else
					{
						using (IEnumerator enumerator = this.CheckBoxList4.Items.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj4 = enumerator.Current;
								ListItem listItem4 = (ListItem)obj4;
								if (listItem4.Value == b)
								{
									listItem4.Selected = true;
								}
							}
							goto IL_D2E;
						}
					}
					using (IEnumerator enumerator = this.CheckBoxList3.Items.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj5 = enumerator.Current;
							ListItem listItem5 = (ListItem)obj5;
							if (listItem5.Value == b)
							{
								listItem5.Selected = true;
							}
						}
						goto IL_D2E;
					}
					IL_C7A:
					using (IEnumerator enumerator = this.CheckBoxList2.Items.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj6 = enumerator.Current;
							ListItem listItem6 = (ListItem)obj6;
							if (listItem6.Value == b)
							{
								listItem6.Selected = true;
							}
						}
						goto IL_D2E;
					}
					IL_CD4:
					foreach (object obj7 in this.CheckBoxList1.Items)
					{
						ListItem listItem7 = (ListItem)obj7;
						if (listItem7.Value == b)
						{
							listItem7.Selected = true;
						}
					}
				}
				IL_D2E:;
			}
			this.dllJobTitleID.SelectedValue = this.usrinfos_teacher.JobTitleID.ToString();
			this.ddlFirstDegreedID.SelectedValue = this.modelUserInfo.FirstDegreeID.ToString();
			this.hidZGZType.Value = this.modelUserInfo.ZGZType;
			if (this.modelUserInfo.WorkingTime != null)
			{
				this.txtWorkingTime.Text = ((this.modelUserInfo.WorkingTime.ToString() == "1753-1-1 0:00:00") ? "" : this.modelUserInfo.WorkingTime.Value.ToString("yyyy-MM-dd"));
			}
			if (this.usrinfos_teacher.JobEmployTime != null)
			{
				this.txtJobEmployTime.Text = ((this.usrinfos_teacher.JobEmployTime.ToString() == "1753-1-1 0:00:00") ? "" : this.usrinfos_teacher.JobEmployTime.Value.ToString("yyyy-MM-dd"));
			}
			this.txtUserQQ.Text = this.modelUserInfo.UserQQ;
			YunEdu.Model.UserInfos_Summarys userInfos_Summarys = new YunEdu.Model.UserInfos_Summarys();
			YunEdu.BLL.UserInfos_Summarys userInfos_Summarys2 = new YunEdu.BLL.UserInfos_Summarys();
			userInfos_Summarys = userInfos_Summarys2.GetModel(new Guid(this.hdUserId.Value));
			if (userInfos_Summarys != null)
			{
				this.txtUserSummary.Text = userInfos_Summarys.UserSummary;
			}
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00023C3C File Offset: 0x00021E3C
		private void SaveUserInfo()
		{
			try
			{
				if (this.txtidcard.Text == "")
				{
					base.Response.Write("身份证号不能为空!");
				}
				else
				{
					this.modelUserInfo = this.bllUserInfo.GetModelList("UserId='" + this.hdUserId.Value + "'")[0];
					DataTable dataTable = new YunEdu.BLL.aspnet_Membership().GetList("IDCardNo='" + this.txtidcard.Text.Trim().ToUpper() + "'").Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0 && dataTable.Rows[0]["UserID"].ToString() != this.modelUserInfo.UserID.ToString())
					{
						base.Response.Write("身份证号已存在");
					}
					else if (this.modelUserInfo.IsPassCounty && base.Request.Form["tp"] != "bg")
					{
						base.Response.Write("已经通过审核，无法修改！请与县级管理员联系,重置不审核后，可登录修改自己的信息！");
					}
					else if (!this.modelUserInfo.IsPassCounty)
					{
						if (base.Request.Form["txttname"] != null)
						{
							this.EditorLog(this.modelUserInfo.TName, base.Request.Form["txttname"].ToString().Trim(), "TName");
							this.modelUserInfo.TName = this.txttname.Text.Trim();
						}
						this.EditorLog(this.modelUserInfo.CengYongMing, base.Request.Form["txtcname"].ToString().Trim(), "CengYongMing");
						this.modelUserInfo.CengYongMing = this.txtcname.Text.Trim();
						this.EditorLog(this.modelUserInfo.NameQuanPin, this.txtquanping.Text.Trim(), "NameQuanPin");
						this.modelUserInfo.NameQuanPin = this.txtquanping.Text.Trim();
						this.EditorLog(this.modelUserInfo.Sex, this.dllsex.Text.Trim(), "Sex");
						this.modelUserInfo.Sex = this.dllsex.Text.Trim();
						this.EditorLog(this.modelUserInfo.Birthday, this.txtbirth.Text.Trim(), "Birthday");
						this.modelUserInfo.Birthday = this.txtbirth.Text.Trim();
						this.EditorLog(this.modelUserInfo.NativeID, this.txtnativeid.Text.Trim(), "NativeID");
						this.modelUserInfo.NativeID = this.txtnativeid.Text.Trim();
						this.EditorLog(this.modelUserInfo.PoliticalID, this.dllpoliticalid.SelectedValue, "PoliticalID");
						this.modelUserInfo.PoliticalID = int.Parse(this.dllpoliticalid.SelectedValue);
						this.EditorLog(this.modelUserInfo.NationalID, this.dllnationalid.SelectedValue, "NationalID");
						this.modelUserInfo.NationalID = int.Parse(this.dllnationalid.SelectedValue);
						this.EditorLog(this.modelUserInfo.UserStatus, this.ddlUserStatus.SelectedValue, "UserStatus");
						this.modelUserInfo.UserStatus = new int?(int.Parse(this.ddlUserStatus.SelectedValue));
						if (this.ddlUserStatus.SelectedValue == "0")
						{
							this.EditorLog(this.modelUserInfo.StatusTime, "null", "UserStatus");
							this.modelUserInfo.StatusTime = null;
						}
						else
						{
							this.EditorLog(this.modelUserInfo.StatusTime, DateTime.Parse(base.Request.Form["txtStatusTime"]), "UserStatus");
							this.modelUserInfo.StatusTime = new DateTime?(DateTime.Parse(base.Request.Form["txtStatusTime"]));
						}
						this.EditorLog(this.modelUserInfo.IdCard, this.txtidcard.Text.Trim(), "IdCard");
						this.modelUserInfo.IdCard = DESEncrypt.Encrypt(this.txtidcard.Text.Trim().ToUpper());
						this.modelUserInfo.NewCardId = this.txtidcard.Text.Trim().ToUpper();
						string text = this.txtWorkingTime.Text.Trim();
						if (text == "")
						{
							text = "1753-01-01";
						}
						this.modelUserInfo.WorkingTime = new DateTime?(DateTime.Parse(text));
						this.EditorLog(this.modelUserInfo.Telephone, this.txtTelephone.Text.Trim(), "Telephone");
						this.modelUserInfo.Telephone = DESEncrypt.Encrypt(this.txtTelephone.Text.Trim());
						if (this.txtMobilePhone.Text.Length == 0)
						{
							base.Response.Write("手机号不能为空！");
						}
						else
						{
							DataTable dataTable2 = new YunEdu.BLL.aspnet_Membership().GetList("MobilePhone='" + DESEncrypt.Encrypt(this.txtMobilePhone.Text.Trim()) + "'").Tables[0];
							if (dataTable2.Rows.Count > 0 && dataTable2.Rows[0]["UserId"].ToString() != this.modelUserInfo.UserID.ToString())
							{
								base.Response.Write("手机号已存在！");
							}
							else
							{
								this.EditorLog(this.modelUserInfo.MobilePhone, this.txtMobilePhone.Text.Trim(), "MobilePhone");
								this.modelUserInfo.MobilePhone = DESEncrypt.Encrypt(this.txtMobilePhone.Text.Trim());
								string text2 = this.txtGraduateTime.Text.Trim();
								if (text2 == "")
								{
									text2 = "1753-01-01 00:00:00";
								}
								this.EditorLog(text2, DateTime.Parse(text2).ToString("yyyy-MM-dd"), "GraduateTime");
								this.modelUserInfo.GraduateTime = new DateTime?(DateTime.Parse(text2));
								this.EditorLog(this.modelUserInfo.GraduateSchool, this.txtGraduateSchool.Text.Trim(), "GraduateSchool");
								this.modelUserInfo.GraduateSchool = this.txtGraduateSchool.Text.Trim();
								this.EditorLog(this.modelUserInfo.MajorName, this.txtMajorName.Text.Trim(), "MajorName");
								this.modelUserInfo.MajorName = this.txtMajorName.Text.Trim();
								this.EditorLog(this.modelUserInfo.QualificationID, this.dllQualificationID.SelectedValue, "QualificationID");
								this.modelUserInfo.QualificationID = int.Parse(this.dllQualificationID.SelectedValue);
								this.EditorLog(this.modelUserInfo.DegreeID, this.dllDegreeID.SelectedValue, "DegreeID");
								this.modelUserInfo.DegreeID = int.Parse(this.dllDegreeID.SelectedValue);
								this.EditorLog(this.modelUserInfo.StudyQualificationID, this.dllStudyQualificationID.SelectedValue, "StudyQualificationID");
								this.modelUserInfo.StudyQualificationID = new int?(int.Parse(this.dllStudyQualificationID.SelectedValue));
								this.EditorLog(this.modelUserInfo.StudyDegreeID, this.dllStudyDegreeID.SelectedValue, "StudyDegreeID");
								this.modelUserInfo.StudyDegreeID = new int?(int.Parse(this.dllStudyDegreeID.SelectedValue));
								this.EditorLog(this.modelUserInfo.UserTypeID, this.dllUserTypeID.SelectedValue.Substring(0, 1), "UserTypeID");
								this.modelUserInfo.UserTypeID = int.Parse(this.dllUserTypeID.SelectedValue.Substring(0, 1));
								this.EditorLog(this.modelUserInfo.UserTypeName, this.dllUserTypeID.SelectedItem.Value.Substring(1), "UserTypeName");
								this.modelUserInfo.UserTypeName = this.dllUserTypeID.SelectedItem.Value.Substring(1);
								this.EditorLog(this.modelUserInfo.LastGraduateSchool, this.txtLastGraduateSchool.Text, "LastGraduateSchool");
								this.modelUserInfo.LastGraduateSchool = this.txtLastGraduateSchool.Text;
								this.EditorLog(this.modelUserInfo.LastMajorName, this.txtLastMajorName.Text, "LastMajorName");
								this.modelUserInfo.LastMajorName = this.txtLastMajorName.Text;
								string s = this.txtLastGraduateTime.Text.Trim();
								if (this.txtLastGraduateTime.Text.Trim() == "")
								{
									s = "1753-01-01 00:00:00";
								}
								this.modelUserInfo.LastGraduateTime = new DateTime?(DateTime.Parse(s));
								IList<YunEdu.Model.UserInfos_Teacher> modelList = this.blluserinfos_teacher.GetModelList("UserId='" + this.modelUserInfo.UserID + "'");
								if (modelList.Count == 0)
								{
									this.usrinfos_teacher = new YunEdu.Model.UserInfos_Teacher();
									this.usrinfos_teacher.UserID = this.modelUserInfo.UserID;
									this.usrinfos_teacher.GetZGZTime = "1753-1-1";
									this.usrinfos_teacher.JobTitleTime = new DateTime?(DateTime.Parse("1753-1-1 0:00:00"));
									this.usrinfos_teacher.PinJobTitleTime = new DateTime?(DateTime.Parse("1753-1-1 0:00:00"));
								}
								else
								{
									this.usrinfos_teacher = modelList[0];
								}
								this.EditorLog(this.usrinfos_teacher.IsGetZGZ, this.rblIsGetZGZ.SelectedValue, "IsGetZGZ");
								this.usrinfos_teacher.IsGetZGZ = (this.rblIsGetZGZ.SelectedValue == "True");
								string text3 = this.hidZGZTime.Value;
								if (this.hidZGZTime.Value == "")
								{
									text3 = "1753-01-01";
								}
								this.EditorLog(this.usrinfos_teacher.GetZGZTime, text3, "GetZGZTime");
								this.usrinfos_teacher.GetZGZTime = text3;
								this.EditorLog(this.usrinfos_teacher.ZGZNo, this.hidZGZNo.Value, "ZGZNo");
								this.usrinfos_teacher.ZGZNo = this.hidZGZNo.Value;
								this.EditorLog(this.usrinfos_teacher.IsHeadteacher, this.rblIsHeadteacher.SelectedValue, "IsHeadteacher");
								this.usrinfos_teacher.IsHeadteacher = (this.rblIsHeadteacher.SelectedValue == "True");
								this.EditorLog(this.usrinfos_teacher.IsSuperTeacher, this.rblIsSuperTeacher.SelectedValue, "IsSuperTeacher");
								this.usrinfos_teacher.IsSuperTeacher = (this.rblIsSuperTeacher.SelectedValue == "True");
								this.EditorLog(this.usrinfos_teacher.CurrentTeachingPeriod, this.dllCurrentTeachingPeriod.SelectedValue, "CurrentTeachingPeriod");
								this.usrinfos_teacher.CurrentTeachingPeriod = this.dllCurrentTeachingPeriod.SelectedValue;
								string text4 = "";
								foreach (object obj in this.ckbSubjectHeader.Items)
								{
									ListItem listItem = (ListItem)obj;
									if (listItem.Selected)
									{
										text4 = text4 + listItem.Value + ",";
									}
								}
								this.EditorLog(this.modelUserInfo.SubjectHeader, this.ckbSubjectHeader, "SubjectHeader");
								this.modelUserInfo.SubjectHeader = text4;
								string text5 = this.txtPhotoPath.Value;
								if (!this.txtPhotoPath.Value.Equals(this.modelUserInfo.UserPhoto) && !string.IsNullOrEmpty(text5))
								{
									string text6 = text5.Substring(text5.LastIndexOf("."));
									if (JC_OrgInfo_edit.UploadMoveFile(base.Server.MapPath("/"), text5, "/avatl/" + this.modelUserInfo.ColumnPath.Replace('|', '/') + "/", this.modelUserInfo.UserNo + text6))
									{
										text5 = string.Concat(new string[]
										{
											"/avatl/",
											this.modelUserInfo.ColumnPath.Replace('|', '/'),
											"/",
											this.modelUserInfo.UserNo,
											text6
										});
									}
								}
								this.EditorLog(this.modelUserInfo.UserPhoto, this.txtPhotoPath.Value, "UserPhoto");
								this.modelUserInfo.UserPhoto = text5;
								string text7 = "";
								foreach (object obj2 in this.ckbEliteTeacher.Items)
								{
									ListItem listItem2 = (ListItem)obj2;
									if (listItem2.Selected)
									{
										text7 = text7 + listItem2.Value + ",";
									}
								}
								this.EditorLog(this.modelUserInfo.EliteTeacher, text7, "EliteTeacher");
								this.modelUserInfo.EliteTeacher = text7;
								this.EditorLog(this.modelUserInfo.GPNCTeacher, this.rblGPNCTeacher.SelectedValue, "GPNCTeacher");
								this.modelUserInfo.GPNCTeacher = bool.Parse(this.rblGPNCTeacher.SelectedValue);
								this.EditorLog(this.modelUserInfo.MBZZTeacher, this.rblMBZZTeacher.SelectedValue, "JobTitleID");
								this.modelUserInfo.MBZZTeacher = bool.Parse(this.rblMBZZTeacher.SelectedValue);
								this.EditorLog(this.modelUserInfo.TGTeacher, this.rblTGTeacher.SelectedValue, "TGTeacher");
								this.modelUserInfo.TGTeacher = bool.Parse(this.rblTGTeacher.SelectedValue);
								this.EditorLog(this.usrinfos_teacher.JobTitleID, this.dllJobTitleID.SelectedValue, "JobTitleID");
								this.usrinfos_teacher.JobTitleID = int.Parse(this.dllJobTitleID.SelectedValue);
								this.EditorLog(this.usrinfos_teacher.PinJobTtileId, this.dllPinJobTtileId.SelectedValue, "PinJobTtileId");
								this.usrinfos_teacher.PinJobTtileId = new int?(int.Parse(this.dllPinJobTtileId.SelectedValue));
								string text8 = this.PinJobTitleTime.Text.Trim();
								if (text8 == "")
								{
									text8 = "1753-01-01 00:00:00";
								}
								this.usrinfos_teacher.PinJobTitleTime = new DateTime?(DateTime.Parse(text8));
								string text9 = this.txtJobTitleTime.Text.Trim();
								if (text9 == "")
								{
									text9 = "1753-01-01 00:00:00";
								}
								this.usrinfos_teacher.JobTitleTime = new DateTime?(DateTime.Parse(text9));
								string text10 = this.txtJobEmployTime.Text.Trim();
								if (text10 == "")
								{
									text10 = "1753-01-01 00:00:00";
								}
								this.usrinfos_teacher.JobEmployTime = new DateTime?(DateTime.Parse(text10));
								string text11 = "";
								string currentTeachingPeriod;
								if ((currentTeachingPeriod = this.usrinfos_teacher.CurrentTeachingPeriod) != null)
								{
									if (!(currentTeachingPeriod == "高中"))
									{
										if (!(currentTeachingPeriod == "初中"))
										{
											if (currentTeachingPeriod == "小学")
											{
												goto IL_115E;
											}
											if (!(currentTeachingPeriod == "幼儿园"))
											{
												goto IL_121E;
											}
											goto IL_11BE;
										}
									}
									else
									{
										using (IEnumerator enumerator = this.CheckBoxList4.Items.GetEnumerator())
										{
											while (enumerator.MoveNext())
											{
												object obj3 = enumerator.Current;
												ListItem listItem3 = (ListItem)obj3;
												if (listItem3.Selected)
												{
													text11 = text11 + "," + listItem3.Value;
												}
											}
											goto IL_121E;
										}
									}
									using (IEnumerator enumerator = this.CheckBoxList3.Items.GetEnumerator())
									{
										while (enumerator.MoveNext())
										{
											object obj4 = enumerator.Current;
											ListItem listItem4 = (ListItem)obj4;
											if (listItem4.Selected)
											{
												text11 = text11 + "," + listItem4.Value;
											}
										}
										goto IL_121E;
									}
									IL_115E:
									using (IEnumerator enumerator = this.CheckBoxList2.Items.GetEnumerator())
									{
										while (enumerator.MoveNext())
										{
											object obj5 = enumerator.Current;
											ListItem listItem5 = (ListItem)obj5;
											if (listItem5.Selected)
											{
												text11 = text11 + "," + listItem5.Value;
											}
										}
										goto IL_121E;
									}
									IL_11BE:
									foreach (object obj6 in this.CheckBoxList1.Items)
									{
										ListItem listItem6 = (ListItem)obj6;
										if (listItem6.Selected)
										{
											text11 = text11 + "," + listItem6.Value;
										}
									}
								}
								IL_121E:
								if (text11.Length > 0)
								{
									text11 = text11.Substring(1);
								}
								this.EditorLog(this.modelUserInfo.TeachingSubject, text11, "teachingSubject");
								this.modelUserInfo.TeachingSubject = text11;
								this.modelUserInfo.LastEditDate = DateTime.Now;
								this.EditorLog(this.modelUserInfo.FirstDegreeID, this.ddlFirstDegreedID.SelectedValue, "FirstDegreeID");
								this.modelUserInfo.FirstDegreeID = new int?(int.Parse(this.ddlFirstDegreedID.SelectedValue));
								this.EditorLog(this.modelUserInfo.ZGZType, this.hidZGZType.Value, "ZGZType");
								this.modelUserInfo.ZGZType = this.hidZGZType.Value;
								this.EditorLog(this.modelUserInfo.Email, this.txtEmail.Text.Trim(), "Email");
								this.modelUserInfo.Email = this.txtEmail.Text.Trim();
								DateTime now = DateTime.Now;
								this.modelUserInfo.LastEditBy = new Guid(base.UserId);
								this.modelUserInfo.LastEditDate = now;
								this.modelUserInfo.UserQQ = this.txtUserQQ.Text.Trim();
								if (GetRecordByPageOrder.GetCount("UserInfos_Teacher", "userid='" + this.hdUserId.Value + "'", null) == 0)
								{
									this.blluserinfos_teacher.Add(this.usrinfos_teacher);
								}
								else
								{
									this.blluserinfos_teacher.Update(this.usrinfos_teacher);
								}
								this.bllUserInfo.Update(this.modelUserInfo);
								YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
								YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(this.modelUserInfo.UserID);
								if (model != null)
								{
									model.CName = this.modelUserInfo.TName;
									model.IDCardNo = this.modelUserInfo.NewCardId;
									model.Email = this.modelUserInfo.Email;
									model.MobilePhone = DESEncrypt.Encrypt(this.txtMobilePhone.Text.Trim());
									model.TeacherNo = this.modelUserInfo.UserNo;
									model.Photo = this.modelUserInfo.UserPhoto;
									aspnet_Membership.Update(model);
								}
								YunEdu.Model.UserInfos_Summarys userInfos_Summarys = new YunEdu.Model.UserInfos_Summarys();
								YunEdu.BLL.UserInfos_Summarys userInfos_Summarys2 = new YunEdu.BLL.UserInfos_Summarys();
								if (GetRecordByPageOrder.GetCount("UserInfos_Summarys", "userid='" + this.hdUserId.Value + "'", null) == 0)
								{
									userInfos_Summarys.UserSummary = this.txtUserSummary.Text;
									userInfos_Summarys.UserId = new Guid(this.hdUserId.Value);
									userInfos_Summarys.CreateDate = new DateTime?(DateTime.Now);
									userInfos_Summarys2.Add(userInfos_Summarys);
								}
								else
								{
									userInfos_Summarys.UserSummary = this.txtUserSummary.Text;
									userInfos_Summarys.UserId = new Guid(this.hdUserId.Value);
									userInfos_Summarys.CreateDate = new DateTime?(DateTime.Now);
									userInfos_Summarys2.Update(userInfos_Summarys);
								}
								if (this.modifyField != "")
								{
									this.logs.ModifyFields = this.modifyField;
									this.logs.BeforeValue = this.Beforevalue;
									this.logs.ModifiedValue = this.Lastvalue;
									this.logs.Module = "修改个人信息";
									this.logs.TbName = "UserInfos";
									this.logs.UserIP = base.Request.UserHostAddress;
									this.logs.time = now;
									this.logs.PrimaryKeyValue = this._userid.ToString();
									this.logs.OtherKeyValue = "";
									this.logs.UserID = new Guid(base.UserId);
									this.blllogs.Add(this.logs);
								}
								base.Response.Write("保存成功！");
								this.imgPhotoPath.ImageUrl = this.modelUserInfo.UserPhoto;
								if (base.Request.Form["type"].ToString() == "send")
								{
									bool flag = false;
									this.EditorLog(this.modelUserInfo.IsEnabledEdit, flag, "IsEnabledEdit");
									this.modelUserInfo.IsEnabledEdit = new bool?(false);
									this.modelUserInfo.LastEditBy = new Guid(base.UserId);
									this.modelUserInfo.LastEditDate = now;
									this.blluserinfos_teacher.Update(this.usrinfos_teacher);
									this.bllUserInfo.Update(this.modelUserInfo);
									if (this.modifyField != "")
									{
										this.logs.ModifyFields = this.modifyField;
										this.logs.BeforeValue = this.Beforevalue;
										this.logs.ModifiedValue = this.Lastvalue;
										this.logs.Module = "提交个人信息";
										this.logs.TbName = "UserInfos";
										this.logs.UserIP = base.Request.UserHostAddress;
										this.logs.time = now;
										this.logs.PrimaryKeyValue = this._userid.ToString();
										this.logs.OtherKeyValue = "";
										this.logs.UserID = new Guid(base.UserId);
										this.blllogs.Add(this.logs);
									}
									base.Response.Clear();
									base.Response.Write("保存并提交成功！");
								}
							}
						}
					}
					else if (this.modelUserInfo.IsPassCounty && base.Request.Form["tp"] == "bg")
					{
						YunEdu.BLL.UserInfos_History userInfos_History = new YunEdu.BLL.UserInfos_History();
						YunEdu.Model.UserInfos_History userInfos_History2 = new YunEdu.Model.UserInfos_History();
						YunEdu.BLL.UserInfos_Teacher_History userInfos_Teacher_History = new YunEdu.BLL.UserInfos_Teacher_History();
						YunEdu.Model.UserInfos_Teacher_History userInfos_Teacher_History2 = new YunEdu.Model.UserInfos_Teacher_History();
						IList<YunEdu.Model.UserInfos_History> modelList2 = userInfos_History.GetModelList("UserId='" + this.modelUserInfo.UserID + "'");
						if (modelList2.Count != 0)
						{
							userInfos_History2 = modelList2[0];
							if (userInfos_History2.UpdateOver.Value)
							{
								userInfos_History2.IsPassCity = new bool?(false);
								userInfos_History2.IsPassCounty = new bool?(false);
								userInfos_History2.IsPassProvince = new bool?(false);
							}
							else
							{
								if (userInfos_History2.IsPassCounty.Value && !userInfos_History2.IsEnabledEdit.Value)
								{
									base.Response.Write("已通过县区审核,无法再修改教师信息，需等待审核流程完成，方可修改！");
									return;
								}
								if (!userInfos_History2.IsEnabledEdit.Value)
								{
									base.Response.Write("修改信息已经提交！请等待审核流程完成！");
								}
							}
						}
						else
						{
							userInfos_History2.UserID = this.modelUserInfo.UserID;
							userInfos_History2.UserNo = this.modelUserInfo.UserNo;
							userInfos_History2.ColumnPath = this.modelUserInfo.ColumnPath;
							userInfos_History2.IsPassCity = new bool?(false);
							userInfos_History2.IsPassCounty = new bool?(false);
							userInfos_History2.IsPassProvince = new bool?(false);
						}
						if (base.Request.Form["txttname"] != null)
						{
							this.EditorLog(userInfos_History2.TName, base.Request.Form["txttname"].ToString().Trim(), "TName");
							userInfos_History2.TName = this.txttname.Text.Trim();
						}
						this.EditorLog(userInfos_History2.CengYongMing, base.Request.Form["txtcname"].ToString().Trim(), "CengYongMing");
						userInfos_History2.CengYongMing = this.txtcname.Text.Trim();
						this.EditorLog(userInfos_History2.NameQuanPin, this.txtquanping.Text.Trim(), "NameQuanPin");
						userInfos_History2.NameQuanPin = this.txtquanping.Text.Trim();
						this.EditorLog(userInfos_History2.Sex, this.dllsex.Text.Trim(), "Sex");
						userInfos_History2.Sex = this.dllsex.Text.Trim();
						this.EditorLog(userInfos_History2.Birthday, this.txtbirth.Text.Trim(), "Birthday");
						userInfos_History2.Birthday = this.txtbirth.Text.Trim();
						this.EditorLog(userInfos_History2.NativeID, this.txtnativeid.Text.Trim(), "NativeID");
						userInfos_History2.NativeID = this.txtnativeid.Text.Trim();
						this.EditorLog(userInfos_History2.PoliticalID, this.dllpoliticalid.SelectedValue, "PoliticalID");
						userInfos_History2.PoliticalID = new int?(int.Parse(this.dllpoliticalid.SelectedValue));
						this.EditorLog(userInfos_History2.NationalID, this.dllnationalid.SelectedValue, "NationalID");
						userInfos_History2.NationalID = new int?(int.Parse(this.dllnationalid.SelectedValue));
						this.EditorLog(userInfos_History2.UserStatus, this.ddlUserStatus.SelectedValue, "UserStatus");
						userInfos_History2.UserStatus = new int?(int.Parse(this.ddlUserStatus.SelectedValue));
						if (this.ddlUserStatus.SelectedValue == "0")
						{
							this.EditorLog(userInfos_History2.StatusTime, "null", "UserStatus");
							userInfos_History2.StatusTime = null;
						}
						else
						{
							this.EditorLog(userInfos_History2.StatusTime, DateTime.Parse(base.Request.Form["txtStatusTime"]), "UserStatus");
							userInfos_History2.StatusTime = new DateTime?(DateTime.Parse(base.Request.Form["txtStatusTime"]));
						}
						this.EditorLog(userInfos_History2.IdCard, this.txtidcard.Text.Trim(), "IdCard");
						userInfos_History2.IdCard = DESEncrypt.Encrypt(this.txtidcard.Text.Trim().ToUpper());
						string text12 = this.txtWorkingTime.Text.Trim();
						if (text12 == "")
						{
							text12 = "1753-01-01";
						}
						this.EditorLog(Convert.ToDateTime(userInfos_History2.WorkingTime).ToString("yyyy-MM-dd"), DateTime.Parse(text12).ToString("yyyy-MM-dd"), "WorkingTime");
						userInfos_History2.WorkingTime = new DateTime?(DateTime.Parse(text12));
						this.EditorLog(userInfos_History2.Telephone, this.txtTelephone.Text.Trim(), "Telephone");
						userInfos_History2.Telephone = DESEncrypt.Encrypt(this.txtTelephone.Text.Trim());
						this.EditorLog(userInfos_History2.MobilePhone, this.txtMobilePhone.Text.Trim(), "MobilePhone");
						userInfos_History2.MobilePhone = DESEncrypt.Encrypt(this.txtMobilePhone.Text.Trim());
						string text13 = this.txtGraduateTime.Text.Trim();
						if (text13 == "")
						{
							text13 = "1753-01-01 00:00:00";
						}
						this.EditorLog(text13, DateTime.Parse(text13).ToString("yyyy-MM-dd"), "GraduateTime");
						userInfos_History2.GraduateTime = new DateTime?(DateTime.Parse(text13));
						this.EditorLog(userInfos_History2.GraduateSchool, this.txtGraduateSchool.Text.Trim(), "GraduateSchool");
						userInfos_History2.GraduateSchool = this.txtGraduateSchool.Text.Trim();
						this.EditorLog(userInfos_History2.MajorName, this.txtMajorName.Text.Trim(), "MajorName");
						userInfos_History2.MajorName = this.txtMajorName.Text.Trim();
						this.EditorLog(userInfos_History2.QualificationID, this.dllQualificationID.SelectedValue, "QualificationID");
						userInfos_History2.QualificationID = new int?(int.Parse(this.dllQualificationID.SelectedValue));
						this.EditorLog(userInfos_History2.DegreeID, this.dllDegreeID.SelectedValue, "DegreeID");
						userInfos_History2.DegreeID = new int?(int.Parse(this.dllDegreeID.SelectedValue));
						this.EditorLog(userInfos_History2.StudyQualificationID, this.dllStudyQualificationID.SelectedValue, "StudyQualificationID");
						userInfos_History2.StudyQualificationID = new int?(int.Parse(this.dllStudyQualificationID.SelectedValue));
						this.EditorLog(userInfos_History2.StudyDegreeID, this.dllStudyDegreeID.SelectedValue, "StudyDegreeID");
						userInfos_History2.StudyDegreeID = new int?(int.Parse(this.dllStudyDegreeID.SelectedValue));
						this.EditorLog(userInfos_History2.UserTypeID, this.dllUserTypeID.SelectedValue.Substring(0, 1), "UserTypeID");
						userInfos_History2.UserTypeID = new int?(int.Parse(this.dllUserTypeID.SelectedValue.Substring(0, 1)));
						this.EditorLog(userInfos_History2.UserTypeName, this.dllUserTypeID.SelectedItem.Value.Substring(1), "UserTypeName");
						userInfos_History2.UserTypeName = this.dllUserTypeID.SelectedItem.Value.Substring(1);
						this.EditorLog(userInfos_History2.LastGraduateSchool, this.txtLastGraduateSchool.Text, "LastGraduateSchool");
						userInfos_History2.LastGraduateSchool = this.txtLastGraduateSchool.Text;
						this.EditorLog(userInfos_History2.LastMajorName, this.txtLastMajorName.Text, "LastMajorName");
						userInfos_History2.LastMajorName = this.txtLastMajorName.Text;
						string s2 = this.txtLastGraduateTime.Text.Trim();
						if (this.txtLastGraduateTime.Text.Trim() == "")
						{
							s2 = "1753-01-01 00:00:00";
						}
						userInfos_History2.LastGraduateTime = new DateTime?(DateTime.Parse(s2));
						IList<YunEdu.Model.UserInfos_Teacher_History> modelList3 = userInfos_Teacher_History.GetModelList("HistoryUserID='" + userInfos_History2.UserID + "'");
						if (modelList3.Count != 0)
						{
							userInfos_Teacher_History2 = modelList3[0];
						}
						else
						{
							userInfos_Teacher_History2.HistoryUserID = userInfos_History2.UserID;
						}
						this.EditorLog(userInfos_Teacher_History2.IsGetZGZ, this.rblIsGetZGZ.SelectedValue, "IsGetZGZ");
						userInfos_Teacher_History2.IsGetZGZ = (this.rblIsGetZGZ.SelectedValue == "True");
						string text14 = this.hidZGZTime.Value;
						if (this.hidZGZTime.Value == "")
						{
							text14 = "1753-01-01";
						}
						this.EditorLog(userInfos_Teacher_History2.GetZGZTime, text14, "GetZGZTime");
						userInfos_Teacher_History2.GetZGZTime = text14;
						this.EditorLog(userInfos_Teacher_History2.ZGZNo, this.hidZGZNo.Value, "ZGZNo");
						userInfos_Teacher_History2.ZGZNo = this.hidZGZNo.Value;
						this.EditorLog(userInfos_Teacher_History2.IsHeadteacher, this.rblIsHeadteacher.SelectedValue, "IsHeadteacher");
						userInfos_Teacher_History2.IsHeadteacher = (this.rblIsHeadteacher.SelectedValue == "True");
						this.EditorLog(userInfos_Teacher_History2.IsSuperTeacher, this.rblIsSuperTeacher.SelectedValue, "IsSuperTeacher");
						userInfos_Teacher_History2.IsSuperTeacher = (this.rblIsSuperTeacher.SelectedValue == "True");
						this.EditorLog(userInfos_Teacher_History2.CurrentTeachingPeriod, this.dllCurrentTeachingPeriod.SelectedValue, "CurrentTeachingPeriod");
						userInfos_Teacher_History2.CurrentTeachingPeriod = this.dllCurrentTeachingPeriod.SelectedValue;
						string text15 = "";
						foreach (object obj7 in this.ckbSubjectHeader.Items)
						{
							ListItem listItem7 = (ListItem)obj7;
							if (listItem7.Selected)
							{
								text15 = text15 + listItem7.Value + ",";
							}
						}
						this.EditorLog(userInfos_History2.SubjectHeader, this.ckbSubjectHeader, "SubjectHeader");
						userInfos_History2.SubjectHeader = text15;
						string text16 = this.txtPhotoPath.Value;
						if (!this.txtPhotoPath.Value.Equals(this.modelUserInfo.UserPhoto) && !string.IsNullOrEmpty(text16))
						{
							string text17 = text16.Substring(text16.LastIndexOf("."));
							if (JC_OrgInfo_edit.UploadMoveFile(base.Server.MapPath("/"), text16, "/avatl/" + this.modelUserInfo.ColumnPath.Replace('|', '/') + "/", this.modelUserInfo.UserNo + text17))
							{
								text16 = string.Concat(new string[]
								{
									"/avatl/",
									this.modelUserInfo.ColumnPath.Replace('|', '/'),
									"/",
									this.modelUserInfo.UserNo,
									text17
								});
							}
						}
						this.EditorLog(userInfos_History2.UserPhoto, this.txtPhotoPath.Value, "UserPhoto");
						userInfos_History2.UserPhoto = text16;
						string text18 = "";
						foreach (object obj8 in this.ckbEliteTeacher.Items)
						{
							ListItem listItem8 = (ListItem)obj8;
							if (listItem8.Selected)
							{
								text18 = text18 + listItem8.Value + ",";
							}
						}
						this.EditorLog(userInfos_History2.EliteTeacher, text18, "EliteTeacher");
						userInfos_History2.EliteTeacher = text18;
						this.EditorLog(userInfos_History2.GPNCTeacher, this.rblGPNCTeacher.SelectedValue, "GPNCTeacher");
						userInfos_History2.GPNCTeacher = new bool?(bool.Parse(this.rblGPNCTeacher.SelectedValue));
						this.EditorLog(userInfos_History2.MBZZTeacher, this.rblMBZZTeacher.SelectedValue, "JobTitleID");
						userInfos_History2.MBZZTeacher = new bool?(bool.Parse(this.rblMBZZTeacher.SelectedValue));
						this.EditorLog(userInfos_History2.TGTeacher, this.rblTGTeacher.SelectedValue, "TGTeacher");
						userInfos_History2.TGTeacher = new bool?(bool.Parse(this.rblTGTeacher.SelectedValue));
						this.EditorLog(userInfos_Teacher_History2.JobTitleID, this.dllJobTitleID.SelectedValue, "JobTitleID");
						userInfos_Teacher_History2.JobTitleID = int.Parse(this.dllJobTitleID.SelectedValue);
						this.EditorLog(userInfos_Teacher_History2.PinJobTtileId, this.dllPinJobTtileId.SelectedValue, "PinJobTtileId");
						userInfos_Teacher_History2.PinJobTtileId = new int?(int.Parse(this.dllPinJobTtileId.SelectedValue));
						string text19 = this.PinJobTitleTime.Text.Trim();
						if (text19 == "")
						{
							text19 = "1753-01-01 00:00:00";
						}
						this.EditorLog(Convert.ToDateTime(userInfos_Teacher_History2.PinJobTitleTime).ToString("yyyy-MM-dd"), text19, "PinJobTitleTime");
						userInfos_Teacher_History2.PinJobTitleTime = new DateTime?(DateTime.Parse(text19));
						string text20 = this.txtJobTitleTime.Text.Trim();
						if (text20 == "")
						{
							text20 = "1753-01-01 00:00:00";
						}
						this.EditorLog(Convert.ToDateTime(userInfos_Teacher_History2.JobTitleTime).ToString("yyyy-MM-dd"), text20, "JobTitleTime");
						userInfos_Teacher_History2.JobTitleTime = new DateTime?(DateTime.Parse(text20));
						string text21 = this.txtJobEmployTime.Text.Trim();
						if (text21 == "")
						{
							text21 = "1753-01-01 00:00:00";
						}
						this.EditorLog(Convert.ToDateTime(userInfos_Teacher_History2.JobEmployTime).ToString("yyyy-MM-dd"), text21, "JobEmployTime");
						userInfos_Teacher_History2.JobEmployTime = DateTime.Parse(text21);
						string text22 = "";
						string currentTeachingPeriod;
						if ((currentTeachingPeriod = userInfos_Teacher_History2.CurrentTeachingPeriod) != null)
						{
							if (!(currentTeachingPeriod == "高中"))
							{
								if (!(currentTeachingPeriod == "初中"))
								{
									if (currentTeachingPeriod == "小学")
									{
										goto IL_27C3;
									}
									if (!(currentTeachingPeriod == "幼儿园"))
									{
										goto IL_2883;
									}
									goto IL_2823;
								}
							}
							else
							{
								using (IEnumerator enumerator = this.CheckBoxList4.Items.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										object obj9 = enumerator.Current;
										ListItem listItem9 = (ListItem)obj9;
										if (listItem9.Selected)
										{
											text22 = text22 + "," + listItem9.Value;
										}
									}
									goto IL_2883;
								}
							}
							using (IEnumerator enumerator = this.CheckBoxList3.Items.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									object obj10 = enumerator.Current;
									ListItem listItem10 = (ListItem)obj10;
									if (listItem10.Selected)
									{
										text22 = text22 + "," + listItem10.Value;
									}
								}
								goto IL_2883;
							}
							IL_27C3:
							using (IEnumerator enumerator = this.CheckBoxList2.Items.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									object obj11 = enumerator.Current;
									ListItem listItem11 = (ListItem)obj11;
									if (listItem11.Selected)
									{
										text22 = text22 + "," + listItem11.Value;
									}
								}
								goto IL_2883;
							}
							IL_2823:
							foreach (object obj12 in this.CheckBoxList1.Items)
							{
								ListItem listItem12 = (ListItem)obj12;
								if (listItem12.Selected)
								{
									text22 = text22 + "," + listItem12.Value;
								}
							}
						}
						IL_2883:
						if (text22.Length > 0)
						{
							text22 = text22.Substring(1);
						}
						this.EditorLog(userInfos_History2.TeachingSubject, text22, "teachingSubject");
						userInfos_History2.TeachingSubject = text22;
						userInfos_Teacher_History2.MainTeachingSubject = "";
						userInfos_Teacher_History2.ComputerRank = "";
						userInfos_History2.LastEditDate = new DateTime?(DateTime.Now);
						this.EditorLog(userInfos_History2.FirstDegreeID, this.ddlFirstDegreedID.SelectedValue, "FirstDegreeID");
						userInfos_History2.FirstDegreeID = new int?(int.Parse(this.ddlFirstDegreedID.SelectedValue));
						this.EditorLog(userInfos_History2.ZGZType, this.hidZGZType.Value, "ZGZType");
						userInfos_History2.ZGZType = this.hidZGZType.Value;
						this.EditorLog(userInfos_History2.Email, this.txtEmail.Text.Trim(), "Email");
						userInfos_History2.Email = this.txtEmail.Text.Trim();
						if (base.Request.Form["type"].ToString() == "send")
						{
							bool flag2 = false;
							this.EditorLog(userInfos_History2.IsEnabledEdit, flag2, "IsEnabledEdit");
							userInfos_History2.IsEnabledEdit = new bool?(false);
						}
						DateTime now2 = DateTime.Now;
						userInfos_History2.LastEditBy = new Guid(base.UserId);
						userInfos_History2.LastEditDate = new DateTime?(now2);
						userInfos_History2.UpdateType = "信息变更";
						userInfos_History2.UpdateTime = new DateTime?(now2);
						userInfos_History2.UpdateOver = new bool?(false);
						if (userInfos_History2.HistoryID.ToString() == "00000000-0000-0000-0000-000000000000")
						{
							userInfos_History2.HistoryID = Guid.NewGuid();
							userInfos_Teacher_History2.HistoryUserID = userInfos_History2.UserID;
							userInfos_Teacher_History.Add(userInfos_Teacher_History2);
							userInfos_History.Add(userInfos_History2);
						}
						else
						{
							userInfos_Teacher_History.Update(userInfos_Teacher_History2);
							userInfos_History.Update(userInfos_History2);
						}
						YunEdu.Model.UserInfos_Summarys userInfos_Summarys3 = new YunEdu.Model.UserInfos_Summarys();
						YunEdu.BLL.UserInfos_Summarys userInfos_Summarys4 = new YunEdu.BLL.UserInfos_Summarys();
						if (GetRecordByPageOrder.GetCount("UserInfos_Summarys", "userid='" + this.hdUserId.Value + "'", null) == 0)
						{
							userInfos_Summarys3.UserSummary = this.txtUserSummary.Text;
							userInfos_Summarys3.UserId = new Guid(this.hdUserId.Value);
							userInfos_Summarys3.CreateDate = new DateTime?(DateTime.Now);
							userInfos_Summarys4.Add(userInfos_Summarys3);
						}
						else
						{
							userInfos_Summarys3.UserSummary = this.txtUserSummary.Text;
							userInfos_Summarys3.UserId = new Guid(this.hdUserId.Value);
							userInfos_Summarys3.CreateDate = new DateTime?(DateTime.Now);
							userInfos_Summarys4.Update(userInfos_Summarys3);
						}
						if (this.modifyField != "")
						{
							this.logs.ModifyFields = this.modifyField;
							this.logs.BeforeValue = this.Beforevalue;
							this.logs.ModifiedValue = this.Lastvalue;
							this.logs.Module = "信息变更";
							this.logs.TbName = "modelhistory";
							this.logs.UserIP = base.Request.UserHostAddress;
							this.logs.time = now2;
							this.logs.PrimaryKeyValue = this._userid.ToString();
							this.logs.OtherKeyValue = "";
							this.logs.UserID = new Guid(base.UserId);
							this.blllogs.Add(this.logs);
						}
						base.Response.Write("保存成功！");
						this.imgPhotoPath.ImageUrl = userInfos_History2.UserPhoto;
					}
					else
					{
						base.Response.Write("保存失败");
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				base.Response.End();
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00026A0C File Offset: 0x00024C0C
		private void GetDictionary()
		{
			this.dllpoliticalid.DataSource = this.bllDictionary.GetList("DictTypeId=2");
			this.dllpoliticalid.DataBind();
			this.dllpoliticalid.Items.Insert(0, new ListItem("未选择", "0"));
			this.dllnationalid.DataSource = this.bllDictionary.GetList("DictTypeId=1");
			this.dllnationalid.DataBind();
			this.dllnationalid.Items.Insert(0, new ListItem("未选择", "0"));
			this.dllQualificationID.DataSource = this.bllDictionary.GetList("DictTypeId=4");
			this.dllQualificationID.DataBind();
			this.dllQualificationID.Items.Insert(0, new ListItem("", "-1"));
			this.ddlFirstDegreedID.DataSource = this.bllDictionary.GetList("DictTypeId=4");
			this.ddlFirstDegreedID.DataBind();
			this.ddlFirstDegreedID.Items.Insert(0, new ListItem("", "-1"));
			this.dllDegreeID.DataSource = this.bllDictionary.GetList("DictTypeId=7");
			this.dllDegreeID.DataBind();
			this.dllDegreeID.Items.Insert(0, new ListItem("", "0"));
			this.dllStudyQualificationID.DataSource = this.bllDictionary.GetList("DictTypeId=10");
			this.dllStudyQualificationID.DataBind();
			this.dllStudyQualificationID.Items.Insert(0, new ListItem("", "-1"));
			this.dllStudyDegreeID.DataSource = this.bllDictionary.GetList("DictTypeId=11");
			this.dllStudyDegreeID.DataBind();
			this.dllStudyDegreeID.Items.Insert(0, new ListItem("", "-1"));
			this.dllJobTitleID.DataSource = this.bllDictionary.GetList("DictTypeId=9");
			this.dllJobTitleID.DataBind();
			this.dllJobTitleID.Items.Insert(0, new ListItem("", "-1"));
			this.dllPinJobTtileId.DataSource = this.bllDictionary.GetList("DictTypeId=9");
			this.dllPinJobTtileId.DataBind();
			this.dllPinJobTtileId.Items.Insert(0, new ListItem("", "-1"));
			this.ckbSubjectHeader.DataSource = this.bllDictionary.GetList("DictTypeId=12");
			this.ckbSubjectHeader.DataBind();
			this.ckbSubjectHeader.SelectedValue = "1";
			this.ckbEliteTeacher.DataSource = this.bllDictionary.GetList("DictTypeId=13");
			this.ckbEliteTeacher.DataBind();
			this.ckbSubjectHeader.SelectedValue = "1";
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00026CFC File Offset: 0x00024EFC
		protected void Button2_Click(object sender, EventArgs e)
		{
			DateTime now = DateTime.Now;
			this.researchresults.ResearchID = Guid.NewGuid();
			this.researchresults.LastEditDate = now;
			this.researchresults.NewspapersORpress = "";
			this.researchresults.UserID = this._userid;
			this.researchresults.IsDelete = false;
			this.bllresearchResults.Add(this.researchresults);
			this.logs.UserIP = base.Request.UserHostAddress;
			this.logs.time = now;
			this.logs.TbName = "User_ResearchResults";
			this.logs.Module = "添加 User_ResearchResults";
			this.logs.ModifyFields = "整表";
			this.logs.ModifiedValue = "";
			this.logs.OtherKeyValue = "";
			this.logs.PrimaryKeyValue = "";
			this.logs.BeforeValue = "";
			this.logs.UserID = this._loginuserid;
			this.blllogs.Add(this.logs);
			MessageBox.Show(this.Page, "添加主要研究成果成功！");
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00026E2E File Offset: 0x0002502E
		protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
		{
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00026E30 File Offset: 0x00025030
		protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
		{
			DateTime now = DateTime.Now;
			this.researchresults.IsDelete = true;
			this.researchresults.LastEditBy = this._loginuserid;
			this.researchresults.LastEditDate = now;
			this.bllresearchResults.Update(this.researchresults);
			this.logs.UserIP = base.Request.UserHostAddress;
			this.logs.time = now;
			this.logs.TbName = "User_ResearchResults";
			this.logs.Module = "删除研究成果";
			this.logs.ModifyFields = "IsDelete";
			this.logs.ModifiedValue = "True";
			this.logs.OtherKeyValue = "";
			this.logs.PrimaryKeyValue = this.researchresults.ResearchID.ToString();
			this.logs.BeforeValue = "False";
			this.logs.UserID = this._loginuserid;
			this.blllogs.Add(this.logs);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00026F48 File Offset: 0x00025148
		protected void EditorLog(object beforevalue, object lastvalue, string fieldname)
		{
			if (beforevalue != null && lastvalue != null && beforevalue.ToString() != lastvalue.ToString())
			{
				this.modifyField = this.modifyField + fieldname + ";";
				this.Beforevalue = this.Beforevalue + beforevalue + ";";
				this.Lastvalue = this.Lastvalue + lastvalue + ";";
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00026FB4 File Offset: 0x000251B4
		protected void Button3_Click(object sender, EventArgs e)
		{
			DateTime now = DateTime.Now;
			this.honors.HonorID = Guid.NewGuid();
			this.honors.LastEditBy = this._loginuserid;
			this.honors.LastEditDate = now;
			this.honors.IsDelete = false;
			this.honors.UserID = this._userid;
			this.blluser_honors.Add(this.honors);
			this.logs.UserIP = base.Request.UserHostAddress;
			this.logs.time = now;
			this.logs.TbName = "User_Honors";
			this.logs.Module = "添加 User_Honors";
			this.logs.ModifyFields = "整表";
			this.logs.ModifiedValue = "";
			this.logs.OtherKeyValue = "";
			this.logs.PrimaryKeyValue = "";
			this.logs.BeforeValue = "";
			this.logs.UserID = this._loginuserid;
			this.blllogs.Add(this.logs);
			MessageBox.Show(this.Page, "荣誉添加成功！");
		}

		// Token: 0x0600020E RID: 526 RVA: 0x000270E8 File Offset: 0x000252E8
		protected void GridView2_RowDeleting(object sender, GridViewDeleteEventArgs e)
		{
			DateTime now = DateTime.Now;
			this.honors.IsDelete = true;
			this.honors.LastEditBy = this._loginuserid;
			this.honors.LastEditDate = now;
			this.blluser_honors.Update(this.honors);
			this.logs.UserIP = base.Request.UserHostAddress;
			this.logs.time = now;
			this.logs.TbName = "User_Honors";
			this.logs.Module = "删除荣誉";
			this.logs.ModifyFields = "IsDelete";
			this.logs.ModifiedValue = "True";
			this.logs.OtherKeyValue = "";
			this.logs.PrimaryKeyValue = this.honors.HonorID.ToString();
			this.logs.BeforeValue = "False";
			this.logs.UserID = this._loginuserid;
			this.blllogs.Add(this.logs);
			MessageBox.Show(this.Page, "荣誉删除成功！");
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0002720F File Offset: 0x0002540F
		protected void GridView2_RowEditing(object sender, GridViewEditEventArgs e)
		{
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00027214 File Offset: 0x00025414
		private void StringtoPinYing()
		{
			if (base.Request.Form["tn"] != "")
			{
				base.Response.Write(StringToPinyin.Convert(base.Request.Form["tn"]).ToLower());
			}
			base.Response.End();
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00027278 File Offset: 0x00025478
		public static bool UploadMoveFile(string RootPath, string SourcePath, string DesFilePath, string FileName)
		{
			bool result;
			try
			{
				if (File.Exists(RootPath + DesFilePath + FileName))
				{
					File.Delete(RootPath + DesFilePath + FileName);
				}
				if (File.Exists(RootPath + SourcePath))
				{
					if (!Directory.Exists(RootPath + DesFilePath))
					{
						Directory.CreateDirectory(RootPath + DesFilePath);
					}
					File.Move(RootPath + SourcePath, RootPath + DesFilePath + FileName);
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000212 RID: 530 RVA: 0x000272FC File Offset: 0x000254FC
		private void SyncUpdateDeptToOtherSystem(YunEdu.Model.aspnet_Membership model)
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

		// Token: 0x04000391 RID: 913
		public YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x04000392 RID: 914
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000393 RID: 915
		private YunEdu.BLL.Site_Logs blllogs = new YunEdu.BLL.Site_Logs();

		// Token: 0x04000394 RID: 916
		private YunEdu.BLL.UserInfos_Teacher blluserinfos_teacher = new YunEdu.BLL.UserInfos_Teacher();

		// Token: 0x04000395 RID: 917
		private YunEdu.BLL.User_Honors blluser_honors = new YunEdu.BLL.User_Honors();

		// Token: 0x04000396 RID: 918
		private YunEdu.BLL.User_ResearchResults bllresearchResults = new YunEdu.BLL.User_ResearchResults();

		// Token: 0x04000397 RID: 919
		private YunEdu.BLL.User_Cultivates bllcultivates = new YunEdu.BLL.User_Cultivates();

		// Token: 0x04000398 RID: 920
		private YunEdu.Model.UserInfos_Teacher usrinfos_teacher = new YunEdu.Model.UserInfos_Teacher();

		// Token: 0x04000399 RID: 921
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400039A RID: 922
		private YunEdu.Model.User_ResearchResults researchresults = new YunEdu.Model.User_ResearchResults();

		// Token: 0x0400039B RID: 923
		private YunEdu.Model.User_Honors honors = new YunEdu.Model.User_Honors();

		// Token: 0x0400039C RID: 924
		private YunEdu.Model.Site_Logs logs = new YunEdu.Model.Site_Logs();

		// Token: 0x0400039D RID: 925
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400039E RID: 926
		private YunEdu.BLL.OAuth_Config bll_oauth_config = new YunEdu.BLL.OAuth_Config();

		// Token: 0x0400039F RID: 927
		private YunEdu.Model.OAuth_Config model_oauth_config;

		// Token: 0x040003A0 RID: 928
		private string siteApiUrl = string.Empty;

		// Token: 0x040003A1 RID: 929
		private string jcjs_access_token = string.Empty;

		// Token: 0x040003A2 RID: 930
		private int siteId;

		// Token: 0x040003A3 RID: 931
		public Guid _userid = Guid.Empty;

		// Token: 0x040003A4 RID: 932
		public Guid _loginuserid = default(Guid);

		// Token: 0x040003A5 RID: 933
		private string modifyField = "";

		// Token: 0x040003A6 RID: 934
		private string Beforevalue = "";

		// Token: 0x040003A7 RID: 935
		private string Lastvalue = "";

		// Token: 0x040003A8 RID: 936
		public string _type = "";

		// Token: 0x040003A9 RID: 937
		private string _returnUrl = "";

		// Token: 0x040003AA RID: 938
		protected HtmlForm form1;

		// Token: 0x040003AB RID: 939
		protected HyperLink HyperLink1;

		// Token: 0x040003AC RID: 940
		protected Label lblUserNo;

		// Token: 0x040003AD RID: 941
		protected HiddenField hdUserId;

		// Token: 0x040003AE RID: 942
		protected HiddenField hidZGZType;

		// Token: 0x040003AF RID: 943
		protected HiddenField hidZGZTime;

		// Token: 0x040003B0 RID: 944
		protected HiddenField hidZGZNo;

		// Token: 0x040003B1 RID: 945
		protected TextBox txttname;

		// Token: 0x040003B2 RID: 946
		protected RegularExpressionValidator RegularExpressionValidator1;

		// Token: 0x040003B3 RID: 947
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040003B4 RID: 948
		protected TextBox txtcname;

		// Token: 0x040003B5 RID: 949
		protected RegularExpressionValidator RegularExpressionValidator2;

		// Token: 0x040003B6 RID: 950
		protected TextBox txtquanping;

		// Token: 0x040003B7 RID: 951
		protected RegularExpressionValidator RegularExpressionValidator3;

		// Token: 0x040003B8 RID: 952
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x040003B9 RID: 953
		protected Image imgPhotoPath;

		// Token: 0x040003BA RID: 954
		protected HiddenField txtPhotoPath;

		// Token: 0x040003BB RID: 955
		protected DropDownList dllsex;

		// Token: 0x040003BC RID: 956
		protected CompareValidator CompareValidator1;

		// Token: 0x040003BD RID: 957
		protected TextBox txtbirth;

		// Token: 0x040003BE RID: 958
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x040003BF RID: 959
		protected RegularExpressionValidator RegularExpressionValidator11;

		// Token: 0x040003C0 RID: 960
		protected DropDownList dllpoliticalid;

		// Token: 0x040003C1 RID: 961
		protected CompareValidator CompareValidator3;

		// Token: 0x040003C2 RID: 962
		protected TextBox txtnativeid;

		// Token: 0x040003C3 RID: 963
		protected RegularExpressionValidator RegularExpressionValidator8;

		// Token: 0x040003C4 RID: 964
		protected RequiredFieldValidator RequiredFieldValidator7;

		// Token: 0x040003C5 RID: 965
		protected DropDownList dllnationalid;

		// Token: 0x040003C6 RID: 966
		protected CompareValidator CompareValidator4;

		// Token: 0x040003C7 RID: 967
		protected TextBox txtidcard;

		// Token: 0x040003C8 RID: 968
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x040003C9 RID: 969
		protected RegularExpressionValidator RegularExpressionValidator4;

		// Token: 0x040003CA RID: 970
		protected TextBox txtUserQQ;

		// Token: 0x040003CB RID: 971
		protected RegularExpressionValidator RegularExpressionValidator12;

		// Token: 0x040003CC RID: 972
		protected TextBox txtTelephone;

		// Token: 0x040003CD RID: 973
		protected TextBox txtWorkingTime;

		// Token: 0x040003CE RID: 974
		protected TextBox txtJobEmployTime;

		// Token: 0x040003CF RID: 975
		protected TextBox txtMobilePhone;

		// Token: 0x040003D0 RID: 976
		protected RadioButtonList rblIsGetZGZ;

		// Token: 0x040003D1 RID: 977
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040003D2 RID: 978
		protected DropDownList ddlFirstDegreedID;

		// Token: 0x040003D3 RID: 979
		protected CompareValidator CompareValidator5;

		// Token: 0x040003D4 RID: 980
		protected TextBox txtGraduateSchool;

		// Token: 0x040003D5 RID: 981
		protected RegularExpressionValidator RegularExpressionValidator5;

		// Token: 0x040003D6 RID: 982
		protected TextBox txtMajorName;

		// Token: 0x040003D7 RID: 983
		protected RegularExpressionValidator RegularExpressionValidator6;

		// Token: 0x040003D8 RID: 984
		protected TextBox txtGraduateTime;

		// Token: 0x040003D9 RID: 985
		protected DropDownList dllQualificationID;

		// Token: 0x040003DA RID: 986
		protected TextBox txtLastGraduateSchool;

		// Token: 0x040003DB RID: 987
		protected RegularExpressionValidator RegularExpressionValidator7;

		// Token: 0x040003DC RID: 988
		protected TextBox txtLastMajorName;

		// Token: 0x040003DD RID: 989
		protected RegularExpressionValidator RegularExpressionValidator9;

		// Token: 0x040003DE RID: 990
		protected TextBox txtLastGraduateTime;

		// Token: 0x040003DF RID: 991
		protected DropDownList dllStudyQualificationID;

		// Token: 0x040003E0 RID: 992
		protected CompareValidator CompareValidator6;

		// Token: 0x040003E1 RID: 993
		protected TextBox txtEmail;

		// Token: 0x040003E2 RID: 994
		protected RegularExpressionValidator RegularExpressionValidator10;

		// Token: 0x040003E3 RID: 995
		protected DropDownList dllDegreeID;

		// Token: 0x040003E4 RID: 996
		protected CompareValidator CompareValidator10;

		// Token: 0x040003E5 RID: 997
		protected DropDownList dllStudyDegreeID;

		// Token: 0x040003E6 RID: 998
		protected CompareValidator CompareValidator7;

		// Token: 0x040003E7 RID: 999
		protected DropDownList dllPinJobTtileId;

		// Token: 0x040003E8 RID: 1000
		protected CompareValidator CompareValidator2;

		// Token: 0x040003E9 RID: 1001
		protected TextBox PinJobTitleTime;

		// Token: 0x040003EA RID: 1002
		protected DropDownList dllJobTitleID;

		// Token: 0x040003EB RID: 1003
		protected CompareValidator CompareValidator9;

		// Token: 0x040003EC RID: 1004
		protected TextBox txtJobTitleTime;

		// Token: 0x040003ED RID: 1005
		protected DropDownList dllUserTypeID;

		// Token: 0x040003EE RID: 1006
		protected CompareValidator CompareValidator8;

		// Token: 0x040003EF RID: 1007
		protected DropDownList ddlUserStatus;

		// Token: 0x040003F0 RID: 1008
		protected TextBox txtStatusTime;

		// Token: 0x040003F1 RID: 1009
		protected DropDownList dllCurrentTeachingPeriod;

		// Token: 0x040003F2 RID: 1010
		protected CompareValidator CompareValidator11;

		// Token: 0x040003F3 RID: 1011
		protected RadioButtonList rblIsHeadteacher;

		// Token: 0x040003F4 RID: 1012
		protected CheckBoxList CheckBoxList1;

		// Token: 0x040003F5 RID: 1013
		protected CheckBoxList CheckBoxList2;

		// Token: 0x040003F6 RID: 1014
		protected CheckBoxList CheckBoxList3;

		// Token: 0x040003F7 RID: 1015
		protected CheckBoxList CheckBoxList4;

		// Token: 0x040003F8 RID: 1016
		protected CheckBoxList ckbEliteTeacher;

		// Token: 0x040003F9 RID: 1017
		protected CheckBoxList ckbSubjectHeader;

		// Token: 0x040003FA RID: 1018
		protected RadioButtonList rblIsSuperTeacher;

		// Token: 0x040003FB RID: 1019
		protected RadioButtonList rblGPNCTeacher;

		// Token: 0x040003FC RID: 1020
		protected RadioButtonList rblMBZZTeacher;

		// Token: 0x040003FD RID: 1021
		protected RadioButtonList rblTGTeacher;

		// Token: 0x040003FE RID: 1022
		protected TextBox txtUserSummary;

		// Token: 0x040003FF RID: 1023
		protected HtmlTableRow trButtonArea;

		// Token: 0x04000400 RID: 1024
		protected Label lblsave;

		// Token: 0x04000401 RID: 1025
		protected Label lblTiJiao;
	}
}
