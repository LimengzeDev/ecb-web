using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200018E RID: 398
	public class JC_StudentInfos_show : AdminCommonJC
	{
		// Token: 0x06000B71 RID: 2929 RVA: 0x000FB554 File Offset: 0x000F9754
		protected void Page_Load(object sender, EventArgs e)
		{
			this._preUrl = base.Request.QueryString["preUrl"];
			if (!base.IsPostBack)
			{
				string text = string.Empty;
				if (!string.IsNullOrEmpty(base.Request["id"]))
				{
					text = base.Request.QueryString["id"];
				}
				else if (base.RoleLevel.Contains(8.ToString()))
				{
					text = base.StudentId.ToString();
				}
				else if (base.RoleLevel.Contains(7.ToString()))
				{
					this.modelStudent = this.bllStudent.GetModel(new Guid(base.UserId));
					if (this.modelStudent != null)
					{
						text = this.modelStudent.ID.ToString();
					}
					else
					{
						this.lblMessage.Text = "未找到信息，请查看是否已经注册！";
						this.lblMessage.Visible = true;
					}
				}
				if (string.IsNullOrEmpty(text))
				{
					throw new Exception("当前用户没有信息!");
				}
				Guid id = new Guid(text);
				this.ShowInfo(id);
			}
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x000FB684 File Offset: 0x000F9884
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			if (base.RoleLevel.Contains(8.ToString()))
			{
				this.aBack.Visible = false;
			}
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x000FB6BC File Offset: 0x000F98BC
		private string TranslateCode(DataTable dict, string typeId, string code)
		{
			dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictValue='{1}'", typeId, code);
			string result = string.Empty;
			if (dict.DefaultView.Count > 0)
			{
				result = dict.DefaultView.ToTable().Rows[0]["DictText"].ToString();
			}
			return result;
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x000FB71C File Offset: 0x000F991C
		private void ShowInfo(Guid ID)
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataTable dict = site_Dictionary.GetAllList().Tables[0];
			YunEdu.Model.JC_StudentInfos model = this.bllStudent.GetModel(ID);
			if (model == null)
			{
				throw new Exception("没有找到相关信息!");
			}
			if (model.PassDate != null && !string.IsNullOrEmpty(model.PassDate.ToString()))
			{
				if (!base.RoleLevel.Contains(7.ToString()))
				{
					this.btnPass.Text = "取消审核";
				}
				else
				{
					this.btnPass.Visible = false;
				}
			}
			else if (base.RoleLevel.Contains(7.ToString()))
			{
				string url = string.Concat(new object[]
				{
					"/admin/jc_infos/JC_StudentInfos_edit.aspx?purl=",
					DESEncrypt.Encrypt(base.Request.Url.AbsolutePath),
					"&MenuId=",
					base.Request.QueryString["MenuId"],
					"&action=",
					CodeTable.ActionType.Edit,
					"&&id=",
					model.ID,
					"&schoolId=",
					model.ColumnId,
					"&GradeId=",
					model.GradeID,
					"&ClassId=",
					model.ClassID,
					"&IsShow=1"
				});
				base.Response.Redirect(url);
			}
			this.hidStudentId.Value = model.ID.ToString();
			this.lblStudentName.Text = model.StudentName;
			this.lblCardType.Text = this.TranslateCode(dict, "31", model.CardTypeCode);
			this.lblSex.Text = this.TranslateCode(dict, "27", model.Sex);
			this.lblIdCardNo.Text = model.IdCardNo;
			if (model.BirthDay != null)
			{
				this.lblBirthDay.Text = model.BirthDay.Value.ToString("yyyy-MM-dd");
			}
			this.lblGATQW.Text = this.TranslateCode(dict, "49", model.GATQW);
			this.lblAreaCode.Text = this.TranslateCode(dict, "50", model.AreaCode);
			this.lblPoliticsCode.Text = this.TranslateCode(dict, "33", model.PoliticsCode);
			this.lblNative.Text = model.Native;
			this.lblHealthStatusCode.Text = this.TranslateCode(dict, "35", model.HealthStatusCode);
			this.lblNationCode.Text = this.TranslateCode(dict, "29", model.NationCode);
			this.lblBloodTypeCode.Text = this.TranslateCode(dict, "36", model.BloodTypeCode);
			this.lblNationalityCode.Text = this.TranslateCode(dict, "45", model.NationalityCode);
			this.imgPhoto.ImageUrl = model.Photo;
			this.lblNamePY.Text = model.NamePY;
			this.lblRegisteredPlace.Text = model.RegisteredPlace;
			this.lblUsedName.Text = model.UsedName;
			this.lblRegisteredTypeCode.Text = this.TranslateCode(dict, "38", model.RegisteredTypeCode);
			this.lblIdCardIndate.Text = model.IdCardIndate;
			this.lblSpecialty.Text = model.Specialty;
			this.lblStuAssistNo.Text = model.StuAssistNo;
			if (model.ToSchoolYear != null)
			{
				this.lblToSchoolYear.Text = model.ToSchoolYear.Value.ToString("yyyy-MM-dd");
			}
			this.lblStuInSchoolNo.Text = model.StuInSchoolNo;
			this.lblStuInClassNo.Text = model.StuInClassNo;
			this.lblToSchoolCode.Text = this.TranslateCode(dict, "42", model.ToSchoolCode);
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			YunEdu.Model.JC_GradeInfos model2 = jc_GradeInfos.GetModel(model.GradeID);
			string text = string.Empty;
			if (model2 != null)
			{
				text = model2.GradeName;
			}
			this.lblGradeCode.Text = text;
			this.lblAttendSchoolCode.Text = this.TranslateCode(dict, "62", model.AttendSchoolCode);
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			YunEdu.Model.JC_ClassInfos model3 = jc_ClassInfos.GetModel(model.ClassID);
			string text2 = string.Empty;
			if (model3 != null)
			{
				text2 = model3.ClassName;
			}
			this.lblClassCode.Text = text2;
			this.lblStudentSourceCode.Text = this.TranslateCode(dict, "43", model.StudentSourceCode);
			this.lblCurrentAddress.Text = model.CurrentAddress;
			this.lblPostalCode.Text = model.PostalCode;
			this.lblCommunicateAddress.Text = model.CommunicateAddress;
			this.lblEmail.Text = model.Email;
			this.lblHomeAddress.Text = model.HomeAddress;
			this.lblHomePage.Text = model.HomePage;
			this.lblTelPhone.Text = model.TelPhone;
			this.lblIsOnlyChild.Text = (model.IsOnlyChild ? "是" : "否");
			this.lblWithClassCode.Text = this.TranslateCode(dict, "19", model.WithClassCode);
			this.lblIsPreschoolEdu.Text = (model.IsPreschoolEdu ? "是" : "否");
			this.lblDisabilityTypeCode.Text = this.TranslateCode(dict, "21", model.DisabilityTypeCode);
			this.lblIsLeftChildrenCode.Text = this.TranslateCode(dict, "44", model.IsLeftChildrenCode);
			this.lblIsGovBuyDegree.Text = (model.IsGovBuyDegree ? "是" : "否");
			this.lblIsAccompanyingChildren.Text = (model.IsAccompanyingChildren ? "是" : "否");
			this.lblIsApplySupport.Text = (model.IsApplySupport ? "是" : "否");
			this.lblIsOrphan.Text = (model.IsOrphan ? "是" : "否");
			this.lblIsHaveSubsidy.Text = (model.IsHaveSubsidy ? "是" : "否");
			this.lblIsMartyr.Text = (model.IsMartyr ? "是" : "否");
			this.lblSchoolDistance.Text = model.SchoolDistance;
			this.lblIsBySchoolBus.Text = (model.IsBySchoolBus ? "是" : "否");
			this.lblTrafficModesCode.Text = this.TranslateCode(dict, "24", model.TrafficModesCode);
			try
			{
				DataSet list = this.bllFamily.GetList(2, string.Format("StudentId='{0}'", model.ID), "UserId desc");
				if (list != null && list.Tables.Count > 0)
				{
					DataTable dataTable = list.Tables[0];
					dataTable.Columns.Add("index", typeof(int));
					dataTable.Columns.Add("Guardian", typeof(string));
					dataTable.Columns.Add("num", typeof(string));
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						dataTable.Rows[i]["index"] = i;
						dataTable.Rows[i]["num"] = ((i + 1 == 1) ? "一" : "二");
						dataTable.Rows[i]["RelationCode"] = this.TranslateCode(dict, "26", dataTable.Rows[i]["RelationCode"].ToString());
						dataTable.Rows[i]["NationCode"] = this.TranslateCode(dict, "29", dataTable.Rows[i]["NationCode"].ToString());
						dataTable.Rows[i]["CardTypeCode"] = this.TranslateCode(dict, "31", dataTable.Rows[i]["CardTypeCode"].ToString());
						dataTable.Rows[i]["Guardian"] = (((bool)dataTable.Rows[i]["IsGuardian"]) ? "是" : "否");
					}
					this.rptParent.DataSource = dataTable;
					this.rptParent.DataBind();
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x000FC06C File Offset: 0x000FA26C
		protected void btnPass_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.hidStudentId.Value))
			{
				MessageBox.Show(this, "未找到该学生！");
				return;
			}
			YunEdu.Model.JC_StudentInfos model = this.bllStudent.GetModel(new Guid(this.hidStudentId.Value));
			if (model == null)
			{
				MessageBox.Show(this, "未找到该学生！");
				return;
			}
			if (this.btnPass.Text == "审核")
			{
				model.RegisterDate = new DateTime?(DateTime.Now);
				model.PassBy = new Guid(base.UserId);
				model.PassDate = new DateTime?(DateTime.Now);
			}
			else
			{
				model.RegisterDate = null;
				model.PassBy = Guid.Empty;
				model.PassDate = null;
			}
			if (!this.bllStudent.Update(model))
			{
				MessageBox.Show(this, this.btnPass.Text + "失败！");
				return;
			}
			MessageBox.Show(this, this.btnPass.Text + "成功！");
			if (this.btnPass.Text == "审核")
			{
				this.btnPass.Text = "取消审核";
				return;
			}
			this.btnPass.Text = "审核";
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x000FC1B4 File Offset: 0x000FA3B4
		protected void aBack_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this._preUrl))
			{
				base.Response.Redirect(string.Concat(new string[]
				{
					DESEncrypt.Decrypt(this._preUrl),
					"?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&MenuId=",
					base.Request.QueryString["MenuId"],
					"&ctlId=",
					base.Request.QueryString["pctlId"],
					"&id=",
					base.Request.QueryString["id"]
				}));
				return;
			}
			base.Response.Redirect(string.Concat(new string[]
			{
				"JC_StudentInfos_list_main.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&purl=",
				base.Request.QueryString["purl"],
				"&MenuId=",
				base.Request.QueryString["MenuId"],
				"&schoolId=",
				base.Request.QueryString["schoolId"],
				"&GradeId=",
				base.Request.QueryString["GradeID"],
				"&ClassId=",
				base.Request.QueryString["ClassID"],
				"&selectType=",
				base.Request.QueryString["selectType"],
				"&selectId=",
				base.Request.QueryString["selectId"],
				"&module=",
				base.Request.QueryString["module"]
			}));
		}

		// Token: 0x040017EA RID: 6122
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040017EB RID: 6123
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x040017EC RID: 6124
		private YunEdu.Model.JC_FamilyInfos modelFamily = new YunEdu.Model.JC_FamilyInfos();

		// Token: 0x040017ED RID: 6125
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040017EE RID: 6126
		public string _tableClass = "show";

		// Token: 0x040017EF RID: 6127
		public string _preUrl = string.Empty;

		// Token: 0x040017F0 RID: 6128
		protected HtmlForm form1;

		// Token: 0x040017F1 RID: 6129
		protected Label lblMessage;

		// Token: 0x040017F2 RID: 6130
		protected Label lblStudentName;

		// Token: 0x040017F3 RID: 6131
		protected Label lblCardType;

		// Token: 0x040017F4 RID: 6132
		protected Label lblSex;

		// Token: 0x040017F5 RID: 6133
		protected Label lblIdCardNo;

		// Token: 0x040017F6 RID: 6134
		protected Label lblBirthDay;

		// Token: 0x040017F7 RID: 6135
		protected Label lblGATQW;

		// Token: 0x040017F8 RID: 6136
		protected Label lblAreaCode;

		// Token: 0x040017F9 RID: 6137
		protected Label lblPoliticsCode;

		// Token: 0x040017FA RID: 6138
		protected Label lblNative;

		// Token: 0x040017FB RID: 6139
		protected Label lblHealthStatusCode;

		// Token: 0x040017FC RID: 6140
		protected Label lblNationCode;

		// Token: 0x040017FD RID: 6141
		protected Label lblBloodTypeCode;

		// Token: 0x040017FE RID: 6142
		protected Label lblNationalityCode;

		// Token: 0x040017FF RID: 6143
		protected Image imgPhoto;

		// Token: 0x04001800 RID: 6144
		protected Label lblNamePY;

		// Token: 0x04001801 RID: 6145
		protected Label lblRegisteredPlace;

		// Token: 0x04001802 RID: 6146
		protected Label lblUsedName;

		// Token: 0x04001803 RID: 6147
		protected Label lblRegisteredTypeCode;

		// Token: 0x04001804 RID: 6148
		protected Label lblIdCardIndate;

		// Token: 0x04001805 RID: 6149
		protected Label lblSpecialty;

		// Token: 0x04001806 RID: 6150
		protected Label lblStuAssistNo;

		// Token: 0x04001807 RID: 6151
		protected Label lblToSchoolYear;

		// Token: 0x04001808 RID: 6152
		protected Label lblStuInSchoolNo;

		// Token: 0x04001809 RID: 6153
		protected Label lblToSchoolCode;

		// Token: 0x0400180A RID: 6154
		protected Label lblStuInClassNo;

		// Token: 0x0400180B RID: 6155
		protected Label lblAttendSchoolCode;

		// Token: 0x0400180C RID: 6156
		protected Label lblGradeCode;

		// Token: 0x0400180D RID: 6157
		protected Label lblStudentSourceCode;

		// Token: 0x0400180E RID: 6158
		protected Label lblClassCode;

		// Token: 0x0400180F RID: 6159
		protected Label lblCurrentAddress;

		// Token: 0x04001810 RID: 6160
		protected Label lblPostalCode;

		// Token: 0x04001811 RID: 6161
		protected Label lblCommunicateAddress;

		// Token: 0x04001812 RID: 6162
		protected Label lblEmail;

		// Token: 0x04001813 RID: 6163
		protected Label lblHomeAddress;

		// Token: 0x04001814 RID: 6164
		protected Label lblHomePage;

		// Token: 0x04001815 RID: 6165
		protected Label lblTelPhone;

		// Token: 0x04001816 RID: 6166
		protected Label lblIsOnlyChild;

		// Token: 0x04001817 RID: 6167
		protected Label lblWithClassCode;

		// Token: 0x04001818 RID: 6168
		protected Label lblIsPreschoolEdu;

		// Token: 0x04001819 RID: 6169
		protected Label lblDisabilityTypeCode;

		// Token: 0x0400181A RID: 6170
		protected Label lblIsLeftChildrenCode;

		// Token: 0x0400181B RID: 6171
		protected Label lblIsGovBuyDegree;

		// Token: 0x0400181C RID: 6172
		protected Label lblIsAccompanyingChildren;

		// Token: 0x0400181D RID: 6173
		protected Label lblIsApplySupport;

		// Token: 0x0400181E RID: 6174
		protected Label lblIsOrphan;

		// Token: 0x0400181F RID: 6175
		protected Label lblIsHaveSubsidy;

		// Token: 0x04001820 RID: 6176
		protected Label lblIsMartyr;

		// Token: 0x04001821 RID: 6177
		protected Label lblSchoolDistance;

		// Token: 0x04001822 RID: 6178
		protected Label lblIsBySchoolBus;

		// Token: 0x04001823 RID: 6179
		protected Label lblTrafficModesCode;

		// Token: 0x04001824 RID: 6180
		protected Repeater rptParent;

		// Token: 0x04001825 RID: 6181
		protected Button btnPass;

		// Token: 0x04001826 RID: 6182
		protected Button aBack;

		// Token: 0x04001827 RID: 6183
		protected HiddenField hidStudentId;
	}
}
