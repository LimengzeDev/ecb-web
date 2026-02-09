using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200002C RID: 44
	public class ecb_reboot_rule
	{
		// Token: 0x06000249 RID: 585 RVA: 0x00021330 File Offset: 0x0001F530
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_reboot_rule");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00021394 File Offset: 0x0001F594
		public bool Add(ecb_reboot_rule model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_reboot_rule(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,RuleName,Ids,LastEditTime,LastEditor)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@RuleName,@Ids,@LastEditTime,@LastEditor)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@RuleName", SqlDbType.NVarChar, 255),
				new SqlParameter("@Ids", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.RuleName;
			array[4].Value = model.Ids;
			array[5].Value = model.LastEditTime;
			array[6].Value = model.LastEditor;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x000214F4 File Offset: 0x0001F6F4
		public bool Update(ecb_reboot_rule model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_reboot_rule set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("RuleName=@RuleName,");
			stringBuilder.Append("Ids=@Ids,");
			stringBuilder.Append("LastEditTime=@LastEditTime,");
			stringBuilder.Append("LastEditor=@LastEditor");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@RuleName", SqlDbType.NVarChar, 255),
				new SqlParameter("@Ids", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.RuleName;
			array[3].Value = model.Ids;
			array[4].Value = model.LastEditTime;
			array[5].Value = model.LastEditor;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00021684 File Offset: 0x0001F884
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_time ");
			stringBuilder.Append(" where RuleId=@Id  ");
			stringBuilder.Append("delete from ecb_reboot_rule ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00021714 File Offset: 0x0001F914
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_rule ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0002176C File Offset: 0x0001F96C
		public ecb_reboot_rule GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,RuleName,Ids,LastEditTime,LastEditor from ecb_reboot_rule ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_reboot_rule ecb_reboot_rule = new ecb_reboot_rule();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_reboot_rule result;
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

		// Token: 0x0600024F RID: 591 RVA: 0x0002181C File Offset: 0x0001FA1C
		public ecb_reboot_rule DataRowToModel(DataRow row)
		{
			ecb_reboot_rule ecb_reboot_rule = new ecb_reboot_rule();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_reboot_rule.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_reboot_rule.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_reboot_rule.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["RuleName"] != null;
				if (flag5)
				{
					ecb_reboot_rule.RuleName = row["RuleName"].ToString();
				}
				bool flag6 = row["Ids"] != null;
				if (flag6)
				{
					ecb_reboot_rule.Ids = row["Ids"].ToString();
				}
				bool flag7 = row["LastEditTime"] != null && row["LastEditTime"].ToString() != "";
				if (flag7)
				{
					ecb_reboot_rule.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
				bool flag8 = row["LastEditor"] != null && row["LastEditor"].ToString() != "";
				if (flag8)
				{
					ecb_reboot_rule.LastEditor = new Guid(row["LastEditor"].ToString());
				}
			}
			return ecb_reboot_rule;
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00021A0C File Offset: 0x0001FC0C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,RuleName,Ids,LastEditTime,LastEditor ");
			stringBuilder.Append(" FROM ecb_reboot_rule ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00021A70 File Offset: 0x0001FC70
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,RuleName,Ids,LastEditTime,LastEditor ");
			stringBuilder.Append(" FROM ecb_reboot_rule ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00021B14 File Offset: 0x0001FD14
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_reboot_rule ");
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

		// Token: 0x06000253 RID: 595 RVA: 0x00021B84 File Offset: 0x0001FD84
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_reboot_rule T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00021C50 File Offset: 0x0001FE50
		public bool SubRule(ecb_reboot_rule ecb_reboot_rule, List<ecb_reboot_time> ecb_reboot_time)
		{
			int num = 0;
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
					bool isUpdate = ecb_reboot_rule.IsUpdate;
					if (isUpdate)
					{
						stringBuilder.Clear();
						stringBuilder.Append("update ecb_reboot_rule set ");
						stringBuilder.Append("ColumnId=@ColumnId,");
						stringBuilder.Append("ColumnPath=@ColumnPath,");
						stringBuilder.Append("RuleName=@RuleName,");
						stringBuilder.Append("Ids=@Ids,");
						stringBuilder.Append("LastEditTime=@LastEditTime,");
						stringBuilder.Append("LastEditor=@LastEditor");
						stringBuilder.Append(" where Id=@Id ");
						SqlParameter[] array = new SqlParameter[]
						{
							new SqlParameter("@ColumnId", SqlDbType.Int, 4),
							new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
							new SqlParameter("@RuleName", SqlDbType.NVarChar, 255),
							new SqlParameter("@Ids", SqlDbType.NVarChar, -1),
							new SqlParameter("@LastEditTime", SqlDbType.DateTime),
							new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
							new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
						};
						array[0].Value = ecb_reboot_rule.ColumnId;
						array[1].Value = ecb_reboot_rule.ColumnPath;
						array[2].Value = ecb_reboot_rule.RuleName;
						array[3].Value = ecb_reboot_rule.Ids;
						array[4].Value = ecb_reboot_rule.LastEditTime;
						array[5].Value = ecb_reboot_rule.LastEditor;
						array[6].Value = ecb_reboot_rule.Id;
						ecb_reboot_rule.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
						num = sqlCommand.ExecuteNonQuery();
						sqlCommand.Parameters.Clear();
					}
					else
					{
						stringBuilder.Clear();
						stringBuilder.Append("insert into ecb_reboot_rule(");
						stringBuilder.Append("Id,ColumnId,ColumnPath,RuleName,Ids,LastEditTime,LastEditor)");
						stringBuilder.Append(" values (");
						stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@RuleName,@Ids,@LastEditTime,@LastEditor)");
						SqlParameter[] array2 = new SqlParameter[]
						{
							new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
							new SqlParameter("@ColumnId", SqlDbType.Int, 4),
							new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
							new SqlParameter("@RuleName", SqlDbType.NVarChar, 255),
							new SqlParameter("@Ids", SqlDbType.NVarChar, -1),
							new SqlParameter("@LastEditTime", SqlDbType.DateTime),
							new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16)
						};
						array2[0].Value = ecb_reboot_rule.Id;
						array2[1].Value = ecb_reboot_rule.ColumnId;
						array2[2].Value = ecb_reboot_rule.ColumnPath;
						array2[3].Value = ecb_reboot_rule.RuleName;
						array2[4].Value = ecb_reboot_rule.Ids;
						array2[5].Value = ecb_reboot_rule.LastEditTime;
						array2[6].Value = ecb_reboot_rule.LastEditor;
						ecb_reboot_rule.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
						num = sqlCommand.ExecuteNonQuery();
						sqlCommand.Parameters.Clear();
					}
					bool flag = num > 0;
					if (flag)
					{
						bool flag2 = ecb_reboot_time.Count > 0;
						if (flag2)
						{
							foreach (ecb_reboot_time ecb_reboot_time2 in ecb_reboot_time)
							{
								stringBuilder.Clear();
								bool isUpdate2 = ecb_reboot_time2.IsUpdate;
								if (isUpdate2)
								{
									stringBuilder.Append("update ecb_reboot_time set ");
									stringBuilder.Append("RuleId=@RuleId,");
									stringBuilder.Append("WeekId=@WeekId,");
									stringBuilder.Append("BootTime=@BootTime,");
									stringBuilder.Append("OffTime=@OffTime");
									stringBuilder.Append(" where Id=@Id ");
									SqlParameter[] array3 = new SqlParameter[]
									{
										new SqlParameter("@RuleId", SqlDbType.UniqueIdentifier, 16),
										new SqlParameter("@WeekId", SqlDbType.Int, 4),
										new SqlParameter("@BootTime", SqlDbType.DateTime),
										new SqlParameter("@OffTime", SqlDbType.DateTime),
										new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
									};
									array3[0].Value = ecb_reboot_time2.RuleId;
									array3[1].Value = ecb_reboot_time2.WeekId;
									array3[2].Value = ecb_reboot_time2.BootTime;
									array3[3].Value = ecb_reboot_time2.OffTime;
									array3[4].Value = ecb_reboot_time2.Id;
									ecb_reboot_rule.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
									sqlCommand.ExecuteNonQuery();
									sqlCommand.Parameters.Clear();
								}
								else
								{
									stringBuilder.Append("insert into ecb_reboot_time(");
									stringBuilder.Append("Id,RuleId,WeekId,BootTime,OffTime)");
									stringBuilder.Append(" values (");
									stringBuilder.Append("@Id,@RuleId,@WeekId,@BootTime,@OffTime)");
									SqlParameter[] array4 = new SqlParameter[]
									{
										new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
										new SqlParameter("@RuleId", SqlDbType.UniqueIdentifier, 16),
										new SqlParameter("@WeekId", SqlDbType.Int, 4),
										new SqlParameter("@BootTime", SqlDbType.DateTime),
										new SqlParameter("@OffTime", SqlDbType.DateTime)
									};
									array4[0].Value = Guid.NewGuid();
									array4[1].Value = ecb_reboot_time2.RuleId;
									array4[2].Value = ecb_reboot_time2.WeekId;
									array4[3].Value = ecb_reboot_time2.BootTime;
									array4[4].Value = ecb_reboot_time2.OffTime;
									ecb_reboot_rule.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array4);
									sqlCommand.ExecuteNonQuery();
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

		// Token: 0x06000255 RID: 597 RVA: 0x00022334 File Offset: 0x00020534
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

		// Token: 0x06000256 RID: 598 RVA: 0x000223F0 File Offset: 0x000205F0
		public DataSet GetList(string tabName, string fileName, string strWhere, string orderName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  " + fileName);
			stringBuilder.Append(" FROM " + tabName);
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			bool flag2 = orderName.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" ORDER BY  " + orderName);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0002248C File Offset: 0x0002068C
		public DataSet GetListByPage(string fileName, string tabName, string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by " + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, " + fileName + "  from " + tabName);
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
