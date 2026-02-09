using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.studentinfos
{
	// Token: 0x02000031 RID: 49
	public class student_basic_infos : AdminCommonJC
	{
		// Token: 0x06000148 RID: 328 RVA: 0x00014A2C File Offset: 0x00012C2C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(7.ToString()))
			{
				throw new Exception("只有学生具有该页面权限！");
			}
			if (!base.IsPostBack)
			{
				this.BindStudentInfos();
				return;
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00014A6C File Offset: 0x00012C6C
		private string TranslateCode(DataTable dict, string typeId, string code)
		{
			string result = string.Empty;
			if (dict != null)
			{
				dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictValue='{1}'", typeId, code);
				if (dict.DefaultView.Count > 0)
				{
					result = dict.DefaultView.ToTable().Rows[0]["DictText"].ToString();
				}
			}
			return result;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00014AD0 File Offset: 0x00012CD0
		private void BindStudentInfos()
		{
			this.model_studentInfos = this.bll_studentInfos.GetModel(new Guid(base.UserId));
			if (this.model_studentInfos != null)
			{
				this.lblStudentName.Text = this.model_studentInfos.StudentName;
				if (this.model_studentInfos.BirthDay != null)
				{
					this.lblBirthDay.Text = this.model_studentInfos.BirthDay.Value.ToString("yyyy-MM-dd");
				}
				DataTable dict = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=27").Tables[0];
				this.lblSex.Text = this.TranslateCode(dict, "27", this.model_studentInfos.Sex);
				this.lblJiGuan.Text = this.model_studentInfos.Native;
				this.lblStudentNo.Text = this.model_studentInfos.StuInClassNo;
				this.lblClass.Text = this.bll_class.GetModel(this.model_studentInfos.ClassID).ClassName;
				this.txtCharacters.Text = this.model_studentInfos.Characters;
				this.txtHobby.Text = this.model_studentInfos.Hobby;
				this.txtAmbition.Text = this.model_studentInfos.Ambition;
				this.lblHomeAddress.Text = this.model_studentInfos.HomeAddress;
				DataSet list = this.bll_family.GetList(2, string.Format("StudentId='{0}' and b.RelationCode in (51,52)", this.model_studentInfos.ID), "b.RelationCode");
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

		// Token: 0x0600014B RID: 331 RVA: 0x00014D94 File Offset: 0x00012F94
		protected void btnSave_Click(object sender, EventArgs e)
		{
			this.model_studentInfos = this.bll_studentInfos.GetModel(new Guid(base.UserId));
			if (this.model_studentInfos != null)
			{
				this.model_studentInfos.Characters = this.txtCharacters.Text;
				this.model_studentInfos.Hobby = this.txtHobby.Text;
				this.model_studentInfos.Ambition = this.txtAmbition.Text;
				this.bll_studentInfos.Update(this.model_studentInfos);
				MessageBox.Show(this, "保存成功！");
			}
		}

		// Token: 0x04000295 RID: 661
		private YunEdu.BLL.JC_StudentInfos bll_studentInfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000296 RID: 662
		private YunEdu.Model.JC_StudentInfos model_studentInfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000297 RID: 663
		private YunEdu.BLL.JC_ClassInfos bll_class = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000298 RID: 664
		private YunEdu.BLL.JC_FamilyInfos bll_family = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x04000299 RID: 665
		protected HtmlForm form1;

		// Token: 0x0400029A RID: 666
		protected Label lblStudentName;

		// Token: 0x0400029B RID: 667
		protected Label lblBirthDay;

		// Token: 0x0400029C RID: 668
		protected Label lblSex;

		// Token: 0x0400029D RID: 669
		protected Label lblJiGuan;

		// Token: 0x0400029E RID: 670
		protected Label lblStudentNo;

		// Token: 0x0400029F RID: 671
		protected Label lblClass;

		// Token: 0x040002A0 RID: 672
		protected TextBox txtCharacters;

		// Token: 0x040002A1 RID: 673
		protected TextBox txtHobby;

		// Token: 0x040002A2 RID: 674
		protected TextBox txtAmbition;

		// Token: 0x040002A3 RID: 675
		protected Label lblHomeAddress;

		// Token: 0x040002A4 RID: 676
		protected Label lblMomName;

		// Token: 0x040002A5 RID: 677
		protected Label lblMomWorkAddress;

		// Token: 0x040002A6 RID: 678
		protected Label lblMomTelPhone;

		// Token: 0x040002A7 RID: 679
		protected Label lblFatherName;

		// Token: 0x040002A8 RID: 680
		protected Label lblFatherWorkAddress;

		// Token: 0x040002A9 RID: 681
		protected Label lblFatherTelPhone;

		// Token: 0x040002AA RID: 682
		protected Button btnSave;
	}
}
