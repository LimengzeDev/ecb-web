using System;
using System.Drawing;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DBSX.BLL;
using DBSX.Model;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace DBSX.Web.dbsx
{
	// Token: 0x02000005 RID: 5
	public class DBSX_Config_List : AdminCommonJC
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00003254 File Offset: 0x00001454
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000327C File Offset: 0x0000147C
		private void Bind()
		{
			base.CheckIsHistory(false);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DBSX_Config a left join wx_config b on a.WxConfigId=b.ConfigId  ");
			stringBuilder.Append(" left join BM_Areas c on c.ColumnID=a.ColumnId ");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(" a.*,b.ConfigName,c.AreaName");
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(stringBuilder.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder2.ToString(), where, " a.Id", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00003324 File Offset: 0x00001524
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new string[]
			{
				" (a.ColumnPath='",
				this.Area_Basic1.CurrentColumnPath,
				"'OR a.ColumnPath LIKE'",
				this.Area_Basic1.CurrentColumnPath,
				"|%')"
			}));
			return stringBuilder.ToString();
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00003385 File Offset: 0x00001585
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00003390 File Offset: 0x00001590
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDelete");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "return confirm('删除不可逆，是否确认删除？');");
				bool flag = (bool)DataBinder.Eval(e.Row.DataItem, "IsRemindEnable");
				ImageButton imageButton = (ImageButton)e.Row.FindControl("imgbtnEnable");
				if (imageButton != null)
				{
					if (!flag)
					{
						imageButton.ToolTip = "点击启动提醒";
						imageButton.OnClientClick = "return confirm('是否启动提醒?')";
					}
					else
					{
						imageButton.ToolTip = "点击取消提醒";
						imageButton.OnClientClick = "return confirm('是否取消提醒?')";
					}
				}
				this.model_config = this.bll_config.GetModel(Convert.ToInt32(this.gvInfo.DataKeys[Convert.ToInt32(e.Row.RowIndex)][0].ToString()));
				TextBox textBox = (TextBox)e.Row.FindControl("txtIssued");
				textBox.BackColor = ColorTranslator.FromHtml(this.model_config.XFBackGroudColor);
				textBox.ForeColor = ColorTranslator.FromHtml(this.model_config.XFFontColor);
				TextBox textBox2 = (TextBox)e.Row.FindControl("txtPerson");
				textBox2.BackColor = ColorTranslator.FromHtml(this.model_config.GRBackGroudColor);
				textBox2.ForeColor = ColorTranslator.FromHtml(this.model_config.GRFontColor);
				TextBox textBox3 = (TextBox)e.Row.FindControl("txtSystem");
				textBox3.BackColor = ColorTranslator.FromHtml(this.model_config.SysBackGroudColor);
				textBox3.ForeColor = ColorTranslator.FromHtml(this.model_config.SysFontColor);
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00003568 File Offset: 0x00001768
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "btnDelete")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string value = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bll_config.Delete(Convert.ToInt32(value)))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('删除成功');</script>");
				}
			}
			if (e.CommandName == "IsRemindEnable")
			{
				this.model_config = this.bll_config.GetModel(int.Parse(e.CommandArgument.ToString()));
				if (this.model_config != null && this.model_config.IsRemindEnable)
				{
					this.model_config.IsRemindEnable = false;
					this.bll_config.Update(this.model_config);
					this.Bind();
				}
				else if (this.model_config != null && !this.model_config.IsRemindEnable)
				{
					this.model_config.IsRemindEnable = true;
					this.bll_config.Update(this.model_config);
				}
			}
			this.Bind();
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003688 File Offset: 0x00001888
		protected void Area_Basic1_SelectChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0400002F RID: 47
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000030 RID: 48
		private YunEdu.Model.BM_Areas modelAreas = new YunEdu.Model.BM_Areas();

		// Token: 0x04000031 RID: 49
		private DBSX.BLL.DBSX_Config bll_config = new DBSX.BLL.DBSX_Config();

		// Token: 0x04000032 RID: 50
		private DBSX.Model.DBSX_Config model_config = new DBSX.Model.DBSX_Config();

		// Token: 0x04000033 RID: 51
		protected HtmlForm form1;

		// Token: 0x04000034 RID: 52
		protected Panel PnlJSearch;

		// Token: 0x04000035 RID: 53
		protected Area_Basic Area_Basic1;

		// Token: 0x04000036 RID: 54
		protected HtmlInputButton btnAdd;

		// Token: 0x04000037 RID: 55
		protected GridView gvInfo;

		// Token: 0x04000038 RID: 56
		protected AspNetPager AspNetPager1;
	}
}
