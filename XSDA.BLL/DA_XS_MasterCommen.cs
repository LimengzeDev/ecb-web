using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x02000006 RID: 6
	public class DA_XS_MasterCommen
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00004A2C File Offset: 0x00002C2C
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_XS_MasterCommen_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00004A78 File Offset: 0x00002C78
		public bool Add(DA_XS_MasterCommen model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CommentTime", SqlDbType.DateTime),
				new SqlParameter("@Contents", SqlDbType.NVarChar, -1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.CreatorUserId;
			array[4].Value = model.CommentTime;
			array[5].Value = model.Contents;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_XS_MasterCommen_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00004B6C File Offset: 0x00002D6C
		public bool Update(DA_XS_MasterCommen model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CommentTime", SqlDbType.DateTime),
				new SqlParameter("@Contents", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.CreatorUserId;
			array[4].Value = model.CommentTime;
			array[5].Value = model.Contents;
			DbHelperSQL.RunProcedure("UP_DA_XS_MasterCommen_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00004C64 File Offset: 0x00002E64
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_XS_MasterCommen_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00004CB4 File Offset: 0x00002EB4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_MasterCommen ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00004D00 File Offset: 0x00002F00
		public DA_XS_MasterCommen GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_XS_MasterCommen();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_XS_MasterCommen_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00004D88 File Offset: 0x00002F88
		public DA_XS_MasterCommen DataRowToModel(DataRow row)
		{
			DA_XS_MasterCommen da_XS_MasterCommen = new DA_XS_MasterCommen();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_XS_MasterCommen.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_XS_MasterCommen.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					da_XS_MasterCommen.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["CreatorUserId"] != null && row["CreatorUserId"].ToString() != "")
				{
					da_XS_MasterCommen.CreatorUserId = new Guid(row["CreatorUserId"].ToString());
				}
				if (row["CommentTime"] != null && row["CommentTime"].ToString() != "")
				{
					da_XS_MasterCommen.CommentTime = new DateTime?(DateTime.Parse(row["CommentTime"].ToString()));
				}
				if (row["Contents"] != null)
				{
					da_XS_MasterCommen.Contents = row["Contents"].ToString();
				}
			}
			return da_XS_MasterCommen;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00004F04 File Offset: 0x00003104
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnId,SchoolColumnPath,CreatorUserId,CommentTime,Contents ");
			stringBuilder.Append(" FROM DA_XS_MasterCommen ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00004F60 File Offset: 0x00003160
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnId,SchoolColumnPath,CreatorUserId,CommentTime,Contents ");
			stringBuilder.Append(" FROM DA_XS_MasterCommen ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00004FF8 File Offset: 0x000031F8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_XS_MasterCommen ");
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

		// Token: 0x06000042 RID: 66 RVA: 0x00005054 File Offset: 0x00003254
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from DA_XS_MasterCommen T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00005108 File Offset: 0x00003308
		public DA_XS_MasterCommen GetModelByColumnId(int columnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			string sqlstring = "SELECT * FROM DA_XS_MasterCommen WHERE SchoolColumnId=@SchoolColumnId";
			new DA_XS_MasterCommen();
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00005188 File Offset: 0x00003388
		public DA_XS_MasterCommen GetModelByUserId(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			string sqlstring = "SELECT * FROM DA_XS_MasterCommen WHERE CreatorUserId=@CreatorUserId";
			new DA_XS_MasterCommen();
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
