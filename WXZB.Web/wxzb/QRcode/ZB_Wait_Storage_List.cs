using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x02000023 RID: 35
	public class ZB_Wait_Storage_List : AdminCommonJC
	{
		// Token: 0x060000CB RID: 203 RVA: 0x00010854 File Offset: 0x0000EA54
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.BindPage();
				this.Bind();
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00010884 File Offset: 0x0000EA84
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "ZB_DeviceInfo a left join ZB_BrandInfo b on a.ModelId=b.Id  left join ZB_TypeInfo c on a.TypeId = c.Id  ";
			string showField = "a.*,TypeName,BrandName";
			string orderField = " a.CreateTime desc,a.IsBfPass";
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlPageSize.SelectedValue);
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00010914 File Offset: 0x0000EB14
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" a.ColumnId = '" + base.modelAreaUser.ColumnID + "'");
			stringBuilder.Append(" and  a.WLStatus='" + 2.ToString() + "'");
			if (this.txtSelect.Text.Trim() != "")
			{
				stringBuilder.AppendFormat(" and (charindex('{0}',DeviceCode)>0 or  charindex('{0}',DeviceName)>0)", DataSecurity.FilteSQLStrAll(this.txtSelect.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000CE RID: 206 RVA: 0x000109BC File Offset: 0x0000EBBC
		protected void BindPage()
		{
			this.ddlPageSize.Items.Add(new ListItem("10", "10"));
			this.ddlPageSize.Items.Add(new ListItem("25", "25"));
			this.ddlPageSize.Items.Add(new ListItem("50", "50"));
			this.ddlPageSize.Items.Add(new ListItem("100", "100"));
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00010A4C File Offset: 0x0000EC4C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				if (!string.IsNullOrEmpty(this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString()))
				{
					Guid id = new Guid(this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString());
					this.modelDeviceInfo = this.bllDeviceInfo.GetModel(id);
					Label label = (Label)e.Row.FindControl("lblEndTime");
					Label label2 = (Label)e.Row.FindControl("lblStatusTime");
					if (this.modelDeviceInfo != null)
					{
						if (!string.IsNullOrEmpty(this.modelDeviceInfo.EquipTime.ToString()))
						{
							label2.Text = string.Format("{0:yyyy-MM-dd}", this.modelDeviceInfo.EquipTime);
						}
						if (!string.IsNullOrEmpty(this.modelDeviceInfo.GuaranteePeriod.ToString()))
						{
							label.Text = string.Format("{0:yyyy-MM-dd}", this.modelDeviceInfo.GuaranteePeriod);
						}
					}
					YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
					YunEdu.BLL.Site_DictType site_DictType = new YunEdu.BLL.Site_DictType();
					DataTable dataTable = site_Dictionary.GetList("DictTypeId = 87 and DictValue ='" + this.modelDeviceInfo.DeviceState.ToString() + "'").Tables[0];
					Label label3 = (Label)e.Row.FindControl("lblState");
					object obj = dataTable.Rows[0]["DictText"];
					if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(obj.ToString()))
					{
						label3.Text = obj.ToString();
					}
					else
					{
						label3.Text = "状态异常";
					}
					Label label4 = (Label)e.Row.FindControl("lblPath");
					int value = this.modelDeviceInfo.ColumnId.Value;
					label4.Text = this.bllArea.GetModel(value).AreaName;
					Label label5 = (Label)e.Row.FindControl("lblSite");
					if (this.modelDeviceInfo.SiteId > 0)
					{
						int value2 = this.modelDeviceInfo.SiteId.Value;
						this.modelSiteInfo = this.bllSiteInfo.GetModel(value2);
						if (this.modelSiteInfo == null)
						{
							label5.Text = "";
						}
						else
						{
							string siteName = this.modelSiteInfo.SiteName;
							if (this.modelSiteInfo.ParentID.Value != 0)
							{
								string siteName2 = this.bllSiteInfo.GetModel(this.modelSiteInfo.ParentID.Value).SiteName;
								label5.Text = siteName2 + " " + siteName;
							}
							else
							{
								label5.Text = siteName;
							}
						}
					}
				}
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00010DD0 File Offset: 0x0000EFD0
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "RK")
			{
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
				Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex].Value.ToString());
				this.modelDeviceInfo = this.bllDeviceInfo.GetModel(id);
				if (this.modelDeviceInfo != null)
				{
					if (!string.IsNullOrEmpty(this.modelDeviceInfo.SiteId.ToString()))
					{
						this.modelDeviceInfo.WLStatus = 3.ToString();
						this.modelDeviceInfo.WaitStorageCreator = new Guid(base.UserId);
						this.modelDeviceInfo.WaitStorageDate = new DateTime?(DateTime.Now);
						if (this.bllDeviceInfo.Update(this.modelDeviceInfo))
						{
							MessageBox.Show(this, "操作成功！");
							this.Bind();
						}
						else
						{
							MessageBox.Show(this, "操作失败！请稍后重试");
						}
					}
					else
					{
						MessageBox.Show(this, "该条装备不存在地点信息！请补全信息后重试！");
					}
				}
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00010F19 File Offset: 0x0000F119
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00010F23 File Offset: 0x0000F123
		protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00010F30 File Offset: 0x0000F130
		protected void btnPL_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null)
				{
					if (checkBox.Checked)
					{
						Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
						this.modelDeviceInfo = this.bllDeviceInfo.GetModel(id);
						if (this.modelDeviceInfo != null)
						{
							if (!string.IsNullOrEmpty(this.modelDeviceInfo.SiteId.ToString()))
							{
								this.modelDeviceInfo.WLStatus = 3.ToString();
								this.modelDeviceInfo.WaitStorageCreator = new Guid(base.UserId);
								this.modelDeviceInfo.WaitStorageDate = new DateTime?(DateTime.Now);
								if (this.bllDeviceInfo.Update(this.modelDeviceInfo))
								{
									Label label = this.lbl_msg;
									label.Text = label.Text + "设备：" + this.modelDeviceInfo.DeviceName + "  入库操作成功<br/>";
								}
								else
								{
									Label label2 = this.lbl_msg;
									label2.Text = label2.Text + "设备：" + this.modelDeviceInfo.DeviceName + "  入库操作失败！请重试<br/>";
								}
							}
							else
							{
								Label label3 = this.lbl_msg;
								label3.Text = label3.Text + "设备：" + this.modelDeviceInfo.DeviceName + "  不存在地点信息！请补全信息后重试<br/>";
							}
						}
					}
				}
			}
			this.Bind();
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0001114C File Offset: 0x0000F34C
		protected void btnAll_Click(object sender, EventArgs e)
		{
			DataTable dataTable = this.bllDeviceInfo.GetList(string.Concat(new object[]
			{
				" ColumnID Like '",
				base.modelAreaUser.ColumnID,
				"' and  WLStatus='",
				2.ToString(),
				"' ORDER BY CreateTime desc"
			})).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.modelDeviceInfo = this.bllDeviceInfo.GetModel(new Guid(dataRow["Id"].ToString()));
					if (this.modelDeviceInfo != null)
					{
						if (!string.IsNullOrEmpty(dataRow["SiteId"].ToString()))
						{
							this.modelDeviceInfo.WLStatus = 3.ToString();
							this.modelDeviceInfo.WaitStorageCreator = new Guid(base.UserId);
							this.modelDeviceInfo.WaitStorageDate = new DateTime?(DateTime.Now);
							if (this.bllDeviceInfo.Update(this.modelDeviceInfo))
							{
								Label label = this.lbl_msg;
								label.Text = label.Text + "设备：" + this.modelDeviceInfo.DeviceName + "  入库操作成功<br/>";
							}
							else
							{
								Label label2 = this.lbl_msg;
								label2.Text = label2.Text + "设备：" + this.modelDeviceInfo.DeviceName + "  入库操作失败！请重试<br/>";
							}
						}
						else
						{
							Label label3 = this.lbl_msg;
							label3.Text = label3.Text + "设备：" + this.modelDeviceInfo.DeviceName + "  不存在地点信息！请补全信息后重试<br/>";
						}
					}
				}
			}
			this.Bind();
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0001138C File Offset: 0x0000F58C
		protected void btnSelect_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040001D7 RID: 471
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040001D8 RID: 472
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040001D9 RID: 473
		private WXZB.Model.ZB_DeviceInfo modelDeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x040001DA RID: 474
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040001DB RID: 475
		private WXZB.BLL.ZB_BrandInfo bllBrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x040001DC RID: 476
		private WXZB.BLL.ZB_TypeInfo bllTypeInfo = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x040001DD RID: 477
		private WXZB.BLL.ZB_SiteInfo bllSiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x040001DE RID: 478
		private WXZB.Model.ZB_SiteInfo modelSiteInfo = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x040001DF RID: 479
		private YunEdu.Model.BM_Areas modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x040001E0 RID: 480
		private YunEdu.BLL.BM_Areas bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x040001E1 RID: 481
		private YunEdu.Model.UserInfos model_UserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x040001E2 RID: 482
		private YunEdu.BLL.UserInfos bll_UserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040001E3 RID: 483
		protected HtmlForm form1;

		// Token: 0x040001E4 RID: 484
		protected Panel pnlSelect;

		// Token: 0x040001E5 RID: 485
		protected Label lblPageSize;

		// Token: 0x040001E6 RID: 486
		protected DropDownList ddlPageSize;

		// Token: 0x040001E7 RID: 487
		protected TextBox txtSelect;

		// Token: 0x040001E8 RID: 488
		protected Button btnSearch;

		// Token: 0x040001E9 RID: 489
		protected Button btnPL;

		// Token: 0x040001EA RID: 490
		protected Button btnAll;

		// Token: 0x040001EB RID: 491
		protected GridView gvInfo;

		// Token: 0x040001EC RID: 492
		protected AspNetPager AspNetPager1;

		// Token: 0x040001ED RID: 493
		protected Label lbl_msg;
	}
}
