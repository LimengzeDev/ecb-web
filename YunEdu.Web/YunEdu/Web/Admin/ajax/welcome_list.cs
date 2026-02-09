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
	// Token: 0x02000044 RID: 68
	public class welcome_list : IHttpHandler
	{
		// Token: 0x06000189 RID: 393 RVA: 0x00018678 File Offset: 0x00016878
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

		// Token: 0x0600018A RID: 394 RVA: 0x000187A8 File Offset: 0x000169A8
		private void GetSelect(HttpContext context)
		{
			try
			{
				Guid.Empty.ToString();
				string arg = context.Request.Form["strWhere"];
				string strWhere = string.Format(" ModuleDepth<=2 {0}", arg);
				DataSet list = this.bllWelcome.GetList(0, strWhere, "SortId asc");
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

		// Token: 0x0600018B RID: 395 RVA: 0x00018868 File Offset: 0x00016A68
		private void BindList(HttpContext context)
		{
			try
			{
				string arg = context.Request.Form["strWhere"];
				string strWhere = string.Format("1=1 {0}", arg);
				DataSet list = this.bllWelcome.GetList(0, strWhere, "SortId asc");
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

		// Token: 0x0600018C RID: 396 RVA: 0x00018910 File Offset: 0x00016B10
		private void MoveUp(HttpContext context)
		{
			try
			{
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
				this.bllWelcome.MoveUp(moduleId, columnId, moduleType);
				string s = "1";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00018A00 File Offset: 0x00016C00
		private void MoveDown(HttpContext context)
		{
			try
			{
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
				this.bllWelcome.MoveDown(moduleId, columnId, moduleType);
				string s = "1";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00018AF0 File Offset: 0x00016CF0
		private void Delete(HttpContext context)
		{
			try
			{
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
				int recordCount = this.bllWelcome.GetRecordCount(string.Format("ParentModuleId='{0}'  and ColumnId={1} and ModuleType={2} ", text, num, num2));
				string s;
				if (recordCount > 0)
				{
					s = "含有子节点，不能删除！";
				}
				else if (this.bllWelcome.Delete(text, num, num2))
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

		// Token: 0x0600018F RID: 399 RVA: 0x00018C1C File Offset: 0x00016E1C
		private void Export(HttpContext context)
		{
			try
			{
				string userName = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
				string columnPath = context.Request.Form["UserColumnPath"];
				string text = context.Request.Form["chkIncludeRoot"];
				string text2 = context.Request.Form["ModulePath"];
				int num = 0;
				if (!string.IsNullOrWhiteSpace(context.Request.Form["ColumnId"]))
				{
					num = int.Parse(context.Request.Form["ColumnId"]);
				}
				string text3 = string.Format("1=1 and ColumnId={0} ", num);
				if (!string.IsNullOrEmpty(text2))
				{
					if (text.ToLower() == "true")
					{
						text3 += string.Format(" and ModulePath like '{0}%' ", text2);
					}
					else
					{
						text3 += string.Format(" and ModulePath like '{0}|%' ", text2);
					}
				}
				DataSet list = this.bllWelcome.GetList(0, text3, "SortId asc");
				DataTable dt = list.Tables[0];
				string text4 = Json.DataTableToJSON(dt, "tb");
				string directoryTemp = CodeTable.GetDirectoryTemp(columnPath, userName, CodeTable.FileType.files);
				string text5 = context.Server.MapPath(directoryTemp);
				Random random = new Random();
				string text6 = string.Format("modules-export-{0}-{1}.txt", DateTime.Now.ToString("yyyyMMdd"), random.Next(1000, 9999));
				string path = text5 + text6;
				if (!Directory.Exists(text5))
				{
					Directory.CreateDirectory(text5);
				}
				FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write);
				StreamWriter streamWriter = new StreamWriter(fileStream);
				streamWriter.WriteLine(DESEncrypt.Encrypt(text4));
				streamWriter.Close();
				fileStream.Close();
				context.Response.Write(string.Concat(new string[]
				{
					"{\"code\":\"1\",\"msg\":\"成功\",\"path\":\"",
					DESEncrypt.Encrypt(directoryTemp + text6),
					"\",\"text\":\"",
					text6,
					"\",\"filename\":\"",
					DESEncrypt.Encrypt(text6),
					"\"}"
				}));
			}
			catch (Exception ex)
			{
				context.Response.Write("{\"code\":\"0\",\"msg\":\"" + ex.Message + "\"}");
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00018EA0 File Offset: 0x000170A0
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
				string userName = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
				string columnPath2 = context.Request.Form["UserColumnPath"];
				string text = context.Request.Form["ModulePath"];
				HttpFileCollection files = context.Request.Files;
				string directoryTemp = CodeTable.GetDirectoryTemp(columnPath2, userName, CodeTable.FileType.files);
				Random random = new Random();
				string str = string.Format("modules-import-{0}-{1}.txt", DateTime.Now.ToString("yyyyMMdd"), random.Next(1000, 9999));
				string text2 = context.Server.MapPath(directoryTemp);
				string text3 = text2 + str;
				if (!Directory.Exists(text2))
				{
					Directory.CreateDirectory(text2);
				}
				files[0].SaveAs(text3);
				if (!File.Exists(text3))
				{
					throw new Exception("文件导入不成功！");
				}
				FileStream fileStream = new FileStream(text3, FileMode.Open, FileAccess.Read);
				StreamReader streamReader = new StreamReader(fileStream);
				string text4 = streamReader.ReadLine();
				streamReader.Close();
				fileStream.Close();
				if (string.IsNullOrEmpty(text4))
				{
					throw new Exception("文件内容不能为空！");
				}
				text4 = DESEncrypt.Decrypt(text4);
				DataSet dataSet = Json.JsonToDataSet(text4);
				if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
				{
					new YunEdu.BLL.aspnet_Applications();
					YunEdu.Model.aspnet_Welcome aspnet_Welcome = new YunEdu.Model.aspnet_Welcome();
					YunEdu.BLL.aspnet_Welcome aspnet_Welcome2 = new YunEdu.BLL.aspnet_Welcome();
					string text5 = "0";
					if (!string.IsNullOrEmpty(text))
					{
						string[] array = text.Split(new char[]
						{
							'|'
						});
						text5 = array[array.Length - 1];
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
							string text6 = text5;
							if (dictionary.ContainsKey(dataRow["ParentModuleId"].ToString()))
							{
								text6 = dictionary[dataRow["ParentModuleId"].ToString()];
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
							string maxModuleId;
							if (text6.Equals("0"))
							{
								maxModuleId = aspnet_Welcome2.GetMaxModuleId(text6, moduleType);
							}
							else
							{
								maxModuleId = aspnet_Welcome2.GetMaxModuleId(text6, columnId, moduleType);
							}
							int num = 0;
							if (!string.IsNullOrEmpty(maxModuleId))
							{
								num = Convert.ToInt32(maxModuleId.Substring(maxModuleId.Length - 2, 2));
							}
							string text7 = (num + 1).ToString();
							if (text7.Length == 1)
							{
								text7 = "0" + text7;
							}
							else if (text7.Length > 2)
							{
								return;
							}
							string text8;
							string modulePath;
							if (!text6.Equals("0"))
							{
								text8 = text6 + text7;
								YunEdu.Model.aspnet_Welcome model = aspnet_Welcome2.GetModel(text6, columnId, moduleType);
								modulePath = model.ModulePath + "|" + text8;
								aspnet_Welcome.ModuleDepth = model.ModuleDepth + 1;
							}
							else
							{
								text8 = text7;
								modulePath = text8;
								aspnet_Welcome.ModuleDepth = new int?(1);
							}
							dictionary.Add(dataRow["ModuleId"].ToString(), text8);
							aspnet_Welcome.ModuleId = text8;
							aspnet_Welcome.ModulePath = modulePath;
							aspnet_Welcome.ModuleName = moduleName;
							aspnet_Welcome.ModuleUrl = moduleUrl;
							aspnet_Welcome.ParentModuleId = text6;
							aspnet_Welcome.IsButton = isButton;
							aspnet_Welcome.ButtonID = buttonID;
							aspnet_Welcome.ModuleType = moduleType2;
							aspnet_Welcome.ModuleDescripion = moduleDescripion;
							aspnet_Welcome.ModuleImg = moduleImg;
							aspnet_Welcome.LastEditDate = new DateTime?(value);
							aspnet_Welcome.LastEditBy = lastEditBy;
							aspnet_Welcome.ModuleColor = moduleColor;
							aspnet_Welcome.AppId = Guid.Empty;
							aspnet_Welcome.IsShow = isShow;
							aspnet_Welcome.ColumnId = columnId;
							aspnet_Welcome.ColumnPath = columnPath;
							aspnet_Welcome2.Add(aspnet_Welcome);
						}
						goto IL_5F5;
					}
					goto IL_5DF;
					IL_5F5:
					context.Response.Write("{\"code\":\"1\",\"msg\":\"导入成功!\"}");
					return;
				}
				IL_5DF:
				throw new Exception("导入文件没有数据！");
			}
			catch (Exception ex)
			{
				context.Response.Write("{\"code\":\"0\",\"msg\":\"" + ex.Message + "\"}");
			}
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00019510 File Offset: 0x00017710
		private void ImportReplace(HttpContext context)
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
				string userName = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
				string columnPath2 = context.Request.Form["UserColumnPath"];
				string text = context.Request.Form["ModulePath"];
				HttpFileCollection files = context.Request.Files;
				string directoryTemp = CodeTable.GetDirectoryTemp(columnPath2, userName, CodeTable.FileType.files);
				Random random = new Random();
				string str = string.Format("modules-import-{0}-{1}.txt", DateTime.Now.ToString("yyyyMMdd"), random.Next(1000, 9999));
				string text2 = context.Server.MapPath(directoryTemp);
				string text3 = text2 + str;
				if (!Directory.Exists(text2))
				{
					Directory.CreateDirectory(text2);
				}
				files[0].SaveAs(text3);
				if (!File.Exists(text3))
				{
					throw new Exception("文件导入不成功！");
				}
				FileStream fileStream = new FileStream(text3, FileMode.Open, FileAccess.Read);
				StreamReader streamReader = new StreamReader(fileStream);
				string text4 = streamReader.ReadLine();
				streamReader.Close();
				fileStream.Close();
				if (string.IsNullOrEmpty(text4))
				{
					throw new Exception("文件内容不能为空！");
				}
				text4 = DESEncrypt.Decrypt(text4);
				DataSet dataSet = Json.JsonToDataSet(text4);
				if (dataSet == null || dataSet.Tables[0].Rows.Count <= 0)
				{
					throw new Exception("导入文件没有数据！");
				}
				YunEdu.Model.aspnet_Welcome aspnet_Welcome = new YunEdu.Model.aspnet_Welcome();
				YunEdu.BLL.aspnet_Welcome aspnet_Welcome2 = new YunEdu.BLL.aspnet_Welcome();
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
				aspnet_Welcome = aspnet_Welcome2.GetModel(moduleId, columnId, moduleType);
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
				aspnet_Welcome.ModuleName = moduleName;
				aspnet_Welcome.ModuleUrl = moduleUrl;
				aspnet_Welcome.IsButton = isButton;
				aspnet_Welcome.ButtonID = buttonID;
				aspnet_Welcome.ModuleType = moduleType2;
				aspnet_Welcome.ModuleDescripion = moduleDescripion;
				aspnet_Welcome.ModuleImg = moduleImg;
				aspnet_Welcome.LastEditDate = new DateTime?(value);
				aspnet_Welcome.LastEditBy = lastEditBy;
				aspnet_Welcome.ModuleColor = moduleColor;
				aspnet_Welcome.IsShow = isShow;
				aspnet_Welcome.ColumnId = columnId;
				aspnet_Welcome.ColumnPath = columnPath;
				aspnet_Welcome2.Update(aspnet_Welcome);
				context.Response.Write("{\"code\":\"1\",\"msg\":\"导入成功!\"}");
			}
			catch (Exception ex)
			{
				context.Response.Write("{\"code\":\"0\",\"msg\":\"" + ex.Message + "\"}");
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x000199AC File Offset: 0x00017BAC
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

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00019A88 File Offset: 0x00017C88
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040002C2 RID: 706
		private YunEdu.BLL.aspnet_Welcome bllWelcome = new YunEdu.BLL.aspnet_Welcome();
	}
}
