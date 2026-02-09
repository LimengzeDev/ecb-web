using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using WPSL.BLL;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WPSL.Web.wpsl.ajax
{
	// Token: 0x02000009 RID: 9
	public class wpsl_apply : IHttpHandler
	{
		// Token: 0x0600005E RID: 94 RVA: 0x0000C8E8 File Offset: 0x0000AAE8
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "save"))
				{
					if (text2 == "Apply_goods_allinfo")
					{
						this.GetApply_goods_allinfo(context);
					}
				}
				else
				{
					this.SaveApply(context);
				}
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000C944 File Offset: 0x0000AB44
		private void SaveApply(HttpContext context)
		{
			WPSL.BLL.wpsl_apply wpsl_apply = new WPSL.BLL.wpsl_apply();
			WPSL.BLL.wpsl_apply_goods wpsl_apply_goods = new WPSL.BLL.wpsl_apply_goods();
			WPSL.BLL.wpsl_flow_detail wpsl_flow_detail = new WPSL.BLL.wpsl_flow_detail();
			WPSL.BLL.wpsl_goods_stock wpsl_goods_stock = new WPSL.BLL.wpsl_goods_stock();
			WPSL.BLL.wpsl_check_records wpsl_check_records = new WPSL.BLL.wpsl_check_records();
			WPSL.Model.wpsl_apply_records wpsl_apply_records = new WPSL.Model.wpsl_apply_records();
			WPSL.BLL.wpsl_apply_records wpsl_apply_records2 = new WPSL.BLL.wpsl_apply_records();
			YunEdu.Model.JC_Department jc_Department = new YunEdu.Model.JC_Department();
			YunEdu.BLL.JC_Department jc_Department2 = new YunEdu.BLL.JC_Department();
			bool flag = false;
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("code", "false");
			dictionary.Add("msg", "保存失败！");
			dictionary.Add("ico", "2");
			string text = context.Request.Form["ApplyNo"];
			string title = StringHelper.ToText(context.Request.Form["title"]);
			string reason = StringHelper.ToText(context.Request.Form["reason"]);
			string value = context.Request.Form["goodsList"];
			string s = context.Request.Form["deptId"];
			jc_Department = jc_Department2.GetModel(int.Parse(s));
			List<WPSL.Web.wpsl.ajax.wpsl_apply.Goods> list = new List<WPSL.Web.wpsl.ajax.wpsl_apply.Goods>();
			WPSL.Model.wpsl_apply wpsl_apply2 = new WPSL.Model.wpsl_apply();
			if (!string.IsNullOrEmpty(value))
			{
				list = JsonConvert.DeserializeObject<List<WPSL.Web.wpsl.ajax.wpsl_apply.Goods>>(value);
			}
			if (!string.IsNullOrEmpty(text))
			{
				wpsl_apply2 = wpsl_apply.GetModel(text);
				wpsl_apply2.Title = title;
				wpsl_apply2.Reason = reason;
				wpsl_apply2.DeptId = new int?(jc_Department.ID);
				wpsl_apply2.DeptPath = jc_Department.DeptPath;
				wpsl_apply2.ApplyTime = new DateTime?(DateTime.Now);
				if (list.Count > 0)
				{
					foreach (WPSL.Web.wpsl.ajax.wpsl_apply.Goods goods in list)
					{
						WPSL.Model.wpsl_apply_goods wpsl_apply_goods2 = new WPSL.Model.wpsl_apply_goods();
						wpsl_apply_goods2.ColumnId = wpsl_apply2.ColumnId;
						wpsl_apply_goods2.ColumnPath = wpsl_apply2.ColumnPath;
						wpsl_apply_goods2.SerialNo = goods.SerialNo;
						wpsl_apply_goods2.Num = new int?(goods.GoodNum);
						wpsl_apply2.GoodsList.Add(wpsl_apply_goods2);
					}
				}
				flag = wpsl_apply.Update(wpsl_apply2);
				if (wpsl_apply2.StatusCode == 2.ToString() || wpsl_apply2.StatusCode == 6.ToString())
				{
					WPSL.Model.wpsl_flow_detail flow = wpsl_flow_detail.GetFlow(this._ac.modelAreaUser.ColumnID, 1.ToString());
					if (flow != null)
					{
						wpsl_apply2.FlowId = flow.FlowId;
						wpsl_apply2.FlowCode = flow.FlowCode;
						wpsl_apply2.StatusCode = 1.ToString();
						flag = wpsl_apply.Update(wpsl_apply2);
						wpsl_apply_records.ColumnId = wpsl_apply2.ColumnId.Value;
						wpsl_apply_records.ColumnPath = wpsl_apply2.ColumnPath;
						wpsl_apply_records.ApplyNo = wpsl_apply2.ApplyNo;
						wpsl_apply_records.Modifier = wpsl_apply2.Applier;
						wpsl_apply_records.ModifTime = new DateTime?(DateTime.Now);
						wpsl_apply_records.FlowCode = "";
						wpsl_apply_records.FlowId = Guid.Empty;
						wpsl_apply_records.StatusCode = 1.ToString();
						wpsl_apply_records2.Add(wpsl_apply_records);
					}
					else
					{
						dictionary["msg"] = "添加失败，未设置申领审核流程！";
					}
				}
				else if (wpsl_apply2.StatusCode == 1.ToString())
				{
					if (!wpsl_check_records.ExitsRecord(wpsl_apply2.ColumnId.Value, wpsl_apply2.ApplyNo))
					{
						flag = wpsl_apply.Update(wpsl_apply2);
					}
					else
					{
						dictionary["msg"] = "保存失败，申购单已处于审核流程中！";
					}
				}
				else
				{
					dictionary["msg"] = "保存失败，申购单已处于审核流程中！";
				}
			}
			else
			{
				WPSL.Model.wpsl_flow_detail flow = wpsl_flow_detail.GetFlow(this._ac.modelAreaUser.ColumnID, 1.ToString());
				if (flow != null)
				{
					wpsl_apply2.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
					wpsl_apply2.ColumnPath = this._ac.modelAreaUser.ColumnPath;
					wpsl_apply2.ApplyTime = new DateTime?(DateTime.Now);
					wpsl_apply2.Applier = new Guid(this._ac.UserId);
					wpsl_apply2.FlowId = flow.FlowId;
					wpsl_apply2.FlowCode = flow.FlowCode;
					wpsl_apply2.IsPrint = false;
					wpsl_apply2.Reason = reason;
					wpsl_apply2.DeptId = new int?(jc_Department.ID);
					wpsl_apply2.DeptPath = jc_Department.DeptPath;
					wpsl_apply2.Title = title;
					wpsl_apply2.StatusCode = 1.ToString();
					wpsl_apply2.IsPrint = false;
					if (list.Count > 0)
					{
						foreach (WPSL.Web.wpsl.ajax.wpsl_apply.Goods goods in list)
						{
							WPSL.Model.wpsl_apply_goods wpsl_apply_goods2 = new WPSL.Model.wpsl_apply_goods();
							wpsl_apply_goods2.ColumnId = wpsl_apply2.ColumnId;
							wpsl_apply_goods2.ColumnPath = wpsl_apply2.ColumnPath;
							wpsl_apply_goods2.SerialNo = goods.SerialNo;
							wpsl_apply_goods2.Num = new int?(goods.GoodNum);
							wpsl_apply2.GoodsList.Add(wpsl_apply_goods2);
						}
					}
					flag = wpsl_apply.Add(wpsl_apply2);
					wpsl_apply_records.ColumnId = wpsl_apply2.ColumnId.Value;
					wpsl_apply_records.ColumnPath = wpsl_apply2.ColumnPath;
					wpsl_apply_records.ApplyNo = wpsl_apply2.ApplyNo;
					wpsl_apply_records.Modifier = wpsl_apply2.Applier;
					wpsl_apply_records.ModifTime = new DateTime?(DateTime.Now);
					wpsl_apply_records.FlowCode = "";
					wpsl_apply_records.FlowId = Guid.Empty;
					wpsl_apply_records.StatusCode = 1.ToString();
					wpsl_apply_records2.Add(wpsl_apply_records);
				}
				else
				{
					dictionary["msg"] = "添加失败，未设置申领审核流程！";
				}
			}
			if (flag)
			{
				dictionary["code"] = "true";
				dictionary["msg"] = "添加成功！";
				dictionary["ico"] = "1";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000D03C File Offset: 0x0000B23C
		public void GetApply_goods_allinfo(HttpContext context)
		{
			string text = DataSecurity.FilteSQLStrAll(context.Request["ApplyNo"]);
			WPSL.Model.wpsl_apply model = new WPSL.BLL.wpsl_apply().GetModel(text);
			DataTable value = new WPSL.BLL.wpsl_apply_goods().GetGoodsList(0, "ApplyNo='" + text + "'", "wpsl_goods.SerialNo", "wpsl_goods.SerialNo,Name,Unit,Num").Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			stringBuilder.Append("\"ApplyNo\":\"" + text + "\",");
			if (model != null)
			{
				stringBuilder.Append("\"Title\":\"" + model.Title + "\",");
				stringBuilder.Append("\"Reason\":\"" + model.Reason + "\",");
				stringBuilder.Append("\"Applier\":\"" + new YunEdu.BLL.aspnet_Users().GetCName(model.Applier) + "\",");
				string text2 = "";
				string userName = new YunEdu.BLL.aspnet_Users().GetUserName(model.Applier);
				DataTable dataTable = new YunEdu.BLL.JC_TeacherDept().GetTeacherDepts(userName).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					text2 = text2 + dataRow["DeptName"].ToString() + ",";
				}
				if (text2.Length > 0)
				{
					text2 = text2.Remove(text2.Length - 1, 1);
				}
				stringBuilder.Append("\"Dept\":\"" + text2 + "\",");
			}
			stringBuilder.Append("\"list\":" + JsonConvert.SerializeObject(value));
			stringBuilder.Append("}");
			context.Response.Write(stringBuilder.ToString());
			context.Response.End();
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000061 RID: 97 RVA: 0x0000D264 File Offset: 0x0000B464
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000059 RID: 89
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0200000A RID: 10
		private class Goods
		{
			// Token: 0x17000019 RID: 25
			// (get) Token: 0x06000063 RID: 99 RVA: 0x0000D28C File Offset: 0x0000B48C
			// (set) Token: 0x06000064 RID: 100 RVA: 0x0000D2A3 File Offset: 0x0000B4A3
			public string SerialNo { get; set; }

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x06000065 RID: 101 RVA: 0x0000D2AC File Offset: 0x0000B4AC
			// (set) Token: 0x06000066 RID: 102 RVA: 0x0000D2C3 File Offset: 0x0000B4C3
			public int GoodNum { get; set; }
		}
	}
}
