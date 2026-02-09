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

namespace XSDA.Web.xsda.view
{
	// Token: 0x0200003C RID: 60
	public class JC_StudentInfos_show : AdminCommonJC
	{
		// Token: 0x06000178 RID: 376 RVA: 0x00017778 File Offset: 0x00015978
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
					string arg = base.UserName.Substring(0, base.UserName.Length - 1);
					DataSet list = this.bllStudent.GetList(string.Format("StudentCode='{0}'", arg));
					if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
					{
						text = list.Tables[0].Rows[0]["ID"].ToString();
					}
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

		// Token: 0x06000179 RID: 377 RVA: 0x00017920 File Offset: 0x00015B20
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0001792C File Offset: 0x00015B2C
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

		// Token: 0x0600017B RID: 379 RVA: 0x0001798C File Offset: 0x00015B8C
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
					model.ClassID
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
				DataSet list = this.bllFamily.GetList(2, string.Format("StudentCode='{0}'", model.StudentCode), "UserId desc");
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

		// Token: 0x0600017C RID: 380 RVA: 0x0001829C File Offset: 0x0001649C
		protected void btnPass_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0001829E File Offset: 0x0001649E
		protected void aBack_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0400031A RID: 794
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0400031B RID: 795
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x0400031C RID: 796
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x0400031D RID: 797
		public string _tableClass = "show";

		// Token: 0x0400031E RID: 798
		public string _preUrl = string.Empty;

		// Token: 0x0400031F RID: 799
		protected HtmlForm form1;

		// Token: 0x04000320 RID: 800
		protected Label lblMessage;

		// Token: 0x04000321 RID: 801
		protected Label lblStudentName;

		// Token: 0x04000322 RID: 802
		protected Label lblCardType;

		// Token: 0x04000323 RID: 803
		protected Label lblSex;

		// Token: 0x04000324 RID: 804
		protected Label lblIdCardNo;

		// Token: 0x04000325 RID: 805
		protected Label lblBirthDay;

		// Token: 0x04000326 RID: 806
		protected Label lblGATQW;

		// Token: 0x04000327 RID: 807
		protected Label lblAreaCode;

		// Token: 0x04000328 RID: 808
		protected Label lblPoliticsCode;

		// Token: 0x04000329 RID: 809
		protected Label lblNative;

		// Token: 0x0400032A RID: 810
		protected Label lblHealthStatusCode;

		// Token: 0x0400032B RID: 811
		protected Label lblNationCode;

		// Token: 0x0400032C RID: 812
		protected Label lblBloodTypeCode;

		// Token: 0x0400032D RID: 813
		protected Label lblNationalityCode;

		// Token: 0x0400032E RID: 814
		protected Image imgPhoto;

		// Token: 0x0400032F RID: 815
		protected Label lblNamePY;

		// Token: 0x04000330 RID: 816
		protected Label lblRegisteredPlace;

		// Token: 0x04000331 RID: 817
		protected Label lblUsedName;

		// Token: 0x04000332 RID: 818
		protected Label lblRegisteredTypeCode;

		// Token: 0x04000333 RID: 819
		protected Label lblIdCardIndate;

		// Token: 0x04000334 RID: 820
		protected Label lblSpecialty;

		// Token: 0x04000335 RID: 821
		protected Label lblStuAssistNo;

		// Token: 0x04000336 RID: 822
		protected Label lblToSchoolYear;

		// Token: 0x04000337 RID: 823
		protected Label lblStuInClassNo;

		// Token: 0x04000338 RID: 824
		protected Label lblToSchoolCode;

		// Token: 0x04000339 RID: 825
		protected Label lblGradeCode;

		// Token: 0x0400033A RID: 826
		protected Label lblAttendSchoolCode;

		// Token: 0x0400033B RID: 827
		protected Label lblClassCode;

		// Token: 0x0400033C RID: 828
		protected Label lblStudentSourceCode;

		// Token: 0x0400033D RID: 829
		protected Label lblCurrentAddress;

		// Token: 0x0400033E RID: 830
		protected Label lblPostalCode;

		// Token: 0x0400033F RID: 831
		protected Label lblCommunicateAddress;

		// Token: 0x04000340 RID: 832
		protected Label lblEmail;

		// Token: 0x04000341 RID: 833
		protected Label lblHomeAddress;

		// Token: 0x04000342 RID: 834
		protected Label lblHomePage;

		// Token: 0x04000343 RID: 835
		protected Label lblTelPhone;

		// Token: 0x04000344 RID: 836
		protected Label lblIsOnlyChild;

		// Token: 0x04000345 RID: 837
		protected Label lblWithClassCode;

		// Token: 0x04000346 RID: 838
		protected Label lblIsPreschoolEdu;

		// Token: 0x04000347 RID: 839
		protected Label lblDisabilityTypeCode;

		// Token: 0x04000348 RID: 840
		protected Label lblIsLeftChildrenCode;

		// Token: 0x04000349 RID: 841
		protected Label lblIsGovBuyDegree;

		// Token: 0x0400034A RID: 842
		protected Label lblIsAccompanyingChildren;

		// Token: 0x0400034B RID: 843
		protected Label lblIsApplySupport;

		// Token: 0x0400034C RID: 844
		protected Label lblIsOrphan;

		// Token: 0x0400034D RID: 845
		protected Label lblIsHaveSubsidy;

		// Token: 0x0400034E RID: 846
		protected Label lblIsMartyr;

		// Token: 0x0400034F RID: 847
		protected Label lblSchoolDistance;

		// Token: 0x04000350 RID: 848
		protected Label lblIsBySchoolBus;

		// Token: 0x04000351 RID: 849
		protected Label lblTrafficModesCode;

		// Token: 0x04000352 RID: 850
		protected Repeater rptParent;

		// Token: 0x04000353 RID: 851
		protected HiddenField hidStudentId;
	}
}
