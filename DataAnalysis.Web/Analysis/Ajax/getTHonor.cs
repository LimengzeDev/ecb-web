using System;
using System.Data;
using System.Text;
using System.Web;
using DataAnalysis.BLL;
using YunEdu.Authority;
using YunEdu.DBUtility;

namespace DataAnalysis.Web.Analysis.Ajax
{
	// Token: 0x02000002 RID: 2
	public class getTHonor : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "getdic":
					this.getdic(context);
					break;
				case "getHonor":
					this.getHonor(context);
					break;
				case "gethonorRk":
					this.gethonorRk(context);
					break;
				case "getguide":
					this.getguide(context);
					break;
				case "getusecount":
					this.getusecount(context);
					break;
				case "getDegree":
					this.getDegree(context);
					break;
				case "getstuHonor":
					this.getstuHonor(context);
					break;
				case "getschoolHonor":
					this.getschoolHonor(context);
					break;
				case "GetSHonorCount":
					this.GetSHonorCount(context);
					break;
				case "getSchoolusecount":
					this.getSchoolusecount(context);
					break;
				}
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000021C8 File Offset: 0x000003C8
		private void getSchoolusecount(HttpContext context)
		{
			string text = this._ac.modelAreaUser.ColumnPath.ToString();
			string where = string.Concat(new string[]
			{
				"(a.ColumnPath like '%",
				text,
				"|%' or a.ColumnPath ='",
				text,
				"') "
			});
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<div style='padding-top:10px; white-space: nowrap; overflow: hidden;text-overflow: clip;width: 100%;'><span class='test'>\u3000</span><span class='text'>最喜欢本系统的学校</span><span class='more'> </span><span style='clear:both;'></span></div>");
			stringBuilder.Append("<ul class='ul_class'>");
			DataSet schoolUseCount = this.bll_tHonor.GetSchoolUseCount(where);
			for (int i = 0; i < schoolUseCount.Tables[0].Rows.Count; i++)
			{
				if (Convert.ToInt32(schoolUseCount.Tables[0].Rows[i]["_count"].ToString()) > 10000)
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<li class='li_class",
						i + 1,
						"'><span tilte='",
						schoolUseCount.Tables[0].Rows[i]["AreaName"].ToString(),
						"' class='span_class",
						i + 1,
						"'>",
						schoolUseCount.Tables[0].Rows[i]["AreaName"].ToString(),
						"</span><span class='count' >",
						Math.Round(Convert.ToDouble(schoolUseCount.Tables[0].Rows[i]["_count"].ToString()) / 10000.0, 1),
						"万次</span><span style='clear:both;'></span></li>"
					}));
				}
				else
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<li class='li_class",
						i + 1,
						"'><span tilte='",
						schoolUseCount.Tables[0].Rows[i]["AreaName"].ToString(),
						"' class='span_class",
						i + 1,
						"'>",
						schoolUseCount.Tables[0].Rows[i]["AreaName"].ToString(),
						"</span><span class='count'>",
						schoolUseCount.Tables[0].Rows[i]["_count"].ToString(),
						"次</span><span style='clear:both;'></span></li>"
					}));
				}
			}
			stringBuilder.Append("</ul>");
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000024D4 File Offset: 0x000006D4
		private void GetSHonorCount(HttpContext context)
		{
			string text = this._ac.modelAreaUser.ColumnPath.ToString();
			string where = string.Concat(new string[]
			{
				"(a.ColumnPath like '%",
				text,
				"|%' or a.ColumnPath ='",
				text,
				"') "
			});
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\"xdata\":[");
			DataSet dataSet = this.bll_tHonor.GetstudentHonorbydic(where);
			foreach (object obj in dataSet.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("\"" + dataRow["DictText"] + "\",");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.Append("],\"ydata\":[");
			foreach (object obj2 in dataSet.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj2;
				stringBuilder.Append(dataRow["_count"] + ",");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.Append("]}");
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000026A4 File Offset: 0x000008A4
		private void getstuHonor(HttpContext context)
		{
			string text = this._ac.modelAreaUser.ColumnPath.ToString();
			string where = string.Concat(new string[]
			{
				"(a.ColumnPath like '%",
				text,
				"|%' or a.ColumnPath ='",
				text,
				"') "
			});
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<div style='padding-top:10px; white-space: nowrap; overflow: hidden;text-overflow: clip;width: 100%;'><span class='test'>\u3000</span><span class='text'>学生荣誉排行</span><span class='more'> </span><span style='clear:both;'></span></div>");
			stringBuilder.Append("<ul class='ul_class'>");
			DataSet dataSet = this.bll_tHonor.GetstudentHonor(where);
			for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
			{
				if (Convert.ToInt32(dataSet.Tables[0].Rows[i]["_count"].ToString()) > 10000)
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<li class='li_class",
						i + 1,
						"'><span tilte='",
						dataSet.Tables[0].Rows[i]["StudentName"].ToString(),
						"' class='span_class",
						i + 1,
						"'>",
						dataSet.Tables[0].Rows[i]["StudentName"].ToString(),
						"</span><span class='count'>",
						Math.Round(Convert.ToDouble(dataSet.Tables[0].Rows[i]["_count"].ToString()) / 10000.0, 1),
						"万次</span><span style='clear:both;'></span></li>"
					}));
				}
				else
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<li class='li_class",
						i + 1,
						"'><span tilte='",
						dataSet.Tables[0].Rows[i]["StudentName"].ToString(),
						"' class='span_class",
						i + 1,
						"'>",
						dataSet.Tables[0].Rows[i]["StudentName"].ToString(),
						"</span><span class='count'>",
						dataSet.Tables[0].Rows[i]["_count"].ToString(),
						"次</span><span style='clear:both;'></span></li>"
					}));
				}
			}
			stringBuilder.Append("<li style='clear:both;'></li></ul>");
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000029B0 File Offset: 0x00000BB0
		private void getschoolHonor(HttpContext context)
		{
			string text = this._ac.modelAreaUser.ColumnPath.ToString();
			string where = string.Concat(new string[]
			{
				"(a.ColumnPath like '%",
				text,
				"|%' or a.ColumnPath ='",
				text,
				"') "
			});
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<div style='padding-top:10px; white-space: nowrap; overflow: hidden;text-overflow: clip;width: 100%;'><span class='test'>\u3000</span><span class='text'>学校荣誉排行</span><span class='more'> </span><span style='clear:both;'></span></div>");
			stringBuilder.Append("<ul class='ul_class'>");
			DataSet dataSet = this.bll_tHonor.getschoolHonor(where);
			for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
			{
				if (Convert.ToInt32(dataSet.Tables[0].Rows[i]["_count"].ToString()) > 10000)
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<li class='li_class",
						i + 1,
						"'><span tilte='",
						dataSet.Tables[0].Rows[i]["AreaName"].ToString(),
						"' class='span_class",
						i + 1,
						"'>",
						dataSet.Tables[0].Rows[i]["AreaName"].ToString(),
						"</span><span class='count'>",
						Math.Round(Convert.ToDouble(dataSet.Tables[0].Rows[i]["_count"].ToString()) / 10000.0, 1),
						"万次</span><span style='clear:both;'></span></li>"
					}));
				}
				else
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<li class='li_class",
						i + 1,
						"'><span tilte='",
						dataSet.Tables[0].Rows[i]["AreaName"].ToString(),
						"' class='span_class",
						i + 1,
						"'>",
						dataSet.Tables[0].Rows[i]["AreaName"].ToString(),
						"</span><span class='count'>",
						dataSet.Tables[0].Rows[i]["_count"].ToString(),
						"次</span><span style='clear:both;'></span></li>"
					}));
				}
			}
			stringBuilder.Append("</ul>");
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002CBC File Offset: 0x00000EBC
		private void getDegree(HttpContext context)
		{
			string text = this._ac.modelAreaUser.ColumnPath.ToString();
			string text2 = context.Request.QueryString["level"];
			string where = string.Concat(new string[]
			{
				"(a.ColumnPath like '%",
				text,
				"|%' or a.ColumnPath ='",
				text,
				"') and CHARINDEX(RoleLevel,",
				text2,
				")>0 "
			});
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<div style='padding-top:10px; white-space: nowrap; overflow: hidden;text-overflow: clip;width: 100%;'><span class='test'>\u3000</span><span class='text'>常用应用排行</span><span class='more'> </span><span style='clear:both;'></span></div>");
			stringBuilder.Append("<ul class='ul_class'>");
			DataSet degree = this.bll_tHonor.GetDegree(where);
			for (int i = 0; i < degree.Tables[0].Rows.Count; i++)
			{
				if (Convert.ToInt32(degree.Tables[0].Rows[i]["_count"].ToString()) > 10000)
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<li class='li_class",
						i + 1,
						"'><span tilte='",
						degree.Tables[0].Rows[i]["ModuleName"].ToString(),
						"' class='span_class",
						i + 1,
						"'>",
						degree.Tables[0].Rows[i]["ModuleName"].ToString(),
						"</span><span class='count'>",
						Math.Round(Convert.ToDouble(degree.Tables[0].Rows[i]["_count"].ToString()) / 10000.0, 1),
						"万次</span><span style='clear:both;'></span></li>"
					}));
				}
				else
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<li class='li_class",
						i + 1,
						"'><span tilte='",
						degree.Tables[0].Rows[i]["ModuleName"].ToString(),
						"' class='span_class",
						i + 1,
						"'>",
						degree.Tables[0].Rows[i]["ModuleName"].ToString(),
						"</span><span class='count'>",
						degree.Tables[0].Rows[i]["_count"].ToString(),
						"次</span><span style='clear:both;'></span></li>"
					}));
				}
			}
			stringBuilder.Append("</ul>");
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002FF4 File Offset: 0x000011F4
		private void getusecount(HttpContext context)
		{
			string text = this._ac.modelAreaUser.ColumnPath.ToString();
			string where = string.Concat(new string[]
			{
				"(a.ColumnPath like '%",
				text,
				"|%' or a.ColumnPath ='",
				text,
				"') "
			});
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<div style='padding-top:10px; white-space: nowrap; overflow: hidden;text-overflow: clip;width: 100%;'><span class='test'>\u3000</span><span class='text'>教师使用次数排行</span><span class='more'> </span><span style='clear:both;'></span></div>");
			stringBuilder.Append("<ul class='ul_class'>");
			DataSet teacheruseCount = this.bll_tHonor.GetTeacheruseCount(where);
			for (int i = 0; i < teacheruseCount.Tables[0].Rows.Count; i++)
			{
				if (Convert.ToInt32(teacheruseCount.Tables[0].Rows[i]["_count"].ToString()) > 10000)
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<li class='li_class",
						i + 1,
						"'><span tilte='",
						teacheruseCount.Tables[0].Rows[i]["TName"].ToString(),
						"' class='span_class",
						i + 1,
						"'>",
						teacheruseCount.Tables[0].Rows[i]["TName"].ToString(),
						"</span><span class='count'>",
						Math.Round(Convert.ToDouble(teacheruseCount.Tables[0].Rows[i]["_count"].ToString()) / 10000.0, 1),
						"万次</span><span style='clear:both;'></span></li>"
					}));
				}
				else
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<li class='li_class",
						i + 1,
						"'><span tilte='",
						teacheruseCount.Tables[0].Rows[i]["TName"].ToString(),
						"' class='span_class",
						i + 1,
						"'>",
						teacheruseCount.Tables[0].Rows[i]["TName"].ToString(),
						"</span><span class='count'>",
						teacheruseCount.Tables[0].Rows[i]["_count"].ToString(),
						"次</span><span style='clear:both;'></span></li>"
					}));
				}
			}
			stringBuilder.Append("</ul>");
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00003300 File Offset: 0x00001500
		private void getguide(HttpContext context)
		{
			string text = this._ac.modelAreaUser.ColumnPath.ToString();
			string where = string.Concat(new string[]
			{
				"(a.ColumnPath like '%",
				text,
				"|%' or a.ColumnPath ='",
				text,
				"') "
			});
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<div style='padding-top:10px; white-space: nowrap; overflow: hidden;text-overflow: clip;width: 100%;'><span class='test'>\u3000</span><span class='text'>教师带学生获奖数排行</span><span class='more'> </span><span style='clear:both;'></span></div>");
			stringBuilder.Append("<ul class='ul_class'>");
			DataSet teacherHonorGuide = this.bll_tHonor.GetTeacherHonorGuide(where);
			for (int i = 0; i < teacherHonorGuide.Tables[0].Rows.Count; i++)
			{
				if (Convert.ToInt32(teacherHonorGuide.Tables[0].Rows[i]["_count"].ToString()) > 10000)
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<li class='li_class",
						i + 1,
						"'><span tilte='",
						teacherHonorGuide.Tables[0].Rows[i]["TName"].ToString(),
						"' class='span_class",
						i + 1,
						"'>",
						teacherHonorGuide.Tables[0].Rows[i]["TName"].ToString(),
						"</span><span class='count'>",
						Math.Round(Convert.ToDouble(teacherHonorGuide.Tables[0].Rows[i]["_count"].ToString()) / 10000.0, 1),
						"万次</span><span style='clear:both;'></span></li>"
					}));
				}
				else
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<li class='li_class",
						i + 1,
						"'><span tilte='",
						teacherHonorGuide.Tables[0].Rows[i]["TName"].ToString(),
						"' class='span_class",
						i + 1,
						"'>",
						teacherHonorGuide.Tables[0].Rows[i]["TName"].ToString(),
						"</span><span class='count'>",
						teacherHonorGuide.Tables[0].Rows[i]["_count"].ToString(),
						"次</span><span style='clear:both;'></span></li>"
					}));
				}
			}
			stringBuilder.Append("</ul>");
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000360C File Offset: 0x0000180C
		private void gethonorRk(HttpContext context)
		{
			string text = this._ac.modelAreaUser.ColumnPath.ToString();
			string where = string.Concat(new string[]
			{
				"(a.ColumnPath like '%",
				text,
				"|%' or a.ColumnPath ='",
				text,
				"') "
			});
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<div style='padding-top:10px; white-space: nowrap; overflow: hidden;text-overflow: clip;width: 100%;'><span class='test'>\u3000</span><span class='text'>教师荣誉排行</span><span class='more'> </span><span style='clear:both;'></span></div>");
			stringBuilder.Append("<ul class='ul_class'>");
			DataSet teacherHonorRK = this.bll_tHonor.GetTeacherHonorRK(where);
			for (int i = 0; i < teacherHonorRK.Tables[0].Rows.Count; i++)
			{
				if (Convert.ToInt32(teacherHonorRK.Tables[0].Rows[i]["_count"].ToString()) > 10000)
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<li class='li_class",
						i + 1,
						"'><span tilte='",
						teacherHonorRK.Tables[0].Rows[i]["TName"].ToString(),
						"' class='span_class",
						i + 1,
						"'>",
						teacherHonorRK.Tables[0].Rows[i]["TName"].ToString(),
						"</span><span class='count'>",
						Math.Round(Convert.ToDouble(teacherHonorRK.Tables[0].Rows[i]["_count"].ToString()) / 10000.0, 1),
						"万次</span><span style='clear:both;'></span></li>"
					}));
				}
				else
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<li class='li_class",
						i + 1,
						"'><span tilte='",
						teacherHonorRK.Tables[0].Rows[i]["TName"].ToString(),
						"' class='span_class",
						i + 1,
						"'>",
						teacherHonorRK.Tables[0].Rows[i]["TName"].ToString(),
						"</span><span class='count'>",
						teacherHonorRK.Tables[0].Rows[i]["_count"].ToString(),
						"次</span><span style='clear:both;'></span></li>"
					}));
				}
			}
			stringBuilder.Append("</ul>");
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00003918 File Offset: 0x00001B18
		private void getHonor(HttpContext context)
		{
			string text = this._ac.modelAreaUser.ColumnPath.ToString();
			string text2 = string.Concat(new string[]
			{
				"(a.ColumnPath like '%",
				text,
				"|%' or a.ColumnPath ='",
				text,
				"') "
			});
			string where = string.Concat(new string[]
			{
				"(ColumnPath like '%",
				text,
				"|%' or ColumnPath ='",
				text,
				"') "
			});
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select COUNT(DictText) as _count ");
			stringBuilder.Append(" from JC_TeacherHonors a left join UserInfos b on a.TeacherNo = b.UserNo left join Site_Dictionary c on a.LeveCode = c.DictValue ");
			stringBuilder.Append(" where " + text2 + " and DictTypeId=22  ");
			stringBuilder.Append(" group by DictText,DictValue order by DictValue desc ");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			string[] array = new string[dataSet.Tables[0].Rows.Count];
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("[");
			stringBuilder2.Append("{\"name\":\"30岁以下\",\"type\":\"column\",");
			stringBuilder2.Append("\"data\":\"[");
			DataSet teacherHonorDic = this.bll_tHonor.GetTeacherHonorDic(where);
			foreach (object obj in teacherHonorDic.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				int teacherCountByAgesWidthLeve = this.bll_tHonor.GetTeacherCountByAgesWidthLeve(text2, "year(getdate())-year(birthday) < 30 and LeveCode = " + dataRow["DictValue"]);
				stringBuilder2.Append(teacherCountByAgesWidthLeve + ",");
			}
			stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
			stringBuilder2.Append("]\"},");
			stringBuilder2.Append("{\"name\":\"30-45\",\"type\":\"column\",");
			stringBuilder2.Append("\"data\":\"[");
			foreach (object obj2 in teacherHonorDic.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj2;
				int teacherCountByAgesWidthLeve = this.bll_tHonor.GetTeacherCountByAgesWidthLeve(text2, "year(getdate())-year(birthday) > 30 and year(getdate())-year(birthday) < 45  and LeveCode = " + dataRow["DictValue"]);
				stringBuilder2.Append(teacherCountByAgesWidthLeve + ",");
			}
			stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
			stringBuilder2.Append("]\"},");
			stringBuilder2.Append("{\"name\":\"45以上\",\"type\":\"column\",");
			stringBuilder2.Append("\"data\":\"[");
			foreach (object obj3 in teacherHonorDic.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj3;
				int teacherCountByAgesWidthLeve = this.bll_tHonor.GetTeacherCountByAgesWidthLeve(text2, " year(getdate())-year(birthday) > 45  and LeveCode = " + dataRow["DictValue"]);
				stringBuilder2.Append(teacherCountByAgesWidthLeve + ",");
			}
			stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
			stringBuilder2.Append("]\"},");
			stringBuilder2.Append("{\"name\":\"总数\",\"type\":\"line\",\"yAxis\":\"1\",");
			stringBuilder2.Append("\"data\":\"[");
			for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
			{
				array[i] = dataSet.Tables[0].Rows[i]["_count"].ToString();
				stringBuilder2.Append(array[i] + ",");
			}
			stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
			stringBuilder2.Append("]\"}]");
			context.Response.Write(stringBuilder2.ToString());
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00003D88 File Offset: 0x00001F88
		private void getdic(HttpContext context)
		{
			string text = this._ac.modelAreaUser.ColumnPath.ToString();
			string str = string.Concat(new string[]
			{
				"(ColumnPath like '%",
				text,
				"|%' or ColumnPath ='",
				text,
				"') "
			});
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DictText ");
			stringBuilder.Append(" FROM Site_Dictionary ");
			stringBuilder.Append(" where  DictTypeId=22 and DictValue in(select leveCode from JC_TeacherHonors where " + str + "  ) order by  DictValue  desc");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("{\"data\":[");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			string[] array = new string[dataSet.Tables[0].Rows.Count];
			for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
			{
				array[i] = dataSet.Tables[0].Rows[i]["DictText"].ToString();
				string text2 = array[i] ?? "";
				stringBuilder2.Append("\"" + array[i] + "\",");
			}
			stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
			stringBuilder2.Append("]}");
			context.Response.Write(stringBuilder2.ToString());
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00003F0C File Offset: 0x0000210C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private TeacherHonor bll_tHonor = new TeacherHonor();

		// Token: 0x04000002 RID: 2
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
