using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using ECB.PC.BLL;
using ECB.PC.Model;
using JsonHelper;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC.ajax
{
	// Token: 0x020000AA RID: 170
	public class GetWelcome : IHttpHandler
	{
		// Token: 0x0600048E RID: 1166 RVA: 0x00066288 File Offset: 0x00064488
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text2);
			if (num <= 1463683828U)
			{
				if (num <= 784210496U)
				{
					if (num != 1160441U)
					{
						if (num == 784210496U)
						{
							if (text2 == "MoveDown")
							{
								this.MoveDown(context);
							}
						}
					}
					else if (text2 == "MoveUp")
					{
						this.MoveUp(context);
					}
				}
				else if (num != 809156248U)
				{
					if (num == 1463683828U)
					{
						if (text2 == "Import")
						{
							this.Import(context);
						}
					}
				}
				else if (text2 == "ClearTemp")
				{
					this.ClearTemp(context);
				}
			}
			else if (num <= 2499966455U)
			{
				if (num != 1469573738U)
				{
					if (num == 2499966455U)
					{
						if (text2 == "GetSelect")
						{
							this.GetSelect(context);
						}
					}
				}
				else if (text2 == "Delete")
				{
					this.Delete(context);
				}
			}
			else if (num != 2570575967U)
			{
				if (num != 3151782284U)
				{
					if (num == 3898821075U)
					{
						if (text2 == "Export")
						{
							this.Export(context);
						}
					}
				}
				else if (text2 == "ImportReplace")
				{
					this.ImportReplace(context);
				}
			}
			else if (text2 == "GetList")
			{
				this.BindList(context);
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00066440 File Offset: 0x00064640
		private void GetSelect(HttpContext context)
		{
			try
			{
				DataSet list = this.bllWelcome.GetList(0, "ModuleDepth<=2 and ModuleType=4", "SortId asc");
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

		// Token: 0x06000490 RID: 1168 RVA: 0x000664C8 File Offset: 0x000646C8
		private void BindList(HttpContext context)
		{
			try
			{
				DataSet list = this.bllWelcome.GetList(0, "ModuleType=4", "SortId asc");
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

		// Token: 0x06000491 RID: 1169 RVA: 0x00066550 File Offset: 0x00064750
		private void MoveUp(HttpContext context)
		{
			try
			{
				int moduleType = 1;
				bool flag = !string.IsNullOrWhiteSpace(context.Request.Form["ModuleType"]);
				if (flag)
				{
					moduleType = int.Parse(context.Request.Form["ModuleType"]);
				}
				int columnId = 0;
				bool flag2 = !string.IsNullOrWhiteSpace(context.Request.Form["ColumnId"]);
				if (flag2)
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

		// Token: 0x06000492 RID: 1170 RVA: 0x00066658 File Offset: 0x00064858
		private void MoveDown(HttpContext context)
		{
			try
			{
				int moduleType = 1;
				bool flag = !string.IsNullOrWhiteSpace(context.Request.Form["ModuleType"]);
				if (flag)
				{
					moduleType = int.Parse(context.Request.Form["ModuleType"]);
				}
				int columnId = 0;
				bool flag2 = !string.IsNullOrWhiteSpace(context.Request.Form["ColumnId"]);
				if (flag2)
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

		// Token: 0x06000493 RID: 1171 RVA: 0x00066760 File Offset: 0x00064960
		private void Delete(HttpContext context)
		{
			try
			{
				int num = 0;
				bool flag = !string.IsNullOrWhiteSpace(context.Request.Form["ColumnId"]);
				if (flag)
				{
					num = int.Parse(context.Request.Form["ColumnId"]);
				}
				int num2 = 1;
				bool flag2 = !string.IsNullOrWhiteSpace(context.Request.Form["ModuleType"]);
				if (flag2)
				{
					num2 = int.Parse(context.Request.Form["ModuleType"]);
				}
				string text = context.Request.Form["ModuleId"];
				int recordCount = this.bllWelcome.GetRecordCount(string.Format("ParentModuleId='{0}'  and ColumnId={1} and ModuleType={2} ", text, num, num2));
				bool flag3 = recordCount > 0;
				string s;
				if (flag3)
				{
					s = "含有子节点，不能删除！";
				}
				else
				{
					bool flag4 = this.bllWelcome.Delete(text, num, num2);
					if (flag4)
					{
						s = "1";
					}
					else
					{
						s = "删除失败！";
					}
				}
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x000668C0 File Offset: 0x00064AC0
		private void Export(HttpContext context)
		{
			try
			{
				string userName = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
				string columnPath = context.Request.Form["UserColumnPath"];
				string text = context.Request.Form["chkIncludeRoot"];
				string text2 = context.Request.Form["ModulePath"];
				int num = 0;
				string text3 = string.Format("1=1 and ColumnId={0} ", num);
				bool flag = !string.IsNullOrEmpty(text2);
				if (flag)
				{
					bool flag2 = text.ToLower() == "true";
					if (flag2)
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
				bool flag3 = !Directory.Exists(text5);
				if (flag3)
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

		// Token: 0x06000495 RID: 1173 RVA: 0x00066B20 File Offset: 0x00064D20
		private void Import(HttpContext context)
		{
			try
			{
				int columnId = 0;
				string columnPath = "";
				int moduleType = 4;
				string userName = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
				string columnPath2 = context.Request.Form["UserColumnPath"];
				string text = context.Request.Form["ModulePath"];
				HttpFileCollection files = context.Request.Files;
				string directoryTemp = CodeTable.GetDirectoryTemp(columnPath2, userName, CodeTable.FileType.files);
				Random random = new Random();
				string str = string.Format("modules-import-{0}-{1}.txt", DateTime.Now.ToString("yyyyMMdd"), random.Next(1000, 9999));
				string text2 = context.Server.MapPath(directoryTemp);
				string text3 = text2 + str;
				bool flag = !Directory.Exists(text2);
				if (flag)
				{
					Directory.CreateDirectory(text2);
				}
				files[0].SaveAs(text3);
				bool flag2 = File.Exists(text3);
				if (!flag2)
				{
					throw new Exception("文件导入不成功！");
				}
				FileStream fileStream = new FileStream(text3, FileMode.Open, FileAccess.Read);
				StreamReader streamReader = new StreamReader(fileStream);
				string text4 = streamReader.ReadLine();
				streamReader.Close();
				fileStream.Close();
				bool flag3 = string.IsNullOrEmpty(text4);
				if (flag3)
				{
					throw new Exception("文件内容不能为空！");
				}
				text4 = DESEncrypt.Decrypt(text4);
				DataSet dataSet = Json.JsonToDataSet(text4);
				bool flag4 = dataSet != null && dataSet.Tables[0].Rows.Count > 0;
				if (!flag4)
				{
					throw new Exception("导入文件没有数据！");
				}
				YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
				string text5 = "0";
				bool flag5 = !string.IsNullOrEmpty(text);
				if (flag5)
				{
					string[] array = text.Split(new char[]
					{
						'|'
					});
					text5 = array[array.Length - 1];
				}
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string moduleName = dataRow["ModuleName"].ToString();
					string moduleUrl = dataRow["ModuleUrl"].ToString();
					string text6 = text5;
					bool flag6 = dictionary.ContainsKey(dataRow["ParentModuleId"].ToString());
					if (flag6)
					{
						text6 = dictionary[dataRow["ParentModuleId"].ToString()];
					}
					bool isButton = false;
					bool flag7 = dataRow["IsButton"].ToString().ToLower() == "true";
					if (flag7)
					{
						isButton = true;
					}
					bool isShow = false;
					bool flag8 = dataRow["IsShow"].ToString().ToLower() == "true";
					if (flag8)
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
					bool flag9 = text6.Equals("0");
					string maxModuleId;
					if (flag9)
					{
						maxModuleId = this.bllWelcome.GetMaxModuleId(text6, moduleType);
					}
					else
					{
						maxModuleId = this.bllWelcome.GetMaxModuleId(text6, columnId, moduleType);
					}
					int num = 0;
					bool flag10 = !string.IsNullOrEmpty(maxModuleId);
					if (flag10)
					{
						num = Convert.ToInt32(maxModuleId.Substring(maxModuleId.Length - 2, 2));
					}
					string text7 = (num + 1).ToString();
					bool flag11 = text7.Length == 1;
					if (flag11)
					{
						text7 = "0" + text7;
					}
					else
					{
						bool flag12 = text7.Length > 2;
						if (flag12)
						{
							return;
						}
					}
					bool flag13 = !text6.Equals("0");
					string text8;
					string modulePath;
					if (flag13)
					{
						text8 = text6 + text7;
						YunEdu.Model.aspnet_Welcome model = this.bllWelcome.GetModel(text6, columnId, moduleType);
						modulePath = model.ModulePath + "|" + text8;
						this.modelModules.ModuleDepth = model.ModuleDepth + 1;
					}
					else
					{
						text8 = text7;
						modulePath = text8;
						this.modelModules.ModuleDepth = new int?(1);
					}
					dictionary.Add(dataRow["ModuleId"].ToString(), text8);
					this.modelModules.ModuleId = text8;
					this.modelModules.ModulePath = modulePath;
					this.modelModules.ModuleName = moduleName;
					this.modelModules.ModuleUrl = moduleUrl;
					this.modelModules.ParentModuleId = text6;
					this.modelModules.IsButton = isButton;
					this.modelModules.ButtonID = buttonID;
					this.modelModules.ModuleType = moduleType2;
					this.modelModules.ModuleDescripion = moduleDescripion;
					this.modelModules.ModuleImg = moduleImg;
					this.modelModules.LastEditDate = new DateTime?(value);
					this.modelModules.LastEditBy = lastEditBy;
					this.modelModules.ModuleColor = moduleColor;
					this.modelModules.AppId = Guid.Empty;
					this.modelModules.IsShow = isShow;
					this.modelModules.ColumnId = columnId;
					this.modelModules.ColumnPath = columnPath;
					this.bllWelcome.Add(this.modelModules);
				}
				context.Response.Write("{\"code\":\"1\",\"msg\":\"导入成功!\"}");
			}
			catch (Exception ex)
			{
				context.Response.Write("{\"code\":\"0\",\"msg\":\"" + ex.Message + "\"}");
			}
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x000671B0 File Offset: 0x000653B0
		private void ImportReplace(HttpContext context)
		{
			try
			{
				int num = 0;
				string columnPath = "";
				int columnId = 4;
				string userName = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
				string columnPath2 = context.Request.Form["UserColumnPath"];
				string text = context.Request.Form["ModulePath"];
				HttpFileCollection files = context.Request.Files;
				string directoryTemp = CodeTable.GetDirectoryTemp(columnPath2, userName, CodeTable.FileType.files);
				Random random = new Random();
				string str = string.Format("modules-import-{0}-{1}.txt", DateTime.Now.ToString("yyyyMMdd"), random.Next(1000, 9999));
				string text2 = context.Server.MapPath(directoryTemp);
				string text3 = text2 + str;
				bool flag = !Directory.Exists(text2);
				if (flag)
				{
					Directory.CreateDirectory(text2);
				}
				files[0].SaveAs(text3);
				bool flag2 = File.Exists(text3);
				if (!flag2)
				{
					throw new Exception("文件导入不成功！");
				}
				FileStream fileStream = new FileStream(text3, FileMode.Open, FileAccess.Read);
				StreamReader streamReader = new StreamReader(fileStream);
				string text4 = streamReader.ReadLine();
				streamReader.Close();
				fileStream.Close();
				bool flag3 = string.IsNullOrEmpty(text4);
				if (flag3)
				{
					throw new Exception("文件内容不能为空！");
				}
				text4 = DESEncrypt.Decrypt(text4);
				DataSet dataSet = Json.JsonToDataSet(text4);
				bool flag4 = dataSet != null && dataSet.Tables[0].Rows.Count > 0;
				if (!flag4)
				{
					throw new Exception("导入文件没有数据！");
				}
				ECB.PC.Model.aspnet_Welcome aspnet_Welcome = new ECB.PC.Model.aspnet_Welcome();
				ECB.PC.BLL.aspnet_Welcome aspnet_Welcome2 = new ECB.PC.BLL.aspnet_Welcome();
				bool flag5 = !string.IsNullOrEmpty(text);
				if (!flag5)
				{
					throw new Exception("请选择需要替换的节点！");
				}
				string[] array = text.Split(new char[]
				{
					'|'
				});
				string moduleId = array[array.Length - 1];
				DataRow dataRow = dataSet.Tables[0].Rows[0];
				aspnet_Welcome = aspnet_Welcome2.GetModel(moduleId, num, columnId);
				string moduleName = dataRow["ModuleName"].ToString();
				string moduleUrl = dataRow["ModuleUrl"].ToString();
				bool isButton = false;
				bool flag6 = dataRow["IsButton"].ToString().ToLower() == "true";
				if (flag6)
				{
					isButton = true;
				}
				bool isShow = false;
				bool flag7 = dataRow["IsShow"].ToString().ToLower() == "true";
				if (flag7)
				{
					isShow = true;
				}
				string buttonID = dataRow["ButtonID"].ToString();
				string moduleDescripion = dataRow["ModuleDescripion"].ToString();
				string moduleImg = dataRow["ModuleImg"].ToString();
				DateTime value = DateTime.Parse(dataRow["LastEditDate"].ToString());
				Guid lastEditBy = new Guid(dataRow["LastEditBy"].ToString());
				int moduleType = int.Parse(dataRow["ModuleType"].ToString());
				string moduleColor = dataRow["ModuleColor"].ToString();
				aspnet_Welcome.ModuleName = moduleName;
				aspnet_Welcome.ModuleUrl = moduleUrl;
				aspnet_Welcome.IsButton = isButton;
				aspnet_Welcome.ButtonID = buttonID;
				aspnet_Welcome.ModuleType = moduleType;
				aspnet_Welcome.ModuleDescripion = moduleDescripion;
				aspnet_Welcome.ModuleImg = moduleImg;
				aspnet_Welcome.LastEditDate = new DateTime?(value);
				aspnet_Welcome.LastEditBy = lastEditBy;
				aspnet_Welcome.ModuleColor = moduleColor;
				aspnet_Welcome.IsShow = isShow;
				aspnet_Welcome.ColumnId = num;
				aspnet_Welcome.ColumnPath = columnPath;
				aspnet_Welcome2.Update(aspnet_Welcome);
				context.Response.Write("{\"code\":\"1\",\"msg\":\"导入成功!\"}");
			}
			catch (Exception ex)
			{
				context.Response.Write("{\"code\":\"0\",\"msg\":\"" + ex.Message + "\"}");
			}
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x000675D0 File Offset: 0x000657D0
		private void ClearTemp(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				string text = context.Request.Form["FolderPath"];
				bool flag = !string.IsNullOrEmpty(text);
				if (!flag)
				{
					throw new Exception("文件目录不能为空！");
				}
				string path = context.Server.MapPath(text);
				bool flag2 = !Directory.Exists(path);
				if (flag2)
				{
					throw new Exception("文件目录不存在！");
				}
				string[] files = Directory.GetFiles(path);
				foreach (string path2 in files)
				{
					bool flag3 = File.Exists(path2);
					if (flag3)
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

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x000676D0 File Offset: 0x000658D0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400096A RID: 2410
		private YunEdu.BLL.aspnet_Welcome bllWelcome = new YunEdu.BLL.aspnet_Welcome();

		// Token: 0x0400096B RID: 2411
		private YunEdu.Model.aspnet_Welcome modelModules = new YunEdu.Model.aspnet_Welcome();
	}
}
