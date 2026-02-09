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

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000024 RID: 36
	public class ecb_FunctionSubject_list1 : AdminCommonJC
	{
		// Token: 0x060000C1 RID: 193 RVA: 0x000105F8 File Offset: 0x0000E7F8
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Bind();
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0001061C File Offset: 0x0000E81C
		public void Bind()
		{
			string where = this.GetWhere();
			string text = " ecb_FunctionRoom ";
			string showField = " * ";
			string orderField = " ID";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00010694 File Offset: 0x0000E894
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnId =" + base.modelAreaUser.ColumnID.ToString());
			bool flag = !string.IsNullOrEmpty(this.txtSearch.Text.Trim());
			if (flag)
			{
				stringBuilder.AppendFormat(" AND (CHARINDEX('{0}',RoomName)>0 OR CHARINDEX('{0}',RoomAddress)>0) ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0001070E File Offset: 0x0000E90E
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0001070E File Offset: 0x0000E90E
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00010718 File Offset: 0x0000E918
		protected void btnDel_Click(object sender, EventArgs e)
		{
			bool flag = this.bllFunctionSubject.Delete(new Guid(this.hidId.Value));
			if (flag)
			{
				MessageBox.ResponseScript(this, "showMessage('true','删除成功！',1)");
				this.Bind();
			}
			else
			{
				MessageBox.ResponseScript(this, "showMessage('false','删除失败！',0)");
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0001076C File Offset: 0x0000E96C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.modelRoom = this.bllRoom.GetModel(new Guid(dataRowView["Id"].ToString()));
				bool flag2 = this.modelRoom != null;
				if (flag2)
				{
					HyperLink hyperLink = (HyperLink)e.Row.FindControl("lbDel");
					HyperLink hyperLink2 = (HyperLink)e.Row.FindControl("lnkEdit");
					Label label = (Label)e.Row.FindControl("lblSubject");
					label.Text = "无";
					Label label2 = (Label)e.Row.FindControl("lblClass");
					label2.Text = "无";
					string a = "";
					DataTable dataTable = new ECB.PC.BLL.ecb_FunctionSubject().GetList(string.Concat(new string[]
					{
						" RoomId ='",
						this.modelRoom.ID.ToString(),
						"' AND EndTime>='",
						DateTime.Now.ToString(),
						"'  "
					})).Tables[0];
					bool flag3 = dataTable.Rows.Count > 0;
					if (flag3)
					{
						hyperLink.Attributes.Add("FunctionSubjectId", dataTable.Rows[0]["ID"].ToString());
						a = dataTable.Rows[0]["CreateUserId"].ToString();
						DataTable dataTable2 = new Site_Dictionary().GetList("DictTypeId=28 AND DictValue='" + dataTable.Rows[0]["SubjectCode"].ToString() + "'").Tables[0];
						bool flag4 = dataTable2.Rows.Count > 0;
						if (flag4)
						{
							label.Text = dataTable2.Rows[0]["DictText"].ToString();
						}
						else
						{
							bool flag5 = dataTable.Rows[0]["SubjectCode"].ToString() == "CM";
							if (flag5)
							{
								label.Text = "班会";
							}
						}
						ECB.PC.Model.JC_ClassInfos model = new ECB.PC.BLL.JC_ClassInfos().GetModel(new Guid(dataTable.Rows[0]["ClassId"].ToString()));
						bool flag6 = model != null;
						if (flag6)
						{
							label2.Text = model.ClassName;
						}
					}
					bool flag7 = label.Text == "无" && label2.Text == "无";
					if (flag7)
					{
						hyperLink.Visible = false;
					}
					bool flag8 = label.Text != "无" && label2.Text != "无";
					if (flag8)
					{
						hyperLink2.Visible = false;
						bool flag9 = a != base.UserId;
						if (flag9)
						{
							hyperLink.Visible = false;
						}
					}
				}
			}
		}

		// Token: 0x040001E5 RID: 485
		private ECB.PC.BLL.ecb_ClassBrands bllClassBrande = new ECB.PC.BLL.ecb_ClassBrands();

		// Token: 0x040001E6 RID: 486
		private ECB.PC.Model.ecb_ClassBrands modelClassBrande = new ECB.PC.Model.ecb_ClassBrands();

		// Token: 0x040001E7 RID: 487
		private ECB.PC.BLL.ecb_FunctionSubject bllFunctionSubject = new ECB.PC.BLL.ecb_FunctionSubject();

		// Token: 0x040001E8 RID: 488
		private ECB.PC.Model.ecb_FunctionRoom modelRoom = new ECB.PC.Model.ecb_FunctionRoom();

		// Token: 0x040001E9 RID: 489
		private ECB.PC.BLL.ecb_FunctionRoom bllRoom = new ECB.PC.BLL.ecb_FunctionRoom();

		// Token: 0x040001EA RID: 490
		protected HtmlForm form1;

		// Token: 0x040001EB RID: 491
		protected Panel pnlButtons;

		// Token: 0x040001EC RID: 492
		protected TextBox txtSearch;

		// Token: 0x040001ED RID: 493
		protected Button btnSearch;

		// Token: 0x040001EE RID: 494
		protected Button btnDel;

		// Token: 0x040001EF RID: 495
		protected HiddenField hidId;

		// Token: 0x040001F0 RID: 496
		protected GridView gvInfo;

		// Token: 0x040001F1 RID: 497
		protected Panel pnlPage;

		// Token: 0x040001F2 RID: 498
		protected AspNetPager AspNetPager1;
	}
}
