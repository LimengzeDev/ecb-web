using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.Script.Serialization;
using WJDC.BLL;
using WJDC.Common;
using WJDC.Model;
using YunEdu.Authority;

namespace WJDC.Web.WJDC.ajax
{
	// Token: 0x02000003 RID: 3
	public class wjdc_submit : IHttpHandler
	{
		// Token: 0x06000004 RID: 4 RVA: 0x000020D0 File Offset: 0x000002D0
		public void ProcessRequest(HttpContext context)
		{
			Guid empty = Guid.Empty;
			if (!string.IsNullOrEmpty(context.Request.Form["suerveryid"]))
			{
				Guid.TryParse(context.Request.Form["suerveryid"], out empty);
			}
			this.model_Wjdc_Surverys = new WJDC.BLL.WJDC_Surveys().GetModel(empty);
			if (this.model_Wjdc_Surverys != null)
			{
				if (string.IsNullOrEmpty(this.model_Wjdc_Surverys.Status))
				{
					context.Response.Write("问卷状态异常!");
				}
				else if (this.model_Wjdc_Surverys.Status == 1.ToString())
				{
					context.Response.Write("问卷未开始发布!");
				}
				else if (this.model_Wjdc_Surverys.Status == 2.ToString())
				{
					context.Response.Write("问卷已暂停发布!");
				}
				else if (this.model_Wjdc_Surverys.Status == 4.ToString())
				{
					context.Response.Write("问卷已结束!");
				}
				else if (!(DateTime.Now >= this.model_Wjdc_Surverys.StartDate) || !(DateTime.Now <= this.model_Wjdc_Surverys.EndDate))
				{
					context.Response.Write("问卷已过期!");
				}
				else if (this.model_Wjdc_Surverys.Status == 3.ToString())
				{
					DataTable dataTable = this.Json2Dtb(context.Request.Form["action"]);
					if (dataTable.Rows.Count == 0)
					{
						context.Response.Write("error");
					}
					else
					{
						WJDC.Model.WJDC_ResponseUsers wjdc_ResponseUsers = new WJDC.Model.WJDC_ResponseUsers();
						WJDC.Model.WJDC_ResponseOptions wjdc_ResponseOptions = new WJDC.Model.WJDC_ResponseOptions();
						WJDC.BLL.WJDC_ResponseOptions wjdc_ResponseOptions2 = new WJDC.BLL.WJDC_ResponseOptions();
						Guid guid = Guid.Empty;
						int num = 0;
						try
						{
							AdminCommonJC adminCommonJC = new AdminCommonJC();
							guid = new Guid(adminCommonJC.UserId);
							num = adminCommonJC.modelAreaUser.ColumnID;
						}
						catch
						{
							guid = Guid.Empty;
							num = 0;
						}
						if (this.model_Wjdc_Surverys.IsAnonymity)
						{
							wjdc_ResponseUsers = new WJDC.BLL.WJDC_ResponseUsers().GetModel(empty, IPHelper.GetHostAddress());
							if (wjdc_ResponseUsers != null)
							{
								wjdc_ResponseUsers.PostTime = new DateTime?(DateTime.Now);
								new WJDC.BLL.WJDC_ResponseUsers().Update(wjdc_ResponseUsers);
								wjdc_ResponseOptions.SuerveryId = empty;
								wjdc_ResponseOptions.UserId = wjdc_ResponseUsers.UserId;
								wjdc_ResponseOptions.ColumnId = wjdc_ResponseUsers.ColumnId;
								wjdc_ResponseOptions.ColumnPath = wjdc_ResponseUsers.ColumnPath;
								wjdc_ResponseOptions.TermId = wjdc_ResponseUsers.TermId;
								wjdc_ResponseOptions.SchoolYear = wjdc_ResponseUsers.SchoolYear;
								wjdc_ResponseOptions.ResponseUsersId = wjdc_ResponseUsers.Id;
							}
						}
						else
						{
							if (new WJDC.BLL.WJDC_Surveys().GetRecordCount(string.Concat(new object[]
							{
								"ID IN(SELECT SuerveryId FROM WJDC_RangeUnits WHERE RangeColumnId=",
								num,
								")OR ID IN(SELECT SuerveryId FROM WJDC_RangeUsers WHERE UserId='",
								guid,
								"')"
							})) == 0)
							{
								context.Response.Write("你没有权限操作");
								return;
							}
							if (new WJDC.BLL.WJDC_ResponseUsers().GetRecordCount(string.Concat(new object[]
							{
								"SuerveryId='",
								empty,
								"'and UserId='",
								guid,
								"'and PostTime is not null"
							})) >= this.model_Wjdc_Surverys.AnswerNum)
							{
								context.Response.Write("你已提交过问卷!不可重复操作");
								return;
							}
							wjdc_ResponseUsers = new WJDC.BLL.WJDC_ResponseUsers().GetModel(empty, guid);
							if (wjdc_ResponseUsers != null)
							{
								wjdc_ResponseUsers.PostTime = new DateTime?(DateTime.Now);
								new WJDC.BLL.WJDC_ResponseUsers().Update(wjdc_ResponseUsers);
								wjdc_ResponseOptions.SuerveryId = empty;
								wjdc_ResponseOptions.UserId = wjdc_ResponseUsers.UserId;
								wjdc_ResponseOptions.ColumnId = wjdc_ResponseUsers.ColumnId;
								wjdc_ResponseOptions.ColumnPath = wjdc_ResponseUsers.ColumnPath;
								wjdc_ResponseOptions.TermId = wjdc_ResponseUsers.TermId;
								wjdc_ResponseOptions.SchoolYear = wjdc_ResponseUsers.SchoolYear;
								wjdc_ResponseOptions.ResponseUsersId = wjdc_ResponseUsers.Id;
							}
						}
						if (wjdc_ResponseUsers != null)
						{
							WJDC.Model.WJDC_Options wjdc_Options = new WJDC.Model.WJDC_Options();
							WJDC.BLL.WJDC_Options wjdc_Options2 = new WJDC.BLL.WJDC_Options();
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								if (!string.IsNullOrEmpty(dataRow["value"].ToString().Trim()))
								{
									wjdc_ResponseOptions.ItemId = new Guid(dataRow["id"].ToString());
									wjdc_ResponseOptions.OptionId = Guid.Empty;
									wjdc_ResponseOptions.AnswerText = string.Empty;
									switch ((int)dataRow["type"])
									{
									case 1:
										wjdc_ResponseOptions.AnswerText = dataRow["value"].ToString();
										wjdc_ResponseOptions2.Add(wjdc_ResponseOptions);
										break;
									case 2:
										wjdc_ResponseOptions.OptionId = new Guid(dataRow["value"].ToString());
										wjdc_Options = wjdc_Options2.GetModel(wjdc_ResponseOptions.OptionId);
										wjdc_Options.SelectedNum++;
										if (wjdc_ResponseOptions2.Add(wjdc_ResponseOptions))
										{
											wjdc_Options2.Update(wjdc_Options);
										}
										break;
									case 3:
										foreach (string text in dataRow["value"].ToString().Split(new char[]
										{
											','
										}))
										{
											if (!string.IsNullOrEmpty(text))
											{
												wjdc_ResponseOptions.OptionId = new Guid(text);
												wjdc_Options = wjdc_Options2.GetModel(wjdc_ResponseOptions.OptionId);
												wjdc_Options.SelectedNum++;
												if (wjdc_ResponseOptions2.Add(wjdc_ResponseOptions))
												{
													wjdc_Options2.Update(wjdc_Options);
												}
											}
										}
										break;
									case 4:
										wjdc_ResponseOptions.OptionId = new Guid(dataRow["value"].ToString());
										wjdc_Options = wjdc_Options2.GetModel(wjdc_ResponseOptions.OptionId);
										wjdc_Options.SelectedNum++;
										if (wjdc_ResponseOptions2.Add(wjdc_ResponseOptions))
										{
											wjdc_Options2.Update(wjdc_Options);
										}
										break;
									case 5:
										foreach (string text in dataRow["value"].ToString().Split(new char[]
										{
											','
										}))
										{
											if (!string.IsNullOrEmpty(text))
											{
												wjdc_ResponseOptions.OptionId = new Guid(text);
												wjdc_Options = wjdc_Options2.GetModel(wjdc_ResponseOptions.OptionId);
												wjdc_Options.SelectedNum++;
												if (wjdc_ResponseOptions2.Add(wjdc_ResponseOptions))
												{
													wjdc_Options2.Update(wjdc_Options);
												}
											}
										}
										break;
									}
								}
							}
							context.Response.Write("提交成功!");
						}
					}
				}
			}
			else
			{
				context.Response.Write("error");
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002980 File Offset: 0x00000B80
		private DataTable Json2Dtb(string json)
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			ArrayList arrayList = javaScriptSerializer.Deserialize<ArrayList>(json);
			DataTable dataTable = new DataTable();
			if (arrayList.Count > 0)
			{
				foreach (object obj in arrayList)
				{
					Dictionary<string, object> dictionary = (Dictionary<string, object>)obj;
					if (dataTable.Columns.Count == 0)
					{
						foreach (string text in dictionary.Keys)
						{
							dataTable.Columns.Add(text, dictionary[text].GetType());
						}
					}
					DataRow dataRow = dataTable.NewRow();
					foreach (string text in dictionary.Keys)
					{
						dataRow[text] = dictionary[text];
					}
					dataTable.Rows.Add(dataRow);
				}
			}
			return dataTable;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002B08 File Offset: 0x00000D08
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private WJDC.Model.WJDC_Surveys model_Wjdc_Surverys = new WJDC.Model.WJDC_Surveys();
	}
}
