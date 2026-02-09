using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace XSDA.Web.xsda.view
{
	// Token: 0x02000038 RID: 56
	public class xsda_basic_infos : AdminCommonJC
	{
		// Token: 0x06000163 RID: 355 RVA: 0x00015F68 File Offset: 0x00014168
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack && !string.IsNullOrEmpty(base.Request.QueryString["studentId"]))
			{
				this.BindStudentInfos(new Guid(base.Request.QueryString["studentId"]));
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00015FBC File Offset: 0x000141BC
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

		// Token: 0x06000165 RID: 357 RVA: 0x0001601C File Offset: 0x0001421C
		private void BindStudentInfos(Guid studentId)
		{
			this.model_student = this.bll_student.GetModel(studentId);
			if (this.model_student != null)
			{
				this.lblStudentName.Text = this.model_student.StudentName;
				this.lblBirthDay.Text = (string.IsNullOrEmpty(this.model_student.BirthDay.ToString()) ? string.Empty : this.model_student.BirthDay.Value.ToString("yyyy-MM-dd"));
				DataTable dict = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=27").Tables[0];
				this.lblSex.Text = this.TranslateCode(dict, "27", this.model_student.Sex);
				this.lblJiGuan.Text = this.model_student.Native;
				this.lblStudentNo.Text = this.model_student.StuInClassNo;
				this.lblClass.Text = this.bll_class.GetModel(this.model_student.ClassID).ClassName;
				this.lblCharacters.Text = this.model_student.Characters;
				this.lblHobby.Text = this.model_student.Hobby;
				this.lblAmbition.Text = this.model_student.Ambition;
				this.lblHomeAddress.Text = this.model_student.HomeAddress;
				DataSet list = this.bll_family.GetList(2, string.Format("UserName like '{0}%' and a.RelationCode in (51,52)", this.model_student.UserName), "RelationCode");
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					DataRow[] array = list.Tables[0].Select("RelationCode=52");
					DataRow[] array2 = list.Tables[0].Select("RelationCode=51");
					if (array != null && array.Length > 0)
					{
						this.lblMomName.Text = array[0]["Name"].ToString();
						this.lblMomWorkAddress.Text = array[0]["WorkUnit"].ToString();
						this.lblMomTelPhone.Text = array[0]["TelPhone"].ToString();
					}
					if (array2 != null && array2.Length > 0)
					{
						this.lblFatherName.Text = array2[0]["Name"].ToString();
						this.lblFatherWorkAddress.Text = array2[0]["WorkUnit"].ToString();
						this.lblFatherTelPhone.Text = array2[0]["TelPhone"].ToString();
					}
				}
			}
		}

		// Token: 0x040002D7 RID: 727
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040002D8 RID: 728
		private YunEdu.Model.JC_StudentInfos model_student = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040002D9 RID: 729
		private YunEdu.BLL.JC_ClassInfos bll_class = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040002DA RID: 730
		private YunEdu.BLL.JC_FamilyInfos bll_family = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x040002DB RID: 731
		protected HtmlForm form1;

		// Token: 0x040002DC RID: 732
		protected Label lblStudentName;

		// Token: 0x040002DD RID: 733
		protected Label lblBirthDay;

		// Token: 0x040002DE RID: 734
		protected Label lblSex;

		// Token: 0x040002DF RID: 735
		protected Label lblJiGuan;

		// Token: 0x040002E0 RID: 736
		protected Label lblStudentNo;

		// Token: 0x040002E1 RID: 737
		protected Label lblClass;

		// Token: 0x040002E2 RID: 738
		protected Label lblCharacters;

		// Token: 0x040002E3 RID: 739
		protected Label lblHobby;

		// Token: 0x040002E4 RID: 740
		protected Label lblAmbition;

		// Token: 0x040002E5 RID: 741
		protected Label lblHomeAddress;

		// Token: 0x040002E6 RID: 742
		protected Label lblMomName;

		// Token: 0x040002E7 RID: 743
		protected Label lblMomWorkAddress;

		// Token: 0x040002E8 RID: 744
		protected Label lblMomTelPhone;

		// Token: 0x040002E9 RID: 745
		protected Label lblFatherName;

		// Token: 0x040002EA RID: 746
		protected Label lblFatherWorkAddress;

		// Token: 0x040002EB RID: 747
		protected Label lblFatherTelPhone;
	}
}
