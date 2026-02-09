using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;
using YunEdu.Common;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200005D RID: 93
	public class SMS_Records : ISMS_Records
	{
		// Token: 0x0600050C RID: 1292 RVA: 0x00058D74 File Offset: 0x00056F74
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

		// Token: 0x0600050D RID: 1293 RVA: 0x00058DD8 File Offset: 0x00056FD8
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

		// Token: 0x0600050E RID: 1294 RVA: 0x00058FEC File Offset: 0x000571EC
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

		// Token: 0x0600050F RID: 1295 RVA: 0x000591D0 File Offset: 0x000573D0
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

		// Token: 0x06000510 RID: 1296 RVA: 0x00059230 File Offset: 0x00057430
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from SMS_Records ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0005928C File Offset: 0x0005748C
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

		// Token: 0x06000512 RID: 1298 RVA: 0x00059328 File Offset: 0x00057528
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

		// Token: 0x06000513 RID: 1299 RVA: 0x000596D4 File Offset: 0x000578D4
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

		// Token: 0x06000514 RID: 1300 RVA: 0x0005973C File Offset: 0x0005793C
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

		// Token: 0x06000515 RID: 1301 RVA: 0x000597E8 File Offset: 0x000579E8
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

		// Token: 0x06000516 RID: 1302 RVA: 0x0005985C File Offset: 0x00057A5C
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

		// Token: 0x06000517 RID: 1303 RVA: 0x00059920 File Offset: 0x00057B20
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

		// Token: 0x06000518 RID: 1304 RVA: 0x00059988 File Offset: 0x00057B88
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

		// Token: 0x06000519 RID: 1305 RVA: 0x00059A94 File Offset: 0x00057C94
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

		// Token: 0x0600051A RID: 1306 RVA: 0x00059BCC File Offset: 0x00057DCC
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
