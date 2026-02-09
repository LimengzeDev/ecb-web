using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x02000063 RID: 99
	public class ZB_BrandInfo_list : AdminCommonJC
	{
		// Token: 0x0600023F RID: 575 RVA: 0x0002B730 File Offset: 0x00029930
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.BindShowCount();
				this.BindLevel();
				this.Bind();
			}
			this.lblMessage.Text = "";
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0002B778 File Offset: 0x00029978
		public void Bind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlShowCount.SelectedValue);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ZB_BrandInfo");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("*,CONVERT(varchar(100), CreateTime, 23) as Time");
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), this.strWhere(), null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(stringBuilder.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder2.ToString(), this.strWhere(), "[Order]", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0002B830 File Offset: 0x00029A30
		private string strWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			stringBuilder.Append(" and ColumnId='" + base.modelAreaUser.ColumnID + "'");
			if (this.ddlLevel.SelectedValue != "0")
			{
				stringBuilder.Append(" and BrandDepth='" + this.ddlLevel.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and (charindex('{0}',BrandName)>0 or  charindex('{0}',[Desc])>0)", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0002B8F4 File Offset: 0x00029AF4
		private void BindShowCount()
		{
			this.ddlShowCount.Items.Add(new ListItem("10", "10"));
			this.ddlShowCount.Items.Add(new ListItem("25", "25"));
			this.ddlShowCount.Items.Add(new ListItem("50", "50"));
			this.ddlShowCount.Items.Add(new ListItem("100", "100"));
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0002B984 File Offset: 0x00029B84
		private void BindLevel()
		{
			this.ddlLevel.Items.Add(new ListItem("全部栏目", "0"));
			this.ddlLevel.Items.Add(new ListItem("显示一级", "1"));
			this.ddlLevel.Items.Add(new ListItem("显示二级", "2"));
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0002B9F4 File Offset: 0x00029BF4
		public string BrandInfoName(string BrandName, int BrandDepth)
		{
			string result = null;
			if (BrandDepth == 1)
			{
				result = BrandName;
			}
			else if (BrandDepth >= 2)
			{
				string str = null;
				for (int i = 0; i < BrandDepth - 1; i++)
				{
					str += "&nbsp;&nbsp;&nbsp;";
				}
				result = str + BrandName;
			}
			return result;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0002BA54 File Offset: 0x00029C54
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Up")
			{
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
				int num = int.Parse(this.gvInfo.DataKeys[gridViewRow.RowIndex].Value.ToString());
				this.bll_BrandInfo.MoveUp(num);
				this.Bind();
			}
			else if (e.CommandName == "Down")
			{
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
				int num = int.Parse(this.gvInfo.DataKeys[gridViewRow.RowIndex].Value.ToString());
				this.bll_BrandInfo.MoveDown(num);
				this.Bind();
			}
			if (e.CommandName == "Del")
			{
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent.Parent;
				int num = int.Parse(this.gvInfo.DataKeys[gridViewRow.RowIndex].Value.ToString());
				if (this.bll_BrandInfo.GetRecordCount(string.Format("ParentID={0}", num)) > 0)
				{
					MessageBox.Show(this, "存在子节点，请先清空子节点！");
				}
				else if (this.bllDeviceInfo.GetList(string.Concat(new object[]
				{
					"ModelId = '",
					num,
					"' AND  ColumnId = '",
					base.modelAreaUser.ColumnID.ToString(),
					"'"
				})).Tables[0].Rows.Count > 0)
				{
					MessageBox.Show(this, "存在装备使用该品牌，请删除装备列表中的数据后再删除品牌！");
				}
				else if (this.bll_BrandInfo.Delete(num))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('删除成功！');ParentLoad();</script>");
					this.Bind();
				}
				else
				{
					MessageBox.Show(this, "删除失败！");
				}
			}
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0002BC9F File Offset: 0x00029E9F
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0002BCA9 File Offset: 0x00029EA9
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0002BCB3 File Offset: 0x00029EB3
		protected void ddlShowCount_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0002BCC0 File Offset: 0x00029EC0
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				LinkButton linkButton = e.Row.FindControl("lbDel") as LinkButton;
				linkButton.Attributes.Add("onclick", "javascript:return confirm('该操作不可恢复!是否真的要删除该类型！');");
				this.model_BrandInfo = this.bll_BrandInfo.GetModel(int.Parse(dataRowView["ID"].ToString()));
				if (this.model_BrandInfo.BrandDepth == 2)
				{
					Panel panel = e.Row.FindControl("pnlAddChild") as Panel;
					panel.Visible = false;
				}
				if (this.bll_BrandInfo.GetRecordCount(" ParentID=" + dataRowView["Id"]) > 0)
				{
					linkButton.Visible = false;
				}
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0002BDC8 File Offset: 0x00029FC8
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (this.fuProfessor.PostedFile != null && this.fuProfessor.PostedFile.FileName.Length > 0)
				{
					if (string.IsNullOrEmpty(base.UserName))
					{
						MessageBox.Show(this, "登录超时请重新！");
					}
					else if (Path.GetExtension(this.fuProfessor.PostedFile.FileName) != ".xls")
					{
						MessageBox.Show(this, "请选择Excel文件!");
					}
					else
					{
						UpLoad upLoad = new UpLoad();
						UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuProfessor, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
						DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
						this.lblMessage.Text = this.ImportExcel(excelData);
						this.Bind();
					}
				}
				else
				{
					MessageBox.Show(this, "请选择Excel文件!");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.ToString());
			}
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0002BEF8 File Offset: 0x0002A0F8
		private string ImportExcel(DataTable dt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			int rarentId = 0;
			int num2 = 0;
			string str;
			if (base.modelAreaUser.ColumnDepth > 3)
			{
				str = " and ColumnId='" + base.modelAreaUser.ColumnID + "'";
			}
			else
			{
				str = " and ColumnPath LIKE '" + base.modelAreaUser.ColumnPath + "%'";
			}
			foreach (object obj in dt.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				num2++;
				string text = dataRow["品牌"].ToString();
				string text2 = dataRow["型号"].ToString();
				string desc = dataRow["简介"].ToString();
				DataSet list = this.bll_BrandInfo.GetList(" BrandName='" + text + "' " + str);
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
				{
					if (list.Tables[0].Rows.Count <= 0)
					{
						this.model_BrandInfo = this.AddParent(text, desc);
						if (this.bll_BrandInfo.Add(this.model_BrandInfo))
						{
							num++;
							rarentId = Convert.ToInt32(list.Tables[0].Rows[0]["Id"]);
						}
					}
					list = this.bll_BrandInfo.GetList(" BrandName='" + text2 + "' " + str);
					if (list.Tables[0].Rows.Count <= 0)
					{
						this.model_BrandInfo = this.AddChild(text2, desc, rarentId);
						if (this.bll_BrandInfo.Add(this.model_BrandInfo))
						{
							num++;
						}
					}
				}
				else if (!string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2))
				{
					if (list.Tables[0].Rows.Count <= 0)
					{
						this.model_BrandInfo = this.AddParent(text, desc);
						if (this.bll_BrandInfo.Add(this.model_BrandInfo))
						{
							num++;
							list = this.bll_BrandInfo.GetList(" BrandName='" + text + "' " + str);
							rarentId = Convert.ToInt32(list.Tables[0].Rows[0]["Id"]);
						}
					}
				}
				else if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
				{
					stringBuilder.Append("<li>第" + num2 + "行一级类别不存在，请按模板填写数据！</li>");
				}
			}
			stringBuilder.Append("成功导入" + num + "条数据");
			return stringBuilder.ToString();
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0002C268 File Offset: 0x0002A468
		private WXZB.Model.ZB_BrandInfo AddParent(string brandParentName, string Desc)
		{
			return new WXZB.Model.ZB_BrandInfo
			{
				BrandName = brandParentName,
				Desc = Desc,
				ParentID = new int?(0),
				ColumnId = new int?(base.modelAreaUser.ColumnID),
				ColumnPath = base.modelAreaUser.ColumnPath,
				CreateTime = new DateTime?(DateTime.Now),
				CreateUser = base.modelAreaUser.UserId
			};
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0002C2EC File Offset: 0x0002A4EC
		private WXZB.Model.ZB_BrandInfo AddChild(string BrandChildName, string Desc, int RarentId)
		{
			WXZB.Model.ZB_BrandInfo zb_BrandInfo = new WXZB.Model.ZB_BrandInfo();
			if (RarentId != 0)
			{
				zb_BrandInfo.BrandName = BrandChildName;
				zb_BrandInfo.Desc = Desc;
				zb_BrandInfo.ParentID = new int?(RarentId);
				zb_BrandInfo.ColumnId = new int?(base.modelAreaUser.ColumnID);
				zb_BrandInfo.ColumnPath = base.modelAreaUser.ColumnPath;
				zb_BrandInfo.CreateTime = new DateTime?(DateTime.Now);
				zb_BrandInfo.CreateUser = base.modelAreaUser.UserId;
			}
			return zb_BrandInfo;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0002C378 File Offset: 0x0002A578
		protected void btnExport_Click(object sender, EventArgs e)
		{
			DataSet dataSet = this.bll_BrandInfo.ExeclOut(this.strWhere());
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "装备品牌.xls";
				DataToExcel.ExportEasy(dataSet.Tables[0], "", text, base.Server.MapPath("/"));
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("装备品牌.xls", Encoding.UTF8));
				string filename = base.Server.MapPath(text);
				base.Response.TransmitFile(filename);
			}
		}

		// Token: 0x04000515 RID: 1301
		private WXZB.BLL.ZB_BrandInfo bll_BrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x04000516 RID: 1302
		private WXZB.Model.ZB_BrandInfo model_BrandInfo = new WXZB.Model.ZB_BrandInfo();

		// Token: 0x04000517 RID: 1303
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x04000518 RID: 1304
		protected HtmlForm form1;

		// Token: 0x04000519 RID: 1305
		protected Panel PnlJSearch;

		// Token: 0x0400051A RID: 1306
		protected DropDownList ddlShowCount;

		// Token: 0x0400051B RID: 1307
		protected DropDownList ddlLevel;

		// Token: 0x0400051C RID: 1308
		protected TextBox txtKeywords;

		// Token: 0x0400051D RID: 1309
		protected Button btnSearch;

		// Token: 0x0400051E RID: 1310
		protected FileUpload fuProfessor;

		// Token: 0x0400051F RID: 1311
		protected Button btnImport;

		// Token: 0x04000520 RID: 1312
		protected Button btnExport;

		// Token: 0x04000521 RID: 1313
		protected Label lblMessage;

		// Token: 0x04000522 RID: 1314
		protected GridView gvInfo;

		// Token: 0x04000523 RID: 1315
		protected AspNetPager AspNetPager1;
	}
}
