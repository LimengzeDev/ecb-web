using System;
using System.Data;
using System.Linq;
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

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000015 RID: 21
	public class ecb_class_honor_list : AdminCommonJC
	{
		// Token: 0x06000065 RID: 101 RVA: 0x00009DC8 File Offset: 0x00007FC8
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class.UserId = base.UserId;
				this.Area_Class.RoleLevel = base.RoleLevel;
				this.Area_Class.IsTermEnable = false;
				this.Bind();
				this.DropDictionarye();
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00009E3C File Offset: 0x0000803C
		public string getImage(string Value)
		{
			string result = "false";
			bool flag = Value == "1";
			if (flag)
			{
				result = "true";
			}
			return result;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00009E6C File Offset: 0x0000806C
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "dbo.ecb_class_honor a LEFT JOIN Site_Dictionary b ON a.TypeCode=b.DictValue AND b.DictTypeId=20 LEFT JOIN Site_Dictionary c ON a.LeveCode=c.DictValue AND c.DictTypeId=22 LEFT JOIN Site_Dictionary d ON a.RankCode=d.DictValue AND d.DictTypeId=23 left join JC_ClassInfos e on a.ClassId=e.ID";
			string showField = "a.ID,a.AwardsName,a.AwardsDesc,a.AwardsDate,a.is_show,a.is_top,b.DictText AS TypeName,c.DictText AS LeveName,d.DictText AS RankName,ClassName";
			string orderField = " CreatDate";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00009EE0 File Offset: 0x000080E0
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			bool flag = !base.RoleLevel.Contains(4.ToString());
			if (flag)
			{
				stringBuilder.AppendFormat(" AND (ClassId IN (SELECT ID FROM dbo.JC_ClassInfos WHERE TeacherNo='{0}') OR ClassId IN (SELECT ClassID FROM dbo.JC_Subjects WHERE TeacherNo='{0}'))", base.UserName);
			}
			else
			{
				stringBuilder.AppendFormat(" AND a.ColumnPath like '{0}%'", base.modelAreaUser.ColumnPath);
			}
			bool flag2 = !string.IsNullOrEmpty(this.Area_Class.ClassId);
			if (flag2)
			{
				stringBuilder.AppendFormat(" and  ClassId='{0}'", this.Area_Class.ClassId);
			}
			bool flag3 = this.txtSearch.Text.Trim() != "";
			if (flag3)
			{
				stringBuilder.AppendFormat(" AND a.AwardsName like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			bool flag4 = this.dropType.SelectedValue != "";
			if (flag4)
			{
				stringBuilder.AppendFormat(" and a.TypeCode={0}", this.dropType.SelectedValue.Trim());
			}
			bool flag5 = this.dropLeve.SelectedValue != "";
			if (flag5)
			{
				stringBuilder.AppendFormat(" and a.LeveCode={0}", this.dropLeve.SelectedValue.Trim());
			}
			bool flag6 = this.dropRank.SelectedValue != "";
			if (flag6)
			{
				stringBuilder.AppendFormat(" and a.RankCode={0}", this.dropRank.SelectedValue.Trim());
			}
			DateTime minValue = DateTime.MinValue;
			bool flag7 = DateTime.TryParse(this.txtStart.Text, out minValue);
			if (flag7)
			{
				stringBuilder.AppendFormat(" and a.AwardsDate>='{0}'", minValue);
			}
			bool flag8 = DateTime.TryParse(this.txtEnd.Text, out minValue);
			if (flag8)
			{
				stringBuilder.AppendFormat(" and a.AwardsDate < '" + minValue.AddDays(1.0).ToString() + "' ", new object[0]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000A0F0 File Offset: 0x000082F0
		private void DropDictionarye()
		{
			DataTable dataTable = new Site_DictType().GetAllList().Tables[0];
			DataTable dt = new Site_Dictionary().GetAllList().Tables[0];
			dataTable.DefaultView.RowFilter = "DictTypeNo='JSHJLB'";
			bool flag = dataTable.DefaultView.Count > 0;
			if (flag)
			{
				GetRecordByPageOrder.BindDropDownList(this.dropType, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择类别", "");
			}
			dataTable.DefaultView.RowFilter = "DictTypeNo='JB'";
			bool flag2 = dataTable.DefaultView.Count > 0;
			if (flag2)
			{
				GetRecordByPageOrder.BindDropDownList(this.dropLeve, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择级别", "");
			}
			dataTable.DefaultView.RowFilter = "DictTypeNo='JLDJ'";
			bool flag3 = dataTable.DefaultView.Count > 0;
			if (flag3)
			{
				GetRecordByPageOrder.BindDropDownList(this.dropRank, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择等级", "");
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000A24F File Offset: 0x0000844F
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000A24F File Offset: 0x0000844F
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600006C RID: 108 RVA: 0x0000A25C File Offset: 0x0000845C
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null && checkBox.Checked;
				if (flag)
				{
					Guid id = Guid.Parse(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.modelhonor = this.bllhonor.GetModel(id);
					bool flag2 = this.modelhonor != null;
					if (flag2)
					{
						bool flag3 = this.bllhonor.Delete(id) && this.bllachhonor.Delete(this.modelhonor.ID);
						if (flag3)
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

		// Token: 0x0600006D RID: 109 RVA: 0x0000A388 File Offset: 0x00008588
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				this.modelhonor = this.bllhonor.GetModel(Guid.Parse(dataRowView["Id"].ToString()));
				bool flag2 = this.modelhonor != null && !string.IsNullOrEmpty(this.modelhonor.AwardsDate.ToString());
				if (flag2)
				{
					Label label = (Label)e.Row.FindControl("lblSchoolYear");
					label.Text = this.modelhonor.AwardsDate.Value.ToString("yyyy-MM-dd");
				}
			}
		}

		// Token: 0x04000110 RID: 272
		private ECB.PC.Model.ecb_class_honor modelhonor = new ECB.PC.Model.ecb_class_honor();

		// Token: 0x04000111 RID: 273
		private ECB.PC.BLL.ecb_class_honor bllhonor = new ECB.PC.BLL.ecb_class_honor();

		// Token: 0x04000112 RID: 274
		private ECB.PC.BLL.ecb_class_honor_attachement bllachhonor = new ECB.PC.BLL.ecb_class_honor_attachement();

		// Token: 0x04000113 RID: 275
		protected HtmlForm form1;

		// Token: 0x04000114 RID: 276
		protected Panel PnlList1;

		// Token: 0x04000115 RID: 277
		protected Panel pnlAdminMB;

		// Token: 0x04000116 RID: 278
		protected Panel pnlMb;

		// Token: 0x04000117 RID: 279
		protected Area_Class Area_Class;

		// Token: 0x04000118 RID: 280
		protected DropDownList dropType;

		// Token: 0x04000119 RID: 281
		protected DropDownList dropLeve;

		// Token: 0x0400011A RID: 282
		protected DropDownList dropRank;

		// Token: 0x0400011B RID: 283
		protected TextBox txtStart;

		// Token: 0x0400011C RID: 284
		protected TextBox txtEnd;

		// Token: 0x0400011D RID: 285
		protected TextBox txtSearch;

		// Token: 0x0400011E RID: 286
		protected Button btnSearch;

		// Token: 0x0400011F RID: 287
		protected HtmlInputButton btnAdd;

		// Token: 0x04000120 RID: 288
		protected Button btnDelete;

		// Token: 0x04000121 RID: 289
		protected GridView gvData;

		// Token: 0x04000122 RID: 290
		protected Panel pnlPage;

		// Token: 0x04000123 RID: 291
		protected AspNetPager AspNetPager1;
	}
}
