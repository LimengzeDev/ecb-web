using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000011 RID: 17
	public class ecb_kq_class_records : AdminCommonJC
	{
		// Token: 0x06000068 RID: 104 RVA: 0x00008104 File Offset: 0x00006304
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				CodeTable.BindDropDownList(this.ddlStauts, typeof(CommonEnum.KQStatus));
				this.ddlStauts.Items.Remove(this.ddlStauts.Items.FindByValue(3.ToString()));
				this.ddlStauts.Items.Remove(this.ddlStauts.Items.FindByValue(4.ToString()));
				this.ddlStauts.Items.Insert(0, new ListItem("==所有状态==", ""));
				this.BindData();
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000081CA File Offset: 0x000063CA
		protected override void OnLoadComplete(EventArgs e)
		{
			base.OnLoadComplete(e);
			base.InitControlAuthority(this);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000081E0 File Offset: 0x000063E0
		private void BindData()
		{
			string selectedValue = this.ddlType.SelectedValue;
			if (selectedValue != null)
			{
				if (!(selectedValue == "1"))
				{
					if (selectedValue == "2")
					{
						this.BindTeacherRecords();
						this.pnlStudent.Visible = false;
						this.pnlTeacher.Visible = true;
					}
				}
				else
				{
					this.BindStudentRecords();
					this.pnlStudent.Visible = true;
					this.pnlTeacher.Visible = false;
				}
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00008264 File Offset: 0x00006464
		private void BindStudentRecords()
		{
			string where = this.GetWhere();
			string showField = "a.Id,b.CName,c.ClassName,d.DictText SubjectName,a.SignTime,a.Status";
			string text = "ecb_kq_class_student a LEFT JOIN dbo.aspnet_Membership b ON a.UserId=b.UserId LEFT JOIN dbo.JC_ClassInfos c ON a.ClassId=c.ID LEFT JOIN dbo.Site_Dictionary d ON a.SubjectCode=d.DictValue AND d.DictTypeId=28";
			string orderField = "a.SignTime desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvStudentRecords.DataSource = list;
			this.gvStudentRecords.DataBind();
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000082DC File Offset: 0x000064DC
		private void BindTeacherRecords()
		{
			string where = this.GetWhere();
			string showField = "a.Id,b.CName,c.ClassName,d.DictText SubjectName,a.SignTime,a.Status,a.IsSubstitute";
			string text = "ecb_kq_class_teacher a LEFT JOIN dbo.aspnet_Membership b ON a.UserId=b.UserId LEFT JOIN dbo.JC_ClassInfos c ON a.ClassId=c.ID LEFT JOIN dbo.Site_Dictionary d ON a.SubjectCode=d.DictValue AND d.DictTypeId=28";
			string orderField = "a.SignTime desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvTeacherRecords.DataSource = list;
			this.gvTeacherRecords.DataBind();
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00008354 File Offset: 0x00006554
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				stringBuilder.AppendFormat(" and a.ClassId='{0}'", this.Area_Class1.ClassId);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				stringBuilder.AppendFormat(" and c.GradeId='{0}'", this.Area_Class1.GradeId);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.CurrentColumnPath))
			{
				stringBuilder.AppendFormat(" and a.ColumnId={0}", this.Area_Class1.CurrentColumnId);
			}
			else
			{
				stringBuilder.AppendFormat(" and a.ColumnId={0}", base.modelAreaUser.ColumnID);
			}
			if (!string.IsNullOrEmpty(this.ddlStauts.SelectedValue))
			{
				stringBuilder.AppendFormat(" and a.Status={0}", this.ddlStauts.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.txtUserCName.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and b.CName like '%{0}%'", DataSecurity.FilteSQLStr(this.txtUserCName.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtSubjectName.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and d.DictText like '%{0}%'", DataSecurity.FilteSQLStr(this.txtSubjectName.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtBegin.Text.Trim()))
			{
				DateTime minValue = DateTime.MinValue;
				if (DateTime.TryParse(this.txtBegin.Text.Trim(), out minValue))
				{
					stringBuilder.AppendFormat(" and a.SignTime>=cast('{0}' as DateTime)", minValue.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59"));
				}
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				DateTime minValue2 = DateTime.MinValue;
				if (DateTime.TryParse(this.txtEnd.Text.Trim(), out minValue2))
				{
					stringBuilder.AppendFormat(" and a.SignTime<=cast('{0}' as DateTime)", minValue2.ToString("yyyy-MM-dd 23:59:59"));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000085A7 File Offset: 0x000067A7
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000085B1 File Offset: 0x000067B1
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000085BB File Offset: 0x000067BB
		protected void AspNetPager2_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000085C8 File Offset: 0x000067C8
		protected void gvStudentRecords_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Label label = (Label)e.Row.FindControl("lblStatus");
				string value = dataRowView["Status"].ToString();
				label.Text = EnumDescription.GetDescription((CommonEnum.KQStatus)Enum.Parse(typeof(CommonEnum.KQStatus), value));
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000864C File Offset: 0x0000684C
		protected void gvTeacherRecords_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Label label = (Label)e.Row.FindControl("lblStatus");
				string value = dataRowView["Status"].ToString();
				label.Text = EnumDescription.GetDescription((CommonEnum.KQStatus)Enum.Parse(typeof(CommonEnum.KQStatus), value));
			}
		}

		// Token: 0x040000B2 RID: 178
		protected HtmlForm form1;

		// Token: 0x040000B3 RID: 179
		protected Panel pnlAdmin;

		// Token: 0x040000B4 RID: 180
		protected DropDownList ddlType;

		// Token: 0x040000B5 RID: 181
		protected TextBox txtBegin;

		// Token: 0x040000B6 RID: 182
		protected TextBox txtEnd;

		// Token: 0x040000B7 RID: 183
		protected Area_Class Area_Class1;

		// Token: 0x040000B8 RID: 184
		protected DropDownList ddlStauts;

		// Token: 0x040000B9 RID: 185
		protected TextBox txtUserCName;

		// Token: 0x040000BA RID: 186
		protected TextBox txtSubjectName;

		// Token: 0x040000BB RID: 187
		protected Button btnSearch;

		// Token: 0x040000BC RID: 188
		protected Button btnConfig;

		// Token: 0x040000BD RID: 189
		protected Panel pnlStudent;

		// Token: 0x040000BE RID: 190
		protected GridView gvStudentRecords;

		// Token: 0x040000BF RID: 191
		protected Panel pnlPage;

		// Token: 0x040000C0 RID: 192
		protected AspNetPager AspNetPager1;

		// Token: 0x040000C1 RID: 193
		protected Panel pnlTeacher;

		// Token: 0x040000C2 RID: 194
		protected GridView gvTeacherRecords;

		// Token: 0x040000C3 RID: 195
		protected Panel Panel2;

		// Token: 0x040000C4 RID: 196
		protected AspNetPager AspNetPager2;
	}
}
