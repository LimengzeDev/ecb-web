using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XWRZ.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XWRZ.Web.xwrz
{
	// Token: 0x0200000D RID: 13
	public class xwrz_query : AdminCommonJC
	{
		// Token: 0x0600003B RID: 59 RVA: 0x000042DC File Offset: 0x000024DC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()))
			{
				throw new Exception("您没有权限！");
			}
			if (!base.IsPostBack)
			{
				this.InitPageView();
				this.BindData();
				return;
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000434C File Offset: 0x0000254C
		private void InitPageView()
		{
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			YunEdu.BLL.JC_Subjects jc_Subjects = new YunEdu.BLL.JC_Subjects();
			YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
			DataSet gradeBySchoolId = jc_GradeInfos.GetGradeBySchoolId(base.modelAreaUser.ColumnID.ToString());
			if (gradeBySchoolId != null && gradeBySchoolId.Tables.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlGrade, gradeBySchoolId.Tables[0], "", "GradeName", "Id", "请选择", "");
				if (gradeBySchoolId.Tables[0].Rows.Count > 0)
				{
					if (base.RoleLevel.Contains(7.ToString()))
					{
						YunEdu.Model.JC_StudentInfos modelByUserName = jc_StudentInfos.GetModelByUserName(base.UserName);
						if (modelByUserName != null)
						{
							this.ddlGrade.SelectedValue = modelByUserName.GradeID.ToString();
							return;
						}
					}
					else if (base.RoleLevel.Contains(8.ToString()))
					{
						YunEdu.Model.JC_StudentInfos modelByUserName2 = jc_StudentInfos.GetModelByUserName(base.UserName.Substring(0, base.UserName.Length - 1));
						if (modelByUserName2 != null)
						{
							this.ddlGrade.SelectedValue = modelByUserName2.GradeID.ToString();
							return;
						}
					}
					else if (base.RoleLevel.Contains(6.ToString()))
					{
						DataSet gradeByTeacher = jc_Subjects.GetGradeByTeacher(base.modelAreaUser.ColumnID, base.UserName);
						if (gradeByTeacher != null && gradeByTeacher.Tables.Count > 0 && gradeByTeacher.Tables[0].Rows.Count > 0)
						{
							this.ddlGrade.SelectedValue = gradeByTeacher.Tables[0].Rows[0]["ID"].ToString();
							return;
						}
					}
					else
					{
						this.ddlGrade.SelectedIndex = 1;
					}
				}
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00004534 File Offset: 0x00002734
		private void BindData()
		{
			this.litFooter.Text = "";
			if (string.IsNullOrEmpty(this.ddlGrade.SelectedValue))
			{
				this.rptItems.Visible = false;
				return;
			}
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			this._dsClass = jc_ClassInfos.GetList("GradeId='" + this.ddlGrade.SelectedValue + "'", "Id,ClassName", "OrderId");
			this.rptClass.DataSource = this._dsClass;
			this.rptClass.DataBind();
			xwrz_items xwrz_items = new xwrz_items();
			DataSet list = xwrz_items.GetList("ColumnId=" + base.modelAreaUser.ColumnID.ToString());
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				this._dictTotal.Add("total", 0m);
				this.rptItems.DataSource = list;
				this.rptItems.DataBind();
				this.rptItems.Visible = true;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<tr class='f'><td>总计：</td>");
				stringBuilder.AppendFormat("<td>{0}</td>", this._dictTotal["total"]);
				foreach (object obj in this._dsClass.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (this._dictTotal.ContainsKey(dataRow["Id"].ToString()))
					{
						stringBuilder.AppendFormat("<td class='f-total' colspan='2'>{0}</td>", string.Format("{0:N2}", this._dictTotal[dataRow["Id"].ToString()]));
					}
					else
					{
						stringBuilder.Append("<td colspan='2'></td>");
					}
				}
				stringBuilder.Append("<td></td></tr>");
				this.litFooter.Text = stringBuilder.ToString();
				return;
			}
			this.rptItems.Visible = false;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000477C File Offset: 0x0000297C
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00004784 File Offset: 0x00002984
		protected void rptItems_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.DataItem != null && this._dsClass != null)
			{
				Literal literal = e.Item.FindControl("litClassScore") as Literal;
				StringBuilder stringBuilder = new StringBuilder();
				DataRowView dataRowView = e.Item.DataItem as DataRowView;
				int itemId = int.Parse(dataRowView["id"].ToString());
				Dictionary<string, decimal> dictTotal;
				(dictTotal = this._dictTotal)["total"] = dictTotal["total"] + int.Parse(dataRowView["MaxScore"].ToString());
				foreach (object obj in this._dsClass.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					decimal d = 0m;
					DataSet records = this.bll_records.GetRecords(new Guid(dataRow["Id"].ToString()), DateTime.Now, itemId);
					if (records != null && records.Tables.Count > 0 && records.Tables[0].Rows.Count > 0)
					{
						StringBuilder stringBuilder2 = new StringBuilder();
						foreach (object obj2 in records.Tables[0].Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							int value = int.Parse(dataRow2["Score"].ToString());
							string fieldText = EnumDescription.GetFieldText(Enum.Parse(typeof(Common.Week), dataRow2["week"].ToString()));
							stringBuilder2.AppendFormat("<li>{0}{1}{2}{3}</li>", new object[]
							{
								"<span class='title'>" + fieldText + "</span>",
								"<span class='score'>" + value.ToString() + "分</span>",
								"<a class='detail' data-id='" + dataRow2["Id"].ToString() + "' href='javascript:' >详情</a>",
								"<span class='clr'></span>"
							});
							d += value;
						}
						decimal num = d / records.Tables[0].Rows.Count;
						decimal.Round(num, 2);
						if (!this._dictTotal.ContainsKey(dataRow["Id"].ToString()))
						{
							this._dictTotal.Add(dataRow["Id"].ToString(), 0m);
						}
						Dictionary<string, decimal> dictTotal2;
						string key;
						(dictTotal2 = this._dictTotal)[key = dataRow["Id"].ToString()] = dictTotal2[key] + num;
						stringBuilder.AppendFormat("<td>{0}</td><td class='d-score'>{1}</td>", string.Format("{0:N2}", num), stringBuilder2.ToString());
					}
					else
					{
						stringBuilder.AppendFormat("<td></td><td></td>", new object[0]);
					}
				}
				literal.Text = stringBuilder.ToString();
			}
		}

		// Token: 0x04000063 RID: 99
		private DataSet _dsClass = new DataSet();

		// Token: 0x04000064 RID: 100
		private Dictionary<string, decimal> _dictTotal = new Dictionary<string, decimal>();

		// Token: 0x04000065 RID: 101
		private xwrz_records bll_records = new xwrz_records();

		// Token: 0x04000066 RID: 102
		protected HtmlForm form1;

		// Token: 0x04000067 RID: 103
		protected DropDownList ddlGrade;

		// Token: 0x04000068 RID: 104
		protected Repeater rptClass;

		// Token: 0x04000069 RID: 105
		protected Repeater rptItems;

		// Token: 0x0400006A RID: 106
		protected Literal litFooter;
	}
}
