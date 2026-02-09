using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000039 RID: 57
	public class ecb_SchoolVideo
	{
		// Token: 0x060003D7 RID: 983 RVA: 0x0003A980 File Offset: 0x00038B80
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_SchoolVideo");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0003A9E8 File Offset: 0x00038BE8
		public int getmaxsort()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT MAX(Sort) from ecb_SchoolVideo  ");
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

		// Token: 0x060003D9 RID: 985 RVA: 0x0003AA30 File Offset: 0x00038C30
		public bool Add(ecb_SchoolVideo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_SchoolVideo(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,Name,Path,IsTop,CreateDate,CreateUserId,Sort,Type)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@Name,@Path,@IsTop,@CreateDate,@CreateUserId,@Sort,@Type)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@Name", SqlDbType.NVarChar, 150),
				new SqlParameter("@Path", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsTop", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Name;
			array[4].Value = model.Path;
			array[5].Value = model.IsTop;
			array[6].Value = model.CreateDate;
			array[7].Value = Guid.NewGuid();
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0003ABC8 File Offset: 0x00038DC8
		public bool Update(ecb_SchoolVideo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_SchoolVideo set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("Path=@Path,");
			stringBuilder.Append("IsTop=@IsTop,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("Sort=@Sort,");
			stringBuilder.Append("Type=@Type ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@Name", SqlDbType.NVarChar, 150),
				new SqlParameter("@Path", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsTop", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Sort", SqlDbType.Int, 4),
				new SqlParameter("@Type", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Name;
			array[3].Value = model.Path;
			array[4].Value = model.IsTop;
			array[5].Value = model.CreateDate;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.Sort;
			array[8].Value = model.Type;
			array[9].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0003AE00 File Offset: 0x00039000
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_SchoolVideo ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0003AE80 File Offset: 0x00039080
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_SchoolVideo ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0003AEDC File Offset: 0x000390DC
		public ecb_SchoolVideo GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,Name,Path,IsTop,CreateDate,CreateUserId,Sort,Type from ecb_SchoolVideo ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_SchoolVideo ecb_SchoolVideo = new ecb_SchoolVideo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_SchoolVideo result;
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

		// Token: 0x060003DE RID: 990 RVA: 0x0003AF94 File Offset: 0x00039194
		public ecb_SchoolVideo DataRowToModel(DataRow row)
		{
			ecb_SchoolVideo ecb_SchoolVideo = new ecb_SchoolVideo();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ecb_SchoolVideo.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_SchoolVideo.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_SchoolVideo.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Name"] != null)
				{
					ecb_SchoolVideo.Name = row["Name"].ToString();
				}
				if (row["Path"] != null)
				{
					ecb_SchoolVideo.Path = row["Path"].ToString();
				}
				if (row["IsTop"] != null && row["IsTop"].ToString() != "")
				{
					ecb_SchoolVideo.IsTop = int.Parse(row["IsTop"].ToString());
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					ecb_SchoolVideo.CreateDate = DateTime.Parse(row["CreateDate"].ToString());
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					ecb_SchoolVideo.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["Sort"] != null && row["Sort"].ToString() != "")
				{
					ecb_SchoolVideo.Sort = new int?(int.Parse(row["Sort"].ToString()));
				}
				if (row["Type"] != null && row["Type"].ToString() != "")
				{
					ecb_SchoolVideo.Type = new int?(int.Parse(row["Type"].ToString()));
				}
			}
			return ecb_SchoolVideo;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0003B278 File Offset: 0x00039478
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,Name,Path,IsTop,CreateDate,CreateUserId,Sort,Type ");
			stringBuilder.Append(" FROM ecb_SchoolVideo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0003B2E0 File Offset: 0x000394E0
		public DataSet GetList(int Top, string strWhere, string filedSort)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,Name,Path,IsTop,CreateDate,CreateUserId,Sort,Type");
			stringBuilder.Append(" FROM ecb_SchoolVideo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedSort);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0003B38C File Offset: 0x0003958C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_SchoolVideo ");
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

		// Token: 0x060003E2 RID: 994 RVA: 0x0003B400 File Offset: 0x00039600
		public DataSet GetListByPage(string strWhere, string Sortby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(Sortby.Trim()))
			{
				stringBuilder.Append("order by T." + Sortby);
			}
			else
			{
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_SchoolVideo T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0003B4C4 File Offset: 0x000396C4
		public bool Add(List<VideoInfo> video, ecb_SchoolVideo model_schoolvideo)
		{
			int num = 0;
			int num2 = this.getmaxsort();
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				sqlCommand.Transaction = sqlTransaction;
				try
				{
					if (video.Count > 0)
					{
						for (int i = 0; i < video.Count; i++)
						{
							StringBuilder stringBuilder = new StringBuilder();
							stringBuilder.Append("insert into ecb_SchoolVideo(");
							stringBuilder.Append("ID,ColumnId,ColumnPath,Name,Path,IsTop,CreateDate,CreateUserId,Sort,Type)");
							stringBuilder.Append(" values (");
							stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@Name,@Path,@IsTop,@CreateDate,@CreateUserId,@Sort,@Type)");
							SqlParameter[] array = new SqlParameter[]
							{
								new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
								new SqlParameter("@ColumnId", SqlDbType.Int, 4),
								new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
								new SqlParameter("@Name", SqlDbType.NVarChar, 150),
								new SqlParameter("@Path", SqlDbType.NVarChar, 255),
								new SqlParameter("@IsTop", SqlDbType.Int, 4),
								new SqlParameter("@CreateDate", SqlDbType.DateTime),
								new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
								new SqlParameter("@Sort", SqlDbType.Int, 4),
								new SqlParameter("@Type", SqlDbType.Int, 4)
							};
							array[0].Value = Guid.NewGuid();
							array[1].Value = model_schoolvideo.ColumnId;
							array[2].Value = model_schoolvideo.ColumnPath;
							array[3].Value = model_schoolvideo.Name;
							array[4].Value = video[i].path;
							array[5].Value = model_schoolvideo.IsTop;
							array[6].Value = model_schoolvideo.CreateDate;
							array[7].Value = model_schoolvideo.CreateUserId;
							array[8].Value = num2 + i + 1;
							array[9].Value = model_schoolvideo.Type;
							ecb_SchoolVideo.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
							num = sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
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

		// Token: 0x060003E4 RID: 996 RVA: 0x0003B7F0 File Offset: 0x000399F0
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

		// Token: 0x060003E5 RID: 997 RVA: 0x0003B8A4 File Offset: 0x00039AA4
		public object MoveUp(Guid Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			return DbHelperSQL.RunProcedure("UP_school_video_moveup", parameters, null);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0003B8E0 File Offset: 0x00039AE0
		public object MoveDown(Guid Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			return DbHelperSQL.RunProcedure("UP_school_video_movedown", parameters, null);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0003B91C File Offset: 0x00039B1C
		public bool Del(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_school_video_delete", array, out num, null);
			return num > 0;
		}
	}
}
