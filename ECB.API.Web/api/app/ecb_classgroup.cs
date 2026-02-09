using System;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;
using Newtonsoft.Json;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000013 RID: 19
	public class ecb_classgroup : IHttpHandler
	{
		// Token: 0x060000E8 RID: 232 RVA: 0x000140C4 File Offset: 0x000122C4
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "InitClassGroup"))
					{
						if (!(text2 == "AssignClassGroup"))
						{
							if (!(text2 == "AddClassGroup"))
							{
								if (text2 == "DelClassGroup")
								{
									this.DelClassGroup(context);
								}
							}
							else
							{
								this.AddClassGroup(context);
							}
						}
						else
						{
							this.AssignClassGroup(context);
						}
					}
					else
					{
						this.InitClassGroup(context);
					}
				}
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0001415C File Offset: 0x0001235C
		private void InitClassGroup(HttpContext context)
		{
			string arg = "1";
			string arg2 = "获取数据成功";
			string arg3 = "";
			string text = context.Request.QueryString["UserId"];
			string text2 = context.Request.QueryString["ClassId"];
			string s = context.Request.QueryString["ColumnId"];
			string columnPath = context.Request.QueryString["ColumnPath"];
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_ClassGroup.ExistsGroupList(text2).Tables[0];
				if (dataTable.Rows.Count < 6)
				{
					ECB.API.Model.ecb_ClassGroup ecb_ClassGroup = new ECB.API.Model.ecb_ClassGroup();
					ecb_ClassGroup.CreateDate = DateTime.Now;
					ecb_ClassGroup.CreateUserId = new Guid(text);
					ecb_ClassGroup.ColumnId = int.Parse(s);
					ecb_ClassGroup.ColumnPath = columnPath;
					ecb_ClassGroup.ClassId = new Guid(text2);
					for (int i = 0; i < 6 - dataTable.Rows.Count; i++)
					{
						if (dataTable.Rows.Count == 0 && i == 0)
						{
							ecb_ClassGroup.OrderId = 1;
						}
						else
						{
							ecb_ClassGroup.OrderId = (int)this.bll_ClassGroup.GetList(1, "ClassId='" + text2 + "'", "OrderId desc").Tables[0].Rows[0]["OrderId"] + 1;
						}
						ecb_ClassGroup.GroupName = "第" + ecb_ClassGroup.OrderId + "组";
						this.bll_ClassGroup.Add(ecb_ClassGroup);
					}
				}
				DataTable value = this.bll_ClassGroup.GetClassGroupList(text2).Tables[0];
				arg3 = JsonConvert.SerializeObject(value);
			}
			else
			{
				arg = "2";
				arg2 = "获取教师id有误！";
			}
			string s2 = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":{2}}}", arg, arg2, arg3);
			context.Response.Write(s2);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0001439C File Offset: 0x0001259C
		private void AssignClassGroup(HttpContext context)
		{
			string arg = "1";
			string arg2 = "添加成功";
			string arg3 = "1";
			string g = context.Request.QueryString["UserId"];
			string text = context.Request.QueryString["ClassId"];
			string text2 = context.Request.QueryString["StudentId"];
			string g2 = context.Request.QueryString["GroupId"];
			string s = context.Request.QueryString["ColumnId"];
			string columnPath = context.Request.QueryString["ColumnPath"];
			string a = context.Request.QueryString["Status"];
			string g3 = context.Request.QueryString["ConfigId"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.Model.ecb_ClassGroupConfig ecb_ClassGroupConfig = new ECB.API.Model.ecb_ClassGroupConfig();
				ecb_ClassGroupConfig.GroupId = new Guid(g2);
				ecb_ClassGroupConfig.ClassId = new Guid(text);
				ecb_ClassGroupConfig.CreateDate = DateTime.Now;
				ecb_ClassGroupConfig.CreateUserId = new Guid(g);
				ecb_ClassGroupConfig.ColumnId = int.Parse(s);
				ecb_ClassGroupConfig.ColumnPath = columnPath;
				ecb_ClassGroupConfig.Type = 1;
				if (a == "0")
				{
					if (text2.Contains(","))
					{
						string[] array = text2.Split(new char[]
						{
							','
						});
						for (int i = 0; i < array.Length; i++)
						{
							ecb_ClassGroupConfig.StudentId = new Guid(array[i]);
							this.bll_ClassGroupConfig.Add(ecb_ClassGroupConfig);
						}
					}
					else
					{
						ecb_ClassGroupConfig.StudentId = new Guid(text2);
						this.bll_ClassGroupConfig.Add(ecb_ClassGroupConfig);
					}
				}
				else
				{
					ECB.API.Model.ecb_ClassGroupConfig model = this.bll_ClassGroupConfig.GetModel(new Guid(g3));
					model.CreateDate = ecb_ClassGroupConfig.CreateDate;
					model.CreateUserId = ecb_ClassGroupConfig.CreateUserId;
					model.StudentId = new Guid(text2);
					this.bll_ClassGroupConfig.Update(model);
					arg2 = "修改成功";
				}
				DataTable value = this.bll_ClassGroup.GetClassGroupList(text).Tables[0];
				arg3 = JsonConvert.SerializeObject(value);
			}
			else
			{
				arg = "2";
				arg2 = "班级id有误！";
			}
			string s2 = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":{2}}}", arg, arg2, arg3);
			context.Response.Write(s2);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0001463C File Offset: 0x0001283C
		private void AddClassGroup(HttpContext context)
		{
			string arg = "1";
			string arg2 = "添加成功";
			string arg3 = "1";
			string g = context.Request.QueryString["UserId"];
			string text = context.Request.QueryString["ClassId"];
			string s = context.Request.QueryString["ColumnId"];
			string columnPath = context.Request.QueryString["ColumnPath"];
			string text2 = context.Request.QueryString["GroupName"];
			string a = context.Request.QueryString["Status"];
			string g2 = context.Request.QueryString["GroupId"];
			if (!string.IsNullOrEmpty(text))
			{
				if (this.bll_ClassGroup.GetRecordCount(string.Concat(new string[]
				{
					"GroupName='",
					text2,
					"' and ClassId='",
					text,
					"'"
				})) > 0)
				{
					arg = "2";
					arg2 = "小组名称重复！";
				}
				else
				{
					ECB.API.Model.ecb_ClassGroup ecb_ClassGroup = new ECB.API.Model.ecb_ClassGroup();
					ecb_ClassGroup.CreateDate = DateTime.Now;
					ecb_ClassGroup.CreateUserId = new Guid(g);
					ecb_ClassGroup.ColumnId = int.Parse(s);
					ecb_ClassGroup.ColumnPath = columnPath;
					ecb_ClassGroup.ClassId = new Guid(text);
					ecb_ClassGroup.GroupName = text2;
					if (this.bll_ClassGroup.GetRecordCount("ClassId='" + text + "'") == 0)
					{
						ecb_ClassGroup.OrderId = 1;
					}
					else
					{
						ecb_ClassGroup.OrderId = (int)this.bll_ClassGroup.GetList(1, "ClassId='" + text + "'", "OrderId desc").Tables[0].Rows[0]["OrderId"] + 1;
					}
					if (a == "0")
					{
						this.bll_ClassGroup.Add(ecb_ClassGroup);
					}
					else
					{
						ECB.API.Model.ecb_ClassGroup model = this.bll_ClassGroup.GetModel(new Guid(g2));
						model.CreateDate = ecb_ClassGroup.CreateDate;
						model.CreateUserId = ecb_ClassGroup.CreateUserId;
						model.GroupName = ecb_ClassGroup.GroupName;
						this.bll_ClassGroup.Update(model);
						arg2 = "修改成功";
					}
					DataTable value = this.bll_ClassGroup.GetClassGroupList(text).Tables[0];
					arg3 = JsonConvert.SerializeObject(value);
				}
			}
			else
			{
				arg = "2";
				arg2 = "班级id有误！";
			}
			string s2 = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":{2}}}", arg, arg2, arg3);
			context.Response.Write(s2);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00014920 File Offset: 0x00012B20
		private void DelClassGroup(HttpContext context)
		{
			string text = "1";
			string arg = "删除成功";
			string arg2 = "1";
			string text2 = context.Request.QueryString["StudentId"];
			string text3 = context.Request.QueryString["GroupId"];
			string value = context.Request.QueryString["StudentName"];
			string text4 = context.Request.QueryString["ClassId"];
			if (!string.IsNullOrEmpty(text4))
			{
				if (!string.IsNullOrEmpty(value))
				{
					if (!this.bll_ClassGroupConfig.Delete(new Guid(this.bll_ClassGroupConfig.GetList(1, string.Concat(new string[]
					{
						"StudentId='",
						text2,
						"' and GroupId='",
						text3,
						"' and Type=1"
					}), "ID").Tables[0].Rows[0]["ID"].ToString())))
					{
						text = "2";
						arg = "删除组长失败";
					}
				}
				else if (!this.bll_ClassGroup.Delete(new Guid(text3)))
				{
					text = "2";
					arg = "删除小组失败";
				}
				if (text == "1")
				{
					DataTable value2 = this.bll_ClassGroup.GetClassGroupList(text4).Tables[0];
					arg2 = JsonConvert.SerializeObject(value2);
				}
			}
			else
			{
				text = "2";
				arg = "班级Id有误！";
			}
			string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":{2}}}", text, arg, arg2);
			context.Response.Write(s);
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00014AE4 File Offset: 0x00012CE4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400005F RID: 95
		private ECB.API.BLL.ecb_ClassCadre bll_ClassCadre = new ECB.API.BLL.ecb_ClassCadre();

		// Token: 0x04000060 RID: 96
		private ECB.API.BLL.ecb_ClasscadreConfig bll_ClasscadreConfig = new ECB.API.BLL.ecb_ClasscadreConfig();

		// Token: 0x04000061 RID: 97
		private ECB.API.BLL.ecb_ClassGroup bll_ClassGroup = new ECB.API.BLL.ecb_ClassGroup();

		// Token: 0x04000062 RID: 98
		private ECB.API.BLL.ecb_ClassGroupConfig bll_ClassGroupConfig = new ECB.API.BLL.ecb_ClassGroupConfig();
	}
}
