using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200004E RID: 78
	public class xy_app_msg
	{
		// Token: 0x0600042D RID: 1069 RVA: 0x0003BE14 File Offset: 0x0003A014
		public bool Exists(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xy_app_msg");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0003BE78 File Offset: 0x0003A078
		public bool Add(xy_app_msg model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xy_app_msg(");
			stringBuilder.Append("id,cateId,catePath,businessId,send_time,send_userId,msg_type,receive_type,receive_num,msg_title,msg_content,gt_result,gt_taskId,gt_status)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@id,@cateId,@catePath,@businessId,@send_time,@send_userId,@msg_type,@receive_type,@receive_num,@msg_title,@msg_content,@gt_result,@gt_taskId,@gt_status)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@cateId", SqlDbType.NVarChar, 50),
				new SqlParameter("@catePath", SqlDbType.NVarChar, 50),
				new SqlParameter("@businessId", SqlDbType.NVarChar, 50),
				new SqlParameter("@send_time", SqlDbType.DateTime),
				new SqlParameter("@send_userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@msg_type", SqlDbType.Int, 4),
				new SqlParameter("@receive_type", SqlDbType.Int, 4),
				new SqlParameter("@receive_num", SqlDbType.Int, 4),
				new SqlParameter("@msg_title", SqlDbType.NVarChar, 50),
				new SqlParameter("@msg_content", SqlDbType.NVarChar, -1),
				new SqlParameter("@gt_result", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_taskId", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_status", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.id;
			array[1].Value = model.cateId;
			array[2].Value = model.catePath;
			array[3].Value = model.businessId;
			array[4].Value = model.send_time;
			array[5].Value = model.send_userId;
			array[6].Value = model.msg_type;
			array[7].Value = model.receive_type;
			array[8].Value = model.receive_num;
			array[9].Value = model.msg_title;
			array[10].Value = model.msg_content;
			array[11].Value = model.gt_result;
			array[12].Value = model.gt_taskId;
			array[13].Value = model.gt_status;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0003C0C8 File Offset: 0x0003A2C8
		public bool Update(xy_app_msg model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xy_app_msg set ");
			stringBuilder.Append("cateId=@cateId,");
			stringBuilder.Append("catePath=@catePath,");
			stringBuilder.Append("businessId=@businessId,");
			stringBuilder.Append("send_time=@send_time,");
			stringBuilder.Append("send_userId=@send_userId,");
			stringBuilder.Append("msg_type=@msg_type,");
			stringBuilder.Append("receive_type=@receive_type,");
			stringBuilder.Append("receive_num=@receive_num,");
			stringBuilder.Append("msg_title=@msg_title,");
			stringBuilder.Append("msg_content=@msg_content,");
			stringBuilder.Append("gt_result=@gt_result,");
			stringBuilder.Append("gt_taskId=@gt_taskId,");
			stringBuilder.Append("gt_status=@gt_status");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@cateId", SqlDbType.NVarChar, 50),
				new SqlParameter("@catePath", SqlDbType.NVarChar, 50),
				new SqlParameter("@businessId", SqlDbType.NVarChar, 50),
				new SqlParameter("@send_time", SqlDbType.DateTime),
				new SqlParameter("@send_userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@msg_type", SqlDbType.Int, 4),
				new SqlParameter("@receive_type", SqlDbType.Int, 4),
				new SqlParameter("@receive_num", SqlDbType.Int, 4),
				new SqlParameter("@msg_title", SqlDbType.NVarChar, 50),
				new SqlParameter("@msg_content", SqlDbType.NVarChar, -1),
				new SqlParameter("@gt_result", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_taskId", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_status", SqlDbType.NVarChar, 50),
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.cateId;
			array[1].Value = model.catePath;
			array[2].Value = model.businessId;
			array[3].Value = model.send_time;
			array[4].Value = model.send_userId;
			array[5].Value = model.msg_type;
			array[6].Value = model.receive_type;
			array[7].Value = model.receive_num;
			array[8].Value = model.msg_title;
			array[9].Value = model.msg_content;
			array[10].Value = model.gt_result;
			array[11].Value = model.gt_taskId;
			array[12].Value = model.gt_status;
			array[13].Value = model.id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0003C39C File Offset: 0x0003A59C
		public bool Delete(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_app_msg ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0003C414 File Offset: 0x0003A614
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_app_msg ");
			stringBuilder.Append(" where id in (" + idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0003C46C File Offset: 0x0003A66C
		public xy_app_msg GetModel(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 id,cateId,catePath,businessId,send_time,send_userId,msg_type,receive_type,receive_num,msg_title,msg_content,gt_result,gt_taskId,gt_status from xy_app_msg ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			xy_app_msg xy_app_msg = new xy_app_msg();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			xy_app_msg result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0003C51C File Offset: 0x0003A71C
		public xy_app_msg DataRowToModel(DataRow row)
		{
			xy_app_msg xy_app_msg = new xy_app_msg();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["id"] != null && row["id"].ToString() != "";
				if (flag2)
				{
					xy_app_msg.id = new Guid(row["id"].ToString());
				}
				bool flag3 = row["cateId"] != null;
				if (flag3)
				{
					xy_app_msg.cateId = row["cateId"].ToString();
				}
				bool flag4 = row["catePath"] != null;
				if (flag4)
				{
					xy_app_msg.catePath = row["catePath"].ToString();
				}
				bool flag5 = row["businessId"] != null;
				if (flag5)
				{
					xy_app_msg.businessId = row["businessId"].ToString();
				}
				bool flag6 = row["send_time"] != null && row["send_time"].ToString() != "";
				if (flag6)
				{
					xy_app_msg.send_time = new DateTime?(DateTime.Parse(row["send_time"].ToString()));
				}
				bool flag7 = row["send_userId"] != null && row["send_userId"].ToString() != "";
				if (flag7)
				{
					xy_app_msg.send_userId = new Guid(row["send_userId"].ToString());
				}
				bool flag8 = row["msg_type"] != null && row["msg_type"].ToString() != "";
				if (flag8)
				{
					xy_app_msg.msg_type = new int?(int.Parse(row["msg_type"].ToString()));
				}
				bool flag9 = row["receive_type"] != null && row["receive_type"].ToString() != "";
				if (flag9)
				{
					xy_app_msg.receive_type = new int?(int.Parse(row["receive_type"].ToString()));
				}
				bool flag10 = row["receive_num"] != null && row["receive_num"].ToString() != "";
				if (flag10)
				{
					xy_app_msg.receive_num = new int?(int.Parse(row["receive_num"].ToString()));
				}
				bool flag11 = row["msg_title"] != null;
				if (flag11)
				{
					xy_app_msg.msg_title = row["msg_title"].ToString();
				}
				bool flag12 = row["msg_content"] != null;
				if (flag12)
				{
					xy_app_msg.msg_content = row["msg_content"].ToString();
				}
				bool flag13 = row["gt_result"] != null;
				if (flag13)
				{
					xy_app_msg.gt_result = row["gt_result"].ToString();
				}
				bool flag14 = row["gt_taskId"] != null;
				if (flag14)
				{
					xy_app_msg.gt_taskId = row["gt_taskId"].ToString();
				}
				bool flag15 = row["gt_status"] != null;
				if (flag15)
				{
					xy_app_msg.gt_status = row["gt_status"].ToString();
				}
			}
			return xy_app_msg;
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0003C890 File Offset: 0x0003AA90
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id,cateId,catePath,businessId,send_time,send_userId,msg_type,receive_type,receive_num,msg_title,msg_content,gt_result,gt_taskId,gt_status ");
			stringBuilder.Append(" FROM xy_app_msg ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0003C8F4 File Offset: 0x0003AAF4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" id,cateId,catePath,businessId,send_time,send_userId,msg_type,receive_type,receive_num,msg_title,msg_content,gt_result,gt_taskId,gt_status ");
			stringBuilder.Append(" FROM xy_app_msg ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0003C998 File Offset: 0x0003AB98
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xy_app_msg ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0003CA08 File Offset: 0x0003AC08
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from xy_app_msg T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0003CAD4 File Offset: 0x0003ACD4
		public bool SendMsgNoAduit(xy_app_msg model_msg, List<string> checkerIds, string url, string pcUrl)
		{
			int num = 0;
			return num > 0;
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0003CAF8 File Offset: 0x0003ACF8
		public bool AddReciveMsg(xy_app_msg_receive model_recivemsg, Guid id, int recive_num)
		{
			ArrayList arrayList = new ArrayList();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xy_app_msg_receive(");
			stringBuilder.Append("id,msgId,cateId,catePath,userId,isRead,msg_title,msg_content,send_time)");
			stringBuilder.AppendFormat(" values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}')", new object[]
			{
				Guid.NewGuid(),
				model_recivemsg.msgId,
				model_recivemsg.cateId,
				model_recivemsg.catePath,
				model_recivemsg.userId,
				model_recivemsg.isRead,
				model_recivemsg.msg_title,
				model_recivemsg.msg_content,
				model_recivemsg.send_time
			});
			arrayList.Add(stringBuilder.ToString());
			arrayList.Add(string.Format("update xy_app_msg_receive set isRead='{1}' where id='{0}'", id, 2));
			arrayList.Add(string.Format("update xy_app_msg set receive_num='{1}', receive_type='{2}' where id='{0}'", model_recivemsg.msgId, recive_num + 1, 3));
			int num = DbHelperSQL.ExecuteSqlTran(arrayList, null);
			return num > 0;
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0003CC18 File Offset: 0x0003AE18
		private static void PrepareCommand(SqlCommand cmd, SqlConnection conn, SqlTransaction trans, string cmdText, SqlParameter[] cmdParms)
		{
			bool flag = conn.State != ConnectionState.Open;
			if (flag)
			{
				conn.Open();
			}
			cmd.Connection = conn;
			cmd.CommandText = cmdText;
			bool flag2 = trans != null;
			if (flag2)
			{
				cmd.Transaction = trans;
			}
			cmd.CommandType = CommandType.Text;
			bool flag3 = cmdParms != null;
			if (flag3)
			{
				foreach (SqlParameter sqlParameter in cmdParms)
				{
					bool flag4 = (sqlParameter.Direction == ParameterDirection.InputOutput || sqlParameter.Direction == ParameterDirection.Input) && sqlParameter.Value == null;
					if (flag4)
					{
						sqlParameter.Value = DBNull.Value;
					}
					cmd.Parameters.Add(sqlParameter);
				}
			}
		}
	}
}
