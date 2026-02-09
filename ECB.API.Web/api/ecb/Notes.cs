using System;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000072 RID: 114
	public class Notes
	{
		// Token: 0x06000499 RID: 1177 RVA: 0x0006B814 File Offset: 0x00069A14
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getNotes"))
				{
					if (!(text2 == "getSchoolNotes"))
					{
						if (!(text2 == "getSchoolNotesInfo"))
						{
							if (!(text2 == "getClassNotes"))
							{
								if (!(text2 == "getClassNotesInfo"))
								{
									if (text2 == "getNotesByLouPai")
									{
										this.getNotesByLouPai(context);
									}
								}
								else
								{
									this.getClassNotesInfo(context);
								}
							}
							else
							{
								this.getClassNotes(context);
							}
						}
						else
						{
							this.getSchoolNotesInfo(context);
						}
					}
					else
					{
						this.getSchoolNotes(context);
					}
				}
				else
				{
					this.GetNotes(context);
				}
			}
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0006B8CC File Offset: 0x00069ACC
		private void GetNotes(HttpContext context)
		{
			int num = 7;
			int num2 = 0;
			int value = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["classId"];
			string text2 = context.Request.QueryString["columnId"];
			string text3 = context.Request.QueryString["pageSize"];
			string text4 = context.Request.QueryString["currentPageIndex"];
			string a = context.Request.QueryString["noteType"];
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out num);
			}
			if (!string.IsNullOrEmpty(text4) && text4 != "0")
			{
				int.TryParse(text4, out value);
			}
			if (!string.IsNullOrEmpty(text2))
			{
				int.TryParse(text2, out num2);
			}
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(id);
				if (this.model_ClassInfos != null)
				{
					string text5 = string.Format("IsEnabled=1 and SchoolColumnID ='{2}' and CHARINDEX('3',SendArea)>0 and (CHARINDEX('{0}',Ids)>0 or Ids='0' or CHARINDEX('{1}',Ids)>0 )", this.model_ClassInfos.ID, this.model_ClassInfos.GradeId, this.model_ClassInfos.SchoolId);
					if (a == "school")
					{
						text5 += " and NoteType<>3";
					}
					else if (a == "class")
					{
						text5 += " and NoteType=3";
					}
					int num3 = this.bll_SchoolNotes.GetRecordCount(text5);
					num3 = (int)Math.Ceiling((double)num3 / (double)num);
					DataTable dataTable = this.bll_SchoolNotes.GetListByPage(text5, " NoteDate DESC", Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
					actionResult.data = dataTable;
					actionResult.pageCount = num3;
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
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

		// Token: 0x0600049B RID: 1179 RVA: 0x0006BB78 File Offset: 0x00069D78
		private void getSchoolNotes(HttpContext context)
		{
			int num = 7;
			int value = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["currentPageIndex"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out value);
			}
			Guid id;
			int num3;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(id);
				if (this.model_ClassInfos != null)
				{
					string strWhere = string.Format("IsEnabled=1 and SchoolColumnID ='{2}' and CHARINDEX('3',SendArea)>0 and (CHARINDEX('{0}',Ids)>0 or Ids='0' or CHARINDEX('{1}',Ids)>0 )", this.model_ClassInfos.ID, this.model_ClassInfos.GradeId, this.model_ClassInfos.SchoolId);
					int num2 = this.bll_SchoolNotes.GetRecordCount(strWhere);
					num2 = (int)Math.Ceiling((double)num2 / (double)num);
					DataTable dataTable = this.bll_SchoolNotes.GetListByPage(strWhere, " NoteDate DESC", Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
					actionResult.data = dataTable;
					actionResult.pageCount = num2;
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
			}
			else if (int.TryParse(context.Request.QueryString["columnId"], out num3))
			{
				string strWhere = string.Format("IsEnabled=1 and SchoolColumnID = '{0}' and Ids='0'", num3);
				int num2 = this.bll_SchoolNotes.GetRecordCount(strWhere);
				num2 = (int)Math.Ceiling((double)num2 / (double)num);
				DataTable dataTable = this.bll_SchoolNotes.GetListByPage(strWhere, " NoteDate DESC", Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
				actionResult.data = dataTable;
				actionResult.pageCount = num2;
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0006BE50 File Offset: 0x0006A050
		private void getSchoolNotesInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.model_SchoolNotes = this.bll_SchoolNotes.GetModel(id);
				actionResult.data = this.model_SchoolNotes;
				if (this.model_SchoolNotes != null)
				{
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			else if (!string.IsNullOrEmpty(context.Request.QueryString["classId"]) && Guid.TryParse(context.Request.QueryString["classId"], out id))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(id);
				if (this.model_ClassInfos != null)
				{
					string strWhere = string.Format("IsEnabled=1 and SchoolColumnID ='{2}' and CHARINDEX('3',SendArea)>0 and (CHARINDEX('{0}',Ids)>0 or Ids='0' or CHARINDEX('{1}',Ids)>0 )", this.model_ClassInfos.ID, this.model_ClassInfos.GradeId, this.model_ClassInfos.SchoolId);
					DataTable dataTable = this.bll_SchoolNotes.GetList(1, strWhere, " NoteDate DESC").Tables[0];
					actionResult.data = dataTable;
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						this.model_SchoolNotes = this.bll_SchoolNotes.GetModel(new Guid(dataTable.Rows[0]["Id"].ToString()));
						actionResult.data = this.model_SchoolNotes;
						if (this.model_SchoolNotes != null)
						{
							actionResult.code = true;
						}
						else
						{
							actionResult.code = false;
						}
					}
					else
					{
						actionResult.code = false;
					}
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

		// Token: 0x0600049D RID: 1181 RVA: 0x0006C080 File Offset: 0x0006A280
		private void getClassNotes(HttpContext context)
		{
			int num = 7;
			int value = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["currentPageIndex"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out value);
			}
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(id);
				if (this.model_ClassInfos != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.model_ClassInfos.SchoolId));
					if (curTerm != null)
					{
						Guid id2 = curTerm.ID;
						int num2 = this.bll_ClassNotes.GetRecordCount(string.Concat(new object[]
						{
							"ClassID='",
							text,
							"' and TermID='",
							id2,
							"'"
						}));
						num2 = (int)Math.Ceiling((double)num2 / (double)num);
						DataTable dataTable = this.bll_ClassNotes.GetListByPage(string.Concat(new object[]
						{
							"ClassID='",
							text,
							"' and TermID='",
							id2,
							"'"
						}), " NoteDate DESC", Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
						actionResult.data = dataTable;
						actionResult.pageCount = num2;
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							actionResult.code = true;
						}
						else
						{
							actionResult.code = false;
						}
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0006C2DC File Offset: 0x0006A4DC
		private void getClassNotesInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.model_ClassNotes = this.bll_ClassNotes.GetModel(id);
				actionResult.data = this.model_ClassNotes;
				if (this.model_ClassNotes != null)
				{
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0006C378 File Offset: 0x0006A578
		private void getNotesByLouPai(HttpContext context)
		{
			int num = 7;
			int num2 = 0;
			int value = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["currentPageIndex"];
			string a = context.Request.QueryString["noteType"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out value);
			}
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out num2);
			}
			string text4 = string.Format("IsEnabled=1 and SchoolColumnID ='{1}' and CHARINDEX('3',SendArea)>0 and (CHARINDEX('{0}',Ids)>0 or Ids='0' )", "", num2);
			if (a == "school")
			{
				text4 += " and NoteType<>3";
			}
			int num3 = this.bll_SchoolNotes.GetRecordCount(text4);
			num3 = (int)Math.Ceiling((double)num3 / (double)num);
			DataTable dataTable = this.bll_SchoolNotes.GetListByPage(text4, " NoteDate DESC", Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
			actionResult.data = dataTable;
			actionResult.pageCount = num3;
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				actionResult.code = true;
			}
			else
			{
				actionResult.code = false;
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

		// Token: 0x04000225 RID: 549
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x04000226 RID: 550
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();

		// Token: 0x04000227 RID: 551
		private ECB.API.BLL.JC_StudentInfos bllStudent = new ECB.API.BLL.JC_StudentInfos();

		// Token: 0x04000228 RID: 552
		private ECB.API.Model.JC_StudentInfos modelStudent = new ECB.API.Model.JC_StudentInfos();

		// Token: 0x04000229 RID: 553
		private Interface bllInterface = new Interface();

		// Token: 0x0400022A RID: 554
		private ECB.API.BLL.JC_SchoolNotes bll_SchoolNotes = new ECB.API.BLL.JC_SchoolNotes();

		// Token: 0x0400022B RID: 555
		private ECB.API.Model.JC_SchoolNotes model_SchoolNotes = new ECB.API.Model.JC_SchoolNotes();

		// Token: 0x0400022C RID: 556
		private ECB.API.BLL.JC_ClassNotes bll_ClassNotes = new ECB.API.BLL.JC_ClassNotes();

		// Token: 0x0400022D RID: 557
		private ECB.API.Model.JC_ClassNotes model_ClassNotes = new ECB.API.Model.JC_ClassNotes();
	}
}
