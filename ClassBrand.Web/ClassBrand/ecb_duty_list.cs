using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x0200000B RID: 11
	public class ecb_duty_list : AdminCommonJC
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00005F14 File Offset: 0x00004114
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Bind();
				this.gvData.Columns[7].Visible = false;
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00005F64 File Offset: 0x00004164
		private void Bind()
		{
			string where = this.GetWhere();
			string tblName = " ecb_Duty a LEFT JOIN dbo.JC_GradeInfos b ON a.GradeId=b.ID LEFT JOIN dbo.JC_ClassInfos c ON a.ClassId=c.ID ";
			string showField = " DISTINCT a.GradeId,a.ClassId, DutyTime,Arrange,ArrangeTime,b.OrderId bOrderId,c.OrderId cOrderId";
			string orderField = " a.DutyTime DESC, bOrderId,cOrderId ";
			this.AspNetPager1.RecordCount = this.bll_Duty.GetRecordCount(" a ", where + " GROUP BY ClassId,DutyTime");
			this.gvData.DataSource = this.bll_Duty.GetList(tblName, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00005FF0 File Offset: 0x000041F0
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" 1=1");
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				stringBuilder.AppendFormat(" and a.ClassId='{0}'", this.Area_Class1.ClassId);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				stringBuilder.AppendFormat(" and a.GradeId='{0}'", this.Area_Class1.GradeId);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.CurrentColumnPath))
			{
				stringBuilder.AppendFormat(" and a.ColumnId={0}", this.Area_Class1.CurrentColumnId);
			}
			else
			{
				stringBuilder.AppendFormat(" and a.ColumnId={0}", base.modelAreaUser.ColumnID);
			}
			if (!string.IsNullOrEmpty(this.txtDate.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND a.DutyTime = '{0}'", DataSecurity.FilteSQLStrAll(this.txtDate.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtSearch.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND a.StudentId IN (SELECT ID FROM dbo.JC_StudentInfos WHERE charindex('{0}',StudentName)>0 )", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000613E File Offset: 0x0000433E
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00006148 File Offset: 0x00004348
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_Duty = this.bll_Duty.GetModel(Convert.ToDateTime(dataRowView["DutyTime"].ToString()), new Guid(dataRowView["ClassId"].ToString()));
				if (this.model_Duty != null)
				{
					YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(this.model_Duty.GradeId);
					if (model != null)
					{
						Label label = (Label)e.Row.FindControl("lblGrade");
						label.Text = model.GradeName;
					}
					YunEdu.Model.JC_ClassInfos model2 = new YunEdu.BLL.JC_ClassInfos().GetModel(this.model_Duty.ClassId);
					if (model2 != null)
					{
						Label label2 = (Label)e.Row.FindControl("lblClass");
						label2.Text = model2.ClassName;
					}
					if (!string.IsNullOrEmpty(this.model_Duty.DutyTime.ToString()))
					{
						Label label3 = (Label)e.Row.FindControl("lblDutyTime");
						label3.Text = this.model_Duty.DutyTime.ToString("yyyy-MM-dd");
					}
					YunEdu.Model.aspnet_Membership model3 = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_Duty.Arrange);
					if (model3 != null)
					{
						Label label4 = (Label)e.Row.FindControl("lblArrange");
						label4.Text = model3.CName;
					}
					if (!string.IsNullOrEmpty(this.model_Duty.ArrangeTime.ToString()))
					{
						Label label5 = (Label)e.Row.FindControl("lblArrangeTime");
						label5.Text = this.model_Duty.ArrangeTime.ToString("yyyy-MM-dd HH:mm");
					}
					string text = "";
					DataTable dataTable = this.bll_Duty.GetList(Convert.ToDateTime(dataRowView["DutyTime"].ToString()), new Guid(dataRowView["ClassId"].ToString())).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							text = text + dataRow["StudentName"].ToString() + "，";
						}
						if (text != "")
						{
							text = text.Substring(0, text.Length - 1);
							Label label6 = (Label)e.Row.FindControl("lblStudent");
							label6.Text = text;
						}
					}
				}
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbDel");
				linkButton.Attributes.Add("onclick", "javascript:return confirm('该操作不可恢复!是否确定删除！');");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
				if (Convert.ToDateTime(dataRowView["DutyTime"].ToString()).AddDays(1.0) < DateTime.Now)
				{
					linkButton.Visible = (hyperLink.Visible = false);
				}
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00006534 File Offset: 0x00004734
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00006540 File Offset: 0x00004740
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Del")
			{
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
				DateTime dutyTime = Convert.ToDateTime(this.gvData.DataKeys[gridViewRow.RowIndex].Value.ToString());
				Label label = (Label)gridViewRow.Cells[7].FindControl("lbl");
				Guid classId = new Guid(label.Text);
				if (this.bll_Duty.Delete(dutyTime, classId))
				{
					this.Bind();
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','删除失败！',0)");
				}
			}
		}

		// Token: 0x04000074 RID: 116
		private ClassBrand.Model.ecb_Duty model_Duty = new ClassBrand.Model.ecb_Duty();

		// Token: 0x04000075 RID: 117
		private ClassBrand.BLL.ecb_Duty bll_Duty = new ClassBrand.BLL.ecb_Duty();

		// Token: 0x04000076 RID: 118
		protected HtmlForm form1;

		// Token: 0x04000077 RID: 119
		protected Panel pnlAdminMB;

		// Token: 0x04000078 RID: 120
		protected Panel pnlMb;

		// Token: 0x04000079 RID: 121
		protected Area_Class Area_Class1;

		// Token: 0x0400007A RID: 122
		protected TextBox txtDate;

		// Token: 0x0400007B RID: 123
		protected TextBox txtSearch;

		// Token: 0x0400007C RID: 124
		protected Button btnSearch;

		// Token: 0x0400007D RID: 125
		protected HtmlInputButton btnAdd;

		// Token: 0x0400007E RID: 126
		protected GridView gvData;

		// Token: 0x0400007F RID: 127
		protected Panel pnlPage;

		// Token: 0x04000080 RID: 128
		protected AspNetPager AspNetPager1;
	}
}
