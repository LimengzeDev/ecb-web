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
	// Token: 0x02000076 RID: 118
	public class ZB_SiteInfo_list : AdminCommonJC
	{
		// Token: 0x060002AF RID: 687 RVA: 0x000317D8 File Offset: 0x0002F9D8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindPage();
				this.BindParent();
				this.Bind();
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00031808 File Offset: 0x0002FA08
		public void Bind()
		{
			base.CheckIsHistory(false);
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlPageSize.SelectedValue);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ZB_SiteInfo");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("*,CONVERT(varchar(100), CreateTime, 23) as Time ");
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(stringBuilder.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder2.ToString(), where, " SiteOrder", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x000318C4 File Offset: 0x0002FAC4
		protected string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" 1=1 ");
			stringBuilder.Append(" and ColumnId='" + base.modelAreaUser.ColumnID + "'");
			if (this.ddlParent.SelectedValue != "-1")
			{
				int id = Convert.ToInt32(this.ddlParent.SelectedValue);
				this.modelSiteInfo = this.bllSiteInfo.GetModel(id);
				stringBuilder.Append(" and SitePath like '" + this.modelSiteInfo.SitePath + "%' ");
			}
			if (this.txtSelect.Text.Trim() != "")
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					" and (SiteName like '%",
					this.txtSelect.Text,
					"%' or SiteDesc like '%",
					this.txtSelect.Text,
					"%')"
				}));
				DataSet list = this.bllSiteInfo.GetList(" SiteName = '" + this.txtSelect.Text + "'");
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append(string.Format(" or SitePath like '{0}%' ", dataRow["SitePath"]));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00031A9C File Offset: 0x0002FC9C
		public string ChangClass(string cateName, int cateDepth)
		{
			string result;
			if (cateDepth == 1)
			{
				result = cateName;
			}
			else if (cateDepth >= 2)
			{
				string str = null;
				for (int i = 0; i < cateDepth - 1; i++)
				{
					str += "&nbsp;&nbsp;&nbsp;";
				}
				result = str + cateName;
			}
			else
			{
				result = cateName;
			}
			return result;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00031AF5 File Offset: 0x0002FCF5
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00031B00 File Offset: 0x0002FD00
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			base.CheckIsHistory(false);
			if (e.CommandName == "Up")
			{
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
				int id = int.Parse(this.gvInfo.DataKeys[gridViewRow.RowIndex].Value.ToString());
				this.bllSiteInfo.MoveUp(id);
				this.Bind();
			}
			else if (e.CommandName == "Down")
			{
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
				int id = int.Parse(this.gvInfo.DataKeys[gridViewRow.RowIndex].Value.ToString());
				this.bllSiteInfo.MoveDown(id);
				this.Bind();
			}
			if (e.CommandName == "Del")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string text = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bllSiteInfo.GetRecordCount(string.Format("ParentID={0}", text)) > 0)
				{
					MessageBox.Show(this, "存在子节点，请先清空子节点！");
				}
				else if (this.bllDeviceInfo.GetList(string.Concat(new string[]
				{
					"SiteId = '",
					text,
					"' AND  ColumnId = '",
					base.modelAreaUser.ColumnID.ToString(),
					"'"
				})).Tables[0].Rows.Count > 0)
				{
					MessageBox.Show(this, "存在装备使用该地点，请删除装备列表中的数据后再删除地点！");
				}
				else if (this.bllSiteInfo.Delete(Convert.ToInt32(text)) != null)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('删除成功！');ParentLoad();</script>");
					this.BindParent();
					this.Bind();
				}
				else
				{
					MessageBox.Show(this, "删除失败！");
				}
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00031D4C File Offset: 0x0002FF4C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbnUp");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("lbnDown");
				linkButton2.CommandArgument = e.Row.RowIndex.ToString();
				LinkButton linkButton3 = (LinkButton)e.Row.FindControl("lblDelete");
				linkButton3.CommandArgument = e.Row.RowIndex.ToString();
				linkButton3.Attributes.Add("onclick", "return confim('')");
				linkButton3.Attributes.Add("OnClientClick", "javascript:return confim('删除不可逆，是否确认删除？')");
				Label label = (Label)e.Row.FindControl("lblAdd");
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				int num = 0;
				if (int.TryParse(dataRowView["SiteDepth"].ToString(), out num))
				{
					if (num > 1)
					{
						label.Visible = false;
					}
					else
					{
						label.Attributes.Add("onclick", "AddChild(" + dataRowView["Id"] + ")");
					}
				}
				if (this.bllSiteInfo.GetRecordCount(" ParentID=" + dataRowView["Id"]) > 0)
				{
					linkButton3.Visible = false;
				}
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00031F04 File Offset: 0x00030104
		protected void BindPage()
		{
			this.ddlPageSize.Items.Add(new ListItem("10", "10"));
			this.ddlPageSize.Items.Add(new ListItem("25", "25"));
			this.ddlPageSize.Items.Add(new ListItem("50", "50"));
			this.ddlPageSize.Items.Add(new ListItem("100", "100"));
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00031F94 File Offset: 0x00030194
		protected void BindParent()
		{
			string str = " and ColumnId='" + base.modelAreaUser.ColumnID + "'";
			DataSet model = GetRecordByPageOrder.GetModel("ZB_SiteInfo", "*", " ParentID=0 " + str, null);
			DataRow dataRow = model.Tables[0].NewRow();
			dataRow["Id"] = "-1";
			dataRow["SiteName"] = "==请选择==";
			model.Tables[0].Rows.InsertAt(dataRow, 0);
			this.ddlParent.DataSource = model;
			this.ddlParent.DataTextField = "SiteName";
			this.ddlParent.DataValueField = "Id";
			this.ddlParent.DataBind();
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00032066 File Offset: 0x00030266
		protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00032070 File Offset: 0x00030270
		protected void ddlParent_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0003207A File Offset: 0x0003027A
		protected void btnSelect_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00032084 File Offset: 0x00030284
		protected void btnImport_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (this.fuProfessor.PostedFile != null && this.fuProfessor.PostedFile.FileName.Length > 0)
				{
					if (string.IsNullOrEmpty(base.UserName))
					{
						MessageBox.Show(this, "登录超时请重新！");
						return;
					}
					if (Path.GetExtension(this.fuProfessor.PostedFile.FileName) != ".xls")
					{
						MessageBox.Show(this, "请选择Excel文件!");
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuProfessor, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					stringBuilder.Append(this.ExeclIn(excelData));
					this.Bind();
				}
				else
				{
					MessageBox.Show(this, "请选择Excel文件!");
				}
			}
			catch (Exception)
			{
				stringBuilder.Append("<li>文件内容格式不正确，请按照模板进行填写！</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x060002BC RID: 700 RVA: 0x000321C4 File Offset: 0x000303C4
		public string ExeclIn(DataTable dt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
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
				string text = dataRow["一级地点"].ToString();
				string text2 = dataRow["二级地点"].ToString();
				string siteDesc = dataRow["地点说明"].ToString();
				DataSet list = this.bllSiteInfo.GetList(" SiteName='" + text + "' and ParentID=0 " + str);
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
				{
					if (list.Tables[0].Rows.Count <= 0)
					{
						WXZB.Model.ZB_SiteInfo zb_SiteInfo = this.AddParent(text, siteDesc);
						zb_SiteInfo.SiteDesc = "";
						if (this.bllSiteInfo.Add(zb_SiteInfo))
						{
							num++;
						}
					}
					DataSet list2 = this.bllSiteInfo.GetList(" SiteName='" + text + "' and ParentID=0 " + str);
					if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 1)
					{
						stringBuilder.Append("存在两个相同的父级，请修改后导入");
					}
					else if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count == 1)
					{
						WXZB.Model.ZB_SiteInfo zb_SiteInfo = this.AddChild(text2, siteDesc, list2);
						if (this.bllSiteInfo.Add(zb_SiteInfo))
						{
							num++;
						}
					}
				}
				else if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
				{
					stringBuilder.Append("<li>第" + num2 + "行一级类别不存在，请按模板填写数据！</li>");
				}
				else if (!string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2))
				{
					if (list.Tables[0].Rows.Count <= 0)
					{
						WXZB.Model.ZB_SiteInfo zb_SiteInfo = this.AddParent(text, siteDesc);
						if (this.bllSiteInfo.Add(zb_SiteInfo))
						{
							num++;
						}
					}
				}
			}
			stringBuilder.Append("成功导入" + num + "条数据");
			return stringBuilder.ToString();
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0003251C File Offset: 0x0003071C
		private WXZB.Model.ZB_SiteInfo AddParent(string siteParentName, string siteDesc)
		{
			return new WXZB.Model.ZB_SiteInfo
			{
				SiteName = siteParentName,
				SiteDesc = siteDesc,
				CreateTime = new DateTime?(DateTime.Now),
				ParentID = new int?(0),
				ColumnPath = base.modelAreaUser.ColumnPath,
				ColumnId = new int?(base.modelAreaUser.ColumnID),
				CreateUser = base.modelAreaUser.UserId
			};
		}

		// Token: 0x060002BE RID: 702 RVA: 0x000325A0 File Offset: 0x000307A0
		private WXZB.Model.ZB_SiteInfo AddChild(string siteChildName, string siteDesc, DataSet ds)
		{
			return new WXZB.Model.ZB_SiteInfo
			{
				SiteName = siteChildName,
				SiteDesc = siteDesc,
				CreateTime = new DateTime?(DateTime.Now),
				ParentID = new int?(Convert.ToInt32(ds.Tables[0].Rows[0]["Id"])),
				ColumnPath = base.modelAreaUser.ColumnPath,
				ColumnId = new int?(base.modelAreaUser.ColumnID),
				CreateUser = base.modelAreaUser.UserId
			};
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00032648 File Offset: 0x00030848
		protected void btnExport_Click(object sender, EventArgs e)
		{
			DataSet dataSet = this.bllSiteInfo.ExeclOut(this.GetWhere());
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "装备地点.xls";
				DataToExcel.ExportEasy(dataSet.Tables[0], "", text, base.Server.MapPath("/"));
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("装备地点.xls", Encoding.UTF8));
				string filename = base.Server.MapPath(text);
				base.Response.TransmitFile(filename);
			}
		}

		// Token: 0x04000634 RID: 1588
		private WXZB.BLL.ZB_SiteInfo bllSiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x04000635 RID: 1589
		private WXZB.Model.ZB_SiteInfo modelSiteInfo = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x04000636 RID: 1590
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x04000637 RID: 1591
		protected HtmlForm form1;

		// Token: 0x04000638 RID: 1592
		protected Panel pnlButtons;

		// Token: 0x04000639 RID: 1593
		protected Label Label2;

		// Token: 0x0400063A RID: 1594
		protected DropDownList DropDownList1;

		// Token: 0x0400063B RID: 1595
		protected Label Label3;

		// Token: 0x0400063C RID: 1596
		protected DropDownList DropDownList2;

		// Token: 0x0400063D RID: 1597
		protected TextBox TextBox1;

		// Token: 0x0400063E RID: 1598
		protected Button Button1;

		// Token: 0x0400063F RID: 1599
		protected HiddenField HiddenField1;

		// Token: 0x04000640 RID: 1600
		protected FileUpload fuProfessor;

		// Token: 0x04000641 RID: 1601
		protected Button btnImport;

		// Token: 0x04000642 RID: 1602
		protected Button btnExport;

		// Token: 0x04000643 RID: 1603
		protected Label lblMessage;

		// Token: 0x04000644 RID: 1604
		protected Panel pnlSelect;

		// Token: 0x04000645 RID: 1605
		protected Label lblPageSize;

		// Token: 0x04000646 RID: 1606
		protected DropDownList ddlPageSize;

		// Token: 0x04000647 RID: 1607
		protected Label Label1;

		// Token: 0x04000648 RID: 1608
		protected DropDownList ddlParent;

		// Token: 0x04000649 RID: 1609
		protected TextBox txtSelect;

		// Token: 0x0400064A RID: 1610
		protected Button btnSelect;

		// Token: 0x0400064B RID: 1611
		protected HiddenField hidParent;

		// Token: 0x0400064C RID: 1612
		protected GridView gvInfo;

		// Token: 0x0400064D RID: 1613
		protected AspNetPager AspNetPager1;
	}
}
