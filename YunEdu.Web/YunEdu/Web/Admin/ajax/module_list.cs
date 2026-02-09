using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using JsonHelper;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x0200010B RID: 267
	public class module_list : IHttpHandler
	{
		// Token: 0x06000716 RID: 1814 RVA: 0x0009873C File Offset: 0x0009693C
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
			case "ClearTemp":
				this.ClearTemp(context);
				break;

				return;
			}
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x0009886C File Offset: 0x00096A6C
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
				DataSet list = this.bllModules.GetList(0, strWhere, "SortId asc");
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

		// Token: 0x06000718 RID: 1816 RVA: 0x00098950 File Offset: 0x00096B50
		private void BindList(HttpContext context)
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
				string strWhere = string.Format("AppId='{0}' {1}", arg, arg2);
				DataSet list = this.bllModules.GetList(0, strWhere, "SortId asc");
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

		// Token: 0x06000719 RID: 1817 RVA: 0x00098A34 File Offset: 0x00096C34
		private void MoveUp(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				int moduleType = 1;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ModuleType"]))
				{
					moduleType = int.Parse(context.Request.Form["ModuleType"]);
				}
				int columnId = 0;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ColumnId"]))
				{
					columnId = int.Parse(context.Request.Form["ColumnId"]);
				}
				string moduleId = context.Request.Form["ModuleId"];
				string text = context.Request.Form["AppId"];
				if (!string.IsNullOrEmpty(text))
				{
					empty = new Guid(text);
				}
				this.bllModules.MoveUp(empty, moduleId, columnId, moduleType);
				string s = "1";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00098B54 File Offset: 0x00096D54
		private void MoveDown(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				int moduleType = 1;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ModuleType"]))
				{
					moduleType = int.Parse(context.Request.Form["ModuleType"]);
				}
				int columnId = 0;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ColumnId"]))
				{
					columnId = int.Parse(context.Request.Form["ColumnId"]);
				}
				string moduleId = context.Request.Form["ModuleId"];
				string text = context.Request.Form["AppId"];
				if (!string.IsNullOrEmpty(text))
				{
					empty = new Guid(text);
				}
				this.bllModules.MoveDown(empty, moduleId, columnId, moduleType);
				string s = "1";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00098C74 File Offset: 0x00096E74
		private void Delete(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				int num = 0;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ColumnId"]))
				{
					num = int.Parse(context.Request.Form["ColumnId"]);
				}
				int num2 = 1;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ModuleType"]))
				{
					num2 = int.Parse(context.Request.Form["ModuleType"]);
				}
				string text = context.Request.Form["ModuleId"];
				string text2 = context.Request.Form["AppId"];
				if (!string.IsNullOrEmpty(text2))
				{
					empty = new Guid(text2);
				}
				int recordCount = this.bllModules.GetRecordCount(string.Format("ParentModuleId='{0}' and AppId='{1}' and ColumnId={2} and ModuleType={3} ", new object[]
				{
					text,
					empty,
					num,
					num2
				}));
				string s;
				if (recordCount > 0)
				{
					s = "含有子节点，不能删除！";
				}
				else if (this.bllModules.Delete(empty, text, num, num2))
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
			context.Response.End();
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00098DFC File Offset: 0x00096FFC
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
					if (text.ToLower() == "true" || text.ToLower() == "checked")
					{
						text4 += string.Format(" and ModulePath like '{0}%' ", text2);
					}
					else
					{
						text4 += string.Format(" and ModulePath like '{0}|%' ", text2);
					}
				}
				DataSet list = this.bllModules.GetList(0, text4, "SortId asc");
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

		// Token: 0x0600071D RID: 1821 RVA: 0x000990C8 File Offset: 0x000972C8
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
					YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
					YunEdu.Model.aspnet_Modules aspnet_Modules = new YunEdu.Model.aspnet_Modules();
					YunEdu.BLL.aspnet_Modules aspnet_Modules2 = new YunEdu.BLL.aspnet_Modules();
					YunEdu.Model.aspnet_Applications model = aspnet_Applications.GetModel(empty);
					string text6;
					if (!string.IsNullOrEmpty(text))
					{
						string[] array = text.Split(new char[]
						{
							'|'
						});
						text6 = array[array.Length - 1];
					}
					else
					{
						text6 = model.AppCode;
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
							string text9;
							string modulePath;
							if (!text7.Equals(model.AppCode))
							{
								text9 = text7 + text8;
								YunEdu.Model.aspnet_Modules model2 = aspnet_Modules2.GetModel(empty, text7, columnId, moduleType);
								modulePath = model2.ModulePath + "|" + text9;
								aspnet_Modules.ModuleDepth = model2.ModuleDepth + 1;
							}
							else
							{
								text9 = model.AppCode + text8;
								modulePath = model.AppCode + "|" + text9;
								aspnet_Modules.ModuleDepth = new int?(1);
							}
							dictionary.Add(dataRow["ModuleId"].ToString(), text9);
							aspnet_Modules.ModuleId = text9;
							aspnet_Modules.ModulePath = modulePath;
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
						goto IL_636;
					}
					goto IL_620;
					IL_636:
					context.Response.Write("{\"code\":\"1\",\"msg\":\"导入成功!\"}");
					return;
				}
				IL_620:
				throw new Exception("导入文件没有数据！");
			}
			catch (Exception ex)
			{
				context.Response.Write("{\"code\":\"0\",\"msg\":\"" + ex.Message + "\"}");
			}
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00099778 File Offset: 0x00097978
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

		// Token: 0x0600071F RID: 1823 RVA: 0x00099C44 File Offset: 0x00097E44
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

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x00099D20 File Offset: 0x00097F20
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000D6D RID: 3437
		private YunEdu.BLL.aspnet_Modules bllModules = new YunEdu.BLL.aspnet_Modules();
	}
}
