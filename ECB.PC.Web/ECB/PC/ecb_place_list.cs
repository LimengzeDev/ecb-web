using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000045 RID: 69
	public class ecb_place_list : AdminCommonJC
	{
		// Token: 0x060001A4 RID: 420 RVA: 0x0001EFA8 File Offset: 0x0001D1A8
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.bindDrop();
				this.Bind();
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0001EFD4 File Offset: 0x0001D1D4
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "dbo.ecb_place a LEFT JOIN dbo.ecb_place_category b ON (a.CategoryCode=b.CategoryCode) ";
			string showField = "a.Id,Code,Name,ShortName,Location,CategoryName,a.SortID,b.CategoryCode";
			string orderField = " a.SortID DESC";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0001F048 File Offset: 0x0001D248
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'");
			bool flag = this.txtSearch.Text.Trim() != "";
			if (flag)
			{
				bool flag2 = this.ddlNameType.SelectedValue == "1";
				if (flag2)
				{
					stringBuilder.AppendFormat(" AND charindex('{0}',a.Name)>0", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
				}
				else
				{
					bool flag3 = this.ddlNameType.SelectedValue == "2";
					if (flag3)
					{
						stringBuilder.AppendFormat(" and charindex('{0}',a.ShortName)>0", this.txtSearch.Text.Trim().Trim());
					}
				}
			}
			bool flag4 = this.dropType.SelectedValue != "-1";
			if (flag4)
			{
				stringBuilder.AppendFormat(" and b.CategoryCode={0}", this.dropType.SelectedValue.Trim());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0001F160 File Offset: 0x0001D360
		private void bindDrop()
		{
			DataTable dataSource = this.bll_place_category.GetAllList().Tables[0];
			this.dropType.DataSource = dataSource;
			this.dropType.DataValueField = "CategoryCode";
			this.dropType.DataTextField = "CategoryName";
			this.dropType.DataBind();
			this.dropType.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0001F1E1 File Offset: 0x0001D3E1
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0001F1E1 File Offset: 0x0001D3E1
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0001F1EC File Offset: 0x0001D3EC
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null && checkBox.Checked;
				if (flag)
				{
					Guid guid = new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString());
					YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
					bool flag2 = curTerm != null;
					if (flag2)
					{
						ECB.PC.BLL.ecb_ClassBrands ecb_ClassBrands = new ECB.PC.BLL.ecb_ClassBrands();
						string[] array = new string[5];
						array[0] = "PlaceId='";
						int num = 1;
						Guid guid2 = guid;
						array[num] = guid2.ToString();
						array[2] = "' and ClassId in (select ID from JC_ClassInfos where  SchoolYear='";
						array[3] = curTerm.SchoolYear;
						array[4] = "') ";
						bool flag3;
						if (ecb_ClassBrands.GetRecordCount(string.Concat(array)) <= 0)
						{
							ECB.PC.BLL.ecb_TimeTable ecb_TimeTable = new ECB.PC.BLL.ecb_TimeTable();
							string[] array2 = new string[5];
							array2[0] = "PlaceId='";
							int num2 = 1;
							guid2 = guid;
							array2[num2] = guid2.ToString();
							array2[2] = "'  and ClassId in (select ID from JC_ClassInfos where  SchoolYear='";
							array2[3] = curTerm.SchoolYear;
							array2[4] = "') ";
							flag3 = (ecb_TimeTable.GetRecordCount(string.Concat(array2)) > 0);
						}
						else
						{
							flag3 = true;
						}
						bool flag4 = flag3;
						if (flag4)
						{
							MessageBox.ResponseScript(this, "showMessage('false','存在相关关联数据，不允许删除！',0)");
						}
						else
						{
							this.model_place = this.bll_place.GetModel(guid);
							bool flag5 = this.model_place != null;
							if (flag5)
							{
								bool flag6 = this.bll_place.Delete(guid);
								if (flag6)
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
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','不存在学期配置！',0)");
					}
				}
			}
			MessageBox.ResponseScript(this, "layer.msg('删除成功')");
			this.Bind();
		}

		// Token: 0x040003AA RID: 938
		private ECB.PC.Model.ecb_place model_place = new ECB.PC.Model.ecb_place();

		// Token: 0x040003AB RID: 939
		private ECB.PC.BLL.ecb_place bll_place = new ECB.PC.BLL.ecb_place();

		// Token: 0x040003AC RID: 940
		private ECB.PC.Model.ecb_place_category model_place_category = new ECB.PC.Model.ecb_place_category();

		// Token: 0x040003AD RID: 941
		private ECB.PC.BLL.ecb_place_category bll_place_category = new ECB.PC.BLL.ecb_place_category();

		// Token: 0x040003AE RID: 942
		protected HtmlForm form1;

		// Token: 0x040003AF RID: 943
		protected Panel PnlList1;

		// Token: 0x040003B0 RID: 944
		protected Panel pnlAdminMB;

		// Token: 0x040003B1 RID: 945
		protected Panel pnlMb;

		// Token: 0x040003B2 RID: 946
		protected DropDownList dropType;

		// Token: 0x040003B3 RID: 947
		protected DropDownList ddlNameType;

		// Token: 0x040003B4 RID: 948
		protected TextBox txtSearch;

		// Token: 0x040003B5 RID: 949
		protected Button btnSearch;

		// Token: 0x040003B6 RID: 950
		protected HtmlInputButton btnAdd;

		// Token: 0x040003B7 RID: 951
		protected Button btnDelete;

		// Token: 0x040003B8 RID: 952
		protected GridView gvData;

		// Token: 0x040003B9 RID: 953
		protected Panel pnlPage;

		// Token: 0x040003BA RID: 954
		protected AspNetPager AspNetPager1;
	}
}
