using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200001D RID: 29
	public class OA_GongWen_Outer
	{
		// Token: 0x0600015A RID: 346 RVA: 0x0001A0D4 File Offset: 0x000182D4
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_GongWen_Outer");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0001A134 File Offset: 0x00018334
		public bool Add(OA_GongWen_Outer model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_GongWen_Outer(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,Title,ReciveNo,ReciveUnit,Creator,CreateTime,Mark,Node)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@Title,@ReciveNo,@ReciveUnit,@Creator,@CreateTime,@Mark,@Node)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Title", SqlDbType.NVarChar, 200),
				new SqlParameter("@ReciveNo", SqlDbType.NVarChar, 150),
				new SqlParameter("@ReciveUnit", SqlDbType.NVarChar, 150),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
				new SqlParameter("@Node", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Title;
			array[4].Value = model.ReciveNo;
			array[5].Value = model.ReciveUnit;
			array[6].Value = Guid.NewGuid();
			array[7].Value = model.CreateTime;
			array[8].Value = model.Mark;
			array[9].Value = model.Node;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0001A2F0 File Offset: 0x000184F0
		public bool Update(OA_GongWen_Outer model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_GongWen_Outer set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Title=@Title,");
			stringBuilder.Append("ReciveNo=@ReciveNo,");
			stringBuilder.Append("ReciveUnit=@ReciveUnit,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("Mark=@Mark,");
			stringBuilder.Append("Node=@Node");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Title", SqlDbType.NVarChar, 200),
				new SqlParameter("@ReciveNo", SqlDbType.NVarChar, 150),
				new SqlParameter("@ReciveUnit", SqlDbType.NVarChar, 150),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
				new SqlParameter("@Node", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Title;
			array[3].Value = model.ReciveNo;
			array[4].Value = model.ReciveUnit;
			array[5].Value = model.Creator;
			array[6].Value = model.CreateTime;
			array[7].Value = model.Mark;
			array[8].Value = model.Node;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0001A500 File Offset: 0x00018700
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
					stringBuilder.Append("delete from OA_GongWen_Outer_View ");
					stringBuilder.Append(" where GongWenId=@GongWenId ");
					OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num += sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					stringBuilder.Clear();
					stringBuilder.Append("delete from OA_GongWen_Outer_Files ");
					stringBuilder.Append(" where GongWenId=@GongWenId ");
					OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num += sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					stringBuilder.Clear();
					stringBuilder.Append("delete from OA_GongWen_Outer ");
					stringBuilder.Append(" where Id=@Id ");
					SqlParameter[] array2 = new SqlParameter[]
					{
						new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
					};
					array2[0].Value = Id;
					OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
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

		// Token: 0x0600015E RID: 350 RVA: 0x0001A708 File Offset: 0x00018908
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_Outer ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0001A754 File Offset: 0x00018954
		public OA_GongWen_Outer GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,Title,ReciveNo,ReciveUnit,Creator,CreateTime,Mark,Node from OA_GongWen_Outer ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new OA_GongWen_Outer();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0001A7F4 File Offset: 0x000189F4
		public OA_GongWen_Outer DataRowToModel(DataRow row)
		{
			OA_GongWen_Outer oa_GongWen_Outer = new OA_GongWen_Outer();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_GongWen_Outer.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					oa_GongWen_Outer.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					oa_GongWen_Outer.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Title"] != null)
				{
					oa_GongWen_Outer.Title = row["Title"].ToString();
				}
				if (row["ReciveNo"] != null)
				{
					oa_GongWen_Outer.ReciveNo = row["ReciveNo"].ToString();
				}
				if (row["ReciveUnit"] != null)
				{
					oa_GongWen_Outer.ReciveUnit = row["ReciveUnit"].ToString();
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					oa_GongWen_Outer.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_GongWen_Outer.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				if (row["Mark"] != null)
				{
					oa_GongWen_Outer.Mark = row["Mark"].ToString();
				}
				if (row["Node"] != null && row["Node"].ToString() != "")
				{
					oa_GongWen_Outer.Node = int.Parse(row["Node"].ToString());
				}
			}
			return oa_GongWen_Outer;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0001AA14 File Offset: 0x00018C14
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Title,ReciveNo,ReciveUnit,Creator,CreateTime,Mark,Node ");
			stringBuilder.Append(" FROM OA_GongWen_Outer ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0001AA70 File Offset: 0x00018C70
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,Title,ReciveNo,ReciveUnit,Creator,CreateTime,Mark,Node ");
			stringBuilder.Append(" FROM OA_GongWen_Outer ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0001AB08 File Offset: 0x00018D08
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_GongWen_Outer ");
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

		// Token: 0x06000164 RID: 356 RVA: 0x0001AB64 File Offset: 0x00018D64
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
			stringBuilder.Append(")AS Row, T.*  from OA_GongWen_Outer T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0001AC18 File Offset: 0x00018E18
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

		// Token: 0x06000166 RID: 358 RVA: 0x0001ACA0 File Offset: 0x00018EA0
		public bool Exists(Guid Id, string GongWenNo, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_GongWen_Outer");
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

		// Token: 0x06000167 RID: 359 RVA: 0x0001AD3C File Offset: 0x00018F3C
		public bool Add(OA_GongWen_Outer model, List<OA_GongWen_Outer_View> viewers, List<OA_GongWen_Outer_Files> files)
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
					stringBuilder.Append("insert into OA_GongWen_Outer(");
					stringBuilder.Append("Id,ColumnId,ColumnPath,Title,ReciveNo,ReciveUnit,Creator,CreateTime,Mark,Node)");
					stringBuilder.Append(" values (");
					stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@Title,@ReciveNo,@ReciveUnit,@Creator,@CreateTime,@Mark,@Node)");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
						new SqlParameter("@Title", SqlDbType.NVarChar, 200),
						new SqlParameter("@ReciveNo", SqlDbType.NVarChar, 150),
						new SqlParameter("@ReciveUnit", SqlDbType.NVarChar, 150),
						new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@CreateTime", SqlDbType.DateTime),
						new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
						new SqlParameter("@Node", SqlDbType.Int, 4)
					};
					array[0].Value = (model.Id = Guid.NewGuid());
					array[1].Value = model.ColumnId;
					array[2].Value = model.ColumnPath;
					array[3].Value = model.Title;
					array[4].Value = model.ReciveNo;
					array[5].Value = model.ReciveUnit;
					array[6].Value = model.Creator;
					array[7].Value = model.CreateTime;
					array[8].Value = model.Mark;
					array[9].Value = model.Node;
					OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0)
					{
						if (viewers.Count > 0)
						{
							foreach (OA_GongWen_Outer_View oa_GongWen_Outer_View in viewers)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_Outer_View(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,JZMark,FJZMark,UpdateTime,CreatTime,Creator,IsRead,ReadTime,Node)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@Viewer,@ViewerType,@Mark,@JZMark,@FJZMark,@UpdateTime,@CreatTime,@Creator,@IsRead,@ReadTime,@Node)");
								SqlParameter[] array2 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
									new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
									new SqlParameter("@JZMark", SqlDbType.NVarChar, 2000),
									new SqlParameter("@FJZMark", SqlDbType.NVarChar, 2000),
									new SqlParameter("@UpdateTime", SqlDbType.DateTime),
									new SqlParameter("@CreatTime", SqlDbType.DateTime),
									new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@IsRead", SqlDbType.Int, 4),
									new SqlParameter("@ReadTime", SqlDbType.DateTime),
									new SqlParameter("@Node", SqlDbType.Int, 4)
								};
								array2[0].Value = (oa_GongWen_Outer_View.Id = Guid.NewGuid());
								array2[1].Value = oa_GongWen_Outer_View.ColumnId;
								array2[2].Value = oa_GongWen_Outer_View.ColumnPath;
								array2[3].Value = model.Id;
								array2[4].Value = oa_GongWen_Outer_View.Viewer;
								array2[5].Value = oa_GongWen_Outer_View.ViewerType;
								array2[6].Value = oa_GongWen_Outer_View.Mark;
								array2[7].Value = oa_GongWen_Outer_View.JZMark;
								array2[8].Value = oa_GongWen_Outer_View.FJZMark;
								array2[9].Value = oa_GongWen_Outer_View.UpdateTime;
								array2[10].Value = model.CreateTime;
								array2[11].Value = model.Creator;
								array2[12].Value = oa_GongWen_Outer_View.IsRead;
								array2[13].Value = oa_GongWen_Outer_View.ReadTime;
								array2[14].Value = oa_GongWen_Outer_View.Node;
								OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
						if (files.Count > 0)
						{
							foreach (OA_GongWen_Outer_Files oa_GongWen_Outer_Files in files)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_Outer_Files(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,CreateTime,CreateUser,Node)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@FileName,@FilePath,@CreateTime,@CreateUser,@Node)");
								SqlParameter[] array3 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@FileName", SqlDbType.NVarChar, 200),
									new SqlParameter("@FilePath", SqlDbType.NVarChar, 500),
									new SqlParameter("@CreateTime", SqlDbType.DateTime),
									new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Node", SqlDbType.Int, 4)
								};
								array3[0].Value = (oa_GongWen_Outer_Files.Id = Guid.NewGuid());
								array3[1].Value = oa_GongWen_Outer_Files.ColumnId;
								array3[2].Value = oa_GongWen_Outer_Files.ColumnPath;
								array3[3].Value = model.Id;
								array3[4].Value = oa_GongWen_Outer_Files.FileName;
								array3[5].Value = oa_GongWen_Outer_Files.FilePath;
								array3[6].Value = oa_GongWen_Outer_Files.CreateTime;
								array3[7].Value = oa_GongWen_Outer_Files.CreateUser;
								array3[8].Value = oa_GongWen_Outer_Files.Node;
								OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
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

		// Token: 0x06000168 RID: 360 RVA: 0x0001B53C File Offset: 0x0001973C
		public bool Update(OA_GongWen_Outer model, List<OA_GongWen_Outer_View> viewers, List<OA_GongWen_Outer_Files> files)
		{
			int num = 0;
			OA_GongWen_Outer_Files oa_GongWen_Outer_Files = new OA_GongWen_Outer_Files();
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
					stringBuilder.Append("update OA_GongWen_Outer set ");
					stringBuilder.Append("ColumnId=@ColumnId,");
					stringBuilder.Append("ColumnPath=@ColumnPath,");
					stringBuilder.Append("Title=@Title,");
					stringBuilder.Append("ReciveNo=@ReciveNo,");
					stringBuilder.Append("ReciveUnit=@ReciveUnit,");
					stringBuilder.Append("Creator=@Creator,");
					stringBuilder.Append("CreateTime=@CreateTime,");
					stringBuilder.Append("Mark=@Mark,");
					stringBuilder.Append("Node=@Node");
					stringBuilder.Append(" where Id=@Id ");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
						new SqlParameter("@Title", SqlDbType.NVarChar, 200),
						new SqlParameter("@ReciveNo", SqlDbType.NVarChar, 150),
						new SqlParameter("@ReciveUnit", SqlDbType.NVarChar, 150),
						new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@CreateTime", SqlDbType.DateTime),
						new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
						new SqlParameter("@Node", SqlDbType.Int, 4),
						new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
					};
					array[0].Value = model.ColumnId;
					array[1].Value = model.ColumnPath;
					array[2].Value = model.Title;
					array[3].Value = model.ReciveNo;
					array[4].Value = model.ReciveUnit;
					array[5].Value = model.Creator;
					array[6].Value = model.CreateTime;
					array[7].Value = model.Mark;
					array[8].Value = model.Node;
					array[9].Value = model.Id;
					OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0)
					{
						if (viewers.Count > 0)
						{
							stringBuilder.Clear();
							stringBuilder.Append("delete from OA_GongWen_Outer_View where GongWenId=@GongWenId and Node=@Node");
							SqlParameter[] array2 = new SqlParameter[]
							{
								new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
								new SqlParameter("@Node", SqlDbType.Int)
							};
							array2[0].Value = model.Id;
							array2[1].Value = 1;
							OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
							num = sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
							foreach (OA_GongWen_Outer_View oa_GongWen_Outer_View in viewers)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_Outer_View(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,JZMark,FJZMark,UpdateTime,CreatTime,Creator,IsRead,ReadTime,Node)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@Viewer,@ViewerType,@Mark,@JZMark,@FJZMark,@UpdateTime,@CreatTime,@Creator,@IsRead,@ReadTime,@Node)");
								SqlParameter[] array3 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
									new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
									new SqlParameter("@JZMark", SqlDbType.NVarChar, 2000),
									new SqlParameter("@FJZMark", SqlDbType.NVarChar, 2000),
									new SqlParameter("@UpdateTime", SqlDbType.DateTime),
									new SqlParameter("@CreatTime", SqlDbType.DateTime),
									new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@IsRead", SqlDbType.Int, 4),
									new SqlParameter("@ReadTime", SqlDbType.DateTime),
									new SqlParameter("@Node", SqlDbType.Int, 4)
								};
								array3[0].Value = (oa_GongWen_Outer_View.Id = Guid.NewGuid());
								array3[1].Value = oa_GongWen_Outer_View.ColumnId;
								array3[2].Value = oa_GongWen_Outer_View.ColumnPath;
								array3[3].Value = model.Id;
								array3[4].Value = oa_GongWen_Outer_View.Viewer;
								array3[5].Value = oa_GongWen_Outer_View.ViewerType;
								array3[6].Value = oa_GongWen_Outer_View.Mark;
								array3[7].Value = oa_GongWen_Outer_View.JZMark;
								array3[8].Value = oa_GongWen_Outer_View.FJZMark;
								array3[9].Value = oa_GongWen_Outer_View.UpdateTime;
								array3[10].Value = model.CreateTime;
								array3[11].Value = model.Creator;
								array3[12].Value = oa_GongWen_Outer_View.IsRead;
								array3[13].Value = oa_GongWen_Outer_View.ReadTime;
								array3[14].Value = oa_GongWen_Outer_View.Node;
								OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
						new List<OA_GongWen_Files_New>();
						stringBuilder.Clear();
						stringBuilder.Append("select Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,CreateTime,CreateUser,Node from OA_GongWen_Outer_Files ");
						stringBuilder.Append(" where GongWenId=@GongWenId");
						SqlParameter[] array4 = new SqlParameter[]
						{
							new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16)
						};
						array4[0].Value = model.Id;
						OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array4);
						SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
						DataSet dataSet = new DataSet();
						sqlDataAdapter.Fill(dataSet, "ds");
						sqlCommand.Parameters.Clear();
						if (dataSet.Tables[0].Rows.Count > 0)
						{
							List<string> list = new List<string>();
							foreach (object obj in dataSet.Tables[0].Rows)
							{
								DataRow row = (DataRow)obj;
								OA_GongWen_Outer_Files model_file = oa_GongWen_Outer_Files.DataRowToModel(row);
								OA_GongWen_Outer_Files oa_GongWen_Outer_Files2 = files.Find((OA_GongWen_Outer_Files r) => r.FilePath == model_file.FilePath);
								if (oa_GongWen_Outer_Files2 != null)
								{
									list.Add("'" + model_file.Id + "'");
									files.Remove(oa_GongWen_Outer_Files2);
								}
							}
							stringBuilder.Clear();
							stringBuilder.Append("delete from OA_GongWen_Outer_Files ");
							stringBuilder.Append(" where GongWenId='" + model.Id + "'");
							if (list.Count > 0)
							{
								stringBuilder.Append(" and Id not in (" + string.Join(",", list) + ")");
							}
							OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), null);
							sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
						}
						if (files.Count > 0)
						{
							foreach (OA_GongWen_Outer_Files oa_GongWen_Outer_Files3 in files)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_Outer_Files(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,CreateTime,CreateUser,Node)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@FileName,@FilePath,@CreateTime,@CreateUser,@Node)");
								SqlParameter[] array5 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@FileName", SqlDbType.NVarChar, 200),
									new SqlParameter("@FilePath", SqlDbType.NVarChar, 500),
									new SqlParameter("@CreateTime", SqlDbType.DateTime),
									new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Node", SqlDbType.Int, 4)
								};
								array5[0].Value = (oa_GongWen_Outer_Files3.Id = Guid.NewGuid());
								array5[1].Value = oa_GongWen_Outer_Files3.ColumnId;
								array5[2].Value = oa_GongWen_Outer_Files3.ColumnPath;
								array5[3].Value = model.Id;
								array5[4].Value = oa_GongWen_Outer_Files3.FileName;
								array5[5].Value = oa_GongWen_Outer_Files3.FilePath;
								array5[6].Value = oa_GongWen_Outer_Files3.CreateTime;
								array5[7].Value = oa_GongWen_Outer_Files3.CreateUser;
								array5[8].Value = oa_GongWen_Outer_Files3.Node;
								OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array5);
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

		// Token: 0x06000169 RID: 361 RVA: 0x0001C018 File Offset: 0x0001A218
		public bool MoveNext(OA_GongWen_Outer model, OA_GongWen_Outer_View currentViewer, List<OA_GongWen_Outer_View> nextViewers, List<OA_GongWen_Outer_Files> files)
		{
			int num = 0;
			OA_GongWen_Outer_Files oa_GongWen_Outer_Files = new OA_GongWen_Outer_Files();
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
					stringBuilder.Append("update OA_GongWen_Outer set ");
					stringBuilder.Append("ColumnId=@ColumnId,");
					stringBuilder.Append("ColumnPath=@ColumnPath,");
					stringBuilder.Append("Title=@Title,");
					stringBuilder.Append("ReciveNo=@ReciveNo,");
					stringBuilder.Append("ReciveUnit=@ReciveUnit,");
					stringBuilder.Append("Creator=@Creator,");
					stringBuilder.Append("CreateTime=@CreateTime,");
					stringBuilder.Append("Mark=@Mark,");
					stringBuilder.Append("Node=@Node");
					stringBuilder.Append(" where Id=@Id ");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
						new SqlParameter("@Title", SqlDbType.NVarChar, 200),
						new SqlParameter("@ReciveNo", SqlDbType.NVarChar, 150),
						new SqlParameter("@ReciveUnit", SqlDbType.NVarChar, 150),
						new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@CreateTime", SqlDbType.DateTime),
						new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
						new SqlParameter("@Node", SqlDbType.Int, 4),
						new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
					};
					array[0].Value = model.ColumnId;
					array[1].Value = model.ColumnPath;
					array[2].Value = model.Title;
					array[3].Value = model.ReciveNo;
					array[4].Value = model.ReciveUnit;
					array[5].Value = model.Creator;
					array[6].Value = model.CreateTime;
					array[7].Value = model.Mark;
					array[8].Value = model.Node;
					array[9].Value = model.Id;
					OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0)
					{
						if (currentViewer != null)
						{
							stringBuilder.Clear();
							stringBuilder.Append("update OA_GongWen_Outer_View set ");
							stringBuilder.Append("ColumnId=@ColumnId,");
							stringBuilder.Append("ColumnPath=@ColumnPath,");
							stringBuilder.Append("GongWenId=@GongWenId,");
							stringBuilder.Append("Viewer=@Viewer,");
							stringBuilder.Append("ViewerType=@ViewerType,");
							stringBuilder.Append("Mark=@Mark,");
							stringBuilder.Append("JZMark=@JZMark,");
							stringBuilder.Append("FJZMark=@FJZMark,");
							stringBuilder.Append("UpdateTime=@UpdateTime,");
							stringBuilder.Append("CreatTime=@CreatTime,");
							stringBuilder.Append("Creator=@Creator,");
							stringBuilder.Append("IsRead=@IsRead,");
							stringBuilder.Append("ReadTime=@ReadTime,");
							stringBuilder.Append("Node=@Node");
							stringBuilder.Append(" where Id=@Id ");
							SqlParameter[] array2 = new SqlParameter[]
							{
								new SqlParameter("@ColumnId", SqlDbType.Int, 4),
								new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
								new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
								new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
								new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
								new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
								new SqlParameter("@JZMark", SqlDbType.NVarChar, 2000),
								new SqlParameter("@FJZMark", SqlDbType.NVarChar, 2000),
								new SqlParameter("@UpdateTime", SqlDbType.DateTime),
								new SqlParameter("@CreatTime", SqlDbType.DateTime),
								new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
								new SqlParameter("@IsRead", SqlDbType.Int, 4),
								new SqlParameter("@ReadTime", SqlDbType.DateTime),
								new SqlParameter("@Node", SqlDbType.Int, 4),
								new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
							};
							array2[0].Value = currentViewer.ColumnId;
							array2[1].Value = currentViewer.ColumnPath;
							array2[2].Value = currentViewer.GongWenId;
							array2[3].Value = currentViewer.Viewer;
							array2[4].Value = currentViewer.ViewerType;
							array2[5].Value = currentViewer.Mark;
							array2[6].Value = currentViewer.JZMark;
							array2[7].Value = currentViewer.FJZMark;
							array2[8].Value = currentViewer.UpdateTime;
							array2[9].Value = currentViewer.CreatTime;
							array2[10].Value = currentViewer.Creator;
							array2[11].Value = currentViewer.IsRead;
							array2[12].Value = currentViewer.ReadTime;
							array2[13].Value = currentViewer.Node;
							array2[14].Value = currentViewer.Id;
							OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
							num = sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
						}
						if (nextViewers != null && nextViewers.Count > 0)
						{
							foreach (OA_GongWen_Outer_View oa_GongWen_Outer_View in nextViewers)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_Outer_View(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,JZMark,FJZMark,UpdateTime,CreatTime,Creator,IsRead,ReadTime,Node)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@Viewer,@ViewerType,@Mark,@JZMark,@FJZMark,@UpdateTime,@CreatTime,@Creator,@IsRead,@ReadTime,@Node)");
								SqlParameter[] array3 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
									new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
									new SqlParameter("@JZMark", SqlDbType.NVarChar, 2000),
									new SqlParameter("@FJZMark", SqlDbType.NVarChar, 2000),
									new SqlParameter("@UpdateTime", SqlDbType.DateTime),
									new SqlParameter("@CreatTime", SqlDbType.DateTime),
									new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@IsRead", SqlDbType.Int, 4),
									new SqlParameter("@ReadTime", SqlDbType.DateTime),
									new SqlParameter("@Node", SqlDbType.Int, 4)
								};
								array3[0].Value = (oa_GongWen_Outer_View.Id = Guid.NewGuid());
								array3[1].Value = oa_GongWen_Outer_View.ColumnId;
								array3[2].Value = oa_GongWen_Outer_View.ColumnPath;
								array3[3].Value = model.Id;
								array3[4].Value = oa_GongWen_Outer_View.Viewer;
								array3[5].Value = oa_GongWen_Outer_View.ViewerType;
								array3[6].Value = oa_GongWen_Outer_View.Mark;
								array3[7].Value = oa_GongWen_Outer_View.JZMark;
								array3[8].Value = oa_GongWen_Outer_View.FJZMark;
								array3[9].Value = oa_GongWen_Outer_View.UpdateTime;
								array3[10].Value = DateTime.Now;
								array3[11].Value = oa_GongWen_Outer_View.Creator;
								array3[12].Value = oa_GongWen_Outer_View.IsRead;
								array3[13].Value = oa_GongWen_Outer_View.ReadTime;
								array3[14].Value = oa_GongWen_Outer_View.Node;
								OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
						new List<OA_GongWen_Files_New>();
						stringBuilder.Clear();
						stringBuilder.Append("select Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,CreateTime,CreateUser,Node from OA_GongWen_Outer_Files ");
						stringBuilder.Append(" where GongWenId=@GongWenId");
						SqlParameter[] array4 = new SqlParameter[]
						{
							new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16)
						};
						array4[0].Value = model.Id;
						OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array4);
						SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
						DataSet dataSet = new DataSet();
						sqlDataAdapter.Fill(dataSet, "ds");
						sqlCommand.Parameters.Clear();
						if (dataSet.Tables[0].Rows.Count > 0)
						{
							List<string> list = new List<string>();
							foreach (object obj in dataSet.Tables[0].Rows)
							{
								DataRow row = (DataRow)obj;
								OA_GongWen_Outer_Files model_file = oa_GongWen_Outer_Files.DataRowToModel(row);
								OA_GongWen_Outer_Files oa_GongWen_Outer_Files2 = files.Find((OA_GongWen_Outer_Files r) => r.FilePath == model_file.FilePath);
								if (oa_GongWen_Outer_Files2 != null)
								{
									list.Add("'" + model_file.Id + "'");
									files.Remove(oa_GongWen_Outer_Files2);
								}
							}
							stringBuilder.Clear();
							stringBuilder.Append("delete from OA_GongWen_Outer_Files ");
							stringBuilder.Append(" where GongWenId='" + model.Id + "'");
							if (list.Count > 0)
							{
								stringBuilder.Append(" and Id not in (" + string.Join(",", list) + ")");
							}
							OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), null);
							sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
						}
						if (files.Count > 0)
						{
							foreach (OA_GongWen_Outer_Files oa_GongWen_Outer_Files3 in files)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_Outer_Files(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,CreateTime,CreateUser,Node)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@FileName,@FilePath,@CreateTime,@CreateUser,@Node)");
								SqlParameter[] array5 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@FileName", SqlDbType.NVarChar, 200),
									new SqlParameter("@FilePath", SqlDbType.NVarChar, 500),
									new SqlParameter("@CreateTime", SqlDbType.DateTime),
									new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Node", SqlDbType.Int, 4)
								};
								array5[0].Value = (oa_GongWen_Outer_Files3.Id = Guid.NewGuid());
								array5[1].Value = oa_GongWen_Outer_Files3.ColumnId;
								array5[2].Value = oa_GongWen_Outer_Files3.ColumnPath;
								array5[3].Value = model.Id;
								array5[4].Value = oa_GongWen_Outer_Files3.FileName;
								array5[5].Value = oa_GongWen_Outer_Files3.FilePath;
								array5[6].Value = oa_GongWen_Outer_Files3.CreateTime;
								array5[7].Value = oa_GongWen_Outer_Files3.CreateUser;
								array5[8].Value = oa_GongWen_Outer_Files3.Node;
								OA_GongWen_Outer.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array5);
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
