using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.ajax
{
	// Token: 0x02000006 RID: 6
	public class zb_assign_list : IHttpHandler
	{
		// Token: 0x06000016 RID: 22 RVA: 0x000042F4 File Offset: 0x000024F4
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getschools"))
				{
					if (text2 == "assign")
					{
						this.Assign(context);
					}
				}
				else
				{
					this.GetSchools(context);
				}
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00004350 File Offset: 0x00002550
		private void Assign(HttpContext context)
		{
			string s = string.Empty;
			string value = context.Request.Form["AsignList"];
			Guid projectId = Guid.Parse(context.Request.Form["ProjectId"]);
			List<zb_assign_list.AssignList> list = JsonConvert.DeserializeObject<List<zb_assign_list.AssignList>>(value);
			if (list != null && list.Count > 0)
			{
				BM_Areas bm_Areas = new BM_Areas();
				WXZB.BLL.ZB_DeviceInfo zb_DeviceInfo = new WXZB.BLL.ZB_DeviceInfo();
				WXZB.BLL.ZB_Assign_Record zb_Assign_Record = new WXZB.BLL.ZB_Assign_Record();
				try
				{
					Random random = new Random();
					foreach (zb_assign_list.AssignList assignList in list)
					{
						zb_Assign_Record.AssignDevices(new WXZB.Model.ZB_Assign_Record
						{
							ColumnId = this._ac.modelAreaUser.ColumnID,
							ColumnPath = this._ac.modelAreaUser.ColumnPath,
							ProjectId = projectId,
							CreateTime = new DateTime?(DateTime.Now),
							Creator = new Guid(this._ac.UserId),
							SchoolId = assignList.ColumnId,
							AssignNo = string.Format("{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), random.Next(999))
						}, assignList.AssignDevices);
					}
					s = "success";
				}
				catch (Exception)
				{
					s = "fail";
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00004528 File Offset: 0x00002728
		private void GetSchools(HttpContext context)
		{
			BM_Areas bm_Areas = new BM_Areas();
			string text = DataSecurity.FilteSQLStr(context.Request.QueryString["EduStageCode"]);
			string text2 = "ColumnPath like '" + this._ac.modelAreaUser.ColumnPath + "%' and IsSub=0 and IsSchool=1";
			if (!string.IsNullOrEmpty(text))
			{
				text2 = text2 + " and charindex('|" + text + "|','|'+StageTypeCode+'|')>0";
			}
			DataTable dataTable = bm_Areas.GetList(text2).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				context.Response.Write(JsonConvert.SerializeObject(dataTable));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000045DC File Offset: 0x000027DC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000035 RID: 53
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x02000007 RID: 7
		[Serializable]
		private class AssignList
		{
			// Token: 0x17000003 RID: 3
			// (get) Token: 0x0600001B RID: 27 RVA: 0x00004604 File Offset: 0x00002804
			// (set) Token: 0x0600001C RID: 28 RVA: 0x0000461B File Offset: 0x0000281B
			public int ColumnId { get; set; }

			// Token: 0x17000004 RID: 4
			// (get) Token: 0x0600001D RID: 29 RVA: 0x00004624 File Offset: 0x00002824
			// (set) Token: 0x0600001E RID: 30 RVA: 0x0000463B File Offset: 0x0000283B
			public List<AssignDeviceInfo> AssignDevices { get; set; }
		}
	}
}
