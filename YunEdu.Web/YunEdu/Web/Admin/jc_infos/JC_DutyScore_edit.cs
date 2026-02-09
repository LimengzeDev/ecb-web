using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000143 RID: 323
	public class JC_DutyScore_edit : AdminCommonJC
	{
		// Token: 0x060008FA RID: 2298 RVA: 0x000C42FC File Offset: 0x000C24FC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				throw new Exception("参数错误!");
			}
			this._id = base.Request.QueryString["ID"].ToString();
			if (base.IsPostBack)
			{
				return;
			}
			this.modelDutyWeek = this.bllDutyWeek.GetModel(new Guid(this._id));
			if (this.modelDutyWeek != null)
			{
				this.hidSchool.Value = this.modelDutyWeek.SchoolColumnID.Value.ToString();
				this.InitData();
				return;
			}
			throw new Exception("参数错误!");
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x000C43B8 File Offset: 0x000C25B8
		private void InitData()
		{
			if (this.hidSchool.Value.Equals(""))
			{
				return;
			}
			DataSet gradeBySchoolId = this.bllGradeInfos.GetGradeBySchoolId(this.hidSchool.Value);
			if (gradeBySchoolId.Tables.Count > 0 && gradeBySchoolId.Tables[0].Rows.Count > 0)
			{
				this.rptGrade.DataSource = gradeBySchoolId;
				this.rptGrade.DataBind();
			}
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x000C4434 File Offset: 0x000C2634
		protected void rptGrade_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
			{
				HiddenField hiddenField = (HiddenField)e.Item.FindControl("hidGradeId");
				if (!hiddenField.Value.Equals(""))
				{
					DataSet model = GetRecordByPageOrder.GetModel("JC_ClassInfos a left join JC_DutyScore b on a.ID=b.ClassId ", "b.Score,a.*", string.Format(" a.GradeId='{0}' ", hiddenField.Value), null);
					if (model.Tables.Count > 0 && model.Tables[0].Rows.Count > 0)
					{
						model.Tables[0].DefaultView.Sort = "OrderId";
						Repeater repeater = (Repeater)e.Item.FindControl("rptClass");
						repeater.DataSource = model.Tables[0].DefaultView;
						repeater.DataBind();
						return;
					}
					e.Item.Visible = false;
					return;
				}
				else
				{
					e.Item.Visible = false;
				}
			}
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x000C453C File Offset: 0x000C273C
		protected void btnSave_Click(object sender, EventArgs e)
		{
			this.modelDutyWeek = this.bllDutyWeek.GetModel(new Guid(this._id));
			this.bllDutyScore.DeleteByWhere(string.Format("DutyId='{0}'", this._id));
			foreach (object obj in this.rptGrade.Items)
			{
				RepeaterItem repeaterItem = (RepeaterItem)obj;
				if (repeaterItem.ItemType == ListItemType.AlternatingItem || repeaterItem.ItemType == ListItemType.Item)
				{
					HiddenField hiddenField = (HiddenField)repeaterItem.FindControl("hidGradeId");
					Repeater repeater = (Repeater)repeaterItem.FindControl("rptClass");
					foreach (object obj2 in repeater.Items)
					{
						RepeaterItem repeaterItem2 = (RepeaterItem)obj2;
						if (repeaterItem2.ItemType == ListItemType.AlternatingItem || repeaterItem2.ItemType == ListItemType.Item)
						{
							HiddenField hiddenField2 = (HiddenField)repeaterItem2.FindControl("hidClassId");
							TextBox textBox = (TextBox)repeaterItem2.FindControl("txtScore");
							this.modelDutyScore.DutyId = this.modelDutyWeek.ID;
							this.modelDutyScore.SchoolColumnID = this.modelDutyWeek.SchoolColumnID;
							this.modelDutyScore.SchoolColumnPath = this.modelDutyWeek.SchoolColumnPath;
							this.modelDutyScore.TermId = this.modelDutyWeek.TermId;
							this.modelDutyScore.GradeId = new Guid(hiddenField.Value);
							this.modelDutyScore.ClassId = new Guid(hiddenField2.Value);
							if (textBox.Text.Trim() == string.Empty)
							{
								this.modelDutyScore.Score = null;
							}
							else
							{
								this.modelDutyScore.Score = new int?(Convert.ToInt32(textBox.Text));
							}
							this.modelDutyScore.LastEditBy = new Guid(base.UserId);
							this.modelDutyScore.LastEditDate = new DateTime?(DateTime.Now);
							this.modelDutyScore.SchoolYear = base.ModelTermInfos(this.modelDutyWeek.SchoolColumnID.ToString()).SchoolYear;
							this.bllDutyScore.Add(this.modelDutyScore);
						}
					}
				}
			}
			MessageBox.Show(this, "保存成功!");
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x000C47FC File Offset: 0x000C29FC
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			foreach (object obj in this.rptGrade.Items)
			{
				RepeaterItem repeaterItem = (RepeaterItem)obj;
				Repeater repeater = (Repeater)repeaterItem.FindControl("rptClass");
				foreach (object obj2 in repeater.Items)
				{
					RepeaterItem repeaterItem2 = (RepeaterItem)obj2;
					TextBox textBox = (TextBox)repeaterItem2.FindControl("txtScore");
					textBox.ReadOnly = !this.btnSave.Visible;
				}
			}
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x000C48E4 File Offset: 0x000C2AE4
		protected void btnCancel_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("JC_DutyWeekInfos_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x040010F7 RID: 4343
		private string _id = string.Empty;

		// Token: 0x040010F8 RID: 4344
		private YunEdu.BLL.JC_DutyWeekInfos bllDutyWeek = new YunEdu.BLL.JC_DutyWeekInfos();

		// Token: 0x040010F9 RID: 4345
		private YunEdu.Model.JC_DutyWeekInfos modelDutyWeek = new YunEdu.Model.JC_DutyWeekInfos();

		// Token: 0x040010FA RID: 4346
		private YunEdu.BLL.JC_GradeInfos bllGradeInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x040010FB RID: 4347
		private YunEdu.BLL.JC_ClassInfos bllClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040010FC RID: 4348
		private YunEdu.BLL.JC_DutyScore bllDutyScore = new YunEdu.BLL.JC_DutyScore();

		// Token: 0x040010FD RID: 4349
		private YunEdu.Model.JC_DutyScore modelDutyScore = new YunEdu.Model.JC_DutyScore();

		// Token: 0x040010FE RID: 4350
		protected HtmlForm form1;

		// Token: 0x040010FF RID: 4351
		protected Repeater rptGrade;

		// Token: 0x04001100 RID: 4352
		protected HiddenField hidSchool;

		// Token: 0x04001101 RID: 4353
		protected Button btnSave;

		// Token: 0x04001102 RID: 4354
		protected Button btnCancel;
	}
}
