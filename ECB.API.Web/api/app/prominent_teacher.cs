using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200003D RID: 61
	public class prominent_teacher : IHttpHandler
	{
		// Token: 0x060002AE RID: 686 RVA: 0x00035F74 File Offset: 0x00034174
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getDeptTeacher"))
				{
					if (!(text2 == "getList"))
					{
						if (!(text2 == "addProminentTeacher"))
						{
							if (!(text2 == "delete"))
							{
								if (text2 == "GetTeachersbyMonth")
								{
									this.GetTeachersbyMonth(context);
								}
							}
							else
							{
								this.DeleteProminentTeacher(context);
							}
						}
						else
						{
							this.AddProminentTeacher(context);
						}
					}
					else
					{
						this.GetList(context);
					}
				}
				else
				{
					this.GetDeptTeacher(context);
				}
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00036014 File Offset: 0x00034214
		private void GetList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out columnId);
			}
			DataSet list = this.bll_prominentTeacher.GetList(columnId);
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = list.Tables[0];
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x000360F4 File Offset: 0x000342F4
		private void GetDeptTeacher(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			int deptId = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out columnId);
			}
			string text2 = context.Request.QueryString["deptId"];
			if (!string.IsNullOrEmpty(text2))
			{
				int.TryParse(text2, out deptId);
			}
			ECB.API.BLL.JC_TeacherDept jc_TeacherDept = new ECB.API.BLL.JC_TeacherDept();
			DataSet userInfos = jc_TeacherDept.GetUserInfos(columnId, deptId);
			if (userInfos != null && userInfos.Tables.Count > 0 && userInfos.Tables[0].Rows.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = userInfos.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x000361E4 File Offset: 0x000343E4
		private void AddProminentTeacher(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string text = context.Request.Form["userId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			string text2 = context.Request.Form["teacherIds"];
			if (empty != Guid.Empty && !string.IsNullOrEmpty(text2))
			{
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(empty);
				if (model != null)
				{
					string[] array = text2.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length > 0)
					{
						int num = 0;
						List<string> list = new List<string>();
						foreach (string input in array)
						{
							Guid empty2 = Guid.Empty;
							if (Guid.TryParse(input, out empty2))
							{
								ECB.API.Model.aspnet_Membership model2 = aspnet_Membership.GetModel(empty2);
								if (model2 != null)
								{
									if (this.bll_prominentTeacher.GetRecordCount("TeacherID='" + model2.UserId + "'") == 0)
									{
										ECB.API.Model.ecb_ProminentTeacher ecb_ProminentTeacher = new ECB.API.Model.ecb_ProminentTeacher();
										ecb_ProminentTeacher.ColumnId = model.ColumnID;
										ecb_ProminentTeacher.ColumnPath = model.ColumnPath;
										ecb_ProminentTeacher.CreateTime = DateTime.Now;
										ecb_ProminentTeacher.CreateUserId = model.UserId;
										ecb_ProminentTeacher.TeacherID = model2.UserId;
										ecb_ProminentTeacher.TeacherName = model2.CName;
										this.bll_prominentTeacher.Add(ecb_ProminentTeacher);
										num++;
									}
									else
									{
										list.Add(model2.CName);
									}
								}
							}
						}
						if (num > 0)
						{
							actionResult.code = true;
							actionResult.msg = "添加成功";
						}
						else
						{
							actionResult.code = false;
							if (list.Count > 0)
							{
								actionResult.msg = "教师" + string.Join(",", list) + "已经是优秀教师";
							}
							else
							{
								actionResult.msg = "添加失败";
							}
						}
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "请选择教师";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "用户身份信息失效，请重新登录";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份信息失效，请重新登录";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x000364AC File Offset: 0x000346AC
		private void DeleteProminentTeacher(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				if (this.bll_prominentTeacher.Delete(empty))
				{
					actionResult.code = true;
					actionResult.msg = "删除成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "删除失败";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "提供的信息错误";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00036558 File Offset: 0x00034758
		private void GetTeachersbyMonth(HttpContext context)
		{
			int num = 12;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			int num2;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num2))
			{
				string text2 = context.Request.QueryString["page"];
				if (!string.IsNullOrEmpty(text2) && text2 != "0")
				{
					int.TryParse(text2, out pageIndex);
				}
				int recordCount = this.bll_prominentTeacher.GetRecordCount("  ColumnId=" + num2 + " ");
				int pageCount = (int)Math.Ceiling((double)recordCount / (double)num);
				DataTable dataTable = GetRecordByPageOrder.GetList("ecb_ProminentTeacher a left join aspnet_Membership b on a.TeacherID=b.UserId ", num, pageIndex, "a.ID,a.TeacherID,a.TeacherName,b.Photo,CONVERT(varchar(7),CreateTime, 120 ) Date", " a.ColumnId=" + num2, "a.CreateTime DESC", null).Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					string b = "";
					List<prominent_teacher.CollapseEntity> list = new List<prominent_teacher.CollapseEntity>();
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						string text3 = dataTable.Rows[i]["Date"].ToString();
						if (text3 != b)
						{
							prominent_teacher.CollapseEntity collapseEntity = new prominent_teacher.CollapseEntity
							{
								teacherDate = Convert.ToDateTime(text3).ToString("yyyy年MM月")
							};
							DataRow[] array = dataTable.Select(" Date='" + text3 + "' ");
							if (array != null && array.Length > 0)
							{
								foreach (DataRow dataRow in array)
								{
									prominent_teacher.CollapseChilds item = new prominent_teacher.CollapseChilds
									{
										ID = dataRow["ID"].ToString(),
										Photo = dataRow["Photo"].ToString(),
										TeacherName = dataRow["TeacherName"].ToString(),
										TeacherID = dataRow["TeacherID"].ToString()
									};
									collapseEntity.childs.Add(item);
								}
							}
							b = text3;
							list.Add(collapseEntity);
						}
					}
					actionResult.code = true;
					actionResult.obj = list;
					actionResult.pageCount = pageCount;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "暂无信息";
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0003686C File Offset: 0x00034A6C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000139 RID: 313
		private ECB.API.BLL.ecb_ProminentTeacher bll_prominentTeacher = new ECB.API.BLL.ecb_ProminentTeacher();

		// Token: 0x0200003E RID: 62
		private class CollapseEntity
		{
			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x060002B6 RID: 694 RVA: 0x00036894 File Offset: 0x00034A94
			// (set) Token: 0x060002B7 RID: 695 RVA: 0x000368AB File Offset: 0x00034AAB
			public string teacherDate { get; set; }

			// Token: 0x0400013A RID: 314
			public List<prominent_teacher.CollapseChilds> childs = new List<prominent_teacher.CollapseChilds>();
		}

		// Token: 0x0200003F RID: 63
		private class CollapseChilds
		{
			// Token: 0x170000A8 RID: 168
			// (get) Token: 0x060002B9 RID: 697 RVA: 0x000368C8 File Offset: 0x00034AC8
			// (set) Token: 0x060002BA RID: 698 RVA: 0x000368DF File Offset: 0x00034ADF
			public string ID { get; set; }

			// Token: 0x170000A9 RID: 169
			// (get) Token: 0x060002BB RID: 699 RVA: 0x000368E8 File Offset: 0x00034AE8
			// (set) Token: 0x060002BC RID: 700 RVA: 0x000368FF File Offset: 0x00034AFF
			public string Photo { get; set; }

			// Token: 0x170000AA RID: 170
			// (get) Token: 0x060002BD RID: 701 RVA: 0x00036908 File Offset: 0x00034B08
			// (set) Token: 0x060002BE RID: 702 RVA: 0x0003691F File Offset: 0x00034B1F
			public string TeacherName { get; set; }

			// Token: 0x170000AB RID: 171
			// (get) Token: 0x060002BF RID: 703 RVA: 0x00036928 File Offset: 0x00034B28
			// (set) Token: 0x060002C0 RID: 704 RVA: 0x0003693F File Offset: 0x00034B3F
			public string TeacherID { get; set; }
		}
	}
}
