using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using ClassBrand.BLL;
using ClassBrand.Model;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand.ajax
{
	// Token: 0x02000003 RID: 3
	public class welcome_message : IHttpHandler
	{
		// Token: 0x06000006 RID: 6 RVA: 0x000022C8 File Offset: 0x000004C8
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "save"))
				{
					if (!(text2 == "show"))
					{
						if (!(text2 == "getserialno"))
						{
							if (text2 == "saveSerialNo")
							{
								this.SaveSerialNo(context);
							}
						}
						else
						{
							this.GetSerialNo(context);
						}
					}
					else
					{
						this.ShowEdit(context);
					}
				}
				else
				{
					this.SaveMessage(context);
				}
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002354 File Offset: 0x00000554
		private void SaveMessage(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			AdminCommonJC adminCommonJC = new AdminCommonJC();
			string messageContent = context.Request.Form["Message"];
			int value;
			if (context.Request.Form["IsEnable"] == null)
			{
				value = 0;
			}
			else
			{
				value = int.Parse(context.Request.Form["IsEnable"]);
			}
			DateTime value2 = DateTime.Parse(context.Request.Form["StarTime"]);
			DateTime value3 = DateTime.Parse(context.Request.Form["EndTime"]);
			if (this.bll_message.Exists(adminCommonJC.modelAreaUser.ColumnPath))
			{
				this.model_message = this.bll_message.GetModel(adminCommonJC.modelAreaUser.ColumnPath);
				if (this.model_message != null)
				{
					this.model_message.MessageContent = messageContent;
					this.model_message.IsEnable = new int?(value);
					this.model_message.StarTime = new DateTime?(value2);
					this.model_message.EndTime = new DateTime?(value3);
					if (this.bll_message.Update(this.model_message))
					{
						dictionary.Add("code", "true");
						dictionary.Add("msg", "保存成功！");
						dictionary.Add("ico", "1");
					}
					else
					{
						dictionary.Add("code", "false");
						dictionary.Add("msg", "保存失败！");
						dictionary.Add("ico", "2");
					}
				}
			}
			else
			{
				this.model_message = new ClassBrand.Model.ecb_welcome_message();
				this.model_message.Id = Guid.NewGuid();
				this.model_message.CoumnId = new int?(this._ac.modelAreaUser.ColumnID);
				this.model_message.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				this.model_message.MessageContent = messageContent;
				this.model_message.IsEnable = new int?(value);
				this.model_message.StarTime = new DateTime?(value2);
				this.model_message.EndTime = new DateTime?(value3);
				if (this.bll_message.Add(this.model_message))
				{
					dictionary.Add("code", "true");
					dictionary.Add("msg", "保存成功！");
					dictionary.Add("ico", "1");
				}
				else
				{
					dictionary.Add("code", "false");
					dictionary.Add("msg", "保存失败！");
					dictionary.Add("ico", "2");
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002660 File Offset: 0x00000860
		private void ShowEdit(HttpContext context)
		{
			string value = context.Request.Form["ColumnPath"];
			string s;
			if (!string.IsNullOrEmpty(value))
			{
				this.model_message = this.bll_message.GetModel(this._ac.modelAreaUser.ColumnPath);
				s = this.model_message.MessageContent;
			}
			else
			{
				s = null;
			}
			context.Response.Write(s);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000026D8 File Offset: 0x000008D8
		private void GetSerialNo(HttpContext context)
		{
			ClassBrand.BLL.ecb_classbrands ecb_classbrands = new ClassBrand.BLL.ecb_classbrands();
			int num = 0;
			int.TryParse(context.Request.QueryString["pageSize"], out num);
			int num2;
			int.TryParse(context.Request.QueryString["currentPageIndex"], out num2);
			string text = context.Request.Form["ColumnPath"];
			string text2 = DataSecurity.FilteSQLStrAll(context.Request.QueryString["keyword"]);
			num = ((num > 0) ? num : 10);
			num2 = ((num2 > 0) ? num2 : 1);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ColumnId=" + this._ac.modelAreaUser.ColumnID);
			if (!string.IsNullOrEmpty(text2))
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					" and (SeriaNo like '%",
					text2,
					"%' or Name='",
					text2,
					"')"
				}));
			}
			string text3 = "dbo.ecb_classbrands";
			string showField = "Id,Name,SeriaNo";
			string orderField = "SeriaNo";
			int count = GetRecordByPageOrder.GetCount(text3, stringBuilder.ToString(), null);
			DataSet list = GetRecordByPageOrder.GetList(text3, num, num2, showField, stringBuilder.ToString(), orderField, null);
			int num3 = (int)Math.Ceiling((double)count / (double)num);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("pages", num3);
			dictionary.Add("dt", list.Tables[0]);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002880 File Offset: 0x00000A80
		private void SaveSerialNo(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string text = context.Request.Form["ClassBrandId"];
			string mode = context.Request.Form["Mode"];
			string text2 = context.Request.Form["ClassName"];
			DataTable dataTable = this.bll_mode.isBrands().Tables[0];
			int num = 0;
			if (string.IsNullOrEmpty(text2))
			{
				if (dataTable != null)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (this.bll_mode.GetRecordCount(string.Concat(new string[]
						{
							"ClassBrandId='",
							dataRow["Id"].ToString(),
							"' and ColumnPath='",
							dataRow["ColumnPath"].ToString(),
							"'"
						})) > 0)
						{
							this.model_mode = this.bll_mode.GetModel(Guid.Parse(dataRow["Id"].ToString()));
							this.model_mode.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
							this.model_mode.ColumnPath = this._ac.modelAreaUser.ColumnPath;
							this.model_mode.Mode = mode;
							this.bll_mode.Update(this.model_mode);
							num++;
						}
						else
						{
							this.model_mode = new ClassBrand.Model.ecb_mode_config();
							this.model_mode.Id = Guid.NewGuid();
							this.model_mode.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
							this.model_mode.ColumnPath = this._ac.modelAreaUser.ColumnPath;
							this.model_mode.ClassBrandId = Guid.Parse(dataRow["Id"].ToString());
							this.model_mode.Mode = mode;
							this.bll_mode.Add(this.model_mode);
							num++;
						}
					}
					if (num == dataTable.Rows.Count)
					{
						dictionary.Add("code", "true");
						dictionary.Add("msg", "保存成功！");
						dictionary.Add("ico", "1");
					}
					else
					{
						dictionary.Add("code", "false");
						dictionary.Add("msg", "保存失败！");
						dictionary.Add("ico", "2");
					}
				}
				else
				{
					dictionary.Add("code", "false");
					dictionary.Add("msg", "保存失败！请先为班级添加班牌");
					dictionary.Add("ico", "2");
				}
			}
			else
			{
				int num2 = text2.IndexOf(",");
				if (num2 != -1)
				{
					string[] array = text2.Split(new char[]
					{
						','
					});
					string[] array2 = text.Split(new char[]
					{
						','
					});
					if (array != null)
					{
						for (int i = 0; i < array.Length; i++)
						{
							if (!this.bll_mode.ExistsClass(array[i]))
							{
								this.model_mode = new ClassBrand.Model.ecb_mode_config();
								this.model_mode.Id = Guid.NewGuid();
								this.model_mode.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
								this.model_mode.ColumnPath = this._ac.modelAreaUser.ColumnPath;
								this.model_mode.Mode = mode;
								this.model_mode.ClassBrandId = Guid.Parse(array2[i]);
								if (this.bll_mode.Add(this.model_mode))
								{
									num++;
								}
								else
								{
									num--;
									dictionary.Add("code", "false");
									dictionary.Add("msg", "保存失败！");
									dictionary.Add("ico", "2");
								}
							}
							else
							{
								this.model_mode = this.bll_mode.GetModel(Guid.Parse(array2[i]));
								this.model_mode.Mode = mode;
								if (this.bll_mode.Update(this.model_mode))
								{
									num++;
								}
								else
								{
									num--;
								}
							}
						}
						if (num == array.Length)
						{
							dictionary.Add("code", "true");
							dictionary.Add("msg", "保存成功！");
							dictionary.Add("ico", "1");
						}
						else
						{
							dictionary.Add("code", "false");
							dictionary.Add("msg", "保存失败！");
							dictionary.Add("ico", "2");
						}
					}
				}
				else if (!this.bll_mode.ExistsClass(text2))
				{
					this.model_mode = new ClassBrand.Model.ecb_mode_config();
					this.model_mode.Id = Guid.NewGuid();
					this.model_mode.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
					this.model_mode.ColumnPath = this._ac.modelAreaUser.ColumnPath;
					this.model_mode.Mode = mode;
					this.model_mode.ClassBrandId = Guid.Parse(text);
					if (this.bll_mode.Add(this.model_mode))
					{
						dictionary.Add("code", "true");
						dictionary.Add("msg", "保存成功！");
						dictionary.Add("ico", "1");
					}
					else
					{
						dictionary.Add("code", "false");
						dictionary.Add("msg", "保存失败！");
						dictionary.Add("ico", "2");
					}
				}
				else
				{
					this.model_mode = this.bll_mode.GetModel(Guid.Parse(text));
					if (this.model_mode != null)
					{
						this.model_mode.Mode = mode;
					}
					if (this.bll_mode.Update(this.model_mode))
					{
						dictionary.Add("code", "true");
						dictionary.Add("msg", "保存成功！");
						dictionary.Add("ico", "1");
					}
					else
					{
						dictionary.Add("code", "false");
						dictionary.Add("msg", "保存失败！");
						dictionary.Add("ico", "2");
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00003024 File Offset: 0x00001224
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000003 RID: 3
		private ClassBrand.Model.ecb_welcome_message model_message = new ClassBrand.Model.ecb_welcome_message();

		// Token: 0x04000004 RID: 4
		private ClassBrand.BLL.ecb_welcome_message bll_message = new ClassBrand.BLL.ecb_welcome_message();

		// Token: 0x04000005 RID: 5
		private ClassBrand.Model.ecb_mode_config model_mode = new ClassBrand.Model.ecb_mode_config();

		// Token: 0x04000006 RID: 6
		private ClassBrand.BLL.ecb_mode_config bll_mode = new ClassBrand.BLL.ecb_mode_config();

		// Token: 0x04000007 RID: 7
		private ClassBrand.BLL.ecb_classbrands bll_classbrands = new ClassBrand.BLL.ecb_classbrands();

		// Token: 0x04000008 RID: 8
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
