using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200005E RID: 94
	public class JC_NotePop_list : AdminCommonJC
	{
		// Token: 0x06000241 RID: 577 RVA: 0x0002BE05 File Offset: 0x0002A005
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0002BE18 File Offset: 0x0002A018
		private void BindData()
		{
			base.CheckIsHistory(false);
			string text = "JC_NotePop a left join aspnet_Membership b on a.Creator=b.UserId";
			string showField = "a.*,b.CName";
			string orderField = "a.CreateTime desc";
			string where = this.GetWhere();
			GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0002BE88 File Offset: 0x0002A088
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.ColumnId=" + base.modelAreaUser.ColumnID);
			DateTime minValue = DateTime.MinValue;
			DateTime minValue2 = DateTime.MinValue;
			if (!string.IsNullOrEmpty(this.txtStartTime.Text.Trim()) && DateTime.TryParse(this.txtStartTime.Text.Trim(), out minValue))
			{
				stringBuilder.AppendFormat(" and a.CreateTime>=CAST('{0}' AS DATETIME)", minValue.ToString());
			}
			if (!string.IsNullOrEmpty(this.txtEndTime.Text.Trim()) && DateTime.TryParse(this.txtEndTime.Text.Trim(), out minValue2))
			{
				stringBuilder.AppendFormat(" and a.CreateTime<=CAST('{0}' AS DATETIME)", minValue2.ToString());
			}
			if (!string.IsNullOrEmpty(this.txtKeyword.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and a.NoteContent like '{0}%'", DataSecurity.FilteSQLStr(this.txtKeyword.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0002BF91 File Offset: 0x0002A191
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0002BF99 File Offset: 0x0002A199
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0002BFA4 File Offset: 0x0002A1A4
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = e.Row.FindControl("lblNoteContent") as Label;
				string text = dataRowView["NoteContent"].ToString();
				text = StringHelper.DropHTML(text, 60) + "...";
				label.Text = text;
			}
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0002C014 File Offset: 0x0002A214
		protected void btnDel_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					YunEdu.Model.JC_NotePop model = this.bllNotePop.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (model != null)
					{
						if (model.Creator.ToString().Equals(base.UserId))
						{
							num2++;
							if (!this.bllNotePop.Delete(model.Id))
							{
								num++;
							}
							else
							{
								num3++;
							}
						}
						else
						{
							num4++;
						}
					}
					else
					{
						num++;
					}
				}
			}
			if (num2 == 0 && num4 == 0)
			{
				MessageBox.Show(this, "请选择要删除的记录！");
				return;
			}
			string text = string.Empty;
			if (num == 0)
			{
				text = "成功删除" + num3.ToString() + "条.";
				if (num4 > 0)
				{
					object obj2 = text;
					text = string.Concat(new object[]
					{
						obj2,
						"有",
						num4,
						"条因您不是创建者无法删除！"
					});
				}
				MessageBox.Show(this, text);
			}
			else
			{
				text = string.Concat(new string[]
				{
					"成功删除",
					num3.ToString(),
					"条,",
					num.ToString(),
					"条删除失败！"
				});
				if (num4 > 0)
				{
					object obj3 = text;
					text = string.Concat(new object[]
					{
						obj3,
						"有",
						num4,
						"条因您不是创建者无法删除！"
					});
				}
				MessageBox.Show(this, text);
			}
			this.BindData();
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0002C240 File Offset: 0x0002A440
		protected void btnEnabled_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			int num = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked && this.bllNotePop.SetEnabled(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString())))
				{
					num++;
				}
			}
			if (num > 0)
			{
				MessageBox.Show(this, "启用成功！");
			}
			else
			{
				MessageBox.Show(this, "启用失败！");
			}
			this.BindData();
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0002C318 File Offset: 0x0002A518
		protected void btnDisabled_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			int num = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked && this.bllNotePop.SetDisabled(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString())))
				{
					num++;
				}
			}
			if (num > 0)
			{
				MessageBox.Show(this, "停用成功！");
			}
			else
			{
				MessageBox.Show(this, "停用失败！");
			}
			this.BindData();
		}

		// Token: 0x040004B0 RID: 1200
		private YunEdu.BLL.JC_NotePop bllNotePop = new YunEdu.BLL.JC_NotePop();

		// Token: 0x040004B1 RID: 1201
		protected HtmlForm form1;

		// Token: 0x040004B2 RID: 1202
		protected Panel pnlButtons;

		// Token: 0x040004B3 RID: 1203
		protected Button btnOpen;

		// Token: 0x040004B4 RID: 1204
		protected Button btnDel;

		// Token: 0x040004B5 RID: 1205
		protected Button btnAdd;

		// Token: 0x040004B6 RID: 1206
		protected Button btnEnabled;

		// Token: 0x040004B7 RID: 1207
		protected Button btnDisabled;

		// Token: 0x040004B8 RID: 1208
		protected Panel pnlSearch;

		// Token: 0x040004B9 RID: 1209
		protected TextBox txtStartTime;

		// Token: 0x040004BA RID: 1210
		protected TextBox txtEndTime;

		// Token: 0x040004BB RID: 1211
		protected TextBox txtKeyword;

		// Token: 0x040004BC RID: 1212
		protected Button btnSearch;

		// Token: 0x040004BD RID: 1213
		protected GridView gvInfo;

		// Token: 0x040004BE RID: 1214
		protected Panel pnlPage;

		// Token: 0x040004BF RID: 1215
		protected AspNetPager AspNetPager1;
	}
}
