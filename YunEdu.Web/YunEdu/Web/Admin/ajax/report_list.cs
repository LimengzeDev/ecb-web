using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using JsonHelper;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x0200003B RID: 59
	public class report_list : IHttpHandler
	{
		// Token: 0x06000142 RID: 322 RVA: 0x00012CF4 File Offset: 0x00010EF4
		public void ProcessRequest(HttpContext context)
		{
			string key;
			switch (key = context.Request.QueryString["action"])
			{
			case "GetList":
				this.BindList(context);
				return;
			case "MoveUp":
				this.MoveUp(context);
				return;
			case "MoveDown":
				this.MoveDown(context);
				return;
			case "Delete":
				this.Delete(context);
				return;
			case "GetSelect":
				this.GetSelect(context);
				return;
			case "Export":
				this.Export(context);
				return;
			case "Import":
				this.Import(context);
				return;
			case "ImportReplace":
				this.ImportReplace(context);
				return;
			case "AddParam":
				this.SaveReportParam(context);
				return;
			case "DeleteParam":
				this.DeleteReportParam(context);
				return;
			case "GetParam":
				this.GetReportParam(context);
				break;

				return;
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00012E5C File Offset: 0x0001105C
		private void GetSelect(HttpContext context)
		{
			try
			{
				string arg = Guid.Empty.ToString();
				string arg2 = context.Request.Form["strWhere"];
				string text = context.Request.Form["AppId"];
				if (!string.IsNullOrEmpty(text))
				{
					arg = text;
				}
				string strWhere = string.Format("AppId='{0}' and ModuleDepth<=2 {1}", arg, arg2);
				DataSet list = this.bll_report_subsys.GetList(0, strWhere, "SortId asc");
				DataTable dt = list.Tables[0];
				string s = Json.DataTableToJSON(dt, "tb");
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00012F40 File Offset: 0x00011140
		private void BindList(HttpContext context)
		{
			try
			{
				string arg = Guid.Empty.ToString();
				string arg2 = context.Request.Form["ModuleId"];
				string text = context.Request.Form["AppId"];
				int num = int.Parse(context.Request.Form["pageSize"]);
				int num2 = int.Parse(context.Request.Form["pageIndex"]);
				if (!string.IsNullOrEmpty(text))
				{
					arg = text;
				}
				string strWhere = string.Format("AppId='{0}' and ModuleId='{1}'", arg, arg2);
				DataSet listByPage = this.bll_report_subsys.GetListByPage(strWhere, "SortId asc", (num2 - 1) * num + 1, num2 * num);
				DataTable dt = listByPage.Tables[0];
				string s = Json.DataTableToJSON(dt, "tb");
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0001306C File Offset: 0x0001126C
		private void MoveUp(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				int reportCode = 0;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ReportCode"]))
				{
					reportCode = int.Parse(context.Request.Form["ReportCode"]);
				}
				int columnId = 0;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ColumnId"]))
				{
					columnId = int.Parse(context.Request.Form["ColumnId"]);
				}
				string text = context.Request.Form["ModuleId"];
				string text2 = context.Request.Form["AppId"];
				if (!string.IsNullOrEmpty(text2))
				{
					empty = new Guid(text2);
				}
				this.bll_report_subsys.MoveUp(empty, columnId, reportCode);
				string s = "1";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00013180 File Offset: 0x00011380
		private void MoveDown(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				int reportCode = 0;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ReportCode"]))
				{
					reportCode = int.Parse(context.Request.Form["ReportCode"]);
				}
				int columnId = 0;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ColumnId"]))
				{
					columnId = int.Parse(context.Request.Form["ColumnId"]);
				}
				string text = context.Request.Form["ModuleId"];
				string text2 = context.Request.Form["AppId"];
				if (!string.IsNullOrEmpty(text2))
				{
					empty = new Guid(text2);
				}
				this.bll_report_subsys.MoveDown(empty, columnId, reportCode);
				string s = "1";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00013294 File Offset: 0x00011494
		private void Delete(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				int columnId = 0;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ColumnId"]))
				{
					columnId = int.Parse(context.Request.Form["ColumnId"]);
				}
				int num = 0;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ReportCode"]))
				{
					num = int.Parse(context.Request.Form["ReportCode"]);
				}
				string text = context.Request.Form["AppId"];
				if (!string.IsNullOrEmpty(text))
				{
					empty = new Guid(text);
				}
				YunEdu.BLL.rt_report_params rt_report_params = new YunEdu.BLL.rt_report_params();
				YunEdu.BLL.rt_report_data rt_report_data = new YunEdu.BLL.rt_report_data();
				string s;
				if (this.bll_report_subsys.Delete(empty, columnId, num) && rt_report_data.Delete(empty, columnId, num) && rt_report_params.Delete(empty, columnId, num))
				{
					s = "1";
				}
				else
				{
					s = "删除失败！";
				}
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x000133C0 File Offset: 0x000115C0
		private void Export(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				string userName = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
				string columnPath = context.Request.Form["UserColumnPath"];
				string text = context.Request.Form["chkIncludeRoot"];
				string text2 = context.Request.Form["ModulePath"];
				int num = 0;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ColumnId"]))
				{
					num = int.Parse(context.Request.Form["ColumnId"]);
				}
				string text3 = context.Request.Form["AppId"];
				if (!string.IsNullOrEmpty(text3))
				{
					empty = new Guid(text3);
				}
				string text4 = string.Format("AppId='{0}' and ColumnId={1} ", empty, num);
				if (!string.IsNullOrEmpty(text2))
				{
					if (text.ToLower() == "true")
					{
						text4 += string.Format(" and ModulePath like '{0}%' ", text2);
					}
					else
					{
						text4 += string.Format(" and ModulePath like '{0}|%' ", text2);
					}
				}
				DataSet list = this.bll_report_subsys.GetList(0, text4, "SortId asc");
				DataTable dt = list.Tables[0];
				string text5 = Json.DataTableToJSON(dt, "tb");
				string directoryTemp = CodeTable.GetDirectoryTemp(columnPath, userName, CodeTable.FileType.files);
				string text6 = context.Server.MapPath(directoryTemp);
				Random random = new Random();
				string text7 = string.Format("modules-export-{0}-{1}.txt", DateTime.Now.ToString("yyyyMMdd"), random.Next(1000, 9999));
				string path = text6 + text7;
				if (!Directory.Exists(text6))
				{
					Directory.CreateDirectory(text6);
				}
				FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write);
				StreamWriter streamWriter = new StreamWriter(fileStream);
				streamWriter.WriteLine(DESEncrypt.Encrypt(text5));
				streamWriter.Close();
				fileStream.Close();
				context.Response.Write(string.Concat(new string[]
				{
					"{\"code\":\"1\",\"msg\":\"成功\",\"path\":\"",
					DESEncrypt.Encrypt(directoryTemp + text7),
					"\",\"text\":\"",
					text7,
					"\",\"filename\":\"",
					DESEncrypt.Encrypt(text7),
					"\"}"
				}));
			}
			catch (Exception ex)
			{
				context.Response.Write("{\"code\":\"0\",\"msg\":\"" + ex.Message + "\"}");
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0001367C File Offset: 0x0001187C
		private void Import(HttpContext context)
		{
			try
			{
				int columnId = 0;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ColumnId"]))
				{
					columnId = int.Parse(context.Request.Form["ColumnId"]);
				}
				string columnPath = "0";
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ColumnPath"]))
				{
					columnPath = context.Request.Form["ColumnPath"];
				}
				int moduleType = 1;
				if (context.Request.Form["ModuleType"] != null && context.Request.Form["ModuleType"] != "")
				{
					moduleType = int.Parse(context.Request.Form["ModuleType"]);
				}
				Guid empty = Guid.Empty;
				string userName = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
				string columnPath2 = context.Request.Form["UserColumnPath"];
				string text = context.Request.Form["ModulePath"];
				string text2 = context.Request.Form["AppId"];
				if (!string.IsNullOrEmpty(text2))
				{
					empty = new Guid(text2);
				}
				HttpFileCollection files = context.Request.Files;
				string directoryTemp = CodeTable.GetDirectoryTemp(columnPath2, userName, CodeTable.FileType.files);
				Random random = new Random();
				string str = string.Format("modules-import-{0}-{1}.txt", DateTime.Now.ToString("yyyyMMdd"), random.Next(1000, 9999));
				string text3 = context.Server.MapPath(directoryTemp);
				string text4 = text3 + str;
				if (!Directory.Exists(text3))
				{
					Directory.CreateDirectory(text3);
				}
				files[0].SaveAs(text4);
				if (!File.Exists(text4))
				{
					throw new Exception("文件导入不成功！");
				}
				FileStream fileStream = new FileStream(text4, FileMode.Open, FileAccess.Read);
				StreamReader streamReader = new StreamReader(fileStream);
				string text5 = streamReader.ReadLine();
				streamReader.Close();
				fileStream.Close();
				if (string.IsNullOrEmpty(text5))
				{
					throw new Exception("文件内容不能为空！");
				}
				text5 = DESEncrypt.Decrypt(text5);
				DataSet dataSet = Json.JsonToDataSet(text5);
				if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
				{
					YunEdu.Model.aspnet_Modules aspnet_Modules = new YunEdu.Model.aspnet_Modules();
					YunEdu.BLL.aspnet_Modules aspnet_Modules2 = new YunEdu.BLL.aspnet_Modules();
					string text6 = "0";
					if (!string.IsNullOrEmpty(text))
					{
						string[] array = text.Split(new char[]
						{
							'|'
						});
						text6 = array[array.Length - 1];
					}
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					using (IEnumerator enumerator = dataSet.Tables[0].Rows.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							DataRow dataRow = (DataRow)obj;
							string moduleName = dataRow["ModuleName"].ToString();
							string moduleUrl = dataRow["ModuleUrl"].ToString();
							string text7 = text6;
							if (dictionary.ContainsKey(dataRow["ParentModuleId"].ToString()))
							{
								text7 = dictionary[dataRow["ParentModuleId"].ToString()];
							}
							bool isButton = false;
							if (dataRow["IsButton"].ToString().ToLower() == "true")
							{
								isButton = true;
							}
							bool isShow = false;
							if (dataRow["IsShow"].ToString().ToLower() == "true")
							{
								isShow = true;
							}
							string buttonID = dataRow["ButtonID"].ToString();
							string moduleDescripion = dataRow["ModuleDescripion"].ToString();
							string moduleImg = dataRow["ModuleImg"].ToString();
							DateTime value = DateTime.Parse(dataRow["LastEditDate"].ToString());
							Guid lastEditBy = new Guid(dataRow["LastEditBy"].ToString());
							int moduleType2 = int.Parse(dataRow["ModuleType"].ToString());
							string moduleColor = dataRow["ModuleColor"].ToString();
							string maxModuleId = aspnet_Modules2.GetMaxModuleId(empty, text7, columnId, moduleType);
							int num = 0;
							if (!string.IsNullOrEmpty(maxModuleId))
							{
								num = Convert.ToInt32(maxModuleId.Substring(maxModuleId.Length - 2, 2));
							}
							string text8 = (num + 1).ToString();
							if (text8.Length == 1)
							{
								text8 = "0" + text8;
							}
							else if (text8.Length > 2)
							{
								return;
							}
							string modulePath = text8;
							string text9 = text8;
							if (!text7.Equals("0"))
							{
								text9 = text7 + text8;
								YunEdu.Model.aspnet_Modules model = aspnet_Modules2.GetModel(empty, text7, columnId, moduleType);
								modulePath = model.ModulePath + "|" + text9;
							}
							dictionary.Add(dataRow["ModuleId"].ToString(), text9);
							aspnet_Modules.ModuleId = text9;
							aspnet_Modules.ModulePath = modulePath;
							aspnet_Modules.ModuleDepth = new int?(text9.Length / 2);
							aspnet_Modules.ModuleName = moduleName;
							aspnet_Modules.ModuleUrl = moduleUrl;
							aspnet_Modules.ParentModuleId = text7;
							aspnet_Modules.IsButton = isButton;
							aspnet_Modules.ButtonID = buttonID;
							aspnet_Modules.ModuleType = moduleType2;
							aspnet_Modules.ModuleDescripion = moduleDescripion;
							aspnet_Modules.ModuleImg = moduleImg;
							aspnet_Modules.LastEditDate = new DateTime?(value);
							aspnet_Modules.LastEditBy = lastEditBy;
							aspnet_Modules.ModuleColor = moduleColor;
							aspnet_Modules.AppId = empty;
							aspnet_Modules.IsShow = isShow;
							aspnet_Modules.ColumnId = columnId;
							aspnet_Modules.ColumnPath = columnPath;
							aspnet_Modules2.Add(aspnet_Modules);
						}
						goto IL_5C6;
					}
					goto IL_5B0;
					IL_5C6:
					context.Response.Write("{\"code\":\"1\",\"msg\":\"导入成功!\"}");
					return;
				}
				IL_5B0:
				throw new Exception("导入文件没有数据！");
			}
			catch (Exception ex)
			{
				context.Response.Write("{\"code\":\"0\",\"msg\":\"" + ex.Message + "\"}");
			}
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00013CBC File Offset: 0x00011EBC
		private void ImportReplace(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				int columnId = 0;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ColumnId"]))
				{
					columnId = int.Parse(context.Request.Form["ColumnId"]);
				}
				string columnPath = "0";
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ColumnPath"]))
				{
					columnPath = context.Request.Form["ColumnPath"];
				}
				int moduleType = 1;
				if (context.Request.Form["ModuleType"] != null && context.Request.Form["ModuleType"] != "")
				{
					moduleType = int.Parse(context.Request.Form["ModuleType"]);
				}
				string userName = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
				string columnPath2 = context.Request.Form["UserColumnPath"];
				string text = context.Request.Form["ModulePath"];
				string text2 = context.Request.Form["AppId"];
				if (!string.IsNullOrEmpty(text2))
				{
					empty = new Guid(text2);
				}
				HttpFileCollection files = context.Request.Files;
				string directoryTemp = CodeTable.GetDirectoryTemp(columnPath2, userName, CodeTable.FileType.files);
				Random random = new Random();
				string str = string.Format("modules-import-{0}-{1}.txt", DateTime.Now.ToString("yyyyMMdd"), random.Next(1000, 9999));
				string text3 = context.Server.MapPath(directoryTemp);
				string text4 = text3 + str;
				if (!Directory.Exists(text3))
				{
					Directory.CreateDirectory(text3);
				}
				files[0].SaveAs(text4);
				if (!File.Exists(text4))
				{
					throw new Exception("文件导入不成功！");
				}
				FileStream fileStream = new FileStream(text4, FileMode.Open, FileAccess.Read);
				StreamReader streamReader = new StreamReader(fileStream);
				string text5 = streamReader.ReadLine();
				streamReader.Close();
				fileStream.Close();
				if (string.IsNullOrEmpty(text5))
				{
					throw new Exception("文件内容不能为空！");
				}
				text5 = DESEncrypt.Decrypt(text5);
				DataSet dataSet = Json.JsonToDataSet(text5);
				if (dataSet == null || dataSet.Tables[0].Rows.Count <= 0)
				{
					throw new Exception("导入文件没有数据！");
				}
				YunEdu.Model.aspnet_Modules aspnet_Modules = new YunEdu.Model.aspnet_Modules();
				YunEdu.BLL.aspnet_Modules aspnet_Modules2 = new YunEdu.BLL.aspnet_Modules();
				if (string.IsNullOrEmpty(text))
				{
					throw new Exception("请选择需要替换的节点！");
				}
				string[] array = text.Split(new char[]
				{
					'|'
				});
				string moduleId = array[array.Length - 1];
				DataRow dataRow = dataSet.Tables[0].Rows[0];
				aspnet_Modules = aspnet_Modules2.GetModel(empty, moduleId, columnId, moduleType);
				string moduleName = dataRow["ModuleName"].ToString();
				string moduleUrl = dataRow["ModuleUrl"].ToString();
				bool isButton = false;
				if (dataRow["IsButton"].ToString().ToLower() == "true")
				{
					isButton = true;
				}
				bool isShow = false;
				if (dataRow["IsShow"].ToString().ToLower() == "true")
				{
					isShow = true;
				}
				string buttonID = dataRow["ButtonID"].ToString();
				string moduleDescripion = dataRow["ModuleDescripion"].ToString();
				string moduleImg = dataRow["ModuleImg"].ToString();
				DateTime value = DateTime.Parse(dataRow["LastEditDate"].ToString());
				Guid lastEditBy = new Guid(dataRow["LastEditBy"].ToString());
				int moduleType2 = int.Parse(dataRow["ModuleType"].ToString());
				string moduleColor = dataRow["ModuleColor"].ToString();
				aspnet_Modules.ModuleName = moduleName;
				aspnet_Modules.ModuleUrl = moduleUrl;
				aspnet_Modules.IsButton = isButton;
				aspnet_Modules.ButtonID = buttonID;
				aspnet_Modules.ModuleType = moduleType2;
				aspnet_Modules.ModuleDescripion = moduleDescripion;
				aspnet_Modules.ModuleImg = moduleImg;
				aspnet_Modules.LastEditDate = new DateTime?(value);
				aspnet_Modules.LastEditBy = lastEditBy;
				aspnet_Modules.ModuleColor = moduleColor;
				aspnet_Modules.IsShow = isShow;
				aspnet_Modules.ColumnId = columnId;
				aspnet_Modules.ColumnPath = columnPath;
				aspnet_Modules2.Update(aspnet_Modules);
				context.Response.Write("{\"code\":\"1\",\"msg\":\"导入成功!\"}");
			}
			catch (Exception ex)
			{
				context.Response.Write("{\"code\":\"0\",\"msg\":\"" + ex.Message + "\"}");
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00014188 File Offset: 0x00012388
		private void ClearTemp(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				string text = context.Request.Form["FolderPath"];
				if (string.IsNullOrEmpty(text))
				{
					throw new Exception("文件目录不能为空！");
				}
				string path = context.Server.MapPath(text);
				if (!Directory.Exists(path))
				{
					throw new Exception("文件目录不存在！");
				}
				string[] files = Directory.GetFiles(path);
				foreach (string path2 in files)
				{
					if (File.Exists(path2))
					{
						File.Delete(path2);
					}
				}
				context.Response.Write("{\"code\":\"1\",\"msg\":\"清空完成!\"}");
			}
			catch (Exception ex)
			{
				context.Response.Write("{\"code\":\"0\",\"msg\":\"" + ex.Message + "\"}");
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00014298 File Offset: 0x00012498
		private void SaveReportParam(HttpContext context)
		{
			Dictionary<string, Regex> dictionary = new Dictionary<string, Regex>
			{
				{
					"delete",
					new Regex("(?<undelete>\\bdelete\\b\\s+\\bfrom\\b\\s+#\\s*\\w+)|(?<undelete>\\bdelete\\b\\s+#\\s*\\w+)|(?<delete>\\bdelete\\b\\s+\\bfrom\\b\\s+[^#]\\s*\\w+)|(?<delete>\\bdelete\\b\\s+\\w+)", RegexOptions.IgnoreCase)
				},
				{
					"drop",
					new Regex("(?<undrop>\\bdrop\\b\\s+\\btable\\b\\s+#\\s*\\w+)|(?<undrop>\\bdrop\\b\\s+#\\s*\\w+)|(?<drop>\\bdrop\\b\\s+\\btable\\b\\s+[^#]\\s*\\w+)|(?<drop>\\bdrop\\b\\s+\\w+)", RegexOptions.IgnoreCase)
				},
				{
					"truncate",
					new Regex("(?<untruncate>\\btruncate\\b\\s+\\btable\\b\\s+#\\s*\\w+)|(?<untruncate>\\btruncate\\b\\s+#\\s*\\w+)|(?<truncate>\\btruncate\\b\\s+\\btable\\b\\s+[^#]\\s*\\w+)|(?<truncate>\\btruncate\\b\\s+\\w+)", RegexOptions.IgnoreCase)
				},
				{
					"insert",
					new Regex("(?<uninsert>\\binsert\\b\\s+\\binto\\b\\s+#\\s*\\w+)|(?<uninsert>\\binsert\\b\\s+#\\s*\\w+)|(?<insert>\\binsert\\b\\s+\\binto\\b\\s+[^#]\\s*\\w+)|(?<insert>\\binsert\\b\\s+\\w+)", RegexOptions.IgnoreCase)
				}
			};
			string s = string.Empty;
			try
			{
				Guid guid;
				Guid.TryParse(context.Request.Form["id"], out guid);
				Guid appId = Guid.Parse(context.Request.Form["appId"]);
				int columnId = int.Parse(context.Request.Form["columnId"]);
				int reportCode = int.Parse(context.Request.Form["repair_code"]);
				string paramName = context.Request.Form["param_name"];
				string paramLabel = context.Request.Form["param_label"];
				string paramDataType = context.Request.Form["param_dataType"];
				string defaultValue = context.Request.Form["param_defaultValue"];
				string logicName = context.Request.Form["param_logicName"];
				string paramDisplayType = context.Request.Form["param_DisplayType"];
				string text = context.Request.Form["param_DataSql"];
				string input = context.Request.Form["param_LinkParamId"];
				string globalVar = context.Request.Form["param_GlobalVar"];
				int value = int.Parse(context.Request.Form["param_SortId"]);
				bool flag = true;
				using (Dictionary<string, Regex>.Enumerator enumerator = dictionary.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, Regex> item = enumerator.Current;
						KeyValuePair<string, Regex> item3 = item;
						MatchCollection matchCollection = item3.Value.Matches(text);
						if (matchCollection.Count > 0)
						{
							List<Match> source = matchCollection.Cast<Match>().ToList<Match>();
							IEnumerable<Match> source2 = source.Where(delegate(Match match)
							{
								GroupCollection groups = match.Groups;
								KeyValuePair<string, Regex> item2 = item;
								return groups[item2.Key].Success;
							});
							if (source2.Count<Match>() > 0)
							{
								flag = false;
								break;
							}
						}
					}
				}
				if (!flag)
				{
					s = "{\"code\":\"fail\",\"msg\":\"数据源SQL包含不安全语法，请仔细检查！\"}";
				}
				else
				{
					YunEdu.BLL.rt_report_params rt_report_params = new YunEdu.BLL.rt_report_params();
					YunEdu.BLL.rt_report_subsys rt_report_subsys = new YunEdu.BLL.rt_report_subsys();
					YunEdu.Model.rt_report_params rt_report_params2 = new YunEdu.Model.rt_report_params();
					YunEdu.Model.rt_report_subsys rt_report_subsys2 = new YunEdu.Model.rt_report_subsys();
					rt_report_subsys2 = rt_report_subsys.GetModel(appId, columnId, reportCode);
					if (guid != Guid.Empty)
					{
						rt_report_params2 = rt_report_params.GetModel(guid);
					}
					else
					{
						rt_report_params2.AppId = rt_report_subsys2.AppId;
						rt_report_params2.ColumnId = rt_report_subsys2.ColumnId;
						rt_report_params2.ColumnPath = rt_report_subsys2.ColumnPath;
					}
					rt_report_params2.DefaultValue = defaultValue;
					rt_report_params2.GlobalVar = globalVar;
					Guid guid2;
					rt_report_params2.LinkParamId = (Guid.TryParse(input, out guid2) ? guid2 : Guid.Empty);
					rt_report_params2.logicName = logicName;
					rt_report_params2.ParamDataSql = text;
					rt_report_params2.ParamDataType = paramDataType;
					rt_report_params2.ParamDisplayType = paramDisplayType;
					rt_report_params2.ParamLabel = paramLabel;
					rt_report_params2.ParamName = paramName;
					rt_report_params2.ReportCode = rt_report_subsys2.ReportCode;
					rt_report_params2.SortId = new int?(value);
					if (guid != Guid.Empty)
					{
						rt_report_params.Update(rt_report_params2);
						s = "{\"code\":\"success\",\"msg\":\"修改成功！\",\"model\":" + JsonConvert.SerializeObject(rt_report_params2) + "}";
					}
					else
					{
						rt_report_params.Add(rt_report_params2);
						s = "{\"code\":\"success\",\"msg\":\"添加成功！\",\"model\":" + JsonConvert.SerializeObject(rt_report_params2) + "}";
					}
				}
			}
			catch (Exception)
			{
				s = "{\"code\":\"fail\",\"msg\":\"保存失败！\"}";
			}
			context.Response.Write(s);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x000146A0 File Offset: 0x000128A0
		private void DeleteReportParam(HttpContext context)
		{
			string s = string.Empty;
			try
			{
				Guid guid;
				Guid.TryParse(context.Request.Form["id"], out guid);
				YunEdu.BLL.rt_report_params rt_report_params = new YunEdu.BLL.rt_report_params();
				if (guid != Guid.Empty)
				{
					rt_report_params.Delete(guid);
					s = "{\"code\":\"success\",\"msg\":\"删除成功！\"}";
				}
			}
			catch (Exception)
			{
				s = "{\"code\":\"fail\",\"msg\":\"删除失败！\"}";
			}
			context.Response.Write(s);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00014718 File Offset: 0x00012918
		private void GetReportParam(HttpContext context)
		{
			string s = string.Empty;
			try
			{
				Guid guid;
				Guid.TryParse(context.Request.Form["id"], out guid);
				YunEdu.BLL.rt_report_params rt_report_params = new YunEdu.BLL.rt_report_params();
				if (guid != Guid.Empty)
				{
					YunEdu.Model.rt_report_params model = rt_report_params.GetModel(guid);
					s = "{\"model\":" + JsonConvert.SerializeObject(model) + "}";
				}
			}
			catch (Exception)
			{
				s = "{\"model\":}";
			}
			context.Response.Write(s);
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600014F RID: 335 RVA: 0x000147A0 File Offset: 0x000129A0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400029C RID: 668
		private YunEdu.BLL.rt_report_subsys bll_report_subsys = new YunEdu.BLL.rt_report_subsys();
	}
}
