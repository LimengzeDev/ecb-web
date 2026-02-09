using System;
using System.Text;
using System.Web;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace WXZB.Web.wxzb.wx.ajax
{
	// Token: 0x02000028 RID: 40
	public class GetMaintenanceInfo : IHttpHandler
	{
		// Token: 0x060000EF RID: 239 RVA: 0x000121B4 File Offset: 0x000103B4
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				if (text2 != null)
				{
					if (text2 == "GetMaintenance")
					{
						this.GetMaintenance(context);
					}
				}
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00012218 File Offset: 0x00010418
		private void GetMaintenance(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string input = context.Request.QueryString["id"];
			string a = context.Request.QueryString["IsExpand"];
			string text = "none";
			string text2 = "off";
			if (a == "1")
			{
				text2 = "on";
				text = "display";
			}
			Guid maintenanceId;
			if (Guid.TryParse(input, out maintenanceId))
			{
				this.modelmainten = this.bllmainten.GetModel(maintenanceId);
				if (this.modelmainten != null)
				{
					string repairCode = this.modelmainten.RepairCode;
					string cname = this.bllUser.GetCName(this.modelmainten.RepairUser);
					string text3 = "";
					this.modelMembership = this.bllMembership.GetModel(this.modelmainten.RepairUser);
					if (this.modelMembership != null && this.modelMembership.MobilePhone != null)
					{
						text3 = DESEncrypt.Decrypt(this.modelMembership.MobilePhone);
					}
					string text4 = this.modelmainten.RepairTime.ToString();
					this.modelDevice = this.bllDevice.GetModel(this.modelmainten.DeviceId);
					string text5 = "";
					string text6 = "";
					string text7 = "";
					string text8 = "";
					string text9 = "";
					if (this.modelDevice != null)
					{
						if (this.modelDevice.GuaranteePeriod > DateTime.Now)
						{
							text5 = "否";
						}
						else
						{
							text5 = "是";
						}
						text6 = this.modelDevice.DeviceName;
						text7 = this.bllSite.GetSiteNameByPath(this.modelDevice.SitePath);
						text8 = this.bllType.GetTypeNameByPath(this.modelDevice.TypeId.Value);
						text9 = this.bllBrand.getBrandNameByPath(this.modelDevice.ModelId.Value);
					}
					string faultyDescription = this.modelmainten.FaultyDescription;
					stringBuilder.AppendFormat("<fieldset>\r\n                        <legend>报修信息<img class='GroupBoxExpandButton' src='/wxzb/css/images/groupbox_expand.gif' t='{11}'></legend>\r\n                        <div>\r\n                        <table class='infoTable' cellspacing='1' cellpadding='3' border='0' style='width: 99%;display:{10}'>\r\n                            <tbody>\r\n                                <tr>\r\n                                    <td align='right' style='min-width: 105px;'  class='left_title_1 table_titlt_td'>报修单号：</td>\r\n                                    <td align='left' colspan='3'>{0}</td>\r\n                                </tr>\r\n                                <tr>\r\n                                    <td align='right' class='left_title_2'>报修人：</td>\r\n                                    <td align='left' class='table_content_td'>{1}</td>\r\n                                    <td align='right' style='min-width: 105px;'   class='left_title_2 table_titlt_td'>报修人电话：</td>\r\n                                    <td align='left' class='table_content_td'>{2}</td>\r\n                                </tr>\r\n                                <tr>\r\n                                    <td align='right' class='left_title_1'>报修时间：</td>\r\n                                    <td align='left'>{3}</td>\r\n                                    <td align='right' class='left_title_1'>是否过保：</td>\r\n                                    <td align='auto-style2'>{4}</td>\r\n                                </tr>\r\n                                <tr>\r\n                                    <td class='left_title_2'>设备名称：</td>\r\n                                    <td class='auto-style2'>{5}</td>\r\n                                    <td class='left_title_2'>设备地点：</td>\r\n                                    <td class='auto-style2'>{6}</td>\r\n                                </tr>\r\n                                <tr>\r\n                                    <td align='right' class='left_title_1'>设备类型：</td>\r\n                                    <td align='left'>{7}</td>\r\n                                    <td align='right' class='left_title_1'>设备品牌：</td>\r\n                                    <td align='left'>{8}</td>\r\n                                </tr>\r\n                                <tr>\r\n                                    <td align='right' class='left_title_2'>故障描述：</td>\r\n                                    <td align='left' colspan='3' style='white-space:normal;'>{9}</td>\r\n                                </tr>\r\n                            </tbody>\r\n                        </table>\r\n                        </div>\r\n                    </fieldset>", new object[]
					{
						repairCode,
						cname,
						text3,
						text4,
						text5,
						text6,
						text7,
						text8,
						text9,
						faultyDescription,
						text,
						text2
					});
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x000124E4 File Offset: 0x000106E4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400020F RID: 527
		private WXZB.Model.ZB_MaintenanceInfo modelmainten = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x04000210 RID: 528
		private WXZB.BLL.ZB_MaintenanceInfo bllmainten = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x04000211 RID: 529
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000212 RID: 530
		private YunEdu.Model.aspnet_Membership modelMembership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000213 RID: 531
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000214 RID: 532
		private WXZB.BLL.ZB_DeviceInfo bllDevice = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x04000215 RID: 533
		private WXZB.Model.ZB_DeviceInfo modelDevice = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x04000216 RID: 534
		private WXZB.BLL.ZB_SiteInfo bllSite = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x04000217 RID: 535
		private WXZB.BLL.ZB_TypeInfo bllType = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x04000218 RID: 536
		private WXZB.Model.ZB_TypeInfo modelType = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x04000219 RID: 537
		private WXZB.BLL.ZB_BrandInfo bllBrand = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x0400021A RID: 538
		private WXZB.Model.ZB_BrandInfo modelBrand = new WXZB.Model.ZB_BrandInfo();
	}
}
