using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Common;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x02000022 RID: 34
	public class ZB_Qrcode_Order_List : AdminCommonJC
	{
		// Token: 0x060000BE RID: 190 RVA: 0x0000F680 File Offset: 0x0000D880
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.BindPage();
				this.BindDropDownList();
				this.Bind();
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000F6B8 File Offset: 0x0000D8B8
		protected void BindPage()
		{
			this.ddlPageSize.Items.Add(new ListItem("10", "10"));
			this.ddlPageSize.Items.Add(new ListItem("25", "25"));
			this.ddlPageSize.Items.Add(new ListItem("50", "50"));
			this.ddlPageSize.Items.Add(new ListItem("100", "100"));
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000F748 File Offset: 0x0000D948
		public void BindDropDownList()
		{
			string text = "1=1";
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				text = text + "and ApplyCompanyId='" + base.UserId + "'";
			}
			DataSet model = GetRecordByPageOrder.GetModel("zb_project", "*", text, null);
			this.ddlProject.DataSource = model;
			this.ddlProject.DataTextField = "ProjectName";
			this.ddlProject.DataValueField = "Id";
			this.ddlProject.DataBind();
			this.ddlProject.Items.Insert(0, new ListItem("==请选择==", ""));
			this.ddlOrderStatus.Items.Add(new ListItem("==请选择==", ""));
			foreach (object obj in Enum.GetValues(typeof(CommonEnum.OrderStatus)))
			{
				CommonEnum.OrderStatus orderStatus = (CommonEnum.OrderStatus)obj;
				ListItem listItem = new ListItem();
				ListItem listItem2 = listItem;
				int num = (int)orderStatus;
				listItem2.Value = num.ToString();
				listItem.Text = EnumDescription.GetDescription(orderStatus);
				this.ddlOrderStatus.Items.Add(listItem);
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000F8C0 File Offset: 0x0000DAC0
		public void Bind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlPageSize.SelectedValue);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("zb_qrcode_order");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("*");
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(stringBuilder.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder2.ToString(), where, " OrderTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000F974 File Offset: 0x0000DB74
		protected string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" 1=1 ");
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				stringBuilder.Append(" and UserId='" + base.UserId + "'");
			}
			if (this.ddlProject.SelectedValue != "")
			{
				stringBuilder.Append(" and ProjectId='" + this.ddlProject.SelectedValue + "'");
			}
			if (this.ddlOrderStatus.SelectedValue != "")
			{
				stringBuilder.Append(" and OrderStatus='" + this.ddlOrderStatus.SelectedValue + "'");
			}
			if (this.txtStartDate.Text != "")
			{
				stringBuilder.Append(" and OrderTime >='" + this.txtStartDate.Text.Trim() + "'");
			}
			if (this.txtEndDate.Text != "")
			{
				stringBuilder.Append(" and OrderTime <='" + this.txtEndDate.Text.Trim() + "'");
			}
			if (this.txtSelect.Text.Trim() != "")
			{
				stringBuilder.AppendFormat(" and (charindex('{0}',OrderNo)>0 or  charindex('{0}',Out_trade_no)>0 or charindex('{0}',ExpressNo)>0)", DataSecurity.FilteSQLStrAll(this.txtSelect.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000FB1E File Offset: 0x0000DD1E
		protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000FB28 File Offset: 0x0000DD28
		protected void btnSelect_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000FB34 File Offset: 0x0000DD34
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_Qrcode_Order = this.bll_Qrcode_Order.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_Qrcode_Order != null)
				{
					Label label = e.Row.FindControl("lblProject") as Label;
					this.model_Project = this.bll_Project.GetModel(this.model_Qrcode_Order.ProjectId);
					if (this.model_Project != null)
					{
						label.Text = this.model_Project.ProjectName;
					}
					Label label2 = e.Row.FindControl("lblUser") as Label;
					this.modelAspnet_Membership = this.bllAspnet_Membership.GetModel(this.model_Qrcode_Order.UserId);
					if (this.modelAspnet_Membership != null)
					{
						label2.Text = this.modelAspnet_Membership.CName;
					}
					Label label3 = e.Row.FindControl("lblOrderTime") as Label;
					if (!string.IsNullOrEmpty(this.model_Qrcode_Order.OrderTime.ToString()))
					{
						label3.Text = string.Format("{0:yyyy-MM-dd}", this.model_Qrcode_Order.OrderTime);
					}
					LinkButton linkButton = e.Row.FindControl("lblcancel") as LinkButton;
					Label label4 = e.Row.FindControl("lblEdit") as Label;
					LinkButton linkButton2 = e.Row.FindControl("lblSign") as LinkButton;
					LinkButton linkButton3 = e.Row.FindControl("lblaccept") as LinkButton;
					Label label5 = e.Row.FindControl("lblOrderStatus") as Label;
					string orderStatus = this.model_Qrcode_Order.OrderStatus;
					if (orderStatus != null)
					{
						if (!(orderStatus == "0"))
						{
							if (!(orderStatus == "1"))
							{
								if (!(orderStatus == "2"))
								{
									if (!(orderStatus == "3"))
									{
										if (!(orderStatus == "4"))
										{
											if (orderStatus == "5")
											{
												label5.Text = "已取消";
											}
										}
										else
										{
											label5.Text = "已签收";
										}
									}
									else
									{
										label5.Text = "配送中";
										if (base.RoleList.Contains("QyAdmin"))
										{
											linkButton2.Visible = true;
										}
									}
								}
								else
								{
									label5.Text = "已受理";
									if (base.RoleLevel.Contains(1.ToString()))
									{
										label4.Visible = true;
										label4.Attributes.Add("onclick", "Edit('" + dataRowView["Id"] + "')");
									}
								}
							}
							else
							{
								label5.Text = "已支付";
								linkButton3.Visible = true;
							}
						}
						else
						{
							label5.Text = "申请中";
							linkButton.Visible = true;
						}
					}
					Label label6 = e.Row.FindControl("lblExpressType") as Label;
					DataTable dataTable = new YunEdu.BLL.Site_DictType().GetList("DictTypeNo='Express'").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						DataTable dataTable2 = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new object[]
						{
							"DictTypeId='",
							dataTable.Rows[0]["DictTypeId"],
							"' and DictValue='",
							this.model_Qrcode_Order.ExpressType,
							"'"
						})).Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							label6.Text = dataTable2.Rows[0]["DictText"].ToString();
						}
					}
				}
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000FF80 File Offset: 0x0000E180
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Cancels")
			{
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
				Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex].Value.ToString());
				this.model_Qrcode_Order = this.bll_Qrcode_Order.GetModel(id);
				this.model_Qrcode_Order.OrderStatus = Convert.ToString(5);
				if (!this.bll_Qrcode_Order.Update(this.model_Qrcode_Order))
				{
					MessageBox.Show(this, "操作失败！");
					return;
				}
				MessageBox.Show(this, "操作成功！");
				this.Bind();
			}
			if (e.CommandName == "Sign")
			{
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
				Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex].Value.ToString());
				this.model_Qrcode_Order = this.bll_Qrcode_Order.GetModel(id);
				this.model_Qrcode_Order.OrderStatus = Convert.ToString(4);
				if (!this.bll_Qrcode_Order.Update(this.model_Qrcode_Order))
				{
					MessageBox.Show(this, "操作失败！");
					return;
				}
				MessageBox.Show(this, "操作成功！");
				this.Bind();
			}
			if (e.CommandName == "Accept")
			{
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
				Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex].Value.ToString());
				this.model_Qrcode_Order = this.bll_Qrcode_Order.GetModel(id);
				this.model_Qrcode_Order.OrderStatus = Convert.ToString(2);
				if (this.bll_Qrcode_Order.Update(this.model_Qrcode_Order))
				{
					MessageBox.Show(this, "操作成功！");
					this.Bind();
				}
				else
				{
					MessageBox.Show(this, "操作失败！");
				}
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000101D7 File Offset: 0x0000E3D7
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x000101E4 File Offset: 0x0000E3E4
		protected void btnExportQRcode_Command(object sender, CommandEventArgs e)
		{
			WXZB.Model.ZB_Qrcode_Order zb_Qrcode_Order = new WXZB.Model.ZB_Qrcode_Order();
			if ((zb_Qrcode_Order = new WXZB.BLL.ZB_Qrcode_Order().GetModel(new Guid(e.CommandArgument.ToString()))) != null)
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("装备标识码", typeof(string));
				dataTable.Columns.Add("二维码编号", typeof(string));
				dataTable.Columns.Add("二维码链接内容", typeof(string));
				foreach (object obj in new WXZB.BLL.ZB_Qrcode_Buy_Records().GetList("OrderNo='" + zb_Qrcode_Order.OrderNo + "'").Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					WXZB.Model.ZB_DeviceInfo model = new WXZB.BLL.ZB_DeviceInfo().GetModel(new Guid(dataRow["DeviceId"].ToString()));
					if (model != null && !string.IsNullOrEmpty(model.EquipNo))
					{
						dataTable.Rows.Add(new object[]
						{
							"(" + model.EquipNo + ")",
							dataRow["QRCode"],
							string.Concat(new object[]
							{
								"http://",
								base.Request.Url.Authority,
								"/m/zb/m_device_detail.html?QRCodeNo=",
								dataRow["QRCode"]
							})
						});
					}
					else
					{
						dataTable.Rows.Add(new object[]
						{
							"",
							dataRow["QRCode"],
							string.Concat(new object[]
							{
								"http://",
								base.Request.Url.Authority,
								"/m/zb/m_device_detail.html?QRCodeNo=",
								dataRow["QRCode"]
							})
						});
					}
				}
				if (dataTable.Rows.Count > 0)
				{
					string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
					DataToExcel.ExportEasy(dataTable, "", text, base.Server.MapPath("/"));
					base.Response.AddHeader("Content-Disposition", string.Format("attachment;filename={0}.xls", HttpUtility.UrlEncode("装备二维码-" + DateTime.Now.ToString("yyyyMMddHHmmss"), Encoding.UTF8)));
					base.Response.TransmitFile(text);
					base.Response.Flush();
					File.Delete(base.Server.MapPath(text));
					base.Response.End();
				}
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00010538 File Offset: 0x0000E738
		protected void btnExportDevice_Command(object sender, CommandEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.CommandArgument.ToString()))
			{
				DataTable dataTable = this.bllDeviceInfo.GetExportExcelData("a.id in(select DeviceId from ZB_Qrcode_Buy_Records where OrderNo='" + e.CommandArgument + "')").Tables[0];
				HSSFWorkbook hssfworkbook = new HSSFWorkbook();
				HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet("Sheet1");
				HSSFRow hssfrow = (HSSFRow)hssfsheet.CreateRow(0);
				foreach (object obj in dataTable.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					hssfrow.CreateCell(dataColumn.Ordinal).SetCellValue(dataColumn.ColumnName);
				}
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					hssfrow = (HSSFRow)hssfsheet.CreateRow(i + 1);
					for (int j = 0; j < dataTable.Columns.Count; j++)
					{
						if (dataTable.Columns[j].ColumnName == "设备状态")
						{
							hssfrow.CreateCell(j).SetCellValue(EnumDescription.GetDescription((CommonEnum.DeviceState)Enum.Parse(typeof(CommonEnum.DeviceState), dataTable.Rows[i][j].ToString())));
						}
						else if (!(dataTable.Columns[j].ColumnName == ""))
						{
							hssfrow.CreateCell(j).SetCellValue(dataTable.Rows[i][j].ToString());
						}
					}
				}
				using (MemoryStream memoryStream = new MemoryStream())
				{
					hssfworkbook.Write(memoryStream);
					base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("设备信息-" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls", Encoding.UTF8));
					base.Response.BinaryWrite(memoryStream.GetBuffer());
					base.Response.Flush();
					base.Response.End();
				}
			}
		}

		// Token: 0x040001BF RID: 447
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040001C0 RID: 448
		private WXZB.BLL.ZB_Qrcode_Order bll_Qrcode_Order = new WXZB.BLL.ZB_Qrcode_Order();

		// Token: 0x040001C1 RID: 449
		private WXZB.Model.ZB_Qrcode_Order model_Qrcode_Order = new WXZB.Model.ZB_Qrcode_Order();

		// Token: 0x040001C2 RID: 450
		private WXZB.BLL.ZB_Project bll_Project = new WXZB.BLL.ZB_Project();

		// Token: 0x040001C3 RID: 451
		private WXZB.Model.ZB_Project model_Project = new WXZB.Model.ZB_Project();

		// Token: 0x040001C4 RID: 452
		private YunEdu.Model.aspnet_Membership modelAspnet_Membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x040001C5 RID: 453
		private YunEdu.BLL.aspnet_Membership bllAspnet_Membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040001C6 RID: 454
		protected HtmlForm form1;

		// Token: 0x040001C7 RID: 455
		protected Panel pnlButtons;

		// Token: 0x040001C8 RID: 456
		protected Button btnOpen;

		// Token: 0x040001C9 RID: 457
		protected Panel pnlSelect;

		// Token: 0x040001CA RID: 458
		protected Label lblPageSize;

		// Token: 0x040001CB RID: 459
		protected DropDownList ddlPageSize;

		// Token: 0x040001CC RID: 460
		protected Label Label1;

		// Token: 0x040001CD RID: 461
		protected DropDownList ddlProject;

		// Token: 0x040001CE RID: 462
		protected Label Label2;

		// Token: 0x040001CF RID: 463
		protected DropDownList ddlOrderStatus;

		// Token: 0x040001D0 RID: 464
		protected Label Label3;

		// Token: 0x040001D1 RID: 465
		protected TextBox txtStartDate;

		// Token: 0x040001D2 RID: 466
		protected TextBox txtEndDate;

		// Token: 0x040001D3 RID: 467
		protected TextBox txtSelect;

		// Token: 0x040001D4 RID: 468
		protected Button btnSelect;

		// Token: 0x040001D5 RID: 469
		protected GridView gvInfo;

		// Token: 0x040001D6 RID: 470
		protected AspNetPager AspNetPager1;
	}
}
