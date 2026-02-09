using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000048 RID: 72
	public class WX_QY_Info_list : AdminCommonJC
	{
		// Token: 0x060001A7 RID: 423 RVA: 0x0001D240 File Offset: 0x0001B440
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0001D26C File Offset: 0x0001B46C
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			if (base.RoleList.Contains("QyAdmin"))
			{
				this.btnDel.Visible = false;
				this.btnAdd.Visible = false;
			}
			this.gvInfo.Columns[0].Visible = (this.chkAll1.Visible = this.btnDel.Visible);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0001D2E8 File Offset: 0x0001B4E8
		private void Bind()
		{
			this.AspNetPager1.RecordCount = new ZB_QY_Info().GetRecordCount(this.GetWhere().ToString());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("ZB_QY_Info ", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere().ToString(), "SetupTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0001D368 File Offset: 0x0001B568
		private StringBuilder GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnId=" + base.modelAreaUser.ColumnID);
			if (base.RoleList.Contains("QyAdmin"))
			{
				stringBuilder.Append(" AND UserId='" + base.UserId + "'");
				this.pnlSelect.Visible = (this.pnlBottom.Visible = false);
				this.gvInfo.Columns[0].Visible = false;
				this.AspNetPager1.Visible = false;
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				string selectedValue = this.ddlType.SelectedValue;
				if (selectedValue != null)
				{
					if (!(selectedValue == "1"))
					{
						if (!(selectedValue == "2"))
						{
							if (!(selectedValue == "3"))
							{
								if (selectedValue == "4")
								{
									stringBuilder.AppendFormat(" AND CHARINDEX('{0}',CompanyType)>0", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
								}
							}
							else
							{
								stringBuilder.AppendFormat(" AND CHARINDEX('{0}',CompanyPhone)>0", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
							}
						}
						else
						{
							stringBuilder.AppendFormat(" AND CHARINDEX('{0}',CompanyManager)>0", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
						}
					}
					else
					{
						stringBuilder.AppendFormat(" AND CHARINDEX('{0}',CompanyName)>0", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
					}
				}
			}
			return stringBuilder;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0001D50C File Offset: 0x0001B70C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0001D516 File Offset: 0x0001B716
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0001D520 File Offset: 0x0001B720
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("chkItem1") as CheckBox;
				if (checkBox != null && checkBox.Checked)
				{
					if (new ZB_QY_User().GetRecordCount("CompanyId=" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0]) > 0)
					{
						num++;
					}
					else
					{
						new ZB_QY_Info().Delete(int.Parse(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
						new aspnet_Users().Delete(AdminCommonJC.ApplicationName, new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][1].ToString()));
					}
				}
			}
			this.Bind();
			if (num == 1)
			{
				MessageBox.Show(this, "删除失败：该企业存在维修员!");
			}
			else if (num == 2)
			{
				MessageBox.Show(this, "删除失败：有" + num + "家企业存在维修员!");
			}
		}

		// Token: 0x040003D6 RID: 982
		protected HtmlForm form1;

		// Token: 0x040003D7 RID: 983
		protected Panel pnlSelect;

		// Token: 0x040003D8 RID: 984
		protected DropDownList ddlType;

		// Token: 0x040003D9 RID: 985
		protected TextBox txtKeywords;

		// Token: 0x040003DA RID: 986
		protected Button btnSearch;

		// Token: 0x040003DB RID: 987
		protected GridView gvInfo;

		// Token: 0x040003DC RID: 988
		protected AspNetPager AspNetPager1;

		// Token: 0x040003DD RID: 989
		protected Panel pnlBottom;

		// Token: 0x040003DE RID: 990
		protected CheckBox chkAll1;

		// Token: 0x040003DF RID: 991
		protected Button btnDel;

		// Token: 0x040003E0 RID: 992
		protected HtmlInputButton btnAdd;
	}
}
