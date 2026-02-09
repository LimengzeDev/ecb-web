using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200008D RID: 141
	public class xy_app_msg
	{
		// Token: 0x06000925 RID: 2341 RVA: 0x00099830 File Offset: 0x00097A30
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

		// Token: 0x06000926 RID: 2342 RVA: 0x00099898 File Offset: 0x00097A98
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

		// Token: 0x06000927 RID: 2343 RVA: 0x00099AFC File Offset: 0x00097CFC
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

		// Token: 0x06000928 RID: 2344 RVA: 0x00099DE4 File Offset: 0x00097FE4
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

		// Token: 0x06000929 RID: 2345 RVA: 0x00099E64 File Offset: 0x00098064
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_app_msg ");
			stringBuilder.Append(" where id in (" + idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x00099EC0 File Offset: 0x000980C0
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
			xy_app_msg result;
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

		// Token: 0x0600092B RID: 2347 RVA: 0x00099F78 File Offset: 0x00098178
		public xy_app_msg DataRowToModel(DataRow row)
		{
			xy_app_msg xy_app_msg = new xy_app_msg();
			if (row != null)
			{
				if (row["id"] != null && row["id"].ToString() != "")
				{
					xy_app_msg.id = new Guid(row["id"].ToString());
				}
				if (row["cateId"] != null)
				{
					xy_app_msg.cateId = row["cateId"].ToString();
				}
				if (row["catePath"] != null)
				{
					xy_app_msg.catePath = row["catePath"].ToString();
				}
				if (row["businessId"] != null)
				{
					xy_app_msg.businessId = row["businessId"].ToString();
				}
				if (row["send_time"] != null && row["send_time"].ToString() != "")
				{
					xy_app_msg.send_time = new DateTime?(DateTime.Parse(row["send_time"].ToString()));
				}
				if (row["send_userId"] != null && row["send_userId"].ToString() != "")
				{
					xy_app_msg.send_userId = new Guid(row["send_userId"].ToString());
				}
				if (row["msg_type"] != null && row["msg_type"].ToString() != "")
				{
					xy_app_msg.msg_type = new int?(int.Parse(row["msg_type"].ToString()));
				}
				if (row["receive_type"] != null && row["receive_type"].ToString() != "")
				{
					xy_app_msg.receive_type = new int?(int.Parse(row["receive_type"].ToString()));
				}
				if (row["receive_num"] != null && row["receive_num"].ToString() != "")
				{
					xy_app_msg.receive_num = new int?(int.Parse(row["receive_num"].ToString()));
				}
				if (row["msg_title"] != null)
				{
					xy_app_msg.msg_title = row["msg_title"].ToString();
				}
				if (row["msg_content"] != null)
				{
					xy_app_msg.msg_content = row["msg_content"].ToString();
				}
				if (row["gt_result"] != null)
				{
					xy_app_msg.gt_result = row["gt_result"].ToString();
				}
				if (row["gt_taskId"] != null)
				{
					xy_app_msg.gt_taskId = row["gt_taskId"].ToString();
				}
				if (row["gt_status"] != null)
				{
					xy_app_msg.gt_status = row["gt_status"].ToString();
				}
			}
			return xy_app_msg;
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0009A2EC File Offset: 0x000984EC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id,cateId,catePath,businessId,send_time,send_userId,msg_type,receive_type,receive_num,msg_title,msg_content,gt_result,gt_taskId,gt_status ");
			stringBuilder.Append(" FROM xy_app_msg ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0009A354 File Offset: 0x00098554
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" id,cateId,catePath,businessId,send_time,send_userId,msg_type,receive_type,receive_num,msg_title,msg_content,gt_result,gt_taskId,gt_status ");
			stringBuilder.Append(" FROM xy_app_msg ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0009A400 File Offset: 0x00098600
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xy_app_msg ");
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

		// Token: 0x0600092F RID: 2351 RVA: 0x0009A474 File Offset: 0x00098674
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
				stringBuilder.Append("order by T.id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from xy_app_msg T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0009A538 File Offset: 0x00098738
		public bool SendMsgNoAduit(xy_app_msg model_msg, List<string> checkerIds, string url, string pcUrl)
		{
			int num = 0;
			xy_app_msg_cate model = new xy_app_msg_cate().GetModel(model_msg.cateId);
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
					stringBuilder.Append("insert into xy_app_msg(");
					stringBuilder.Append("id,msg_title,msg_content,gt_result,gt_taskId,gt_status,cateId,catePath,businessId,send_time,send_userId,msg_type,receive_type,receive_num");
					stringBuilder.Append(") values (");
					stringBuilder.Append("@id,@msg_title,@msg_content,@gt_result,@gt_taskId,@gt_status,@cateId,@catePath,@businessId,@send_time,@send_userId,@msg_type,@receive_type,@receive_num");
					stringBuilder.Append(") ");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@msg_title", SqlDbType.NVarChar, 50),
						new SqlParameter("@msg_content", SqlDbType.NVarChar, -1),
						new SqlParameter("@gt_result", SqlDbType.NVarChar, 50),
						new SqlParameter("@gt_taskId", SqlDbType.NVarChar, 50),
						new SqlParameter("@gt_status", SqlDbType.NVarChar, 50),
						new SqlParameter("@cateId", SqlDbType.NVarChar, 50),
						new SqlParameter("@catePath", SqlDbType.NVarChar, 50),
						new SqlParameter("@businessId", SqlDbType.NVarChar, 50),
						new SqlParameter("@send_time", SqlDbType.DateTime),
						new SqlParameter("@send_userId", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@msg_type", SqlDbType.Int, 4),
						new SqlParameter("@receive_type", SqlDbType.Int, 4),
						new SqlParameter("@receive_num", SqlDbType.Int, 4)
					};
					array[0].Value = model_msg.id;
					array[1].Value = model_msg.msg_title;
					array[2].Value = model_msg.msg_content;
					array[3].Value = model_msg.gt_result;
					array[4].Value = model_msg.gt_taskId;
					array[5].Value = model_msg.gt_status;
					array[6].Value = model_msg.cateId;
					array[7].Value = model_msg.catePath;
					array[8].Value = model_msg.businessId;
					array[9].Value = model_msg.send_time;
					array[10].Value = model_msg.send_userId;
					array[11].Value = model_msg.msg_type;
					array[12].Value = model_msg.receive_type;
					array[13].Value = model_msg.receive_num;
					xy_app_msg.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0)
					{
						if (checkerIds.Count > 0)
						{
							foreach (string g in checkerIds)
							{
								aspnet_Membership model2 = new aspnet_Membership().GetModel(new Guid(g));
								if (model != null && model2 != null)
								{
									string value = string.Concat(new string[]
									{
										"{\"content\":\"",
										model_msg.msg_content,
										"\",\"url\":\"",
										url,
										"\",\"pcUrl\":\"",
										pcUrl,
										"\"}"
									});
									stringBuilder.Clear();
									stringBuilder.Append("insert into xy_app_msg_receive(");
									stringBuilder.Append("id,msgId,cateId,catePath,userId,isRead,msg_title,msg_content,send_time");
									stringBuilder.Append(") values (");
									stringBuilder.Append("@id,@msgId,@cateId,@catePath,@userId,@isRead,@msg_title,@msg_content,@send_time");
									stringBuilder.Append(") ");
									SqlParameter[] array2 = new SqlParameter[]
									{
										new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
										new SqlParameter("@msgId", SqlDbType.UniqueIdentifier, 16),
										new SqlParameter("@cateId", SqlDbType.NVarChar, 50),
										new SqlParameter("@catePath", SqlDbType.NVarChar, 50),
										new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
										new SqlParameter("@isRead", SqlDbType.Int, 4),
										new SqlParameter("@msg_title", SqlDbType.NVarChar, 50),
										new SqlParameter("@msg_content", SqlDbType.NVarChar, -1),
										new SqlParameter("@send_time", SqlDbType.DateTime)
									};
									array2[0].Value = Guid.NewGuid();
									array2[1].Value = model_msg.id;
									array2[2].Value = model_msg.cateId;
									array2[3].Value = model_msg.catePath;
									array2[4].Value = new Guid(g);
									array2[5].Value = 0;
									array2[6].Value = model.name;
									array2[7].Value = value;
									array2[8].Value = model_msg.send_time;
									xy_app_msg.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
									num = sqlCommand.ExecuteNonQuery();
									sqlCommand.Parameters.Clear();
								}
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

		// Token: 0x06000931 RID: 2353 RVA: 0x0009AB68 File Offset: 0x00098D68
		public bool SendMsgToPrents(xy_app_msg model_msg, List<string> checkerIds, string url, string pcUrl)
		{
			int num = 0;
			xy_app_msg_cate model = new xy_app_msg_cate().GetModel(model_msg.cateId);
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
					stringBuilder.Append("insert into xy_app_msg(");
					stringBuilder.Append("id,msg_title,msg_content,gt_result,gt_taskId,gt_status,cateId,catePath,businessId,send_time,send_userId,msg_type,receive_type,receive_num");
					stringBuilder.Append(") values (");
					stringBuilder.Append("@id,@msg_title,@msg_content,@gt_result,@gt_taskId,@gt_status,@cateId,@catePath,@businessId,@send_time,@send_userId,@msg_type,@receive_type,@receive_num");
					stringBuilder.Append(") ");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@msg_title", SqlDbType.NVarChar, 50),
						new SqlParameter("@msg_content", SqlDbType.NVarChar, -1),
						new SqlParameter("@gt_result", SqlDbType.NVarChar, 50),
						new SqlParameter("@gt_taskId", SqlDbType.NVarChar, 50),
						new SqlParameter("@gt_status", SqlDbType.NVarChar, 50),
						new SqlParameter("@cateId", SqlDbType.NVarChar, 50),
						new SqlParameter("@catePath", SqlDbType.NVarChar, 50),
						new SqlParameter("@businessId", SqlDbType.NVarChar, 50),
						new SqlParameter("@send_time", SqlDbType.DateTime),
						new SqlParameter("@send_userId", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@msg_type", SqlDbType.Int, 4),
						new SqlParameter("@receive_type", SqlDbType.Int, 4),
						new SqlParameter("@receive_num", SqlDbType.Int, 4)
					};
					array[0].Value = model_msg.id;
					array[1].Value = model_msg.msg_title;
					array[2].Value = model_msg.msg_content;
					array[3].Value = model_msg.gt_result;
					array[4].Value = model_msg.gt_taskId;
					array[5].Value = model_msg.gt_status;
					array[6].Value = model_msg.cateId;
					array[7].Value = model_msg.catePath;
					array[8].Value = model_msg.businessId;
					array[9].Value = model_msg.send_time;
					array[10].Value = model_msg.send_userId;
					array[11].Value = model_msg.msg_type;
					array[12].Value = model_msg.receive_type;
					array[13].Value = model_msg.receive_num;
					xy_app_msg.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0)
					{
						if (checkerIds.Count > 0)
						{
							foreach (string g in checkerIds)
							{
								if (model != null)
								{
									string value = string.Concat(new string[]
									{
										"{\"content\":\"",
										model_msg.msg_content,
										"\",\"url\":\"",
										url,
										"\",\"pcUrl\":\"",
										pcUrl,
										"\"}"
									});
									stringBuilder.Clear();
									stringBuilder.Append("insert into xy_app_msg_receive(");
									stringBuilder.Append("id,msgId,cateId,catePath,userId,isRead,msg_title,msg_content,send_time");
									stringBuilder.Append(") values (");
									stringBuilder.Append("@id,@msgId,@cateId,@catePath,@userId,@isRead,@msg_title,@msg_content,@send_time");
									stringBuilder.Append(") ");
									SqlParameter[] array2 = new SqlParameter[]
									{
										new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
										new SqlParameter("@msgId", SqlDbType.UniqueIdentifier, 16),
										new SqlParameter("@cateId", SqlDbType.NVarChar, 50),
										new SqlParameter("@catePath", SqlDbType.NVarChar, 50),
										new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
										new SqlParameter("@isRead", SqlDbType.Int, 4),
										new SqlParameter("@msg_title", SqlDbType.NVarChar, 50),
										new SqlParameter("@msg_content", SqlDbType.NVarChar, -1),
										new SqlParameter("@send_time", SqlDbType.DateTime)
									};
									array2[0].Value = Guid.NewGuid();
									array2[1].Value = model_msg.id;
									array2[2].Value = model_msg.cateId;
									array2[3].Value = model_msg.catePath;
									array2[4].Value = new Guid(g);
									array2[5].Value = 0;
									array2[6].Value = model.name;
									array2[7].Value = value;
									array2[8].Value = model_msg.send_time;
									xy_app_msg.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
									num = sqlCommand.ExecuteNonQuery();
									sqlCommand.Parameters.Clear();
								}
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

		// Token: 0x06000932 RID: 2354 RVA: 0x0009B17C File Offset: 0x0009937C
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

		// Token: 0x06000933 RID: 2355 RVA: 0x0009B2AC File Offset: 0x000994AC
		private static void PrepareCommand(SqlCommand cmd, SqlConnection conn, SqlTransaction trans, string cmdText, SqlParameter[] cmdParms)
		{
			if (conn.State != ConnectionState.Open)
			{
				conn.Open();
			}
			cmd.Connection = conn;
			cmd.CommandText = cmdText;
			if (trans != null)
			{
				cmd.Transaction = trans;
			}
			cmd.CommandType = CommandType.Text;
			if (cmdParms != null)
			{
				foreach (SqlParameter sqlParameter in cmdParms)
				{
					if ((sqlParameter.Direction == ParameterDirection.InputOutput || sqlParameter.Direction == ParameterDirection.Input) && sqlParameter.Value == null)
					{
						sqlParameter.Value = DBNull.Value;
					}
					cmd.Parameters.Add(sqlParameter);
				}
			}
		}
	}
}
