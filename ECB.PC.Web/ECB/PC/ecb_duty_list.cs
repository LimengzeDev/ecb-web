using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200001A RID: 26
	public class ecb_duty_list : AdminCommonJC
	{
		// Token: 0x06000089 RID: 137 RVA: 0x0000C380 File Offset: 0x0000A580
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Bind();
				this.gvData.Columns[7].Visible = false;
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000C3D4 File Offset: 0x0000A5D4
		private void Bind()
		{
			string where = this.GetWhere();
			string tblName = " ecb_Duty a LEFT JOIN dbo.JC_GradeInfos b ON a.GradeId=b.ID LEFT JOIN dbo.JC_ClassInfos c ON a.ClassId=c.ID ";
			string showField = " DISTINCT a.GradeId,a.ClassId, DutyTime,Arrange,ArrangeTime,b.OrderId bOrderId,c.OrderId cOrderId";
			string orderField = " a.DutyTime DESC, bOrderId,cOrderId ";
			this.AspNetPager1.RecordCount = this.bll_Duty.GetRecordCount(" a LEFT JOIN dbo.JC_GradeInfos b ON a.GradeId=b.ID ", where + " GROUP BY ClassId,DutyTime");
			this.gvData.DataSource = this.bll_Duty.GetList(tblName, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000C460 File Offset: 0x0000A660
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" 1=1");
			stringBuilder.AppendFormat(" and  b.SchoolYear='{0}'", new YunEdu.BLL.JC_TermInfos().GetCurTerm(this.Area_Class1.CurrentColumnId.Value).SchoolYear);
			bool flag = !string.IsNullOrEmpty(this.Area_Class1.ClassId);
			if (flag)
			{
				stringBuilder.AppendFormat(" and a.ClassId='{0}'", this.Area_Class1.ClassId);
			}
			else
			{
				bool flag2 = !string.IsNullOrEmpty(this.Area_Class1.GradeId);
				if (flag2)
				{
					stringBuilder.AppendFormat(" and a.GradeId='{0}'", this.Area_Class1.GradeId);
				}
				else
				{
					bool flag3 = !string.IsNullOrEmpty(this.Area_Class1.CurrentColumnPath);
					if (flag3)
					{
						stringBuilder.AppendFormat(" and a.ColumnId={0}", this.Area_Class1.CurrentColumnId);
					}
					else
					{
						stringBuilder.AppendFormat(" and a.ColumnId={0}", base.modelAreaUser.ColumnID);
					}
				}
			}
			bool flag4 = !string.IsNullOrEmpty(this.txtDate.Text.Trim());
			if (flag4)
			{
				stringBuilder.AppendFormat(" AND a.DutyTime = '{0}'", DataSecurity.FilteSQLStrAll(this.txtDate.Text.Trim()));
			}
			bool flag5 = !string.IsNullOrEmpty(this.txtSearch.Text.Trim());
			if (flag5)
			{
				stringBuilder.AppendFormat(" AND a.StudentId IN (SELECT ID FROM dbo.JC_StudentInfos WHERE charindex('{0}',StudentName)>0 )", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000C5F3 File Offset: 0x0000A7F3
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000C600 File Offset: 0x0000A800
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_Duty = this.bll_Duty.GetModel(Convert.ToDateTime(dataRowView["DutyTime"].ToString()), new Guid(dataRowView["ClassId"].ToString()));
				bool flag2 = this.model_Duty != null;
				if (flag2)
				{
					YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(this.model_Duty.GradeId);
					bool flag3 = model != null;
					if (flag3)
					{
						Label label = (Label)e.Row.FindControl("lblGrade");
						label.Text = model.GradeName;
					}
					YunEdu.Model.JC_ClassInfos model2 = new YunEdu.BLL.JC_ClassInfos().GetModel(this.model_Duty.ClassId);
					bool flag4 = model2 != null;
					if (flag4)
					{
						Label label2 = (Label)e.Row.FindControl("lblClass");
						label2.Text = model2.ClassName;
					}
					string text = "";
					DataTable dataTable = this.bll_Duty.GetList(Convert.ToDateTime(dataRowView["DutyTime"].ToString()), new Guid(dataRowView["ClassId"].ToString())).Tables[0];
					bool flag5 = dataTable != null && dataTable.Rows.Count > 0;
					if (flag5)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							bool flag6 = !string.IsNullOrEmpty(dataRow["StudentName"].ToString());
							if (flag6)
							{
								text = text + dataRow["StudentName"].ToString() + "，";
							}
						}
						bool flag7 = text != "";
						if (flag7)
						{
							text = text.Substring(0, text.Length - 1);
							Label label3 = (Label)e.Row.FindControl("lblStudent");
							label3.Text = text;
						}
					}
				}
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbDel");
				linkButton.Attributes.Add("onclick", "javascript:return confirm('该操作不可恢复!是否确定删除！');");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
				bool flag8 = Convert.ToDateTime(dataRowView["DutyTime"].ToString()).AddDays(1.0) < DateTime.Now;
				if (flag8)
				{
					linkButton.Visible = (hyperLink.Visible = false);
				}
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000C5F3 File Offset: 0x0000A7F3
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000C8EC File Offset: 0x0000AAEC
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			bool flag = e.CommandName == "Del";
			if (flag)
			{
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
				DateTime dutyDate = Convert.ToDateTime(this.gvData.DataKeys[gridViewRow.RowIndex].Value.ToString());
				Label label = (Label)gridViewRow.Cells[7].FindControl("lbl");
				Guid classId = new Guid(label.Text);
				bool flag2 = this.bll_Duty.Delete(dutyDate, classId);
				if (flag2)
				{
					this.Bind();
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','删除失败！',0)");
				}
			}
		}

		// Token: 0x04000168 RID: 360
		private ECB.PC.Model.ecb_Duty model_Duty = new ECB.PC.Model.ecb_Duty();

		// Token: 0x04000169 RID: 361
		private ECB.PC.BLL.ecb_Duty bll_Duty = new ECB.PC.BLL.ecb_Duty();

		// Token: 0x0400016A RID: 362
		protected HtmlForm form1;

		// Token: 0x0400016B RID: 363
		protected Panel pnlAdminMB;

		// Token: 0x0400016C RID: 364
		protected Panel pnlMb;

		// Token: 0x0400016D RID: 365
		protected Area_Class Area_Class1;

		// Token: 0x0400016E RID: 366
		protected TextBox txtDate;

		// Token: 0x0400016F RID: 367
		protected TextBox txtSearch;

		// Token: 0x04000170 RID: 368
		protected Button btnSearch;

		// Token: 0x04000171 RID: 369
		protected HtmlInputButton btnAdd;

		// Token: 0x04000172 RID: 370
		protected GridView gvData;

		// Token: 0x04000173 RID: 371
		protected Panel pnlPage;

		// Token: 0x04000174 RID: 372
		protected AspNetPager AspNetPager1;
	}
}
