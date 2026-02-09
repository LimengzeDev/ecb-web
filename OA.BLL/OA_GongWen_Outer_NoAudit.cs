using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200001F RID: 31
	public class OA_GongWen_Outer_NoAudit
	{
		// Token: 0x06000177 RID: 375 RVA: 0x0001D6EC File Offset: 0x0001B8EC
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_GongWen_Outer_NoAudit");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0001D74C File Offset: 0x0001B94C
		public bool Add(OA_GongWen_Outer_NoAudit model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_GongWen_Outer_NoAudit(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,Title,ReciveNo,ReciveUnit,Content,Creator,CreateTime,IsNeedReceipt,IsAllowForwarding)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@Title,@ReciveNo,@ReciveUnit,@Content,@Creator,@CreateTime,@IsNeedReceipt,@IsAllowForwarding)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Title", SqlDbType.NVarChar, 200),
				new SqlParameter("@ReciveNo", SqlDbType.NVarChar, 150),
				new SqlParameter("@ReciveUnit", SqlDbType.NVarChar, 150),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsNeedReceipt", SqlDbType.Int, 4),
				new SqlParameter("@IsAllowForwarding", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Title;
			array[4].Value = model.ReciveNo;
			array[5].Value = model.ReciveUnit;
			array[6].Value = model.Content;
			array[7].Value = model.Creator;
			array[8].Value = model.CreateTime;
			array[9].Value = model.IsNeedReceipt;
			array[10].Value = model.IsAllowForwarding;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0001D928 File Offset: 0x0001BB28
		public bool Update(OA_GongWen_Outer_NoAudit model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_GongWen_Outer_NoAudit set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Title=@Title,");
			stringBuilder.Append("ReciveNo=@ReciveNo,");
			stringBuilder.Append("ReciveUnit=@ReciveUnit,");
			stringBuilder.Append("Content=@Content,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("IsNeedReceipt=@IsNeedReceipt,");
			stringBuilder.Append("IsAllowForwarding=@IsAllowForwarding");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Title", SqlDbType.NVarChar, 200),
				new SqlParameter("@ReciveNo", SqlDbType.NVarChar, 150),
				new SqlParameter("@ReciveUnit", SqlDbType.NVarChar, 150),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsNeedReceipt", SqlDbType.Int, 4),
				new SqlParameter("@IsAllowForwarding", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Title;
			array[3].Value = model.ReciveNo;
			array[4].Value = model.ReciveUnit;
			array[5].Value = model.Content;
			array[6].Value = model.Creator;
			array[7].Value = model.CreateTime;
			array[8].Value = model.IsNeedReceipt;
			array[9].Value = model.IsAllowForwarding;
			array[10].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0001DB64 File Offset: 0x0001BD64
		public bool Delete(Guid Id)
		{
			int num = 0;
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction(IsolationLevel.Serializable);
				sqlCommand.Transaction = sqlTransaction;
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16)
					};
					array[0].Value = Id;
					stringBuilder.Clear();
					stringBuilder.Append("delete from OA_GongWen_Outer_NoAudit_View ");
					stringBuilder.Append(" where GongWenId=@GongWenId ");
					OA_GongWen_Outer_NoAudit.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num += sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					stringBuilder.Clear();
					stringBuilder.Append("delete from OA_GongWen_Outer_NoAudit_Files ");
					stringBuilder.Append(" where GongWenId=@GongWenId ");
					OA_GongWen_Outer_NoAudit.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num += sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					stringBuilder.Clear();
					stringBuilder.Append("delete from OA_GongWen_Outer_NoAudit ");
					stringBuilder.Append(" where Id=@Id ");
					SqlParameter[] array2 = new SqlParameter[]
					{
						new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
					};
					array2[0].Value = Id;
					OA_GongWen_Outer_NoAudit.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
					num += sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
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

		// Token: 0x0600017B RID: 379 RVA: 0x0001DD6C File Offset: 0x0001BF6C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_Outer_NoAudit ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0001DDB8 File Offset: 0x0001BFB8
		public OA_GongWen_Outer_NoAudit GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,Title,ReciveNo,ReciveUnit,Content,Creator,CreateTime,IsNeedReceipt,IsAllowForwarding from OA_GongWen_Outer_NoAudit ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new OA_GongWen_Outer_NoAudit();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0001DE58 File Offset: 0x0001C058
		public OA_GongWen_Outer_NoAudit DataRowToModel(DataRow row)
		{
			OA_GongWen_Outer_NoAudit oa_GongWen_Outer_NoAudit = new OA_GongWen_Outer_NoAudit();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					oa_GongWen_Outer_NoAudit.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Title"] != null)
				{
					oa_GongWen_Outer_NoAudit.Title = row["Title"].ToString();
				}
				if (row["ReciveNo"] != null)
				{
					oa_GongWen_Outer_NoAudit.ReciveNo = row["ReciveNo"].ToString();
				}
				if (row["ReciveUnit"] != null)
				{
					oa_GongWen_Outer_NoAudit.ReciveUnit = row["ReciveUnit"].ToString();
				}
				if (row["Content"] != null)
				{
					oa_GongWen_Outer_NoAudit.Content = row["Content"].ToString();
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				if (row["IsNeedReceipt"] != null && row["IsNeedReceipt"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit.IsNeedReceipt = int.Parse(row["IsNeedReceipt"].ToString());
				}
				if (row["IsAllowForwarding"] != null && row["IsAllowForwarding"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit.IsAllowForwarding = int.Parse(row["IsAllowForwarding"].ToString());
				}
			}
			return oa_GongWen_Outer_NoAudit;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0001E0BC File Offset: 0x0001C2BC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Title,ReciveNo,ReciveUnit,Content,Creator,CreateTime,IsNeedReceipt,IsAllowForwarding ");
			stringBuilder.Append(" FROM OA_GongWen_Outer_NoAudit ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0001E118 File Offset: 0x0001C318
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,Title,ReciveNo,ReciveUnit,Content,Creator,CreateTime,IsNeedReceipt,IsAllowForwarding ");
			stringBuilder.Append(" FROM OA_GongWen_Outer_NoAudit ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0001E1B0 File Offset: 0x0001C3B0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_GongWen_Outer_NoAudit ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0001E20C File Offset: 0x0001C40C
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
			stringBuilder.Append(")AS Row, T.*  from OA_GongWen_Outer_NoAudit T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0001E2C0 File Offset: 0x0001C4C0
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

		// Token: 0x06000183 RID: 387 RVA: 0x0001E348 File Offset: 0x0001C548
		public bool Exists(Guid Id, string GongWenNo, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_GongWen_Outer_NoAudit");
			stringBuilder.Append(" where Id!=@Id and ReciveNo=@ReciveNo and ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ReciveNo", SqlDbType.NVarChar, 500),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			array[1].Value = GongWenNo;
			array[2].Value = ColumnId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0001E3E4 File Offset: 0x0001C5E4
		public bool Add(OA_GongWen_Outer_NoAudit model, List<OA_GongWen_Outer_NoAudit_View> viewers, List<OA_GongWen_Outer_NoAudit_Files> files)
		{
			int num = 0;
			new OA_GongWen_Outer_Files();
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
					stringBuilder.Clear();
					stringBuilder.Append("insert into OA_GongWen_Outer_NoAudit(");
					stringBuilder.Append("Id,ColumnId,ColumnPath,Title,ReciveNo,ReciveUnit,Content,Creator,CreateTime,IsNeedReceipt,IsAllowForwarding)");
					stringBuilder.Append(" values (");
					stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@Title,@ReciveNo,@ReciveUnit,@Content,@Creator,@CreateTime,@IsNeedReceipt,@IsAllowForwarding)");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
						new SqlParameter("@Title", SqlDbType.NVarChar, 200),
						new SqlParameter("@ReciveNo", SqlDbType.NVarChar, 150),
						new SqlParameter("@ReciveUnit", SqlDbType.NVarChar, 150),
						new SqlParameter("@Content", SqlDbType.NVarChar, -1),
						new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@CreateTime", SqlDbType.DateTime),
						new SqlParameter("@IsNeedReceipt", SqlDbType.Int, 4),
						new SqlParameter("@IsAllowForwarding", SqlDbType.Int, 4)
					};
					array[0].Value = (model.Id = Guid.NewGuid());
					array[1].Value = model.ColumnId;
					array[2].Value = model.ColumnPath;
					array[3].Value = model.Title;
					array[4].Value = model.ReciveNo;
					array[5].Value = model.ReciveUnit;
					array[6].Value = model.Content;
					array[7].Value = model.Creator;
					array[8].Value = model.CreateTime;
					array[9].Value = model.IsNeedReceipt;
					array[10].Value = model.IsAllowForwarding;
					OA_GongWen_Outer_NoAudit.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0)
					{
						if (viewers.Count > 0)
						{
							foreach (OA_GongWen_Outer_NoAudit_View oa_GongWen_Outer_NoAudit_View in viewers)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_Outer_NoAudit_View(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,Viewer,Mark,UpdateTime,CreatTime,Creator,IsRead,ReadTime)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@Viewer,@Mark,@UpdateTime,@CreatTime,@Creator,@IsRead,@ReadTime)");
								SqlParameter[] array2 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
									new SqlParameter("@UpdateTime", SqlDbType.DateTime),
									new SqlParameter("@CreatTime", SqlDbType.DateTime),
									new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@IsRead", SqlDbType.Int, 4),
									new SqlParameter("@ReadTime", SqlDbType.DateTime)
								};
								array2[0].Value = (oa_GongWen_Outer_NoAudit_View.Id = Guid.NewGuid());
								array2[1].Value = oa_GongWen_Outer_NoAudit_View.ColumnId;
								array2[2].Value = oa_GongWen_Outer_NoAudit_View.ColumnPath;
								array2[3].Value = model.Id;
								array2[4].Value = oa_GongWen_Outer_NoAudit_View.Viewer;
								array2[5].Value = oa_GongWen_Outer_NoAudit_View.Mark;
								array2[6].Value = oa_GongWen_Outer_NoAudit_View.UpdateTime;
								array2[7].Value = oa_GongWen_Outer_NoAudit_View.CreatTime;
								array2[8].Value = oa_GongWen_Outer_NoAudit_View.Creator;
								array2[9].Value = oa_GongWen_Outer_NoAudit_View.IsRead;
								array2[10].Value = oa_GongWen_Outer_NoAudit_View.ReadTime;
								OA_GongWen_Outer_NoAudit.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
						if (files.Count > 0)
						{
							foreach (OA_GongWen_Outer_NoAudit_Files oa_GongWen_Outer_NoAudit_Files in files)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_Outer_NoAudit_Files(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,CreateTime,CreateUser)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@FileName,@FilePath,@CreateTime,@CreateUser)");
								SqlParameter[] array3 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@FileName", SqlDbType.NVarChar, 200),
									new SqlParameter("@FilePath", SqlDbType.NVarChar, 500),
									new SqlParameter("@CreateTime", SqlDbType.DateTime),
									new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16)
								};
								array3[0].Value = (oa_GongWen_Outer_NoAudit_Files.Id = Guid.NewGuid());
								array3[1].Value = oa_GongWen_Outer_NoAudit_Files.ColumnId;
								array3[2].Value = oa_GongWen_Outer_NoAudit_Files.ColumnPath;
								array3[3].Value = model.Id;
								array3[4].Value = oa_GongWen_Outer_NoAudit_Files.FileName;
								array3[5].Value = oa_GongWen_Outer_NoAudit_Files.FilePath;
								array3[6].Value = oa_GongWen_Outer_NoAudit_Files.CreateTime;
								array3[7].Value = oa_GongWen_Outer_NoAudit_Files.CreateUser;
								OA_GongWen_Outer_NoAudit.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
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

		// Token: 0x06000185 RID: 389 RVA: 0x0001EB4C File Offset: 0x0001CD4C
		public bool Update(OA_GongWen_Outer_NoAudit model, List<OA_GongWen_Outer_NoAudit_View> viewers, List<OA_GongWen_Outer_NoAudit_Files> files)
		{
			int num = 0;
			OA_GongWen_Outer_NoAudit_Files oa_GongWen_Outer_NoAudit_Files = new OA_GongWen_Outer_NoAudit_Files();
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
					stringBuilder.Clear();
					stringBuilder.Append("update OA_GongWen_Outer_NoAudit set ");
					stringBuilder.Append("ColumnId=@ColumnId,");
					stringBuilder.Append("ColumnPath=@ColumnPath,");
					stringBuilder.Append("Title=@Title,");
					stringBuilder.Append("ReciveNo=@ReciveNo,");
					stringBuilder.Append("ReciveUnit=@ReciveUnit,");
					stringBuilder.Append("Content=@Content,");
					stringBuilder.Append("Creator=@Creator,");
					stringBuilder.Append("CreateTime=@CreateTime,");
					stringBuilder.Append("IsNeedReceipt=@IsNeedReceipt,");
					stringBuilder.Append("IsAllowForwarding=@IsAllowForwarding");
					stringBuilder.Append(" where Id=@Id ");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
						new SqlParameter("@Title", SqlDbType.NVarChar, 200),
						new SqlParameter("@ReciveNo", SqlDbType.NVarChar, 150),
						new SqlParameter("@ReciveUnit", SqlDbType.NVarChar, 150),
						new SqlParameter("@Content", SqlDbType.NVarChar, -1),
						new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@CreateTime", SqlDbType.DateTime),
						new SqlParameter("@IsNeedReceipt", SqlDbType.Int, 4),
						new SqlParameter("@IsAllowForwarding", SqlDbType.Int, 4),
						new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
					};
					array[0].Value = model.ColumnId;
					array[1].Value = model.ColumnPath;
					array[2].Value = model.Title;
					array[3].Value = model.ReciveNo;
					array[4].Value = model.ReciveUnit;
					array[5].Value = model.Content;
					array[6].Value = model.Creator;
					array[7].Value = model.CreateTime;
					array[8].Value = model.IsNeedReceipt;
					array[9].Value = model.IsAllowForwarding;
					array[10].Value = model.Id;
					OA_GongWen_Outer_NoAudit.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0)
					{
						if (viewers.Count > 0)
						{
							List<OA_GongWen_Outer_NoAudit_View> list = new List<OA_GongWen_Outer_NoAudit_View>();
							foreach (OA_GongWen_Outer_NoAudit_View oa_GongWen_Outer_NoAudit_View in viewers)
							{
								stringBuilder.Clear();
								stringBuilder.Append("select count(1) FROM OA_GongWen_Outer_NoAudit_View where GongWenId=@GongWenId and Viewer=@Viewer");
								SqlParameter[] array2 = new SqlParameter[]
								{
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16)
								};
								array2[0].Value = model.Id;
								array2[1].Value = oa_GongWen_Outer_NoAudit_View.Viewer;
								OA_GongWen_Outer_NoAudit.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
								object obj = sqlCommand.ExecuteScalar();
								sqlCommand.Parameters.Clear();
								int num2 = 0;
								if (obj != null)
								{
									num2 = Convert.ToInt32(obj);
								}
								if (num2 == 0)
								{
									list.Add(oa_GongWen_Outer_NoAudit_View);
									stringBuilder.Clear();
									stringBuilder.Append("insert into OA_GongWen_Outer_NoAudit_View(");
									stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,Viewer,Mark,UpdateTime,CreatTime,Creator,IsRead,ReadTime)");
									stringBuilder.Append(" values (");
									stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@Viewer,@Mark,@UpdateTime,@CreatTime,@Creator,@IsRead,@ReadTime)");
									SqlParameter[] array3 = new SqlParameter[]
									{
										new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
										new SqlParameter("@ColumnId", SqlDbType.Int, 4),
										new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
										new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
										new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
										new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
										new SqlParameter("@UpdateTime", SqlDbType.DateTime),
										new SqlParameter("@CreatTime", SqlDbType.DateTime),
										new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
										new SqlParameter("@IsRead", SqlDbType.Int, 4),
										new SqlParameter("@ReadTime", SqlDbType.DateTime)
									};
									array3[0].Value = (oa_GongWen_Outer_NoAudit_View.Id = Guid.NewGuid());
									array3[1].Value = oa_GongWen_Outer_NoAudit_View.ColumnId;
									array3[2].Value = oa_GongWen_Outer_NoAudit_View.ColumnPath;
									array3[3].Value = model.Id;
									array3[4].Value = oa_GongWen_Outer_NoAudit_View.Viewer;
									array3[5].Value = oa_GongWen_Outer_NoAudit_View.Mark;
									array3[6].Value = oa_GongWen_Outer_NoAudit_View.UpdateTime;
									array3[7].Value = oa_GongWen_Outer_NoAudit_View.CreatTime;
									array3[8].Value = oa_GongWen_Outer_NoAudit_View.Creator;
									array3[9].Value = oa_GongWen_Outer_NoAudit_View.IsRead;
									array3[10].Value = oa_GongWen_Outer_NoAudit_View.ReadTime;
									OA_GongWen_Outer_NoAudit.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
									sqlCommand.ExecuteNonQuery();
									sqlCommand.Parameters.Clear();
								}
							}
							viewers = list;
						}
						new List<OA_GongWen_Outer_NoAudit_Files>();
						stringBuilder.Clear();
						stringBuilder.Append("select Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,CreateTime,CreateUser from OA_GongWen_Outer_NoAudit_Files ");
						stringBuilder.Append(" where GongWenId=@GongWenId");
						SqlParameter[] array4 = new SqlParameter[]
						{
							new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16)
						};
						array4[0].Value = model.Id;
						OA_GongWen_Outer_NoAudit.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array4);
						SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
						DataSet dataSet = new DataSet();
						sqlDataAdapter.Fill(dataSet, "ds");
						sqlCommand.Parameters.Clear();
						if (dataSet.Tables[0].Rows.Count > 0)
						{
							List<string> list2 = new List<string>();
							foreach (object obj2 in dataSet.Tables[0].Rows)
							{
								DataRow row = (DataRow)obj2;
								OA_GongWen_Outer_NoAudit_Files model_file = oa_GongWen_Outer_NoAudit_Files.DataRowToModel(row);
								OA_GongWen_Outer_NoAudit_Files oa_GongWen_Outer_NoAudit_Files2 = files.Find((OA_GongWen_Outer_NoAudit_Files r) => r.FilePath == model_file.FilePath);
								if (oa_GongWen_Outer_NoAudit_Files2 != null)
								{
									list2.Add("'" + model_file.Id + "'");
									files.Remove(oa_GongWen_Outer_NoAudit_Files2);
								}
							}
							stringBuilder.Clear();
							stringBuilder.Append("delete from OA_GongWen_Outer_NoAudit_Files ");
							stringBuilder.Append(" where GongWenId='" + model.Id + "'");
							if (list2.Count > 0)
							{
								stringBuilder.Append(" and Id not in (" + string.Join(",", list2) + ")");
							}
							OA_GongWen_Outer_NoAudit.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), null);
							sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
						}
						if (files.Count > 0)
						{
							foreach (OA_GongWen_Outer_NoAudit_Files oa_GongWen_Outer_NoAudit_Files3 in files)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_Outer_NoAudit_Files(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,CreateTime,CreateUser)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@FileName,@FilePath,@CreateTime,@CreateUser)");
								SqlParameter[] array5 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@FileName", SqlDbType.NVarChar, 200),
									new SqlParameter("@FilePath", SqlDbType.NVarChar, 500),
									new SqlParameter("@CreateTime", SqlDbType.DateTime),
									new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16)
								};
								array5[0].Value = (oa_GongWen_Outer_NoAudit_Files3.Id = Guid.NewGuid());
								array5[1].Value = oa_GongWen_Outer_NoAudit_Files3.ColumnId;
								array5[2].Value = oa_GongWen_Outer_NoAudit_Files3.ColumnPath;
								array5[3].Value = model.Id;
								array5[4].Value = oa_GongWen_Outer_NoAudit_Files3.FileName;
								array5[5].Value = oa_GongWen_Outer_NoAudit_Files3.FilePath;
								array5[6].Value = oa_GongWen_Outer_NoAudit_Files3.CreateTime;
								array5[7].Value = oa_GongWen_Outer_NoAudit_Files3.CreateUser;
								OA_GongWen_Outer_NoAudit.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array5);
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
	}
}
