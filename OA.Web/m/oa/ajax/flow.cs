using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using JsonHelper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace OA.Web.m.oa.ajax
{
	// Token: 0x02000004 RID: 4
	public class flow : IHttpHandler
	{
		// Token: 0x06000010 RID: 16 RVA: 0x00005458 File Offset: 0x00003658
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string key;
			switch (key = text)
			{
			case "save":
				this.FlowSave(context);
				return;
			case "getmodel":
				this.GetFlow(context);
				return;
			case "getflowbytype":
				this.getflowbytype(context);
				return;
			case "GetFlowsByRange":
				this.GetFlowsByRange(context);
				return;
			case "getCategory":
				this.getCategory(context);
				return;
			case "getcheckuser":
				this.getcheckuser(context);
				return;
			case "getflowlist":
				this.getflowlist(context);
				return;
			case "getstatus":
				this.getstatus(context);
				return;
			case "delflow":
				this.delflow(context);
				return;
			case "delapply":
				this.delapply(context);
				break;

				return;
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000055A8 File Offset: 0x000037A8
		private void delapply(HttpContext context)
		{
			string text = context.Request.Form["Id"];
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (text != "")
			{
				OA.Model.OA_Flow_ApplyInfo model = new OA.BLL.OA_Flow_ApplyInfo().GetModel(new Guid(text));
				if (model != null)
				{
					new OA.BLL.OA_Flow_ApplyInfo().Delete(new Guid(text));
					new OA.BLL.OA_Flow_InApproval().Deletebyapplyid(new Guid(text));
				}
				dictionary["code"] = "0";
				dictionary["msg"] = "删除成功！";
			}
			else
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "Id不存在！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00005668 File Offset: 0x00003868
		private void delflow(HttpContext context)
		{
			string text = context.Request.Form["Id"];
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (text != "")
			{
				this.model_approveFlow = this.bll_approveFlow.GetModel(new Guid(text));
				if (this.model_approveFlow != null)
				{
					this.bll_approveFlow.Delete(new Guid(text));
					this.bll_checkuser.Deletebyflowid(new Guid(text));
				}
				dictionary["code"] = "0";
				dictionary["msg"] = "删除成功！";
			}
			else
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "Id不存在！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00005734 File Offset: 0x00003934
		private void getstatus(HttpContext context)
		{
			string text = string.Empty;
			text = "[{\"id\":\"0\",\"value\":\"请选择\"},";
			foreach (object obj in Enum.GetValues(typeof(CommonEnum.ApplyStatus)))
			{
				CommonEnum.ApplyStatus applyStatus = (CommonEnum.ApplyStatus)obj;
				text += "{";
				string str = text;
				string str2 = "\"id\":\"";
				int num = (int)applyStatus;
				text = str + str2 + num.ToString() + "\",";
				text = text + "\"value\":\"" + EnumDescription.GetDescription(applyStatus) + "\"";
				text += "},";
			}
			text = text.Substring(0, text.Length - 1);
			text += "]";
			context.Response.Write(text);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00005814 File Offset: 0x00003A14
		private void getflowlist(HttpContext context)
		{
			string userId = context.Request.Form["userId"];
			string strWhere = string.Empty;
			if (!string.IsNullOrEmpty(context.Request.Form["where"]))
			{
				DataTable data_where = JsonHelper.Json.JsonToDataTable(context.Request.Form["where"]);
				strWhere = this.strWhere(data_where, userId);
			}
			else
			{
				strWhere = "1=1";
			}
			int num = int.Parse(context.Request.Form["display"]);
			flow.ListInfos listInfos = new flow.ListInfos();
			int pageIndex = int.Parse(context.Request.Form["page"]);
			int count = YunEdu.Common.GetRecordByPageOrder.GetCount("OA_Flow a", strWhere, null);
			DataTable dataTable = YunEdu.Common.GetRecordByPageOrder.GetList("OA_Flow a ", num, pageIndex, "*", strWhere, "Id", null).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				dataTable.Columns.Add("categorytext");
				dataTable.Columns.Add("rangetext");
				dataTable.Columns.Add("modename");
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.model_category = this.bll_category.GetModel(int.Parse(dataRow["CategoryId"].ToString()));
					if (this.model_category != null)
					{
						dataRow["categorytext"] = this.model_category.value;
					}
					if (dataRow["Range"].ToString() != "")
					{
						List<OA_Flow_Range> list = JsonConvert.DeserializeObject<List<OA_Flow_Range>>(dataRow["Range"].ToString());
						foreach (OA_Flow_Range oa_Flow_Range in list)
						{
							DataRow dataRow2;
							(dataRow2 = dataRow)["rangetext"] = dataRow2["rangetext"] + oa_Flow_Range.name + ",";
						}
						dataRow["rangetext"] = dataRow["rangetext"].ToString().Substring(0, dataRow["rangetext"].ToString().Length - 1);
					}
					if (dataRow["Mode"].ToString() == "0")
					{
						dataRow["modename"] = "自由流程";
					}
					else
					{
						dataRow["modename"] = "固定流程";
					}
				}
			}
			listInfos.dt = dataTable;
			listInfos.totalCount = count;
			listInfos.totalPages = (int)Math.Ceiling((double)count / (double)num);
			context.Response.Write(JsonConvert.SerializeObject(listInfos));
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00005B44 File Offset: 0x00003D44
		private void getcheckuser(HttpContext context)
		{
			string g = context.Request.QueryString["id"];
			DataTable dataTable = this.bll_checkuser.GetList(0, "FlowGroupId = '" + new Guid(g) + "'", "FlowCode").Tables[0];
			List<object> list = new List<object>();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string text = "";
				string text2 = "";
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary["class"] = "";
				dictionary["title"] = dataRow["title"].ToString();
				dictionary["mode"] = dataRow["Checktype"].ToString();
				dictionary["code"] = dataRow["FlowCode"].ToString();
				string value = dataRow["CheckUser"].ToString();
				try
				{
					List<OA_Flow_Range> list2 = JsonConvert.DeserializeObject<List<OA_Flow_Range>>(value);
					foreach (OA_Flow_Range oa_Flow_Range in list2)
					{
						text = text + oa_Flow_Range.name + ",";
					}
					if (!string.IsNullOrEmpty(text))
					{
						text = text.Substring(0, text.Length - 1);
					}
				}
				catch (Exception)
				{
					text = "";
				}
				dictionary["shenpi"] = text;
				dictionary["shenpiIds"] = dataRow["CheckUser"].ToString();
				try
				{
					string value2 = dataRow["Carboncopy"].ToString();
					List<OA_Flow_Range> list3 = JsonConvert.DeserializeObject<List<OA_Flow_Range>>(value2);
					foreach (OA_Flow_Range oa_Flow_Range2 in list3)
					{
						text2 = text2 + oa_Flow_Range2.name + ",";
					}
					if (!string.IsNullOrEmpty(text2))
					{
						text2 = text2.Substring(0, text2.Length - 1);
					}
				}
				catch (Exception)
				{
					text2 = "";
				}
				dictionary["chaosong"] = text2;
				dictionary["chaosongIds"] = dataRow["Carboncopy"].ToString();
				list.Add(new Dictionary<string, object>
				{
					{
						"obj",
						dictionary
					}
				});
			}
			context.Response.Write(JsonConvert.SerializeObject(list));
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00005E68 File Offset: 0x00004068
		private void getCategory(HttpContext context)
		{
			DataTable value = this.bll_category.GetList(" 1=1 ").Tables[0];
			context.Response.Write(JsonConvert.SerializeObject(value));
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00005EA4 File Offset: 0x000040A4
		private void getflowbytype(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			DataTable value;
			if (!string.IsNullOrEmpty(text))
			{
				value = this.bll_approveFlow.GetList("CategoryId='" + text + "'").Tables[0];
			}
			else
			{
				value = this.bll_approveFlow.GetList("1=1").Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(value));
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00005F28 File Offset: 0x00004128
		private void GetFlowsByRange(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string strWhere = "1=1";
			if (!string.IsNullOrEmpty(text))
			{
				strWhere = "CategoryId='" + YunEdu.Common.DataSecurity.FilteSQLStr(text) + "'";
			}
			DataTable dataTable = this.bll_approveFlow.GetList(strWhere).Tables[0];
			DataTable dataTable2 = dataTable.Clone();
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				YunEdu.BLL.JC_TeacherDept jc_TeacherDept = new YunEdu.BLL.JC_TeacherDept();
				DataSet teacherDepts = jc_TeacherDept.GetTeacherDepts(this.ac.UserName);
				List<string> list = new List<string>();
				if (teacherDepts != null && teacherDepts.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in teacherDepts.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						list.Add(dataRow["ID"].ToString());
					}
				}
				foreach (object obj2 in dataTable.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					bool flag = false;
					string value = dataRow2["Range"].ToString();
					if (!string.IsNullOrEmpty(value))
					{
						List<OA_Flow_Range> list2 = JsonConvert.DeserializeObject<List<OA_Flow_Range>>(value);
						foreach (OA_Flow_Range oa_Flow_Range in list2)
						{
							if (this.ac.UserId.ToLower().Equals(oa_Flow_Range.userid.ToLower()))
							{
								flag = true;
								break;
							}
							if (!string.IsNullOrEmpty(oa_Flow_Range.deptId))
							{
								YunEdu.Model.JC_Department model = this.bll_dept.GetModel(int.Parse(oa_Flow_Range.deptId));
								if (model != null)
								{
									foreach (string str in list)
									{
										if (("|" + str + "|").IndexOf("|" + model.DeptPath + "|") > -1)
										{
											flag = true;
											break;
										}
									}
									if (flag)
									{
										break;
									}
								}
							}
							else if (string.IsNullOrEmpty(oa_Flow_Range.deptId) && string.IsNullOrEmpty(oa_Flow_Range.userid) && oa_Flow_Range.columnid.Equals(this.ac.modelAreaUser.ColumnID.ToString()))
							{
								flag = true;
								break;
							}
						}
					}
					if (flag)
					{
						dataTable2.Rows.Add(dataRow2.ItemArray);
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(dataTable2));
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00006280 File Offset: 0x00004480
		private void FlowSave(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string value = context.Request.Form["postData"];
			string value2 = context.Request.Form["postFlow"];
			string g = this.ac.UserId.ToString();
			string value3 = context.Request.Form["postRule"];
			if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(value2))
			{
				try
				{
					flow.FlowData flowData = JsonConvert.DeserializeObject<flow.FlowData>(value);
					JArray jarray = (JArray)JsonConvert.DeserializeObject(value2);
					JArray jarray2 = (JArray)JsonConvert.DeserializeObject(value3);
					if (flowData != null && jarray != null)
					{
						this.model_approveFlow.CategoryId = flowData.category;
						this.model_approveFlow.FlowDescription = flowData.description;
						this.model_approveFlow.FlowName = flowData.name;
						this.model_approveFlow.FormDesign = flowData.formDesign;
						this.model_approveFlow.Mode = new int?(int.Parse(flowData.mode));
						this.model_approveFlow.Range = flowData.range;
						if (!string.IsNullOrEmpty(flowData.id))
						{
							this.model_approveFlow.Id = new Guid(flowData.id);
							this.bll_approveFlow.Update(this.model_approveFlow);
							this.bll_checkuser.Deletebyflowid(new Guid(flowData.id));
						}
						else
						{
							this.bll_approveFlow.Add(this.model_approveFlow);
						}
						for (int i = 0; i < jarray.Count; i++)
						{
							JObject jobject = (JObject)jarray[i]["obj"];
							this.model_checkuser = new OA.Model.OA_Flow_CheckUser();
							this.model_checkuser.Carboncopy = jobject["chaosongIds"].ToString();
							this.model_checkuser.CheckUser = jobject["shenpiIds"].ToString();
							this.model_checkuser.Checktype = int.Parse(jobject["mode"].ToString());
							this.model_checkuser.FlowCode = jobject["code"].ToString();
							this.model_checkuser.Title = jobject["title"].ToString();
							this.model_checkuser.FlowGroupId = this.model_approveFlow.Id;
							this.model_checkuser.LastEditTime = DateTime.Now;
							this.model_checkuser.LastEditor = new Guid(g);
							this.bll_checkuser.Add(this.model_checkuser);
						}
						string text = "";
						string text2 = "";
						string text3 = "";
						string text4 = "";
						string text5 = "";
						for (int j = 0; j < jarray2.Count; j++)
						{
							JObject jobject2 = (JObject)jarray2[j]["obj"];
							string a;
							if ((a = jobject2["title"].ToString()) != null)
							{
								if (!(a == "标签"))
								{
									if (!(a == "日期"))
									{
										if (!(a == "增长值"))
										{
											if (a == "输入框")
											{
												text4 = text4 + jobject2["value"].ToString() + "|";
												text5 = text5 + 4.ToString() + "|";
											}
										}
										else
										{
											text3 = jobject2["value"].ToString();
											text5 = text5 + 3.ToString() + "|";
										}
									}
									else
									{
										text2 = text2 + jobject2["value"].ToString() + "|";
										text5 = text5 + 1.ToString() + "|";
									}
								}
								else
								{
									text = text + jobject2["value"].ToString() + "|";
									text5 = text5 + 2.ToString() + "|";
								}
							}
						}
						if (this.model_approveFlow.NumruleId != Guid.Empty)
						{
							this.model_numrule = this.bll_numrule.GetModel(this.model_approveFlow.NumruleId);
							this.model_numrule.Addrule = text3.TrimEnd(new char[]
							{
								'|'
							});
							this.model_numrule.Datespan = text2.TrimEnd(new char[]
							{
								'|'
							});
							this.model_numrule.Textspan = text.TrimEnd(new char[]
							{
								'|'
							});
							this.model_numrule.Input = text4.TrimEnd(new char[]
							{
								'|'
							});
							this.model_numrule.Joinchar = flowData.rulejoin;
							this.model_numrule.Order = text5.TrimEnd(new char[]
							{
								'|'
							});
							this.bll_numrule.Update(this.model_numrule);
						}
						else
						{
							this.model_numrule = new OA.Model.OA_Flow_NumRule();
							this.model_numrule.Addrule = text3.TrimEnd(new char[]
							{
								'|'
							});
							this.model_numrule.Datespan = text2.TrimEnd(new char[]
							{
								'|'
							});
							this.model_numrule.Textspan = text.TrimEnd(new char[]
							{
								'|'
							});
							this.model_numrule.Input = text4.TrimEnd(new char[]
							{
								'|'
							});
							this.model_numrule.Joinchar = flowData.rulejoin;
							this.model_numrule.Order = text5.TrimEnd(new char[]
							{
								'|'
							});
							this.bll_numrule.Add(this.model_numrule);
							this.model_approveFlow.NumruleId = this.model_numrule.Id;
							this.bll_approveFlow.Update(this.model_approveFlow);
						}
						dictionary["code"] = "0";
					}
					goto IL_685;
				}
				catch (Exception ex)
				{
					dictionary["code"] = "2";
					dictionary["msg"] = ex.Message;
					goto IL_685;
				}
			}
			dictionary["code"] = "1";
			dictionary["msg"] = "提交的数据存在问题！";
			IL_685:
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00006940 File Offset: 0x00004B40
		private void GetFlow(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			string text = "[";
			Guid guid;
			if (Guid.TryParse(context.Request.QueryString["id"], out guid))
			{
				this.model_approveFlow = this.bll_approveFlow.GetModel(guid);
				if (this.model_approveFlow != null)
				{
					flow.FlowData flowData = new flow.FlowData();
					flowData.id = this.model_approveFlow.Id.ToString();
					flowData.category = this.model_approveFlow.CategoryId;
					flowData.name = this.model_approveFlow.FlowName;
					flowData.description = this.model_approveFlow.FlowDescription;
					flowData.mode = this.model_approveFlow.Mode.ToString();
					flowData.formDesign = this.model_approveFlow.FormDesign;
					flowData.range = this.model_approveFlow.Range;
					if (this.model_approveFlow.Range != "")
					{
						string text2 = "";
						List<OA_Flow_Range> list = JsonConvert.DeserializeObject<List<OA_Flow_Range>>(this.model_approveFlow.Range);
						foreach (OA_Flow_Range oa_Flow_Range in list)
						{
							text2 = text2 + oa_Flow_Range.name + ",";
						}
						text2 = text2.Substring(0, text2.Length - 1);
						flowData.rangetext = text2;
					}
					this.model_numrule = this.bll_numrule.GetModel(this.model_approveFlow.NumruleId);
					string text3 = "";
					if (this.model_numrule != null)
					{
						flowData.rulejoin = this.model_numrule.Joinchar;
						string[] array = this.model_numrule.Order.Split(new char[]
						{
							'|'
						});
						DataTable dataTable = this.bll_numrule.GetList("Id='" + this.model_approveFlow.NumruleId + "'").Tables[0];
						int num = 0;
						DataTable dataTable2 = new OA.BLL.OA_Flow_ApplyInfo().GetList(1, "FlowGroupId='" + guid + "'  and ApplyNo !='' ", "Applilertime desc").Tables[0];
						int num2 = 1;
						foreach (string text4 in array)
						{
							string text5 = "";
							string rulespanDescription = CommonEnum.GetRulespanDescription(text4);
							string a;
							if ((a = text4) != null)
							{
								if (!(a == "1"))
								{
									if (!(a == "2"))
									{
										if (!(a == "3"))
										{
											if (a == "4")
											{
												text5 = "输入框";
												text3 = text3 + dataTable.Rows[0][rulespanDescription].ToString() + this.model_numrule.Joinchar;
											}
										}
										else
										{
											text5 = "增长值";
											if (dataTable2.Rows.Count > 0)
											{
												num = int.Parse(dataTable2.Rows[0]["ApplyNo"].ToString().Substring(text3.Length, int.Parse(dataTable.Rows[0][rulespanDescription].ToString().Split(new char[]
												{
													'|'
												})[0])));
											}
											text3 = text3 + (num + int.Parse(dataTable.Rows[0][rulespanDescription].ToString().Split(new char[]
											{
												'|'
											})[2])).ToString().PadLeft(int.Parse(dataTable.Rows[0][rulespanDescription].ToString().Split(new char[]
											{
												'|'
											})[0]), '0') + this.model_numrule.Joinchar;
										}
									}
									else
									{
										text5 = "标签";
										text3 = text3 + dataTable.Rows[0][rulespanDescription].ToString() + this.model_numrule.Joinchar;
									}
								}
								else
								{
									text5 = "日期";
									text3 = text3 + DateTime.Now.ToString(dataTable.Rows[0][rulespanDescription].ToString()) + this.model_numrule.Joinchar;
								}
							}
							text += "{\"obj\":";
							object obj = text;
							text = string.Concat(new object[]
							{
								obj,
								"{\"class\":\"\",\"title\":\"",
								text5,
								"\",\"value\":\"",
								dataTable.Rows[0][rulespanDescription].ToString(),
								"\",\"num\":\"",
								num2,
								"\"}},"
							});
							num2++;
						}
						text = text.Substring(0, text.Length - 1);
						text += "]";
						if (this.model_numrule.Joinchar != "")
						{
							text3 = text3.Substring(0, text3.Length - 1);
						}
					}
					string value = "";
					string value2 = "";
					DataTable dataTable3 = this.bll_checkuser.GetList(0, " FlowGroupId ='" + guid + "'", "FlowCode").Tables[0];
					string value3 = "[]";
					if (dataTable3.Rows.Count > 0)
					{
						List<object> list2 = new List<object>();
						foreach (object obj2 in dataTable3.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
							dictionary2["mark"] = "";
							dictionary2["title"] = dataRow["Title"].ToString();
							dictionary2["id"] = dataRow["CheckUser"].ToString();
							dictionary2["status"] = "";
							dictionary2["time"] = "";
							string text6 = "";
							List<string> list3 = new List<string>();
							string value4 = dataRow["CheckUser"].ToString();
							if (!string.IsNullOrEmpty(value4))
							{
								List<OA_Flow_Range> list4 = JsonConvert.DeserializeObject<List<OA_Flow_Range>>(value4);
								foreach (OA_Flow_Range oa_Flow_Range2 in list4)
								{
									text6 = text6 + oa_Flow_Range2.name + ",";
									if (!string.IsNullOrEmpty(oa_Flow_Range2.userid) && oa_Flow_Range2.userid != "0")
									{
										this.model_user = this.bll_user.GetModel(new Guid(oa_Flow_Range2.userid));
										if (this.model_user != null)
										{
											list3.Add(this.model_user.Photo.Trim());
										}
									}
								}
								text6 = text6.Substring(0, text6.Length - 1);
							}
							dictionary2["name"] = text6;
							dictionary2["img"] = ((list3.Count > 0) ? list3[0] : "");
							list2.Add(dictionary2);
						}
						value3 = JsonConvert.SerializeObject(list2);
					}
					dictionary["code"] = "0";
					dictionary["msg"] = flowData;
					dictionary["rule"] = text;
					dictionary["applyno"] = text3;
					dictionary["checkername"] = value;
					dictionary["checkerid"] = value2;
					dictionary["flowdata"] = value3;
				}
				else
				{
					dictionary["code"] = "2";
					dictionary["msg"] = "未找到可用信息！";
				}
			}
			else
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "非法的参数！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000071DC File Offset: 0x000053DC
		private string strWhere(DataTable data_where, string _userId)
		{
			StringBuilder stringBuilder = new StringBuilder("1=1 ");
			return stringBuilder.ToString();
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000071FA File Offset: 0x000053FA
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000016 RID: 22
		private OA.BLL.OA_Flow bll_approveFlow = new OA.BLL.OA_Flow();

		// Token: 0x04000017 RID: 23
		private OA.Model.OA_Flow model_approveFlow = new OA.Model.OA_Flow();

		// Token: 0x04000018 RID: 24
		private OA.Model.OA_Flow_Category model_category = new OA.Model.OA_Flow_Category();

		// Token: 0x04000019 RID: 25
		private OA.BLL.OA_Flow_Category bll_category = new OA.BLL.OA_Flow_Category();

		// Token: 0x0400001A RID: 26
		private OA.Model.OA_Flow_CheckUser model_checkuser = new OA.Model.OA_Flow_CheckUser();

		// Token: 0x0400001B RID: 27
		private OA.BLL.OA_Flow_CheckUser bll_checkuser = new OA.BLL.OA_Flow_CheckUser();

		// Token: 0x0400001C RID: 28
		private OA.Model.OA_Flow_NumRule model_numrule = new OA.Model.OA_Flow_NumRule();

		// Token: 0x0400001D RID: 29
		private OA.BLL.OA_Flow_NumRule bll_numrule = new OA.BLL.OA_Flow_NumRule();

		// Token: 0x0400001E RID: 30
		private YunEdu.Model.aspnet_Membership model_user = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400001F RID: 31
		private YunEdu.BLL.aspnet_Membership bll_user = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000020 RID: 32
		private YunEdu.BLL.JC_TeacherDept bll_teacherDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x04000021 RID: 33
		private YunEdu.BLL.JC_Department bll_dept = new YunEdu.BLL.JC_Department();

		// Token: 0x04000022 RID: 34
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x02000005 RID: 5
		private class ListInfos
		{
			// Token: 0x04000023 RID: 35
			public DataTable dt;

			// Token: 0x04000024 RID: 36
			public int totalPages;

			// Token: 0x04000025 RID: 37
			public int totalCount;
		}

		// Token: 0x02000006 RID: 6
		private class FlowData
		{
			// Token: 0x17000003 RID: 3
			// (get) Token: 0x0600001F RID: 31 RVA: 0x000072AA File Offset: 0x000054AA
			// (set) Token: 0x06000020 RID: 32 RVA: 0x000072B2 File Offset: 0x000054B2
			public string id { get; set; }

			// Token: 0x04000026 RID: 38
			public string category = "";

			// Token: 0x04000027 RID: 39
			public string name = "";

			// Token: 0x04000028 RID: 40
			public string description = "";

			// Token: 0x04000029 RID: 41
			public string mode = "0";

			// Token: 0x0400002A RID: 42
			public string formDesign = "";

			// Token: 0x0400002B RID: 43
			public string range = "";

			// Token: 0x0400002C RID: 44
			public string rulejoin = "";

			// Token: 0x0400002D RID: 45
			public string rangetext = "";
		}
	}
}
