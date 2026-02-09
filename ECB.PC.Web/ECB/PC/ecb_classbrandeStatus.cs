using System;
using System.Data;
using System.Linq;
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
	// Token: 0x02000007 RID: 7
	public class ecb_classbrandeStatus : AdminCommonJC
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00003514 File Offset: 0x00001714
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class.UserId = base.UserId;
			this.Area_Class.RoleLevel = base.RoleLevel;
			this.Area_Class.IsTermEnable = false;
			bool flag = !base.IsPostBack;
			if (flag)
			{
				bool flag2 = !base.RoleLevel.Contains(4.ToString());
				if (flag2)
				{
					this.isSchoolAdmin = "0";
				}
				this.Bind();
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000035A8 File Offset: 0x000017A8
		private void Bind()
		{
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("dbo.ecb_classbrands a left join JC_ClassInfos b on a.ClassId=b.ID LEFT JOIN dbo.ecb_FunctionRoom c ON a.PlaceId=c.PlaceId LEFT JOIN dbo.ecb_loupai_info d ON a.PlaceId=d.PlaceId", this.strWhere(), null);
			DataTable dataSource = GetRecordByPageOrder.GetList("dbo.ecb_classbrands a left join JC_ClassInfos b on a.ClassId=b.ID LEFT JOIN dbo.ecb_FunctionRoom c ON a.PlaceId=c.PlaceId LEFT JOIN dbo.ecb_loupai_info d ON a.PlaceId=d.PlaceId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,CASE WHEN b.ID IS NOT NULL THEN b.ClassName WHEN c.ID IS NOT NULL THEN RoomName WHEN d.ID IS NOT NULL THEN d.Name END 'BrandeName'", this.strWhere(), "  b.OrderId,c.RoomName,d.Name,SeriaNo", null).Tables[0];
			this.rtClassBrandeList.DataSource = dataSource;
			this.rtClassBrandeList.DataBind();
			DataTable dataTable = this.bllClassBrande.GetBrandsList("dbo.ecb_classbrands a left join JC_ClassInfos b on a.ClassId=b.ID LEFT JOIN dbo.ecb_FunctionRoom c ON a.PlaceId=c.PlaceId LEFT JOIN dbo.ecb_loupai_info d ON a.PlaceId=d.PlaceId", this.strWhere()).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.SeriaNo = this.SeriaNo + dataRow["SeriaNo"].ToString() + "|";
			}
			bool flag = !string.IsNullOrEmpty(this.SeriaNo);
			if (flag)
			{
				this.SeriaNo = this.SeriaNo.Substring(0, this.SeriaNo.Length - 1);
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000036F4 File Offset: 0x000018F4
		private string strWhere()
		{
			string text = "  a.ColumnPath+'|' like '" + this.Area_Class.CurrentColumnPath + "|%'   AND BrandsType<4";
			bool flag = !base.RoleLevel.Contains(4.ToString());
			if (flag)
			{
				int num = 1;
				DataTable dataTable = new YunEdu.BLL.JC_ClassInfos().GetList("TeacherNo='" + base.UserName + "'", "*", "OrderId").Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					bool flag2 = num == 1;
					if (flag2)
					{
						text += " AND ( 1=2";
					}
					text = text + " OR ClassId='" + dataRow["ID"].ToString() + "'";
					bool flag3 = num == dataTable.Rows.Count;
					if (flag3)
					{
						text += ")";
					}
					num++;
				}
			}
			bool flag4 = !string.IsNullOrEmpty(this.hidClassId.Value);
			if (flag4)
			{
				text = text + " and a.ClassId='" + this.hidClassId.Value + "' ";
			}
			bool flag5 = this.ddlBrandsType.SelectedValue != "-1";
			if (flag5)
			{
				text = text + " AND BrandsType = '" + this.ddlBrandsType.SelectedValue + "'";
			}
			bool flag6 = !string.IsNullOrEmpty(this.txtSearch.Text.Trim());
			if (flag6)
			{
				bool flag7 = this.ddlBrandsType.SelectedValue == "1";
				if (flag7)
				{
					text += string.Format(" AND ( ClassName like '%{0}%' OR  charindex('{0}',SeriaNo)>0) ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
				}
				else
				{
					bool flag8 = this.ddlBrandsType.SelectedValue == "2";
					if (flag8)
					{
						text += string.Format(" AND (  RoomName like '%{0}%' OR  charindex('{0}',SeriaNo)>0) ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
					}
					else
					{
						bool flag9 = this.ddlBrandsType.SelectedValue == "3";
						if (flag9)
						{
							text += string.Format(" AND (  d.Name like '%{0}%'  OR  charindex('{0}',SeriaNo)>0) ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
						}
						else
						{
							text += string.Format(" AND charindex('{0}',SeriaNo)>0 ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000039BC File Offset: 0x00001BBC
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
			MessageBox.ResponseScript(this, " WebSorkct();");
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000039BC File Offset: 0x00001BBC
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
			MessageBox.ResponseScript(this, " WebSorkct();");
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000039D4 File Offset: 0x00001BD4
		protected void btnDel_Click(object sender, EventArgs e)
		{
			bool flag = this.bllClassBrande.Delete(new Guid(this.hidId.Value));
			if (flag)
			{
				MessageBox.ResponseScript(this, " showMessage('true','删除成功！',1)");
				DataTable dataTable = this.bllClassBrande.GetList("ColumnPath+'|' like '" + base.modelAreaUser.ColumnPath + "|%' AND BrandsType<4").Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.SeriaNo = this.SeriaNo + dataRow["SeriaNo"].ToString() + "|";
				}
				bool flag2 = !string.IsNullOrEmpty(this.SeriaNo);
				if (flag2)
				{
					this.SeriaNo = this.SeriaNo.Substring(0, this.SeriaNo.Length - 1);
				}
				this.Bind();
				MessageBox.ResponseScript(this, " WebSorkct();");
			}
			else
			{
				MessageBox.ResponseScript(this, "showMessage('false','删除失败！',0)");
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003B10 File Offset: 0x00001D10
		protected void btnTest_Click(object sender, EventArgs e)
		{
			this.modelClassBrande = this.bllClassBrande.GetModel(new Guid(this.hidId.Value));
			bool flag = this.modelClassBrande != null;
			if (flag)
			{
				int? isTest = this.modelClassBrande.IsTest;
				int num = 1;
				bool flag2 = isTest.GetValueOrDefault() == num & isTest != null;
				if (flag2)
				{
					this.modelClassBrande.IsTest = new int?(0);
				}
				else
				{
					this.modelClassBrande.IsTest = new int?(1);
				}
				this.bllClassBrande.Update(this.modelClassBrande);
				this.Bind();
				MessageBox.ResponseScript(this, "layer.msg('操作成功')");
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003BC4 File Offset: 0x00001DC4
		protected void rtClassBrandeList_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			bool flag = e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem;
			if (flag)
			{
				DataRowView dataRowView = (DataRowView)e.Item.DataItem;
				HyperLink hyperLink = e.Item.FindControl("lbTest") as HyperLink;
				this.modelClassBrande = this.bllClassBrande.GetModel(new Guid(dataRowView["id"].ToString()));
				bool flag2 = this.modelClassBrande != null;
				if (flag2)
				{
					int? isTest = this.modelClassBrande.IsTest;
					int num = 1;
					bool flag3 = isTest.GetValueOrDefault() == num & isTest != null;
					if (flag3)
					{
						hyperLink.Text = "测试使用";
					}
					else
					{
						hyperLink.Text = "正式使用";
					}
				}
				bool flag4 = !base.RoleLevel.Contains(1.ToString());
				if (flag4)
				{
					hyperLink.Visible = false;
				}
			}
		}

		// Token: 0x04000037 RID: 55
		public string isSchoolAdmin = "1";

		// Token: 0x04000038 RID: 56
		private ECB.PC.BLL.ecb_ClassBrands bllClassBrande = new ECB.PC.BLL.ecb_ClassBrands();

		// Token: 0x04000039 RID: 57
		private ECB.PC.Model.ecb_ClassBrands modelClassBrande = new ECB.PC.Model.ecb_ClassBrands();

		// Token: 0x0400003A RID: 58
		public Guid Id = Guid.Empty;

		// Token: 0x0400003B RID: 59
		public string SeriaNo = "";

		// Token: 0x0400003C RID: 60
		protected HtmlForm form1;

		// Token: 0x0400003D RID: 61
		protected Panel pnlButtons;

		// Token: 0x0400003E RID: 62
		protected Area_Class Area_Class;

		// Token: 0x0400003F RID: 63
		protected HiddenField hidClassId;

		// Token: 0x04000040 RID: 64
		protected DropDownList ddlBrandsType;

		// Token: 0x04000041 RID: 65
		protected TextBox txtSearch;

		// Token: 0x04000042 RID: 66
		protected Button btnSearch;

		// Token: 0x04000043 RID: 67
		protected Button btnDel;

		// Token: 0x04000044 RID: 68
		protected Button btnTest;

		// Token: 0x04000045 RID: 69
		protected HiddenField hidId;

		// Token: 0x04000046 RID: 70
		protected Repeater rtClassBrandeList;

		// Token: 0x04000047 RID: 71
		protected Panel pnlPage;

		// Token: 0x04000048 RID: 72
		protected AspNetPager AspNetPager1;
	}
}
