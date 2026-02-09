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
	// Token: 0x02000050 RID: 80
	public class xy_app_msg_receive
	{
		// Token: 0x0600044C RID: 1100 RVA: 0x0003D9F4 File Offset: 0x0003BBF4
		public bool Exists(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xy_app_msg_receive");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0003DA58 File Offset: 0x0003BC58
		public bool Add(xy_app_msg_receive model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xy_app_msg_receive(");
			stringBuilder.Append("id,msgId,cateId,catePath,userId,isRead,read_time,msg_title,msg_content,send_time,push_time,gt_result,gt_taskId,gt_status)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@id,@msgId,@cateId,@catePath,@userId,@isRead,@read_time,@msg_title,@msg_content,@send_time,@push_time,@gt_result,@gt_taskId,@gt_status)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@msgId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@cateId", SqlDbType.NVarChar, 50),
				new SqlParameter("@catePath", SqlDbType.NVarChar, 50),
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@isRead", SqlDbType.Int, 4),
				new SqlParameter("@read_time", SqlDbType.DateTime),
				new SqlParameter("@msg_title", SqlDbType.NVarChar, 50),
				new SqlParameter("@msg_content", SqlDbType.NVarChar, -1),
				new SqlParameter("@send_time", SqlDbType.DateTime),
				new SqlParameter("@push_time", SqlDbType.DateTime),
				new SqlParameter("@gt_result", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_taskId", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_status", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.msgId;
			array[2].Value = model.cateId;
			array[3].Value = model.catePath;
			array[4].Value = model.userId;
			array[5].Value = model.isRead;
			array[6].Value = model.read_time;
			array[7].Value = model.msg_title;
			array[8].Value = model.msg_content;
			array[9].Value = model.send_time;
			array[10].Value = model.push_time;
			array[11].Value = model.gt_result;
			array[12].Value = model.gt_taskId;
			array[13].Value = model.gt_status;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0003DCA8 File Offset: 0x0003BEA8
		public bool Update(xy_app_msg_receive model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xy_app_msg_receive set ");
			stringBuilder.Append("msgId=@msgId,");
			stringBuilder.Append("cateId=@cateId,");
			stringBuilder.Append("catePath=@catePath,");
			stringBuilder.Append("userId=@userId,");
			stringBuilder.Append("isRead=@isRead,");
			stringBuilder.Append("read_time=@read_time,");
			stringBuilder.Append("msg_title=@msg_title,");
			stringBuilder.Append("msg_content=@msg_content,");
			stringBuilder.Append("send_time=@send_time,");
			stringBuilder.Append("push_time=@push_time,");
			stringBuilder.Append("gt_result=@gt_result,");
			stringBuilder.Append("gt_taskId=@gt_taskId,");
			stringBuilder.Append("gt_status=@gt_status");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@msgId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@cateId", SqlDbType.NVarChar, 50),
				new SqlParameter("@catePath", SqlDbType.NVarChar, 50),
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@isRead", SqlDbType.Int, 4),
				new SqlParameter("@read_time", SqlDbType.DateTime),
				new SqlParameter("@msg_title", SqlDbType.NVarChar, 50),
				new SqlParameter("@msg_content", SqlDbType.NVarChar, -1),
				new SqlParameter("@send_time", SqlDbType.DateTime),
				new SqlParameter("@push_time", SqlDbType.DateTime),
				new SqlParameter("@gt_result", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_taskId", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_status", SqlDbType.NVarChar, 50),
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.msgId;
			array[1].Value = model.cateId;
			array[2].Value = model.catePath;
			array[3].Value = model.userId;
			array[4].Value = model.isRead;
			array[5].Value = model.read_time;
			array[6].Value = model.msg_title;
			array[7].Value = model.msg_content;
			array[8].Value = model.send_time;
			array[9].Value = model.push_time;
			array[10].Value = model.gt_result;
			array[11].Value = model.gt_taskId;
			array[12].Value = model.gt_status;
			array[13].Value = model.id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0003DF80 File Offset: 0x0003C180
		public bool Delete(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_app_msg_receive ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0003DFF8 File Offset: 0x0003C1F8
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_app_msg_receive ");
			stringBuilder.Append(" where id in (" + idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0003E050 File Offset: 0x0003C250
		public xy_app_msg_receive GetModel(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 id,msgId,cateId,catePath,userId,isRead,read_time,msg_title,msg_content,send_time,push_time,gt_result,gt_taskId,gt_status from xy_app_msg_receive ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			xy_app_msg_receive xy_app_msg_receive = new xy_app_msg_receive();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			xy_app_msg_receive result;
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

		// Token: 0x06000452 RID: 1106 RVA: 0x0003E100 File Offset: 0x0003C300
		public xy_app_msg_receive DataRowToModel(DataRow row)
		{
			xy_app_msg_receive xy_app_msg_receive = new xy_app_msg_receive();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["id"] != null && row["id"].ToString() != "";
				if (flag2)
				{
					xy_app_msg_receive.id = new Guid(row["id"].ToString());
				}
				bool flag3 = row["msgId"] != null && row["msgId"].ToString() != "";
				if (flag3)
				{
					xy_app_msg_receive.msgId = new Guid(row["msgId"].ToString());
				}
				bool flag4 = row["cateId"] != null;
				if (flag4)
				{
					xy_app_msg_receive.cateId = row["cateId"].ToString();
				}
				bool flag5 = row["catePath"] != null;
				if (flag5)
				{
					xy_app_msg_receive.catePath = row["catePath"].ToString();
				}
				bool flag6 = row["userId"] != null && row["userId"].ToString() != "";
				if (flag6)
				{
					xy_app_msg_receive.userId = new Guid(row["userId"].ToString());
				}
				bool flag7 = row["isRead"] != null && row["isRead"].ToString() != "";
				if (flag7)
				{
					xy_app_msg_receive.isRead = new int?(int.Parse(row["isRead"].ToString()));
				}
				bool flag8 = row["read_time"] != null && row["read_time"].ToString() != "";
				if (flag8)
				{
					xy_app_msg_receive.read_time = new DateTime?(DateTime.Parse(row["read_time"].ToString()));
				}
				bool flag9 = row["msg_title"] != null;
				if (flag9)
				{
					xy_app_msg_receive.msg_title = row["msg_title"].ToString();
				}
				bool flag10 = row["msg_content"] != null;
				if (flag10)
				{
					xy_app_msg_receive.msg_content = row["msg_content"].ToString();
				}
				bool flag11 = row["send_time"] != null && row["send_time"].ToString() != "";
				if (flag11)
				{
					xy_app_msg_receive.send_time = new DateTime?(DateTime.Parse(row["send_time"].ToString()));
				}
				bool flag12 = row["push_time"] != null && row["push_time"].ToString() != "";
				if (flag12)
				{
					xy_app_msg_receive.push_time = new DateTime?(DateTime.Parse(row["push_time"].ToString()));
				}
				bool flag13 = row["gt_result"] != null;
				if (flag13)
				{
					xy_app_msg_receive.gt_result = row["gt_result"].ToString();
				}
				bool flag14 = row["gt_taskId"] != null;
				if (flag14)
				{
					xy_app_msg_receive.gt_taskId = row["gt_taskId"].ToString();
				}
				bool flag15 = row["gt_status"] != null;
				if (flag15)
				{
					xy_app_msg_receive.gt_status = row["gt_status"].ToString();
				}
			}
			return xy_app_msg_receive;
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0003E498 File Offset: 0x0003C698
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id,msgId,cateId,catePath,userId,isRead,read_time,msg_title,msg_content,send_time,push_time,gt_result,gt_taskId,gt_status ");
			stringBuilder.Append(" FROM xy_app_msg_receive ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0003E4FC File Offset: 0x0003C6FC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" id,msgId,cateId,catePath,userId,isRead,read_time,msg_title,msg_content,send_time,push_time,gt_result,gt_taskId,gt_status ");
			stringBuilder.Append(" FROM xy_app_msg_receive ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0003E5A0 File Offset: 0x0003C7A0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xy_app_msg_receive ");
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

		// Token: 0x06000456 RID: 1110 RVA: 0x0003E610 File Offset: 0x0003C810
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
			stringBuilder.Append(")AS Row, T.*  from xy_app_msg_receive T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0003E6DC File Offset: 0x0003C8DC
		public bool AddReciveMsg(xy_app_msg_receive model_recivemsg, Guid id, int? recive_num)
		{
			ArrayList arrayList = new ArrayList();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xy_app_msg_receive(");
			stringBuilder.Append("id,msgId,cateId,catePath,userId,isRead,msg_title,msg_content,send_time)");
			stringBuilder.AppendFormat(" values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}')", new object[]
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

		// Token: 0x06000458 RID: 1112 RVA: 0x0003E820 File Offset: 0x0003CA20
		public DataSet GetRead(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.* FROM xy_app_msg_receive a LEFT JOIN dbo.xy_app_msg b ON a.msgId=b.id");
			StringBuilder stringBuilder2 = stringBuilder;
			string str = "  WHERE b.businessId='";
			Guid guid = Id;
			stringBuilder2.Append(str + guid.ToString() + "'");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0003E878 File Offset: 0x0003CA78
		public bool Addappmsg(List<xy_app_msg> app_msg, List<xy_app_msg_receive> receive)
		{
			int num = 0;
			xy_app_msg xy_app_msg = new xy_app_msg();
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				sqlCommand.Transaction = sqlTransaction;
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					bool flag = app_msg.Count > 0;
					if (flag)
					{
						foreach (xy_app_msg xy_app_msg2 in app_msg)
						{
							stringBuilder.Clear();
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
							array[0].Value = xy_app_msg2.id;
							array[1].Value = xy_app_msg2.cateId;
							array[2].Value = xy_app_msg2.catePath;
							array[3].Value = xy_app_msg2.businessId;
							array[4].Value = xy_app_msg2.send_time;
							array[5].Value = xy_app_msg2.send_userId;
							array[6].Value = xy_app_msg2.msg_type;
							array[7].Value = xy_app_msg2.receive_type;
							array[8].Value = xy_app_msg2.receive_num;
							array[9].Value = xy_app_msg2.msg_title;
							array[10].Value = xy_app_msg2.msg_content;
							array[11].Value = xy_app_msg2.gt_result;
							array[12].Value = xy_app_msg2.gt_taskId;
							array[13].Value = xy_app_msg2.gt_status;
							xy_app_msg_receive.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
							num = sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
						}
					}
					bool flag2 = num > 0;
					if (flag2)
					{
						bool flag3 = receive.Count > 0;
						if (flag3)
						{
							foreach (xy_app_msg_receive xy_app_msg_receive in receive)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into xy_app_msg_receive(");
								stringBuilder.Append("id,msgId,cateId,catePath,userId,isRead,read_time,msg_title,msg_content,send_time,push_time)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@id,@msgId,@cateId,@catePath,@userId,@isRead,@read_time,@msg_title,@msg_content,@send_time,@push_time)");
								SqlParameter[] array2 = new SqlParameter[]
								{
									new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@msgId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@cateId", SqlDbType.NVarChar, 50),
									new SqlParameter("@catePath", SqlDbType.NVarChar, 50),
									new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@isRead", SqlDbType.Int, 4),
									new SqlParameter("@read_time", SqlDbType.DateTime),
									new SqlParameter("@msg_title", SqlDbType.NVarChar, 50),
									new SqlParameter("@msg_content", SqlDbType.NVarChar, -1),
									new SqlParameter("@send_time", SqlDbType.DateTime),
									new SqlParameter("@push_time", SqlDbType.DateTime)
								};
								array2[0].Value = Guid.NewGuid();
								array2[1].Value = xy_app_msg_receive.msgId;
								array2[2].Value = xy_app_msg_receive.cateId;
								array2[3].Value = xy_app_msg_receive.catePath;
								array2[4].Value = xy_app_msg_receive.userId;
								array2[5].Value = xy_app_msg_receive.isRead;
								array2[6].Value = xy_app_msg_receive.read_time;
								array2[7].Value = xy_app_msg_receive.msg_title;
								array2[8].Value = xy_app_msg_receive.msg_content;
								array2[9].Value = xy_app_msg_receive.send_time;
								array2[10].Value = xy_app_msg_receive.push_time;
								xy_app_msg_receive.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
					}
					sqlTransaction.Commit();
				}
				catch (SqlException ex)
				{
					num = 0;
					sqlTransaction.Rollback();
					throw new Exception(ex.Message);
				}
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return num > 0;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0003EEA4 File Offset: 0x0003D0A4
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
