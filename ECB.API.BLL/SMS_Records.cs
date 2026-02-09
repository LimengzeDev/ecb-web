using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000074 RID: 116
	public class SMS_Records
	{
		// Token: 0x060007A9 RID: 1961 RVA: 0x000767C8 File Offset: 0x000749C8
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_SMS_Records_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0007682C File Offset: 0x00074A2C
		public bool Add(SMS_Records model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SendTime", SqlDbType.DateTime),
				new SqlParameter("@SendUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SendUserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@SendStatus", SqlDbType.Int, 4),
				new SqlParameter("@IsGroupSend", SqlDbType.Bit, 1),
				new SqlParameter("@SuccessCount", SqlDbType.Int, 4),
				new SqlParameter("@FailCount", SqlDbType.Int, 4),
				new SqlParameter("@Description", SqlDbType.NVarChar, 100),
				new SqlParameter("@Module", SqlDbType.NVarChar, 4)
			};
			if (model.Id == Guid.Empty)
			{
				array[0].Value = Guid.NewGuid();
			}
			else
			{
				array[0].Value = model.Id;
			}
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.SendTime;
			array[4].Value = model.SendUserId;
			array[5].Value = model.SendUserName;
			array[6].Value = model.SendStatus;
			array[7].Value = model.IsGroupSend;
			array[8].Value = model.SuccessCount;
			array[9].Value = model.FailCount;
			array[10].Value = model.Description;
			array[11].Value = model.Module;
			int num;
			DbHelperSQL.RunProcedure("UP_SMS_Records_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00076A40 File Offset: 0x00074C40
		public bool Update(SMS_Records model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SendTime", SqlDbType.DateTime),
				new SqlParameter("@SendUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SendUserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@SendStatus", SqlDbType.Int, 4),
				new SqlParameter("@IsGroupSend", SqlDbType.Bit, 1),
				new SqlParameter("@SuccessCount", SqlDbType.Int, 4),
				new SqlParameter("@FailCount", SqlDbType.Int, 4),
				new SqlParameter("@Description", SqlDbType.NVarChar, 100),
				new SqlParameter("@Module", SqlDbType.NVarChar, 4)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.SendTime;
			array[4].Value = model.SendUserId;
			array[5].Value = model.SendUserName;
			array[6].Value = model.SendStatus;
			array[7].Value = model.IsGroupSend;
			array[8].Value = model.SuccessCount;
			array[9].Value = model.FailCount;
			array[10].Value = model.Description;
			array[11].Value = model.Module;
			DbHelperSQL.RunProcedure("UP_SMS_Records_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00076C24 File Offset: 0x00074E24
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_SMS_Records_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00076C84 File Offset: 0x00074E84
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from SMS_Records ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00076CE0 File Offset: 0x00074EE0
		public SMS_Records GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			SMS_Records sms_Records = new SMS_Records();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_SMS_Records_GetModel", array, "ds", null);
			SMS_Records result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00076D7C File Offset: 0x00074F7C
		public SMS_Records DataRowToModel(DataRow row)
		{
			SMS_Records sms_Records = new SMS_Records();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					sms_Records.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					sms_Records.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					sms_Records.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["SendTime"] != null && row["SendTime"].ToString() != "")
				{
					sms_Records.SendTime = new DateTime?(DateTime.Parse(row["SendTime"].ToString()));
				}
				if (row["SendUserId"] != null && row["SendUserId"].ToString() != "")
				{
					sms_Records.SendUserId = new Guid(row["SendUserId"].ToString());
				}
				if (row["SendUserName"] != null)
				{
					sms_Records.SendUserName = row["SendUserName"].ToString();
				}
				if (row["SendStatus"] != null && row["SendStatus"].ToString() != "")
				{
					sms_Records.SendStatus = new int?(int.Parse(row["SendStatus"].ToString()));
				}
				if (row["IsGroupSend"] != null && row["IsGroupSend"].ToString() != "")
				{
					if (row["IsGroupSend"].ToString() == "1" || row["IsGroupSend"].ToString().ToLower() == "true")
					{
						sms_Records.IsGroupSend = true;
					}
					else
					{
						sms_Records.IsGroupSend = false;
					}
				}
				if (row["SuccessCount"] != null && row["SuccessCount"].ToString() != "")
				{
					sms_Records.SuccessCount = new int?(int.Parse(row["SuccessCount"].ToString()));
				}
				if (row["FailCount"] != null && row["FailCount"].ToString() != "")
				{
					sms_Records.FailCount = new int?(int.Parse(row["FailCount"].ToString()));
				}
				if (row["Description"] != null)
				{
					sms_Records.Description = row["Description"].ToString();
				}
				if (row["Module"] != null)
				{
					sms_Records.Module = row["Module"].ToString();
				}
			}
			return sms_Records;
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00077128 File Offset: 0x00075328
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM SMS_Records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00077190 File Offset: 0x00075390
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,SendTime,SendUserId,SendUserName,SendStatus,IsGroupSend,SuccessCount,FailCount,Description,Module ");
			stringBuilder.Append(" FROM SMS_Records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x0007723C File Offset: 0x0007543C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM SMS_Records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x000772B0 File Offset: 0x000754B0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from SMS_Records T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00077374 File Offset: 0x00075574
		public DataSet GetRecords(string columnId, string userId = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id,ColumnId,ColumnPath,SendUserName,SendStatus,SuccessCount,FailCount,isnull(SuccessCount,0)+isnull(FailCount,0) totalNum,SendTime,Module from sms_records");
			stringBuilder.Append(" where ColumnId=" + columnId);
			if (!string.IsNullOrEmpty(userId))
			{
				stringBuilder.Append(" and SendUserId='" + userId + "'");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x000773DC File Offset: 0x000755DC
		public int GetSendCount(int columnId, Guid userId)
		{
			DateTime dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd 00:00:00"));
			DateTime dateTime2 = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd 23:59:59"));
			string sqlstring = "select sum(isnull(SuccessCount,0)+ISNULL(FailCount,0)) from SMS_Records where ColumnId=@ColumnId and SendUserId=@SendUserId and SendTime>@begin and SendTime<@end group by SendUserId,ColumnId";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@SendUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@begin", SqlDbType.DateTime),
				new SqlParameter("@end", SqlDbType.DateTime)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			array[2].Value = dateTime;
			array[3].Value = dateTime2;
			object single = DbHelperSQL.GetSingle(sqlstring, array, null);
			int result = 0;
			if (single != null && !string.IsNullOrEmpty(single.ToString()))
			{
				result = int.Parse(single.ToString());
			}
			return result;
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x000774E8 File Offset: 0x000756E8
		public DataSet GetRecordsStat(string columnPath, CodeTable.PaymentModule module, DateTime? begin, DateTime? end)
		{
			StringBuilder stringBuilder = new StringBuilder();
			List<SqlParameter> list = new List<SqlParameter>();
			stringBuilder.Append("SELECT b.AreaName,a.SendUserName,a.SendUserId,a.ColumnId,a.ColumnPath,SUM(ISNULL(a.SuccessCount,0)) SendCount ");
			stringBuilder.Append(" FROM SMS_Records a LEFT JOIN BM_Areas b ON a.ColumnId=b.ColumnID WHERE ");
			stringBuilder.Append(" a.Module=@Module and a.SendStatus=1 and a.ColumnPath like @ColumnPath+'%' ");
			SqlParameter sqlParameter = new SqlParameter("@Module", SqlDbType.NVarChar, 4);
			DbParameter dbParameter = sqlParameter;
			int num = (int)module;
			dbParameter.Value = num.ToString();
			list.Add(sqlParameter);
			list.Add(new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50)
			{
				Value = columnPath
			});
			if (begin != null)
			{
				stringBuilder.Append(" and a.SendTime>@BeginTime ");
				list.Add(new SqlParameter("@BeginTime", SqlDbType.DateTime)
				{
					Value = begin.Value
				});
			}
			if (end != null)
			{
				stringBuilder.Append(" and a.SendTime<@EndTime ");
				list.Add(new SqlParameter("@EndTime", SqlDbType.DateTime)
				{
					Value = end.Value
				});
			}
			stringBuilder.Append(" GROUP BY b.AreaName,a.SendUserName,a.SendUserId,a.ColumnId,a.ColumnPath ORDER BY a.ColumnId,a.SendUserName ");
			return DbHelperSQL.Query(stringBuilder.ToString(), list.ToArray(), null);
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x00077620 File Offset: 0x00075820
		public DataSet GetStatBySchool(string columnPath, DateTime? begin, DateTime? end)
		{
			StringBuilder stringBuilder = new StringBuilder();
			List<string> list = new List<string>();
			List<SqlParameter> list2 = new List<SqlParameter>();
			list2.Add(new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50)
			{
				Value = columnPath
			});
			EnumDescription[] fieldTexts = EnumDescription.GetFieldTexts(typeof(CodeTable.PaymentModule));
			foreach (EnumDescription enumDescription in fieldTexts)
			{
				list.Add("[" + enumDescription.EnumValue.ToString() + "]");
			}
			stringBuilder.Append("select * from (select a.ColumnId,a.ColumnPath,a.Module,SUM(a.SuccessCount) SendCount from SMS_Records a where a.SendStatus=1 and a.ColumnPath like @ColumnPath+'%'");
			if (begin != null)
			{
				stringBuilder.Append(" and a.SendTime>@BeginTime ");
				list2.Add(new SqlParameter("@BeginTime", SqlDbType.DateTime)
				{
					Value = begin.Value
				});
			}
			if (end != null)
			{
				stringBuilder.Append(" and a.SendTime<@EndTime ");
				list2.Add(new SqlParameter("@EndTime", SqlDbType.DateTime)
				{
					Value = end.Value
				});
			}
			stringBuilder.Append(" group by a.ColumnId,a.ColumnPath,a.Module) p");
			stringBuilder.AppendFormat(" pivot (max(SendCount) for Module IN ({0})) tbl order by ColumnId", string.Join(",", list));
			return DbHelperSQL.Query(stringBuilder.ToString(), list2.ToArray(), null);
		}
	}
}
