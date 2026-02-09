using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.edurecords
{
	// Token: 0x02000023 RID: 35
	public class eduRecord_edit : AdminCommonJC
	{
		// Token: 0x060000EE RID: 238 RVA: 0x00010864 File Offset: 0x0000EA64
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.id);
			}
			if (!base.IsPostBack)
			{
				this.Bind();
				if (this.id != Guid.Empty)
				{
					this.Show();
				}
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000108D0 File Offset: 0x0000EAD0
		private void Bind()
		{
			bool flag = false;
			DataTable dataTable = new YunEdu.BLL.JC_Subjects().GetTeachClass(base.modelAreaUser.ColumnID, base.UserName, "").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				flag = true;
				this.ddlClass.DataSource = dataTable;
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, dataTable, string.Empty, "ClassName", "ID", "请选择班级", "");
			}
			if (!flag)
			{
				throw new Exception("你不是班主任，没有权限操作");
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0001095C File Offset: 0x0000EB5C
		private void Show()
		{
			this.modelEduRecord = this.bllEduRecord.GetModel(this.id);
			if (this.modelEduRecord != null)
			{
				this.ddlClass.SelectedValue = this.modelEduRecord.ClassId.ToString();
				this.ddlClass.Enabled = false;
				this.txtWeekNum.Text = this.modelEduRecord.WeekNum.ToString();
				this.txtTheme.Text = this.modelEduRecord.Theme;
				this.txtDescription.Text = this.modelEduRecord.Description;
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00010A0C File Offset: 0x0000EC0C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.id != Guid.Empty)
			{
				this.modelEduRecord = this.bllEduRecord.GetModel(this.id);
				if (this.bllEduRecord.GetRecordCount(string.Format("TermId='{0}'and ClassID='{1}'and WeekNum!={2} and WeekNum={3}", new object[]
				{
					this.modelEduRecord.TermId,
					this.modelEduRecord.ClassId,
					this.modelEduRecord.WeekNum,
					this.txtWeekNum.Text.Trim()
				})) > 0)
				{
					MessageBox.Show(this, "保存失败：第" + this.txtWeekNum.Text.Trim() + "周已存在！");
					this.txtWeekNum.Text = this.modelEduRecord.WeekNum.ToString();
					return;
				}
				this.modelEduRecord.WeekNum = new int?(int.Parse(this.txtWeekNum.Text.Trim()));
				this.modelEduRecord.Theme = this.txtTheme.Text.Trim();
				this.modelEduRecord.Description = this.txtDescription.Text;
				this.bllEduRecord.Update(this.modelEduRecord);
			}
			else
			{
				YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
				this.modelEduRecord.SchoolColumnId = new int?(base.modelAreaUser.ColumnID);
				this.modelEduRecord.SchoolColumnPath = base.modelAreaUser.ColumnPath;
				this.modelEduRecord.SchoolYear = jc_TermInfos.SchoolYear;
				this.modelEduRecord.TermId = jc_TermInfos.ID;
				this.modelEduRecord.GradeId = this.bllClassInfos.GetModel(new Guid(this.ddlClass.SelectedValue)).GradeId;
				this.modelEduRecord.ClassId = new Guid(this.ddlClass.SelectedValue);
				this.modelEduRecord.WeekNum = new int?(int.Parse(this.txtWeekNum.Text));
				this.modelEduRecord.Theme = this.txtTheme.Text.Trim();
				this.modelEduRecord.Description = this.txtDescription.Text;
				this.modelEduRecord.CreateTime = new DateTime?(DateTime.Now);
				this.modelEduRecord.CreatorUserId = new Guid(base.UserId);
				if (this.bllEduRecord.GetRecordCount(string.Format("TermId='{0}'and ClassID='{1}'and WeekNum={2} ", this.modelEduRecord.TermId, this.modelEduRecord.ClassId, this.txtWeekNum.Text.Trim())) > 0)
				{
					MessageBox.Show(this, "保存失败：第" + this.txtWeekNum.Text.Trim() + "周已存在！");
					return;
				}
				this.bllEduRecord.Add(this.modelEduRecord);
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功！');CloseBox(1);</script>");
		}

		// Token: 0x040001BC RID: 444
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x040001BD RID: 445
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040001BE RID: 446
		private YunEdu.BLL.JC_ClassInfos bllClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040001BF RID: 447
		private XSDA.Model.DA_XS_EduRecord modelEduRecord = new XSDA.Model.DA_XS_EduRecord();

		// Token: 0x040001C0 RID: 448
		private XSDA.BLL.DA_XS_EduRecord bllEduRecord = new XSDA.BLL.DA_XS_EduRecord();

		// Token: 0x040001C1 RID: 449
		private Guid id = default(Guid);

		// Token: 0x040001C2 RID: 450
		protected HtmlForm form1;

		// Token: 0x040001C3 RID: 451
		protected DropDownList ddlClass;

		// Token: 0x040001C4 RID: 452
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040001C5 RID: 453
		protected TextBox txtWeekNum;

		// Token: 0x040001C6 RID: 454
		protected CustomValidator CustomValidator1;

		// Token: 0x040001C7 RID: 455
		protected TextBox txtTheme;

		// Token: 0x040001C8 RID: 456
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x040001C9 RID: 457
		protected TextBox txtDescription;

		// Token: 0x040001CA RID: 458
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040001CB RID: 459
		protected Button btnSubmit;
	}
}
