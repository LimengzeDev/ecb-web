using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using XSDA.BLL;
using XSDA.Common;
using XSDA.Model;
using YunEdu.BLL;
using YunEdu.Model;

namespace XSDA.Web.xsda.ajax
{
	// Token: 0x02000010 RID: 16
	public class xsda_view : IHttpHandler
	{
		// Token: 0x06000052 RID: 82 RVA: 0x000072FC File Offset: 0x000054FC
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.QueryString["type"];
			string a;
			if ((a = text) != null)
			{
				if (!(a == "InitCatalog"))
				{
					if (!(a == "GetCatalogs"))
					{
						return;
					}
				}
				else
				{
					this.InitCatalog(context);
				}
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00007358 File Offset: 0x00005558
		private void InitCatalog(HttpContext context)
		{
			Guid id;
			if (!string.IsNullOrEmpty(context.Request.QueryString["studentId"]) && Guid.TryParse(context.Request.QueryString["studentId"], out id))
			{
				this.model_student = this.bll_student.GetModel(id);
				if (this.model_student != null)
				{
					string text = "?studentId=" + this.model_student.ID;
					int num = 0;
					string parentId = "0";
					List<object> list = new List<object>();
					DA_Tree da_Tree = new DA_Tree();
					this.InitTreeData(da_Tree, num.ToString(), parentId, this.model_student.StudentName + "的成长记录目录", true, "student", this.model_student.ID.ToString());
					num++;
					DA_Tree da_Tree2 = new DA_Tree();
					this.InitTreeData(da_Tree2, num.ToString(), parentId, "封面", false, "url", "/xsda/view/xsda_titlePage.aspx" + text);
					num++;
					DA_Tree da_Tree3 = new DA_Tree();
					this.InitTreeData(da_Tree3, num.ToString(), parentId, "校长寄语", false, "url", "/xsda/view/xsda_master_comment.aspx" + text);
					num++;
					DA_Tree da_Tree4 = new DA_Tree();
					this.InitTreeData(da_Tree4, num.ToString(), parentId, "个人资料", false, "url", "/xsda/view/xsda_personal_info.aspx" + text);
					num++;
					DA_Tree da_Tree5 = new DA_Tree();
					this.InitTreeData(da_Tree5, num.ToString(), parentId, "个人基本信息", false, "url", "/xsda/view/xsda_basic_infos.aspx" + text);
					num++;
					list.Add(da_Tree);
					list.Add(da_Tree2);
					list.Add(da_Tree3);
					list.Add(da_Tree4);
					list.Add(da_Tree5);
					XSDA.BLL.DA_Config_Module da_Config_Module = new XSDA.BLL.DA_Config_Module();
					DataSet list2 = da_Config_Module.GetList("SchoolColumnId=" + this.model_student.ColumnId.ToString());
					DataSet list3 = this.bll_catalog.GetList(0, "StudentId='" + this.model_student.ID + "'", "StudentId,GradeCode,TermType");
					if (list3 != null && list3.Tables.Count > 0 && list3.Tables[0].Rows.Count > 0)
					{
						foreach (object obj in list3.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							string str = text + "&termId=" + dataRow["TermId"].ToString();
							DA_Tree da_Tree6 = new DA_Tree();
							this.InitTreeData(da_Tree6, num.ToString(), parentId, dataRow["Name"].ToString(), true, "term", (dataRow["TermId"] == null) ? "" : dataRow["TermId"].ToString());
							list.Add(da_Tree6);
							num++;
							foreach (object obj2 in list2.Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								DA_Tree da_Tree7 = new DA_Tree();
								string text2 = this.GetModulerUrl(dataRow2["ItemValue"].ToString().Trim()) + str;
								this.InitTreeData(da_Tree7, num.ToString(), da_Tree6.id.ToString(), dataRow2["ItemText"].ToString(), false, "url", text2);
								list.Add(da_Tree7);
								num++;
								if (dataRow2["ItemValue"].ToString().Trim() == "6" && dataRow["TermId"] != null && dataRow["TermId"].ToString() != "")
								{
									DataSet list4 = this.bll_xs_edurecord.GetList(string.Concat(new object[]
									{
										"TermId='",
										dataRow["TermId"].ToString(),
										"'and GradeId='",
										dataRow["GradeId"],
										"'"
									}));
									if (list4 != null && list4.Tables.Count > 0 && list4.Tables[0].Rows.Count > 0)
									{
										da_Tree7.isParent = true;
										da_Tree7.curType = "";
										da_Tree7.extraAttributes = "";
										foreach (object obj3 in list4.Tables[0].Rows)
										{
											DataRow dataRow3 = (DataRow)obj3;
											string extraAttribute = text2 + "&eduRecordId=" + dataRow3["Id"].ToString();
											DA_Tree da_Tree8 = new DA_Tree();
											this.InitTreeData(da_Tree8, num.ToString(), da_Tree7.id.ToString(), "第" + dataRow3["WeekNum"].ToString() + "周养成教育记录", false, "url", extraAttribute);
											list.Add(da_Tree8);
											num++;
										}
									}
								}
							}
						}
					}
					context.Response.Write(JsonConvert.SerializeObject(list));
				}
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00007980 File Offset: 0x00005B80
		private void InitTreeData(DA_Tree tree, string id, string parentId, string name, bool isParent, string curType, string extraAttribute = "")
		{
			tree.id = id;
			tree.pId = parentId;
			tree.name = name;
			tree.isParent = isParent;
			tree.curType = curType;
			tree.extraAttributes = extraAttribute;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00007CAC File Offset: 0x00005EAC
		public List<object> GetTreeList(DataTable table, string colId, string colName, string parentId, string childType, string curType, bool hasAreaCode = false)
		{
			List<object> result;
			try
			{
				int num = 0;
				List<object> list = new List<object>();
				string empty = string.Empty;
				foreach (object obj in table.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					bool isParent = false;
					var item = new
					{
						id = dataRow[colId],
						pId = parentId,
						name = dataRow[colName],
						isParent = isParent,
						childType = childType,
						curType = curType,
						areaCode = (hasAreaCode ? dataRow["AreaCode"].ToString() : "")
					};
					list.Add(item);
					num++;
				}
				result = list;
			}
			catch (Exception)
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00007D78 File Offset: 0x00005F78
		public string GetModulerUrl(string moduleId)
		{
			string result = "/xsda/todo.aspx";
			CommonEnum.CatalogModule catalogModule;
			if (Enum.TryParse<CommonEnum.CatalogModule>(moduleId, out catalogModule))
			{
				switch (catalogModule)
				{
				case CommonEnum.CatalogModule.xueqi_comment:
					result = "/xsda/view/xsda_termMsg_view.aspx";
					break;
				case CommonEnum.CatalogModule.qimo_coment:
					result = "/xsda/view/xsda_finalComment_show.aspx";
					break;
				case CommonEnum.CatalogModule.featured_activities:
					result = "/xsda/view/xsda_activities.aspx";
					break;
				case CommonEnum.CatalogModule.grow_records:
					result = "/xsda/view/xsda_studentWorks.aspx";
					break;
				case CommonEnum.CatalogModule.student_honor:
					result = "/xsda/view/xsda_studentWorks.aspx";
					break;
				case CommonEnum.CatalogModule.edu_records:
					result = "/xsda/view/xsda_eduRecord_show.aspx";
					break;
				case CommonEnum.CatalogModule.student_eval:
					result = "/xsda/view/xsda_student_eval.aspx";
					break;
				}
			}
			return result;
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00007DF4 File Offset: 0x00005FF4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000067 RID: 103
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000068 RID: 104
		private YunEdu.Model.JC_StudentInfos model_student = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000069 RID: 105
		private YunEdu.BLL.JC_GradeInfos bll_grade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x0400006A RID: 106
		private YunEdu.Model.JC_GradeInfos model_grade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x0400006B RID: 107
		private YunEdu.BLL.JC_ClassInfos bll_class = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400006C RID: 108
		private YunEdu.Model.JC_ClassInfos model_class = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x0400006D RID: 109
		private YunEdu.BLL.Site_Dictionary bll_dict = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400006E RID: 110
		private XSDA.BLL.DA_Catalog bll_catalog = new XSDA.BLL.DA_Catalog();

		// Token: 0x0400006F RID: 111
		private XSDA.BLL.DA_XS_EduRecord bll_xs_edurecord = new XSDA.BLL.DA_XS_EduRecord();
	}
}
