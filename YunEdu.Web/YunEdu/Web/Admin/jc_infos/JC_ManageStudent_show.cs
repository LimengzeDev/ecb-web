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
	// Token: 0x0200015D RID: 349
	public class JC_ManageStudent_show : AdminCommonJC
	{
		// Token: 0x060009DE RID: 2526 RVA: 0x000D8E18 File Offset: 0x000D7018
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

		// Token: 0x060009DF RID: 2527 RVA: 0x000D8FC0 File Offset: 0x000D71C0
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x000D8FCC File Offset: 0x000D71CC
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

		// Token: 0x060009E1 RID: 2529 RVA: 0x000D902C File Offset: 0x000D722C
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

		// Token: 0x060009E2 RID: 2530 RVA: 0x000D9960 File Offset: 0x000D7B60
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

		// Token: 0x060009E3 RID: 2531 RVA: 0x000D9AA8 File Offset: 0x000D7CA8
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
				"JC_ManageStudent_list_main.aspx?t=",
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
				base.Request.QueryString["selectId"]
			}));
		}

		// Token: 0x04001374 RID: 4980
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04001375 RID: 4981
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x04001376 RID: 4982
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04001377 RID: 4983
		public string _tableClass = "show";

		// Token: 0x04001378 RID: 4984
		public string _preUrl = string.Empty;

		// Token: 0x04001379 RID: 4985
		protected HtmlForm form1;

		// Token: 0x0400137A RID: 4986
		protected Label lblMessage;

		// Token: 0x0400137B RID: 4987
		protected Label lblStudentName;

		// Token: 0x0400137C RID: 4988
		protected Label lblCardType;

		// Token: 0x0400137D RID: 4989
		protected Label lblSex;

		// Token: 0x0400137E RID: 4990
		protected Label lblIdCardNo;

		// Token: 0x0400137F RID: 4991
		protected Label lblBirthDay;

		// Token: 0x04001380 RID: 4992
		protected Label lblGATQW;

		// Token: 0x04001381 RID: 4993
		protected Label lblAreaCode;

		// Token: 0x04001382 RID: 4994
		protected Label lblPoliticsCode;

		// Token: 0x04001383 RID: 4995
		protected Label lblNative;

		// Token: 0x04001384 RID: 4996
		protected Label lblHealthStatusCode;

		// Token: 0x04001385 RID: 4997
		protected Label lblNationCode;

		// Token: 0x04001386 RID: 4998
		protected Label lblBloodTypeCode;

		// Token: 0x04001387 RID: 4999
		protected Label lblNationalityCode;

		// Token: 0x04001388 RID: 5000
		protected Image imgPhoto;

		// Token: 0x04001389 RID: 5001
		protected Label lblNamePY;

		// Token: 0x0400138A RID: 5002
		protected Label lblRegisteredPlace;

		// Token: 0x0400138B RID: 5003
		protected Label lblUsedName;

		// Token: 0x0400138C RID: 5004
		protected Label lblRegisteredTypeCode;

		// Token: 0x0400138D RID: 5005
		protected Label lblIdCardIndate;

		// Token: 0x0400138E RID: 5006
		protected Label lblSpecialty;

		// Token: 0x0400138F RID: 5007
		protected Label lblStuAssistNo;

		// Token: 0x04001390 RID: 5008
		protected Label lblToSchoolYear;

		// Token: 0x04001391 RID: 5009
		protected Label lblStuInClassNo;

		// Token: 0x04001392 RID: 5010
		protected Label lblToSchoolCode;

		// Token: 0x04001393 RID: 5011
		protected Label lblGradeCode;

		// Token: 0x04001394 RID: 5012
		protected Label lblAttendSchoolCode;

		// Token: 0x04001395 RID: 5013
		protected Label lblClassCode;

		// Token: 0x04001396 RID: 5014
		protected Label lblStudentSourceCode;

		// Token: 0x04001397 RID: 5015
		protected Label lblCurrentAddress;

		// Token: 0x04001398 RID: 5016
		protected Label lblPostalCode;

		// Token: 0x04001399 RID: 5017
		protected Label lblCommunicateAddress;

		// Token: 0x0400139A RID: 5018
		protected Label lblEmail;

		// Token: 0x0400139B RID: 5019
		protected Label lblHomeAddress;

		// Token: 0x0400139C RID: 5020
		protected Label lblHomePage;

		// Token: 0x0400139D RID: 5021
		protected Label lblTelPhone;

		// Token: 0x0400139E RID: 5022
		protected Label lblIsOnlyChild;

		// Token: 0x0400139F RID: 5023
		protected Label lblWithClassCode;

		// Token: 0x040013A0 RID: 5024
		protected Label lblIsPreschoolEdu;

		// Token: 0x040013A1 RID: 5025
		protected Label lblDisabilityTypeCode;

		// Token: 0x040013A2 RID: 5026
		protected Label lblIsLeftChildrenCode;

		// Token: 0x040013A3 RID: 5027
		protected Label lblIsGovBuyDegree;

		// Token: 0x040013A4 RID: 5028
		protected Label lblIsAccompanyingChildren;

		// Token: 0x040013A5 RID: 5029
		protected Label lblIsApplySupport;

		// Token: 0x040013A6 RID: 5030
		protected Label lblIsOrphan;

		// Token: 0x040013A7 RID: 5031
		protected Label lblIsHaveSubsidy;

		// Token: 0x040013A8 RID: 5032
		protected Label lblIsMartyr;

		// Token: 0x040013A9 RID: 5033
		protected Label lblSchoolDistance;

		// Token: 0x040013AA RID: 5034
		protected Label lblIsBySchoolBus;

		// Token: 0x040013AB RID: 5035
		protected Label lblTrafficModesCode;

		// Token: 0x040013AC RID: 5036
		protected Repeater rptParent;

		// Token: 0x040013AD RID: 5037
		protected Button btnPass;

		// Token: 0x040013AE RID: 5038
		protected Button aBack;

		// Token: 0x040013AF RID: 5039
		protected HiddenField hidStudentId;
	}
}
