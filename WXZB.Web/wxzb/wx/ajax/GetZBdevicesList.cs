using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using Newtonsoft.Json;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.wx.ajax
{
	// Token: 0x02000029 RID: 41
	public class GetZBdevicesList : AdminCommonJC
	{
		// Token: 0x060000F3 RID: 243 RVA: 0x00012590 File Offset: 0x00010790
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (base.Request.QueryString["tp"] != null)
				{
					this._type = base.Request.QueryString["tp"];
				}
				string type = this._type;
				if (type != null)
				{
					if (type == "device")
					{
						this.GetDevice();
					}
				}
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00012608 File Offset: 0x00010808
		private void GetDevice()
		{
			DataTable dataTable = new DataTable();
			dataTable = GetRecordByPageOrder.GetModel("ZB_DeviceInfo", "", "", null).Tables[0];
			GetZBdevicesList.DeviceModel deviceModel = new GetZBdevicesList.DeviceModel();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			string text = 0.ToString();
			foreach (object obj in GetRecordByPageOrder.GetModel("ZB_DeviceInfo", "", string.Concat(new string[]
			{
				"DeviceState='",
				text,
				"'  and SiteId in (select SiteId from ZB_Site where ColumnId=",
				base.modelAreaUser.ColumnID.ToString(),
				")  order by TypeId"
			}), null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.type1 = this.blltype.GetModel(int.Parse(dataRow["TypeId"].ToString()));
				if (this.type1 != null)
				{
					WXZB.Model.ZB_TypeInfo model = this.blltype.GetModel(int.Parse(this.type1.ParentID.ToString()));
					if (model != null)
					{
						if (!string.IsNullOrEmpty(dataRow["SiteId"].ToString()))
						{
							this.modelsite = this.bllsite.GetModel(int.Parse(dataRow["SiteId"].ToString()));
							if (this.modelsite != null)
							{
								stringBuilder.Append(string.Concat(new object[]
								{
									"{\"OneId\":\"",
									model.Id,
									"\",\"OneName\":\"",
									model.TypeName,
									"\",\"TwoId\":\"",
									this.type1.Id,
									"\",\"TwoName\":\"",
									this.type1.TypeName,
									"\",\"ThreeName\":\"",
									dataRow["DeviceName"],
									"\",\"ThreeId\":\"",
									dataRow["Id"],
									"\",\"Code\":\"",
									dataRow["DeviceCode"],
									"\",\"Site\":\"",
									this.modelsite.SiteName,
									"\"},"
								}));
							}
						}
					}
				}
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.Append("]");
			deviceModel.rows = stringBuilder.ToString();
			deviceModel.total = dataTable.Rows.Count;
			deviceModel.footer = "[]";
			base.Response.Write(JsonConvert.SerializeObject(deviceModel));
			base.Response.End();
		}

		// Token: 0x0400021B RID: 539
		private WXZB.BLL.ZB_DeviceInfo blldevice = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x0400021C RID: 540
		private WXZB.Model.ZB_DeviceInfo modeldevice = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x0400021D RID: 541
		private WXZB.BLL.ZB_TypeInfo blltype = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x0400021E RID: 542
		private WXZB.Model.ZB_TypeInfo type1 = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x0400021F RID: 543
		private WXZB.BLL.ZB_SiteInfo bllsite = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x04000220 RID: 544
		private WXZB.Model.ZB_SiteInfo modelsite = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x04000221 RID: 545
		private WXZB.BLL.ZB_BrandInfo bllbrand = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x04000222 RID: 546
		private WXZB.Model.ZB_BrandInfo modelbrand = new WXZB.Model.ZB_BrandInfo();

		// Token: 0x04000223 RID: 547
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000224 RID: 548
		private YunEdu.Model.BM_Areas modelAreas = new YunEdu.Model.BM_Areas();

		// Token: 0x04000225 RID: 549
		private string _type = "";

		// Token: 0x04000226 RID: 550
		private StringBuilder sb = new StringBuilder();

		// Token: 0x04000227 RID: 551
		protected HtmlForm form1;

		// Token: 0x0200002A RID: 42
		public class CommonModel
		{
			// Token: 0x17000010 RID: 16
			// (get) Token: 0x060000F6 RID: 246 RVA: 0x000129F0 File Offset: 0x00010BF0
			// (set) Token: 0x060000F7 RID: 247 RVA: 0x00012A07 File Offset: 0x00010C07
			public string Content { get; set; }

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x060000F8 RID: 248 RVA: 0x00012A10 File Offset: 0x00010C10
			// (set) Token: 0x060000F9 RID: 249 RVA: 0x00012A27 File Offset: 0x00010C27
			public int totalPages { get; set; }

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x060000FA RID: 250 RVA: 0x00012A30 File Offset: 0x00010C30
			// (set) Token: 0x060000FB RID: 251 RVA: 0x00012A47 File Offset: 0x00010C47
			public int totalCount { get; set; }
		}

		// Token: 0x0200002B RID: 43
		public class DeviceModel
		{
			// Token: 0x17000013 RID: 19
			// (get) Token: 0x060000FD RID: 253 RVA: 0x00012A58 File Offset: 0x00010C58
			// (set) Token: 0x060000FE RID: 254 RVA: 0x00012A6F File Offset: 0x00010C6F
			public string footer { get; set; }

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x060000FF RID: 255 RVA: 0x00012A78 File Offset: 0x00010C78
			// (set) Token: 0x06000100 RID: 256 RVA: 0x00012A8F File Offset: 0x00010C8F
			public string rows { get; set; }

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x06000101 RID: 257 RVA: 0x00012A98 File Offset: 0x00010C98
			// (set) Token: 0x06000102 RID: 258 RVA: 0x00012AAF File Offset: 0x00010CAF
			public int total { get; set; }
		}
	}
}
