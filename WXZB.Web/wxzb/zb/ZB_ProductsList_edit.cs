using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.Services;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x02000077 RID: 119
	public class ZB_ProductsList_edit : AdminCommonJC
	{
		// Token: 0x060002C1 RID: 705 RVA: 0x00032760 File Offset: 0x00030960
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			this._strId = base.Request.QueryString["id"];
			if (base.modelAreaUser.ColumnDepth == 3)
			{
				this._DeliveryMethod = "county";
			}
			else if (base.modelAreaUser.ColumnDepth > 3)
			{
				this._DeliveryMethod = "school";
			}
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(this._strId))
				{
					this.Bind();
				}
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x000327FC File Offset: 0x000309FC
		private void Bind()
		{
			this.modelDeviceInfo = this.bllDeviceInfo.GetModel(new Guid(this._strId));
			this._strColumnId = this.modelDeviceInfo.ColumnId.ToString();
			if (this.modelDeviceInfo != null)
			{
				this.txtName.Text = this.modelDeviceInfo.DeviceName;
				this.txtDevicePrice.Text = this.modelDeviceInfo.DevicePrice.ToString();
				this.txtStartTime.Text = this.modelDeviceInfo.EquipTime.Value.ToString("yyyy-MM-dd", DateTimeFormatInfo.InvariantInfo);
				this.txtScore.Text = this.modelDeviceInfo.GuaranteeMonth.ToString();
				this.txtMoneyPlace.Text = this.modelDeviceInfo.MoneyPlace;
				if (!string.IsNullOrEmpty(this.modelDeviceInfo.ModelId.ToString()))
				{
					int value = this.modelDeviceInfo.ModelId.Value;
					this.hidBrandId.Value = value.ToString();
					if (this.bllBrandInfo.GetModel(value) != null)
					{
						this.citySel.Value = this.bllBrandInfo.GetModel(value).BrandName;
					}
				}
				if (!string.IsNullOrEmpty(this.modelDeviceInfo.TypeId.ToString()))
				{
					int value2 = this.modelDeviceInfo.TypeId.Value;
					this.HiddenFieldType.Value = value2.ToString();
					if (this.bllTypeInfo.GetModel(value2) != null)
					{
						this.citySelType.Value = this.bllTypeInfo.GetModel(value2).TypeName;
					}
				}
				if (!string.IsNullOrEmpty(this.modelDeviceInfo.SiteId.ToString()))
				{
					int value3 = this.modelDeviceInfo.SiteId.Value;
					this.HiddenFieldSite.Value = value3.ToString();
					if (this.bllSiteInfo.GetModel(value3) != null)
					{
						this.citySelSite.Value = this.bllSiteInfo.GetModel(value3).SiteName;
					}
				}
				this.txtEquipNo.Text = this.modelDeviceInfo.EquipNo;
				this.lblQRCodeNo.Text = this.modelDeviceInfo.QRCodeNo;
				this.txtUserName.Value = new aspnet_Users().GetCName(this.modelDeviceInfo.Owner);
				if (!string.IsNullOrEmpty(this.modelDeviceInfo.AssignDate.ToString()))
				{
					this.txtAssignDate.Text = this.modelDeviceInfo.AssignDate.Value.ToString("yyyy-MM-dd", DateTimeFormatInfo.InvariantInfo);
				}
				this.txtSupplier.Text = this.modelDeviceInfo.Supplier;
				this.isHandTr.Visible = false;
				this.hidDeviceId.Value = this._strId;
				this.inOwner.Value = this.modelDeviceInfo.Owner.ToString();
				if (this.modelDeviceInfo.WLStatus == 1.ToString() || this.modelDeviceInfo.WLStatus == 0.ToString())
				{
					this.txtSupplier.Enabled = true;
				}
				else
				{
					this.txtSupplier.Enabled = false;
				}
				this.modelTypeInfo = this.bllTypeInfo.GetModel(Convert.ToInt32(this.modelDeviceInfo.TypeId));
				if (this.modelTypeInfo != null)
				{
					this.ddlStage.SelectedValue = this.modelTypeInfo.EduStageCode;
				}
				return;
			}
			throw new Exception("传入参数错误或不存在设备信息");
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00032C4C File Offset: 0x00030E4C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.checkData())
			{
				int num = 0;
				DateTime value = DateTime.Now;
				if (int.TryParse(this.txtScore.Text, out num))
				{
					int months = int.Parse(this.txtScore.Text);
					if (!string.IsNullOrEmpty(this.txtStartTime.Text))
					{
						value = Convert.ToDateTime(this.txtStartTime.Text).AddMonths(months);
					}
					else
					{
						value = default(DateTime);
					}
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('请填写正确的时间格式!');</script>");
				}
				string sitePath = string.Empty;
				if (this.HiddenFieldSite.Value != null)
				{
					WXZB.BLL.ZB_SiteInfo zb_SiteInfo = new WXZB.BLL.ZB_SiteInfo();
					sitePath = zb_SiteInfo.GetModel(int.Parse(this.HiddenFieldSite.Value)).SitePath;
				}
				else
				{
					sitePath = "";
				}
				string deviceCode = string.Empty;
				if (!string.IsNullOrEmpty(this.txtIsHand.Text))
				{
					if (this.bllDeviceInfo.GetList("DeviceCode = '" + this.txtIsHand.Text + "'").Tables[0].Rows.Count > 0)
					{
						MessageBox.Show(this, "装备编号与现有重复，请重新填写！");
						this.txtIsHand.Text = "";
						return;
					}
					deviceCode = this.txtIsHand.Text;
				}
				else
				{
					deviceCode = this.getDeviceCode();
				}
				string wlstatus = 0.ToString();
				if (base.RoleLevel.Contains(4.ToString()))
				{
					wlstatus = 3.ToString();
				}
				else if (base.RoleLevel.Contains(3.ToString()))
				{
					wlstatus = 1.ToString();
				}
				if (!string.IsNullOrEmpty(this.txtIsHandItem.Text))
				{
					int num2 = int.Parse(this.txtIsHandItem.Text);
					for (int i = 0; i < num2; i++)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append(this.txtName.Text + (i + 1).ToString());
						string deviceName = stringBuilder.ToString();
						WXZB.Model.ZB_DeviceInfo zb_DeviceInfo = new WXZB.Model.ZB_DeviceInfo();
						zb_DeviceInfo.Id = Guid.NewGuid();
						zb_DeviceInfo.DevicePrice = new decimal?(Convert.ToDecimal(this.txtDevicePrice.Text));
						zb_DeviceInfo.DeviceCode = this.getDeviceCode();
						zb_DeviceInfo.DeviceName = deviceName;
						zb_DeviceInfo.ModelId = new int?(int.Parse(this.hidBrandId.Value));
						zb_DeviceInfo.TypeId = new int?(int.Parse(this.HiddenFieldType.Value));
						zb_DeviceInfo.ColumnId = new int?(base.modelAreaUser.ColumnID);
						zb_DeviceInfo.ColumnPath = base.modelAreaUser.ColumnPath;
						zb_DeviceInfo.SiteId = new int?(int.Parse(this.HiddenFieldSite.Value));
						zb_DeviceInfo.SitePath = sitePath;
						zb_DeviceInfo.EquipTime = new DateTime?(Convert.ToDateTime(this.txtStartTime.Text));
						zb_DeviceInfo.GuaranteeMonth = new int?(int.Parse(this.txtScore.Text));
						zb_DeviceInfo.GuaranteePeriod = new DateTime?(value);
						zb_DeviceInfo.CreateTime = new DateTime?(DateTime.Now);
						zb_DeviceInfo.CreateUser = base.modelAreaUser.UserId;
						zb_DeviceInfo.MoneyPlace = this.txtMoneyPlace.Text;
						zb_DeviceInfo.DeviceState = new int?(0);
						zb_DeviceInfo.EquipNo = this.txtEquipNo.Text.Trim();
						zb_DeviceInfo.WLStatus = wlstatus;
						if (!string.IsNullOrEmpty(this.inrwid.Value))
						{
							try
							{
								List<Users> list = JsonConvert.DeserializeObject<List<Users>>(this.inrwid.Value);
								List<string> list2 = new List<string>();
								foreach (Users users in list)
								{
									if (!list2.Contains(users.UserName))
									{
										list2.Add(users.UserName);
									}
								}
								if (list2 != null && list2.Count > 0)
								{
									foreach (string text in list2)
									{
										string userId = new aspnet_Users().GetUserId(text);
										if (string.IsNullOrEmpty(userId) || userId == "")
										{
											DataTable dataTable = new UserInfos().GetList("UserNo='" + text + "'").Tables[0];
											if (dataTable != null)
											{
												zb_DeviceInfo.Owner = new Guid(dataTable.Rows[0]["UserID"].ToString());
											}
										}
										if (!string.IsNullOrEmpty(userId) && userId != "")
										{
											zb_DeviceInfo.Owner = new Guid(userId);
										}
									}
								}
							}
							catch (Exception)
							{
								base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('保存失败！保存过程中发生未知错误');CloseBox();</script>");
								return;
							}
						}
						if (!string.IsNullOrEmpty(this.txtAssignDate.Text))
						{
							zb_DeviceInfo.AssignDate = new DateTime?(Convert.ToDateTime(this.txtAssignDate.Text));
						}
						zb_DeviceInfo.Supplier = this.txtSupplier.Text.Trim();
						if (!this.bllDeviceInfo.Add(zb_DeviceInfo))
						{
							throw new Exception("批量新增失败!请重试");
						}
					}
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('新增成功!'); ColseWindow();</script>");
				}
				else if (!string.IsNullOrEmpty(this.hidDeviceId.Value))
				{
					this.modelDeviceInfo = this.bllDeviceInfo.GetModel(new Guid(this._strId.ToString()));
					this.GetInfos();
					this.modelDeviceInfo.ColumnId = this.bllDeviceInfo.GetModel(new Guid(this.hidDeviceId.Value)).ColumnId;
					this.modelDeviceInfo.ColumnPath = this.bllDeviceInfo.GetModel(new Guid(this.hidDeviceId.Value)).ColumnPath;
					this.modelDeviceInfo.Id = new Guid(this.hidDeviceId.Value);
					this.bllDeviceInfo.Update(this.modelDeviceInfo);
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('保存成功!'); ColseWindow();</script>");
				}
				else
				{
					this.GetInfos();
					this.modelDeviceInfo.WLStatus = wlstatus;
					this.modelDeviceInfo.DeviceCode = deviceCode;
					this.modelDeviceInfo.SitePath = sitePath;
					this.modelDeviceInfo.GuaranteePeriod = new DateTime?(value);
					this.modelDeviceInfo.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.modelDeviceInfo.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelDeviceInfo.Id = Guid.NewGuid();
					this.bllDeviceInfo.Add(this.modelDeviceInfo);
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('新增成功!'); ColseWindow();</script>");
				}
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x000334B4 File Offset: 0x000316B4
		public void GetInfos()
		{
			this.modelDeviceInfo.DevicePrice = new decimal?(Convert.ToDecimal(this.txtDevicePrice.Text));
			this.modelDeviceInfo.DeviceName = this.txtName.Text;
			this.modelDeviceInfo.ModelId = new int?(int.Parse(this.hidBrandId.Value));
			this.modelDeviceInfo.TypeId = new int?(int.Parse(this.HiddenFieldType.Value));
			this.modelDeviceInfo.SiteId = new int?(int.Parse(this.HiddenFieldSite.Value));
			this.modelDeviceInfo.EquipTime = new DateTime?(Convert.ToDateTime(this.txtStartTime.Text));
			this.modelDeviceInfo.GuaranteeMonth = new int?(int.Parse(this.txtScore.Text));
			this.modelDeviceInfo.CreateTime = new DateTime?(DateTime.Now);
			this.modelDeviceInfo.CreateUser = base.modelAreaUser.UserId;
			this.modelDeviceInfo.MoneyPlace = this.txtMoneyPlace.Text;
			this.modelDeviceInfo.DeviceState = new int?(0);
			this.modelDeviceInfo.EquipNo = this.txtEquipNo.Text.Trim();
			if (!string.IsNullOrEmpty(this.inrwid.Value))
			{
				try
				{
					List<Users> list = JsonConvert.DeserializeObject<List<Users>>(this.inrwid.Value);
					List<string> list2 = new List<string>();
					foreach (Users users in list)
					{
						if (!list2.Contains(users.UserName))
						{
							list2.Add(users.UserName);
						}
					}
					if (list2 != null && list2.Count > 0)
					{
						foreach (string text in list2)
						{
							string userId = new aspnet_Users().GetUserId(text);
							if (string.IsNullOrEmpty(userId) || userId == "")
							{
								DataTable dataTable = new UserInfos().GetList("UserNo='" + text + "'").Tables[0];
								if (dataTable != null)
								{
									this.modelDeviceInfo.Owner = new Guid(dataTable.Rows[0]["UserID"].ToString());
								}
							}
							if (!string.IsNullOrEmpty(userId) && userId != "")
							{
								this.modelDeviceInfo.Owner = new Guid(userId);
							}
						}
					}
				}
				catch (Exception)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('保存失败！保存过程中发生未知错误');CloseBox();</script>");
					return;
				}
			}
			if (!string.IsNullOrEmpty(this.txtAssignDate.Text))
			{
				this.modelDeviceInfo.AssignDate = new DateTime?(Convert.ToDateTime(this.txtAssignDate.Text));
			}
			this.modelDeviceInfo.Supplier = this.txtSupplier.Text.Trim();
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00033884 File Offset: 0x00031A84
		private string getDeviceCode()
		{
			string result = string.Empty;
			string value = this.HiddenFieldType.Value;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(value);
			DataTable dataTable = this.bllDeviceInfo.GetList(1, "TypeId ='" + value + "'", "DeviceCode desc").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				int num = int.Parse(dataTable.Rows[0]["DeviceCode"].ToString());
				result = (num + 1).ToString();
			}
			else
			{
				result = stringBuilder.Append("00001").ToString();
			}
			return result;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00033944 File Offset: 0x00031B44
		private bool checkData()
		{
			DateTime now = DateTime.Now;
			bool result;
			if (DateTime.TryParse(this.txtStartTime.Text, out now))
			{
				decimal num = 0m;
				if (decimal.TryParse(this.txtDevicePrice.Text, out num))
				{
					int num2;
					if (int.TryParse(this.txtScore.Text, out num2))
					{
						bool flag = true;
						result = flag;
					}
					else
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('\"保修月份\"请填写正确数字!');</script>");
						result = false;
					}
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('\"设备价格\"请填写正确数字!');</script>");
					result = false;
				}
			}
			else
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('请填写正确的时间格式!');</script>");
				result = false;
			}
			return result;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00033A34 File Offset: 0x00031C34
		[WebMethod]
		public static string GetName(string NameList)
		{
			string text = "";
			if (!string.IsNullOrEmpty(NameList))
			{
				try
				{
					List<Users> list = JsonConvert.DeserializeObject<List<Users>>(NameList);
					List<string> list2 = new List<string>();
					foreach (Users users in list)
					{
						if (!list2.Contains(users.UserName))
						{
							list2.Add(users.UserName);
						}
					}
					if (list2 != null && list2.Count > 0)
					{
						foreach (string text2 in list2)
						{
							string userId = new aspnet_Users().GetUserId(text2);
							if (string.IsNullOrEmpty(userId))
							{
								DataTable dataTable = new UserInfos().GetList("UserNo='" + text2 + "'").Tables[0];
								if (dataTable != null)
								{
									if (text != "")
									{
										text = text + "、" + dataTable.Rows[0]["TName"].ToString();
									}
									else
									{
										text = dataTable.Rows[0]["TName"].ToString();
									}
								}
							}
							if (!string.IsNullOrEmpty(userId))
							{
								string cname = new aspnet_Users().GetCName(new Guid(userId));
								if (text != "")
								{
									text = text + "、" + cname;
								}
								else
								{
									text = cname;
								}
							}
						}
					}
				}
				catch (Exception)
				{
					return text;
				}
			}
			return text;
		}

		// Token: 0x0400064E RID: 1614
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x0400064F RID: 1615
		private WXZB.Model.ZB_DeviceInfo modelDeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x04000650 RID: 1616
		private WXZB.BLL.ZB_BrandInfo bllBrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x04000651 RID: 1617
		private WXZB.BLL.ZB_SiteInfo bllSiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x04000652 RID: 1618
		private WXZB.BLL.ZB_TypeInfo bllTypeInfo = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x04000653 RID: 1619
		private WXZB.Model.ZB_TypeInfo modelTypeInfo = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x04000654 RID: 1620
		public string _strId;

		// Token: 0x04000655 RID: 1621
		public string _strColumnId;

		// Token: 0x04000656 RID: 1622
		public string _DeliveryMethod = string.Empty;

		// Token: 0x04000657 RID: 1623
		protected HtmlForm form1;

		// Token: 0x04000658 RID: 1624
		protected HtmlInputHidden inrwid;

		// Token: 0x04000659 RID: 1625
		protected HtmlInputHidden inOwner;

		// Token: 0x0400065A RID: 1626
		protected TextBox txtName;

		// Token: 0x0400065B RID: 1627
		protected RequiredFieldValidator RequiredFieldValidator7;

		// Token: 0x0400065C RID: 1628
		protected TextBox txtDevicePrice;

		// Token: 0x0400065D RID: 1629
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400065E RID: 1630
		protected HtmlInputText citySel;

		// Token: 0x0400065F RID: 1631
		protected DropDownList ddlStage;

		// Token: 0x04000660 RID: 1632
		protected HtmlInputText citySelType;

		// Token: 0x04000661 RID: 1633
		protected HtmlInputText citySelSite;

		// Token: 0x04000662 RID: 1634
		protected TextBox txtStartTime;

		// Token: 0x04000663 RID: 1635
		protected TextBox txtScore;

		// Token: 0x04000664 RID: 1636
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000665 RID: 1637
		protected TextBox txtMoneyPlace;

		// Token: 0x04000666 RID: 1638
		protected TextBox txtEquipNo;

		// Token: 0x04000667 RID: 1639
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000668 RID: 1640
		protected Label lblQRCodeNo;

		// Token: 0x04000669 RID: 1641
		protected HtmlInputText txtUserName;

		// Token: 0x0400066A RID: 1642
		protected TextBox txtAssignDate;

		// Token: 0x0400066B RID: 1643
		protected TextBox txtSupplier;

		// Token: 0x0400066C RID: 1644
		protected TextBox txtIsHand;

		// Token: 0x0400066D RID: 1645
		protected HtmlTableRow isHandTr;

		// Token: 0x0400066E RID: 1646
		protected TextBox txtIsHandItem;

		// Token: 0x0400066F RID: 1647
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x04000670 RID: 1648
		protected Button btnSubmit;

		// Token: 0x04000671 RID: 1649
		protected Button btnExit;

		// Token: 0x04000672 RID: 1650
		protected HiddenField hidBrandId;

		// Token: 0x04000673 RID: 1651
		protected HiddenField hidDeviceId;

		// Token: 0x04000674 RID: 1652
		protected HiddenField HiddenFieldType;

		// Token: 0x04000675 RID: 1653
		protected HiddenField HiddenFieldSite;
	}
}
