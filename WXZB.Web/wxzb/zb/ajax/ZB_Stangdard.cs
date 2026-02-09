using System;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;

namespace WXZB.Web.wxzb.zb.ajax
{
	// Token: 0x0200005C RID: 92
	public class ZB_Stangdard : IHttpHandler
	{
		// Token: 0x06000229 RID: 553 RVA: 0x0002A634 File Offset: 0x00028834
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "getNum"))
					{
						if (text2 == "SaveNum")
						{
							this.SaveNum(context);
						}
					}
					else
					{
						this.getStangdard(context);
					}
				}
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0002A6AC File Offset: 0x000288AC
		private void getStangdard(HttpContext context)
		{
			ZB_Stangdard.StandardHtml standardHtml = new ZB_Stangdard.StandardHtml();
			standardHtml.code = 0;
			int id;
			if (!string.IsNullOrEmpty(context.Request["id"]) && int.TryParse(context.Request["id"], out id))
			{
				this.modelType = this.bllType.GetModel(id);
				if (this.modelType != null && this.modelType.TypeDepth > 1)
				{
					StringBuilder stringBuilder = new StringBuilder();
					DataTable dataTable = this.bllRule.GetList(0, string.Concat(new object[]
					{
						"ColumnId=",
						this.ac.modelAreaUser.ColumnID,
						" and TypeId=",
						this.modelType.ParentID
					}), "CreateDate").Tables[0];
					bool isCustom = false;
					string text = "";
					DataTable dataTable2 = this.bllNum.GetList(string.Format("TypeId='{0}'", this.modelType.Id)).Tables[0];
					if (dataTable2.Rows.Count > 0 && dataTable2.Rows[0]["IsCustom"].ToString().ToLower() == "true")
					{
						text = dataTable2.Rows[0]["CustomContent"].ToString();
						isCustom = true;
					}
					if (dataTable.Rows.Count > 0)
					{
						stringBuilder.Append("<table id='tdContent'><tr>");
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							stringBuilder.Append("<td style='vertical-align: top;width:" + 100m / dataTable.Rows.Count + "%;'>");
							stringBuilder.Append(dataRow["RuleDesc"].ToString());
							stringBuilder.Append("</td>");
						}
						stringBuilder.Append("</tr>");
						foreach (object obj2 in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							int num = 0;
							DataTable dataTable3 = this.bllNum.GetList(string.Format("ConfigId='{0}' and TypeId='{1}'", dataRow["ID"], this.modelType.Id)).Tables[0];
							if (dataTable3.Rows.Count > 0)
							{
								int.TryParse(dataTable3.Rows[0]["Count"].ToString(), out num);
							}
							stringBuilder.Append("<td style='text-align:center;'>标配数：");
							stringBuilder.Append(string.Concat(new object[]
							{
								"<input type='text' class='txtNum' ruleid='",
								dataRow["ID"].ToString(),
								"' value='",
								num,
								"' />"
							}));
							stringBuilder.Append("<span class='msgNum'>整数</span>");
							stringBuilder.Append("</td>");
						}
						stringBuilder.Append("</tr></table>");
						standardHtml.ContentHtml = stringBuilder.ToString();
						StringBuilder stringBuilder2 = new StringBuilder();
						stringBuilder2.Append("<table id='tbZDY'><tr>");
						string text2 = "";
						foreach (object obj3 in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj3;
							stringBuilder2.Append("<td style='vertical-align: top;width:" + 100m / dataTable.Rows.Count + "%;'>");
							stringBuilder2.Append(dataRow["RuleDesc"].ToString());
							stringBuilder2.Append("</td>");
							text2 = text2 + dataRow["ID"].ToString() + ",";
						}
						stringBuilder2.Append("</tr>");
						stringBuilder2.Append(string.Concat(new object[]
						{
							"<tr><td colspan='",
							dataTable.Rows.Count,
							"'><span style='color: red;'>*</span>自定义内容:<input id='txtZDY' ruleid='",
							text2,
							"' type='text' style='width: 450px;' value='",
							text,
							"' /><span id='msgContent' style='color: red; display: none;'>必填</span></td>"
						}));
						stringBuilder2.Append("</tr></table>");
						standardHtml.CustomHtml = stringBuilder2.ToString();
						standardHtml.IsCustom = isCustom;
						context.Response.Write(JsonConvert.SerializeObject(standardHtml));
						return;
					}
					standardHtml.ContentHtml = "<span style='color:red;'>请添加总类型的规则数据,才可设置标配。</span>";
					standardHtml.CustomHtml = "";
					standardHtml.IsCustom = false;
					standardHtml.code = 2;
					context.Response.Write(JsonConvert.SerializeObject(standardHtml));
					return;
				}
			}
			standardHtml.ContentHtml = "<span style='color:red;'>错误参数</span>";
			standardHtml.CustomHtml = "";
			standardHtml.IsCustom = false;
			standardHtml.code = 1;
			context.Response.Write(JsonConvert.SerializeObject(standardHtml));
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0002ACEC File Offset: 0x00028EEC
		private void SaveNum(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request["Id"]) && !string.IsNullOrEmpty(context.Request["IsCustom"]))
			{
				string[] array = context.Request["ruleId"].Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					DataTable dataTable = this.bllNum.GetList(string.Format("ConfigId='{0}' and TypeId='{1}'", array[i], context.Request["Id"])).Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						this.modelNum = this.bllNum.GetModel(new Guid(dataTable.Rows[0]["Id"].ToString()));
						if (context.Request["IsCustom"] == "true")
						{
							this.modelNum.Count = new int?(0);
							this.modelNum.CustomContent = context.Request["Content"];
							this.modelNum.IsCustom = true;
						}
						else
						{
							int value = 0;
							string[] array2 = context.Request["Num"].Split(new char[]
							{
								','
							}, StringSplitOptions.RemoveEmptyEntries);
							int.TryParse(array2[i], out value);
							this.modelNum.Count = new int?(value);
							this.modelNum.CustomContent = "";
							this.modelNum.IsCustom = false;
						}
						this.bllNum.Update(this.modelNum);
					}
					else
					{
						this.modelNum.Id = Guid.NewGuid();
						this.modelNum.TypeId = new int?(int.Parse(context.Request["Id"]));
						this.modelNum.UserId = new Guid(this.ac.UserId);
						if (context.Request["IsCustom"] == "true")
						{
							this.modelNum.Count = new int?(0);
							this.modelNum.CustomContent = context.Request["Content"];
							this.modelNum.IsCustom = true;
						}
						else
						{
							int value = 0;
							string[] array2 = context.Request["Num"].Split(new char[]
							{
								','
							}, StringSplitOptions.RemoveEmptyEntries);
							int.TryParse(array2[i], out value);
							this.modelNum.Count = new int?(value);
							this.modelNum.CustomContent = "";
							this.modelNum.IsCustom = false;
						}
						this.modelNum.CreateDate = new DateTime?(DateTime.Now);
						this.modelNum.ConfigId = new Guid(array[i]);
						this.bllNum.Add(this.modelNum);
					}
				}
				context.Response.Write("保存成功!");
			}
			else
			{
				context.Response.Write("参数错误");
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600022C RID: 556 RVA: 0x0002B05C File Offset: 0x0002925C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040004DC RID: 1244
		private WXZB.BLL.ZB_TypeInfo bllType = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x040004DD RID: 1245
		private WXZB.Model.ZB_TypeInfo modelType = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x040004DE RID: 1246
		private WXZB.BLL.ZB_ReportRule bllRule = new WXZB.BLL.ZB_ReportRule();

		// Token: 0x040004DF RID: 1247
		private WXZB.Model.ZB_ReportRule modelRule = new WXZB.Model.ZB_ReportRule();

		// Token: 0x040004E0 RID: 1248
		private WXZB.BLL.ZB_BaseNum bllNum = new WXZB.BLL.ZB_BaseNum();

		// Token: 0x040004E1 RID: 1249
		private WXZB.Model.ZB_BaseNum modelNum = new WXZB.Model.ZB_BaseNum();

		// Token: 0x040004E2 RID: 1250
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x0200005D RID: 93
		private class StandardHtml
		{
			// Token: 0x040004E3 RID: 1251
			public string ContentHtml;

			// Token: 0x040004E4 RID: 1252
			public string CustomHtml;

			// Token: 0x040004E5 RID: 1253
			public bool IsCustom;

			// Token: 0x040004E6 RID: 1254
			public int code;
		}
	}
}
