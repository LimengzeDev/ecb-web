using System;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.wx.ajax
{
	// Token: 0x02000025 RID: 37
	public class Handler1 : IHttpHandler
	{
		// Token: 0x060000DD RID: 221 RVA: 0x00011CDE File Offset: 0x0000FEDE
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			this.GetDevice(context);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00011CFC File Offset: 0x0000FEFC
		private void GetDevice(HttpContext context)
		{
			AdminCommonJC adminCommonJC = new AdminCommonJC();
			Handler1.DeviceModel deviceModel = new Handler1.DeviceModel();
			StringBuilder stringBuilder = new StringBuilder();
			string text = 0.ToString();
			DataTable dataTable = GetRecordByPageOrder.GetModel("ZB_DeviceInfo", "", string.Concat(new string[]
			{
				"DeviceState='",
				text,
				"'and ColumnId = '",
				adminCommonJC.modelAreaUser.ColumnID.ToString(),
				"'  order by TypeId "
			}), null).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				stringBuilder.Append("[");
				foreach (object obj in dataTable.Rows)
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
			}
			deviceModel.rows = stringBuilder.ToString();
			deviceModel.total = dataTable.Rows.Count;
			deviceModel.footer = "[]";
			context.Response.Write(JsonConvert.SerializeObject(deviceModel));
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00012040 File Offset: 0x00010240
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040001FE RID: 510
		private WXZB.BLL.ZB_DeviceInfo blldevice = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040001FF RID: 511
		private WXZB.Model.ZB_DeviceInfo modeldevice = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x04000200 RID: 512
		private WXZB.BLL.ZB_TypeInfo blltype = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x04000201 RID: 513
		private WXZB.Model.ZB_TypeInfo type1 = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x04000202 RID: 514
		private WXZB.BLL.ZB_SiteInfo bllsite = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x04000203 RID: 515
		private WXZB.Model.ZB_SiteInfo modelsite = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x04000204 RID: 516
		private WXZB.BLL.ZB_BrandInfo bllbrand = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x04000205 RID: 517
		private WXZB.Model.ZB_BrandInfo modelbrand = new WXZB.Model.ZB_BrandInfo();

		// Token: 0x04000206 RID: 518
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000207 RID: 519
		private YunEdu.Model.BM_Areas modelAreas = new YunEdu.Model.BM_Areas();

		// Token: 0x04000208 RID: 520
		private string _type = "";

		// Token: 0x02000026 RID: 38
		public class CommonModel
		{
			// Token: 0x17000009 RID: 9
			// (get) Token: 0x060000E1 RID: 225 RVA: 0x000120E4 File Offset: 0x000102E4
			// (set) Token: 0x060000E2 RID: 226 RVA: 0x000120FB File Offset: 0x000102FB
			public string Content { get; set; }

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x060000E3 RID: 227 RVA: 0x00012104 File Offset: 0x00010304
			// (set) Token: 0x060000E4 RID: 228 RVA: 0x0001211B File Offset: 0x0001031B
			public int totalPages { get; set; }

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x060000E5 RID: 229 RVA: 0x00012124 File Offset: 0x00010324
			// (set) Token: 0x060000E6 RID: 230 RVA: 0x0001213B File Offset: 0x0001033B
			public int totalCount { get; set; }
		}

		// Token: 0x02000027 RID: 39
		public class DeviceModel
		{
			// Token: 0x1700000C RID: 12
			// (get) Token: 0x060000E8 RID: 232 RVA: 0x0001214C File Offset: 0x0001034C
			// (set) Token: 0x060000E9 RID: 233 RVA: 0x00012163 File Offset: 0x00010363
			public string footer { get; set; }

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x060000EA RID: 234 RVA: 0x0001216C File Offset: 0x0001036C
			// (set) Token: 0x060000EB RID: 235 RVA: 0x00012183 File Offset: 0x00010383
			public string rows { get; set; }

			// Token: 0x1700000E RID: 14
			// (get) Token: 0x060000EC RID: 236 RVA: 0x0001218C File Offset: 0x0001038C
			// (set) Token: 0x060000ED RID: 237 RVA: 0x000121A3 File Offset: 0x000103A3
			public int total { get; set; }
		}
	}
}
