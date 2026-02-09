using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using Wuqi.Webdiyer;
using YunEdu.BLL;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000009 RID: 9
	public class ecb_class_honor_list : Page
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00004EE8 File Offset: 0x000030E8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
				this.DropDictionarye();
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00004F10 File Offset: 0x00003110
		public string getImage(int Value)
		{
			string result = "false";
			if (Value == 1)
			{
				result = "true";
			}
			return result;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00004F3C File Offset: 0x0000313C
		public string getImageUrl(int Value)
		{
			string result = "false";
			if (Value == 1)
			{
				result = "true";
			}
			return result;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00004F68 File Offset: 0x00003168
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "dbo.ecb_class_honor a LEFT JOIN Site_Dictionary b ON a.TypeCode=b.DictValue AND b.DictTypeId=20 LEFT JOIN Site_Dictionary c ON a.LeveCode=c.DictValue AND c.DictTypeId=22 LEFT JOIN Site_Dictionary d ON a.RankCode=d.DictValue AND d.DictTypeId=23 ";
			string showField = "a.ID,a.AwardsName,a.AwardsDesc,a.AwardsDate,a.is_show,a.is_top,b.DictText AS TypeName,c.DictText AS LeveName,d.DictText AS RankName";
			string orderField = " CreatDate";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00004FDC File Offset: 0x000031DC
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (this.txtSearch.Text.Trim() != "")
			{
				stringBuilder.AppendFormat(" AND a.AwardsName like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			if (this.dropType.SelectedValue != "")
			{
				stringBuilder.AppendFormat(" and a.TypeCode={0}", this.dropType.SelectedValue.Trim());
			}
			if (this.dropLeve.SelectedValue != "")
			{
				stringBuilder.AppendFormat(" and a.LeveCode={0}", this.dropLeve.SelectedValue.Trim());
			}
			if (this.dropRank.SelectedValue != "")
			{
				stringBuilder.AppendFormat(" and a.RankCode={0}", this.dropRank.SelectedValue.Trim());
			}
			DateTime minValue = DateTime.MinValue;
			if (DateTime.TryParse(this.txtStart.Text, out minValue))
			{
				stringBuilder.AppendFormat(" and AwardsDate>='{0}'", minValue);
			}
			if (DateTime.TryParse(this.txtEnd.Text, out minValue))
			{
				stringBuilder.AppendFormat(" and AwardsDate < '" + minValue.AddDays(1.0) + "' ", new object[0]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00005170 File Offset: 0x00003370
		private void DropDictionarye()
		{
			DataTable dataTable = new Site_DictType().GetAllList().Tables[0];
			DataTable dt = new Site_Dictionary().GetAllList().Tables[0];
			dataTable.DefaultView.RowFilter = "DictTypeNo='JSHJLB'";
			if (dataTable.DefaultView.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.dropType, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择类别", "");
			}
			dataTable.DefaultView.RowFilter = "DictTypeNo='JB'";
			if (dataTable.DefaultView.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.dropLeve, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择级别", "");
			}
			dataTable.DefaultView.RowFilter = "DictTypeNo='JLDJ'";
			if (dataTable.DefaultView.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.dropRank, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择等级", "");
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000052D6 File Offset: 0x000034D6
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000052E0 File Offset: 0x000034E0
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000052EC File Offset: 0x000034EC
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = Guid.Parse(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.modelhonor = this.bllhonor.GetModel(id);
					if (this.modelhonor != null)
					{
						if (this.bllhonor.Delete(id) && this.bllachhonor.Delete(this.modelhonor.ID))
						{
							MessageBox.ResponseScript(this, "showMessage('true','删除成功！',1)");
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','删除失败！',0)");
						}
					}
				}
			}
			this.Bind();
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000542C File Offset: 0x0000362C
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				this.modelhonor = this.bllhonor.GetModel(Guid.Parse(dataRowView["Id"].ToString()));
				Label label = (Label)e.Row.FindControl("lblSchoolYear");
				label.Text = this.modelhonor.AwardsDate.Value.ToString("yyyy-MM-dd");
			}
		}

		// Token: 0x04000051 RID: 81
		private ClassBrand.Model.ecb_class_honor modelhonor = new ClassBrand.Model.ecb_class_honor();

		// Token: 0x04000052 RID: 82
		private ClassBrand.BLL.ecb_class_honor bllhonor = new ClassBrand.BLL.ecb_class_honor();

		// Token: 0x04000053 RID: 83
		private ClassBrand.BLL.ecb_class_honor_attachement bllachhonor = new ClassBrand.BLL.ecb_class_honor_attachement();

		// Token: 0x04000054 RID: 84
		protected HtmlForm form1;

		// Token: 0x04000055 RID: 85
		protected Panel PnlList1;

		// Token: 0x04000056 RID: 86
		protected Panel pnlAdminMB;

		// Token: 0x04000057 RID: 87
		protected Panel pnlMb;

		// Token: 0x04000058 RID: 88
		protected DropDownList dropType;

		// Token: 0x04000059 RID: 89
		protected DropDownList dropLeve;

		// Token: 0x0400005A RID: 90
		protected DropDownList dropRank;

		// Token: 0x0400005B RID: 91
		protected TextBox txtStart;

		// Token: 0x0400005C RID: 92
		protected TextBox txtEnd;

		// Token: 0x0400005D RID: 93
		protected TextBox txtSearch;

		// Token: 0x0400005E RID: 94
		protected Button btnSearch;

		// Token: 0x0400005F RID: 95
		protected HtmlInputButton btnAdd;

		// Token: 0x04000060 RID: 96
		protected Button btnDelete;

		// Token: 0x04000061 RID: 97
		protected GridView gvData;

		// Token: 0x04000062 RID: 98
		protected Panel pnlPage;

		// Token: 0x04000063 RID: 99
		protected AspNetPager AspNetPager1;
	}
}
