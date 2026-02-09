using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.zb.ajax
{
	// Token: 0x02000056 RID: 86
	public class GetZBStat : IHttpHandler
	{
		// Token: 0x060001FF RID: 511 RVA: 0x00025148 File Offset: 0x00023348
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = "";
			if (context.Request.QueryString["type"] != null)
			{
				text = context.Request.QueryString["type"];
			}
			string text2 = text;
			switch (text2)
			{
			case "type1":
				context.Response.Write(this.select1(context));
				break;
			case "GetTypeByConfig":
				context.Response.Write(this.GetTypeByConfig(context));
				break;
			case "rule":
				this.GetRule(context);
				break;
			case "Stat":
				this.GetSchoolStat(context);
				break;
			case "GetAmountStat":
				this.GetAmountStat(context);
				break;
			case "GetReportCustom":
				this.GetReportCustom(context);
				break;
			}
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0002528C File Offset: 0x0002348C
		private void GetReportCustom(HttpContext context)
		{
			string text = context.Request.QueryString["columnIds"];
			string text2 = context.Request.QueryString["secondTypes"];
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			foreach (string text3 in text.Split(new char[]
			{
				','
			}))
			{
				if (!string.IsNullOrEmpty(text3))
				{
					list.Add(int.Parse(text3));
				}
			}
			foreach (string text3 in text2.Split(new char[]
			{
				','
			}))
			{
				if (!string.IsNullOrEmpty(text3))
				{
					list2.Add(int.Parse(text3));
				}
			}
			DataSet reportCustom = this.bll_devices.GetReportCustom(list, list2);
			StringBuilder stringBuilder = new StringBuilder();
			if (reportCustom != null && reportCustom.Tables.Count > 0 && reportCustom.Tables[0].Rows.Count > 0)
			{
				int num = 0;
				foreach (object obj in reportCustom.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("<tr>");
					foreach (object obj2 in reportCustom.Tables[0].Columns)
					{
						DataColumn dataColumn = (DataColumn)obj2;
						if (dataColumn.ColumnName == "AreaName")
						{
							stringBuilder.Append("<td class=\"school_name\"><span>" + dataRow[dataColumn.ColumnName] + "</span></td>");
							num++;
						}
						else if (num < 2 || num == list.Count + 2)
						{
							stringBuilder.Append("<td>" + dataRow[dataColumn.ColumnName] + "</td>");
						}
						else if (dataRow[dataColumn.ColumnName].ToString() == "0")
						{
							stringBuilder.Append("<td>" + dataRow[dataColumn.ColumnName] + "</td>");
						}
						else
						{
							string text4 = list[num - 2].ToString();
							stringBuilder.Append(string.Concat(new object[]
							{
								"<td><a class='aType' href='javascript:OpenWindow(",
								dataColumn.ColumnName,
								",",
								text4,
								");'>",
								dataRow[dataColumn.ColumnName],
								"</a></td>"
							}));
						}
					}
					stringBuilder.Append("</tr>");
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00025658 File Offset: 0x00023858
		private void GetAmountStat(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int columnID;
			int.TryParse(context.Request.QueryString["columnId"], out columnID);
			string propeCode = context.Request.QueryString["propCode"];
			if (columnID == 0)
			{
				columnID = this.ac.modelAreaUser.ColumnID;
			}
			YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
			DataTable dataTable = bm_Areas.GetList(" ColumnID like '" + columnID.ToString() + "%'").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				string parentId = string.Empty;
				if (int.Parse(dataTable.Rows[0]["ColumnDepth"].ToString()) <= 2)
				{
					parentId = "";
				}
				else
				{
					parentId = dataTable.Rows[0]["ParentID"].ToString();
				}
				DataSet amountStat = this.bll_devices.GetAmountStat(columnID, propeCode, parentId);
				if (amountStat != null && amountStat.Tables.Count > 0 && amountStat.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in amountStat.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<tr>");
						stringBuilder.Append("<td class=\"typename\"><span>" + dataRow["TypeName"].ToString() + "</span></td>");
						stringBuilder.Append("<td>" + dataRow["CurrentAmount"].ToString() + "</td>");
						stringBuilder.Append("<td class=\"money\"><span>" + dataRow["CurrentTotalMoney"].ToString() + "</span></td>");
						stringBuilder.Append("<td>" + dataRow["AddAmount"].ToString() + "</td>");
						stringBuilder.Append("<td class=\"money\"><span>" + dataRow["AddMoney"].ToString() + "</span></td>");
						stringBuilder.Append("<td>" + dataRow["BFAmount"].ToString() + "</td>");
						stringBuilder.Append("<td class=\"money\"><span>" + dataRow["BFMoney"].ToString() + "</span></td>");
						stringBuilder.Append("</tr>");
					}
				}
				else
				{
					stringBuilder.Append("<tr><td colspan=\"7\">未获取到相关信息！</td></tr>");
				}
				context.Response.Write(stringBuilder.ToString());
			}
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00025984 File Offset: 0x00023B84
		public string select1(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			string str;
			if (!string.IsNullOrEmpty(context.Request.QueryString["stage"]))
			{
				str = " and EduStageCode='" + DataSecurity.FilteSQLStrAll(context.Request.QueryString["stage"]) + "'";
			}
			else
			{
				str = "and 1=2 ";
			}
			foreach (object obj in GetRecordByPageOrder.GetListByVW("ZB_TypeInfo", 0, "Id,TypeName", "ParentID=0 and IsPublish=1 and (ColumnId in (select ColumnID from BM_Areas where CHARINDEX(ColumnPath,'" + this.ac.modelAreaUser.ColumnPath + "')>0 and ColumnDepth=3))" + str, "TypeOrder asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("{");
				stringBuilder.Append(string.Concat(new object[]
				{
					"\"DistrictID\":\"",
					dataRow[0],
					"\",\"DistrictName\":\"",
					dataRow[1],
					"\""
				}));
				stringBuilder.Append("},");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00025B24 File Offset: 0x00023D24
		public string GetTypeByConfig(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			string str = "and 1=2 ";
			if (!string.IsNullOrEmpty(context.Request.QueryString["columnId"]))
			{
				int columnId = 0;
				if (int.TryParse(context.Request.QueryString["columnId"], out columnId))
				{
					WXZB.BLL.ZB_rept_config zb_rept_config = new WXZB.BLL.ZB_rept_config();
					WXZB.Model.ZB_rept_config model = zb_rept_config.GetModel(columnId);
					if (model != null)
					{
						str = " and EduStageCode='" + model.EduStageCode + "'";
					}
				}
			}
			foreach (object obj in GetRecordByPageOrder.GetListByVW("ZB_TypeInfo", 0, "Id,TypeName", "ParentID=0 and IsPublish=1 and (ColumnId in (select ColumnID from BM_Areas where CHARINDEX(ColumnPath,'" + this.ac.modelAreaUser.ColumnPath + "')>0 and ColumnDepth=3))" + str, "TypeOrder asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("{");
				stringBuilder.Append(string.Concat(new object[]
				{
					"\"DistrictID\":\"",
					dataRow[0],
					"\",\"DistrictName\":\"",
					dataRow[1],
					"\""
				}));
				stringBuilder.Append("},");
			}
			if (stringBuilder.Length > 2)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00025D04 File Offset: 0x00023F04
		public void GetRule(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(context.Request.QueryString["typeId"]))
			{
				DataTable dataTable = this.bllRule.GetList(0, string.Format("ColumnId={0} and TypeId={1}", this.ac.modelAreaUser.ColumnPath.Split(new char[]
				{
					'|'
				}, StringSplitOptions.RemoveEmptyEntries)[2], context.Request.QueryString["typeId"]), "OrderId,CreateDate").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					stringBuilder.Append("<table class='ulRule'><tr>");
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append(string.Concat(new object[]
						{
							"<td id='",
							dataRow["id"],
							"'>",
							dataRow["RuleDesc"],
							"</td>"
						}));
					}
					stringBuilder.Append("</tr></table>");
				}
				else
				{
					stringBuilder.Append("<span class='msg'>该总类没有配置标配规则,请通知县管理员配置。</span>");
				}
			}
			else
			{
				stringBuilder.Append("<span class='msg'>参数错误,请选择总类型</span>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00025EAC File Offset: 0x000240AC
		private void GetSchoolStat(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			int num = 0;
			int columnID;
			int.TryParse(context.Request.QueryString["columnId"], out columnID);
			if (columnID == 0)
			{
				columnID = this.ac.modelAreaUser.ColumnID;
			}
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			if (int.TryParse(context.Request["ParentTypeId"], out num))
			{
				this.modelType = this.bllType.GetModel(num);
				string text = this.bllAreas.GetModel(columnID).ColumnPath.Split(new char[]
				{
					'|'
				}, StringSplitOptions.RemoveEmptyEntries)[2];
				dataTable = this.bllRule.GetRule(text, columnID.ToString(), this.modelType.EduStageCode, num.ToString());
				if (dataTable.Rows.Count == 0)
				{
					context.Response.Write("当前类型没有配置规则!");
					return;
				}
				Guid.TryParse(dataTable.Rows[0]["Id"].ToString(), out empty2);
				this.modelConfig = this.bllConfig.GetModel(empty2);
				dataTable2 = this.bllNum.GetList(string.Format("ConfigId in (select ID from ZB_ReportRule where ColumnId={0} and TypeId='{1}')", text, num)).Tables[0];
			}
			else
			{
				context.Response.Write("参数错误");
			}
			StringBuilder stringBuilder = new StringBuilder();
			int num2 = 0;
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				num2 = 1;
			}
			string text2 = "";
			if (this.modelType != null)
			{
				text2 = "总类:" + this.modelType.TypeName;
			}
			stringBuilder.Append(string.Concat(new object[]
			{
				"<table border='1' class='schools-stat'><tr><th colspan='",
				15 + num2,
				"' class='title'>教育技术装备情况统计表</th></tr>\r\n                <tr><th colspan='",
				15 + num2,
				"' class='typename'>",
				text2,
				"</th></tr>\r\n                    <tr><th rowspan='2'>编号</th>\r\n                        <th rowspan='2'>名称</th>\r\n                        <th rowspan='2'>规格型号</th>\r\n                        <th rowspan='2'>单位</th>\r\n                        <th rowspan='2'>单价<br/>（元）</th>\r\n                        <th colspan='2'>实存</th>"
			}));
			if (num2 > 0)
			{
				stringBuilder.Append("<th colspan='" + dataTable.Rows.Count + "'>标配</th>");
			}
			stringBuilder.Append("<th colspan='2'>差缺</th>\r\n                        <th colspan='2'>原有装备</th>\r\n                        <th colspan='2'>本年度新增</th>\r\n                        <th colspan='2'>本年度报损</th></tr>\r\n                    <tr><th>数量</th>\r\n                        <th>金额<br/>（元）</th>");
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				stringBuilder.Append("<th class='thRule'>" + dataTable.Rows[0]["RuleDesc"] + "</th>");
			}
			stringBuilder.Append("<th>数量</th>\r\n                        <th>金额<br/>（元）</th>\r\n                        <th>数量</th>\r\n                        <th>金额<br/>（元）</th>\r\n                        <th>数量</th>\r\n                        <th>金额<br/>（元）</th>\r\n                        <th>数量</th>\r\n                        <th>金额<br/>（元）</th></tr>");
			DataSet schoolsStat = this.bll_devices.GetSchoolsStat(columnID, num);
			if (schoolsStat != null && schoolsStat.Tables.Count > 0 && schoolsStat.Tables[0].Rows.Count > 0)
			{
				int num3 = 1;
				int num4 = 0;
				decimal num5 = 0m;
				int num6 = 0;
				decimal num7 = 0m;
				int num8 = 0;
				decimal num9 = 0m;
				int num10 = 0;
				decimal num11 = 0m;
				int num12 = 0;
				decimal num13 = 0m;
				foreach (object obj in schoolsStat.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("<tr>");
					stringBuilder.Append("<td>" + num3.ToString() + "</td>");
					stringBuilder.Append("<td class=\"typename\"><span>" + dataRow["TypeName"].ToString() + "</span></td>");
					stringBuilder.Append("<td style='white-space: normal;'>" + dataRow["XingHao"].ToString() + "</td>");
					stringBuilder.Append("<td>" + dataRow["Units"].ToString() + "</td>");
					stringBuilder.Append("<td class=\"money\"><span>" + dataRow["Price"].ToString() + "</span></td>");
					stringBuilder.Append("<td>" + dataRow["CurrentAmount"].ToString() + "</td>");
					stringBuilder.Append("<td class=\"money\"><span>" + dataRow["CurrentTotalMoney"].ToString() + "</span></td>");
					int num14 = 0;
					int num15 = 0;
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						Guid.TryParse(dataTable.Rows[0]["RuleId"].ToString(), out empty);
						int num16;
						int.TryParse(dataRow["Id"].ToString(), out num16);
						WXZB.Model.ZB_TypeInfo model = this.bllType.GetModel(num16);
						bool flag = false;
						string str = "";
						if (this.modelConfig != null)
						{
							if (model.EduStageCode == "1")
							{
								string text3 = this.modelType.TypeName + "|" + model.TypeName;
								switch (text3)
								{
								case "教育技术设备及软件|学生用计算机":
									num15 = Convert.ToInt32(Math.Ceiling(this.modelConfig.StudentAmount.Value / 30m));
									str = "学生数(" + this.modelConfig.StudentAmount.Value + ")/30";
									flag = true;
									break;
								case "教育技术设备及软件|机房教师用计算机(服务器)、交换机":
									num15 = this.modelConfig.NetworkFacility.Value;
									str = "与计算机网络教室配套(" + this.modelConfig.NetworkFacility.Value + ")";
									flag = true;
									break;
								case "教育技术设备及软件|专任教师用计算机":
									num15 = this.modelConfig.MajorTeacherAmount.Value;
									str = "专任教师数(" + this.modelConfig.MajorTeacherAmount.Value + ")";
									flag = true;
									break;
								case "教育技术设备及软件|多媒体教学设备":
									num15 = this.modelConfig.ClassroomAmount.Value;
									str = "专用教室数+普通教室数(" + this.modelConfig.ClassroomAmount.Value + ")";
									flag = true;
									break;
								case "教育技术设备及软件|复读机":
								case "教育技术设备及软件|学科类软件(录音带、CD)":
									num15 = this.modelConfig.CEMTeacherAmount.Value;
									str = "语文、英语、音乐学科教师数(" + this.modelConfig.CEMTeacherAmount.Value + ")";
									flag = true;
									break;
								case "教育技术设备及软件|学科类软件(VCD、DVD、录像带、CD-ROM、DVD-ROM)":
									num15 = Convert.ToInt32(Math.Ceiling(this.modelConfig.SubjectAmount.Value * this.modelConfig.GradeClassAmount.Value / 4m));
									str = string.Concat(new object[]
									{
										"学科数(",
										this.modelConfig.SubjectAmount.Value,
										")×年级班级数(",
										this.modelConfig.GradeClassAmount.Value,
										")/4"
									});
									flag = true;
									break;
								case "图书资料|藏书总量":
									if (dataTable.Rows[0]["RuleDesc"].ToString() == "1级")
									{
										num15 = this.modelConfig.StudentAmount.Value * 30;
										str = "学生数(" + this.modelConfig.StudentAmount.Value + ")×30";
										flag = true;
									}
									else if (dataTable.Rows[0]["RuleDesc"].ToString() == "2级")
									{
										num15 = this.modelConfig.StudentAmount.Value * 15;
										str = "学生数(" + this.modelConfig.StudentAmount.Value + ")×15";
										flag = true;
									}
									break;
								}
							}
							else if (model.EduStageCode == "2")
							{
								string text3 = this.modelType.TypeName + "|" + model.TypeName;
								switch (text3)
								{
								case "教育技术设备及软件|学生用计算机":
									num15 = Convert.ToInt32(Math.Ceiling(this.modelConfig.StudentAmount.Value / 15m));
									str = "学生数(" + this.modelConfig.StudentAmount.Value + ")/15";
									flag = true;
									break;
								case "教育技术设备及软件|机房教师用计算机(服务器)、交换机":
									num15 = this.modelConfig.NetworkFacility.Value;
									str = "与计算机网络教室配套(" + this.modelConfig.NetworkFacility.Value + ")";
									flag = true;
									break;
								case "教育技术设备及软件|专任教师用计算机":
									num15 = this.modelConfig.MajorTeacherAmount.Value;
									str = "专任教师数(" + this.modelConfig.MajorTeacherAmount.Value + ")";
									flag = true;
									break;
								case "教育技术设备及软件|多媒体教学设备":
									num15 = this.modelConfig.ClassroomAmount.Value;
									str = "专用教室数+普通教室数(" + this.modelConfig.ClassroomAmount.Value + ")";
									flag = true;
									break;
								case "教育技术设备及软件|电子白板":
									num15 = this.modelConfig.MultimediaFacility.Value / 2;
									str = "多媒体教学设备(" + this.modelConfig.MultimediaFacility.Value + ")/2";
									flag = true;
									break;
								case "教育技术设备及软件|复读机":
								case "教育技术设备及软件|学科类软件(录音带、CD)":
									num15 = this.modelConfig.CEMTeacherAmount.Value;
									str = "语文、英语、音乐学科教师数(" + this.modelConfig.CEMTeacherAmount.Value + ")";
									flag = true;
									break;
								case "教育技术设备及软件|学科类软件(VCD、DVD、录像带、CD-ROM、DVD-ROM)":
									num15 = Convert.ToInt32(Math.Ceiling(this.modelConfig.SubjectAmount.Value * this.modelConfig.GradeClassAmount.Value / 4m));
									str = string.Concat(new object[]
									{
										"学科数(",
										this.modelConfig.SubjectAmount.Value,
										")×年级班级数(",
										this.modelConfig.GradeClassAmount.Value,
										")/4"
									});
									flag = true;
									break;
								case "图书资料|藏书总量":
									if (dataTable.Rows[0]["RuleDesc"].ToString() == "1级")
									{
										num15 = this.modelConfig.StudentAmount.Value * 40;
										str = "学生数(" + this.modelConfig.StudentAmount.Value + ")×40";
										flag = true;
									}
									else if (dataTable.Rows[0]["RuleDesc"].ToString() == "2级")
									{
										num15 = this.modelConfig.StudentAmount.Value * 25;
										str = "学生数(" + this.modelConfig.StudentAmount.Value + ")×25";
										flag = true;
									}
									break;
								}
							}
							else if (model.EduStageCode == "3")
							{
								string text3 = this.modelType.TypeName + "|" + model.TypeName;
								switch (text3)
								{
								case "教育技术设备及软件|学生用计算机":
									num15 = Convert.ToInt32(Math.Ceiling(this.modelConfig.StudentAmount.Value / 4m));
									str = "学生数(" + this.modelConfig.StudentAmount.Value + ")/4";
									flag = true;
									break;
								case "教育技术设备及软件|机房教师用计算机(服务器)、交换机":
									num15 = this.modelConfig.NetworkFacility.Value;
									str = "与计算机网络教室配套(" + this.modelConfig.NetworkFacility.Value + ")";
									flag = true;
									break;
								case "教育技术设备及软件|专任教师用计算机":
									num15 = this.modelConfig.MajorTeacherAmount.Value;
									str = "专任教师数(" + this.modelConfig.MajorTeacherAmount.Value + ")";
									flag = true;
									break;
								case "教育技术设备及软件|多媒体教学设备":
									num15 = this.modelConfig.ClassroomAmount.Value;
									str = "专用教室数+普通教室数(" + this.modelConfig.ClassroomAmount.Value + ")";
									flag = true;
									break;
								case "教育技术设备及软件|电子白板":
									num15 = this.modelConfig.MultimediaFacility.Value;
									str = "多媒体教学设备(" + this.modelConfig.MultimediaFacility.Value + ")";
									flag = true;
									break;
								case "教育技术设备及软件|复读机":
								case "教育技术设备及软件|学科类软件(录音带、CD)":
									num15 = this.modelConfig.CEMTeacherAmount.Value;
									str = "语文、英语、音乐学科教师数(" + this.modelConfig.CEMTeacherAmount.Value + ")";
									flag = true;
									break;
								case "教育技术设备及软件|学科类软件(VCD、DVD、录像带、CD-ROM、DVD-ROM)":
									num15 = Convert.ToInt32(Math.Ceiling(this.modelConfig.SubjectAmount.Value * this.modelConfig.GradeClassAmount.Value / 4m));
									str = string.Concat(new object[]
									{
										"学科数(",
										this.modelConfig.SubjectAmount.Value,
										")×年级班级数(",
										this.modelConfig.GradeClassAmount.Value,
										")/4"
									});
									flag = true;
									break;
								case "卫生保健室、健康教育专用设备|眼保健操挂图":
									num15 = this.modelConfig.ClassAmount.Value;
									flag = true;
									break;
								case "图书资料|藏书总量":
									if (dataTable.Rows[0]["RuleDesc"].ToString() == "1级")
									{
										num15 = this.modelConfig.StudentAmount.Value * 50;
										str = "学生数(" + this.modelConfig.StudentAmount.Value + ")×50";
										flag = true;
									}
									else if (dataTable.Rows[0]["RuleDesc"].ToString() == "2级")
									{
										num15 = this.modelConfig.StudentAmount.Value * 35;
										str = "学生数(" + this.modelConfig.StudentAmount.Value + ")×35";
										flag = true;
									}
									break;
								}
							}
						}
						if (!flag)
						{
							DataRow[] array = dataTable2.Select(string.Format("ConfigId='{0}' and TypeId='{1}'", empty, num16));
							if (array.Length > 0)
							{
								int.TryParse(array[0]["Count"].ToString(), out num15);
								stringBuilder.Append("<td>" + num15 + "</td>");
							}
							else
							{
								stringBuilder.Append("<td></td>");
							}
						}
						else
						{
							stringBuilder.Append("<td>" + str + "</td>");
						}
					}
					int.TryParse(dataRow["CurrentAmount"].ToString(), out num14);
					int num18 = 0;
					if (num15 - num14 > 0)
					{
						num18 = num15 - num14;
					}
					stringBuilder.Append("<td>" + num18.ToString() + "</td>");
					decimal d = 0m;
					decimal.TryParse(dataRow["Price"].ToString(), out d);
					stringBuilder.Append("<td class='money'><span>" + num18 * d + "</span></td>");
					num8 += num18;
					num9 += num18 * d;
					stringBuilder.Append("<td>" + dataRow["AllAmount"].ToString() + "</td>");
					stringBuilder.Append("<td class=\"money\"><span>" + dataRow["AllTotalMoney"].ToString() + "</span></td>");
					stringBuilder.Append("<td>" + dataRow["AddAmount"].ToString() + "</td>");
					stringBuilder.Append("<td class=\"money\"><span>" + dataRow["AddMoney"].ToString() + "</span></td>");
					stringBuilder.Append("<td>" + dataRow["BFAmount"].ToString() + "</td>");
					stringBuilder.Append("<td class=\"money\"><span>" + dataRow["BFMoney"].ToString() + "</span></td>");
					stringBuilder.Append("</tr>");
					int num19 = 0;
					decimal d2 = 0m;
					if (int.TryParse(dataRow["CurrentAmount"].ToString(), out num19))
					{
						num4 += num19;
					}
					if (decimal.TryParse(dataRow["CurrentTotalMoney"].ToString(), out d2))
					{
						num5 += d2;
					}
					if (int.TryParse(dataRow["AddAmount"].ToString(), out num19))
					{
						num10 += num19;
					}
					if (decimal.TryParse(dataRow["AddMoney"].ToString(), out d2))
					{
						num11 += d2;
					}
					if (int.TryParse(dataRow["AllAmount"].ToString(), out num19))
					{
						num6 += num19;
					}
					if (decimal.TryParse(dataRow["AllTotalMoney"].ToString(), out d2))
					{
						num7 += d2;
					}
					if (int.TryParse(dataRow["BFAmount"].ToString(), out num19))
					{
						num12 += num19;
					}
					if (decimal.TryParse(dataRow["BFMoney"].ToString(), out d2))
					{
						num13 += d2;
					}
					num3++;
				}
				stringBuilder.Append(string.Concat(new object[]
				{
					"<tr><td>合计</td><td></td><td></td><td></td><td></td>\r\n                                    <td>",
					num4,
					"</td><td class=\"money\"><span>",
					num5,
					"</span></td>"
				}));
				for (int i = 0; i < num2; i++)
				{
					stringBuilder.Append("<td></td>");
				}
				stringBuilder.Append(string.Concat(new object[]
				{
					"<td>",
					num8,
					"</td><td class=\"money\"><span>",
					num9,
					"</span></td><td>",
					num6,
					"</td><td class=\"money\"><span>",
					num7,
					"</span></td><td>",
					num10,
					"</td><td class=\"money\"><span>",
					num11,
					"</span></td><td>",
					num12,
					"</td><td class=\"money\"><span>",
					num13,
					"</span></td></tr>"
				}));
			}
			else
			{
				stringBuilder.Append("<tr><td colspan='" + (15 + num2) + "'\">未获取到相关信息！</td></tr>");
			}
			stringBuilder.Append("</table>");
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000206 RID: 518 RVA: 0x00027714 File Offset: 0x00025914
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040004A4 RID: 1188
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x040004A5 RID: 1189
		private WXZB.BLL.ZB_DeviceInfo bll_devices = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040004A6 RID: 1190
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x040004A7 RID: 1191
		private YunEdu.Model.BM_Areas modelAreas = new YunEdu.Model.BM_Areas();

		// Token: 0x040004A8 RID: 1192
		private WXZB.Model.ZB_TypeInfo modelType = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x040004A9 RID: 1193
		private WXZB.BLL.ZB_TypeInfo bllType = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x040004AA RID: 1194
		private WXZB.BLL.ZB_BaseNum bllNum = new WXZB.BLL.ZB_BaseNum();

		// Token: 0x040004AB RID: 1195
		private WXZB.BLL.ZB_ReportRule bllRule = new WXZB.BLL.ZB_ReportRule();

		// Token: 0x040004AC RID: 1196
		private WXZB.BLL.ZB_rept_config bllConfig = new WXZB.BLL.ZB_rept_config();

		// Token: 0x040004AD RID: 1197
		private WXZB.Model.ZB_rept_config modelConfig = new WXZB.Model.ZB_rept_config();
	}
}
