using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000008 RID: 8
	public class Cards_SendConfig : ICards_SendConfig
	{
		// Token: 0x06000064 RID: 100 RVA: 0x000081CC File Offset: 0x000063CC
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Cards_SendConfig");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00008234 File Offset: 0x00006434
		public bool Add(Cards_SendConfig model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into Cards_SendConfig(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,GradeId,TeacherNo,IsSendSS,IsSendDM)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@GradeId,@TeacherNo,@IsSendSS,@IsSendDM)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 20),
				new SqlParameter("@IsSendSS", SqlDbType.Bit, 1),
				new SqlParameter("@IsSendDM", SqlDbType.Bit, 1)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GradeId;
			array[4].Value = model.TeacherNo;
			array[5].Value = model.IsSendSS;
			array[6].Value = model.IsSendDM;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000083A4 File Offset: 0x000065A4
		public bool Update(Cards_SendConfig model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update Cards_SendConfig set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("TeacherNo=@TeacherNo,");
			stringBuilder.Append("IsSendSS=@IsSendSS,");
			stringBuilder.Append("IsSendDM=@IsSendDM");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 20),
				new SqlParameter("@IsSendSS", SqlDbType.Bit, 1),
				new SqlParameter("@IsSendDM", SqlDbType.Bit, 1),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.TeacherNo;
			array[4].Value = model.IsSendSS;
			array[5].Value = model.IsSendDM;
			array[6].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00008544 File Offset: 0x00006744
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Cards_SendConfig ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000085C4 File Offset: 0x000067C4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Cards_SendConfig ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00008620 File Offset: 0x00006820
		public Cards_SendConfig GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,GradeId,TeacherNo,IsSendSS,IsSendDM from Cards_SendConfig ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			Cards_SendConfig cards_SendConfig = new Cards_SendConfig();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Cards_SendConfig result;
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

		// Token: 0x0600006A RID: 106 RVA: 0x000086D8 File Offset: 0x000068D8
		public Cards_SendConfig DataRowToModel(DataRow row)
		{
			Cards_SendConfig cards_SendConfig = new Cards_SendConfig();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					cards_SendConfig.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					cards_SendConfig.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					cards_SendConfig.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					cards_SendConfig.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["TeacherNo"] != null)
				{
					cards_SendConfig.TeacherNo = row["TeacherNo"].ToString();
				}
				if (row["IsSendSS"] != null && row["IsSendSS"].ToString() != "")
				{
					if (row["IsSendSS"].ToString() == "1" || row["IsSendSS"].ToString().ToLower() == "true")
					{
						cards_SendConfig.IsSendSS = true;
					}
					else
					{
						cards_SendConfig.IsSendSS = false;
					}
				}
				if (row["IsSendDM"] != null && row["IsSendDM"].ToString() != "")
				{
					if (row["IsSendDM"].ToString() == "1" || row["IsSendDM"].ToString().ToLower() == "true")
					{
						cards_SendConfig.IsSendDM = true;
					}
					else
					{
						cards_SendConfig.IsSendDM = false;
					}
				}
			}
			return cards_SendConfig;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00008964 File Offset: 0x00006B64
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,GradeId,TeacherNo,IsSendSS,IsSendDM ");
			stringBuilder.Append(" FROM Cards_SendConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000089CC File Offset: 0x00006BCC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,GradeId,TeacherNo,IsSendSS,IsSendDM ");
			stringBuilder.Append(" FROM Cards_SendConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00008A78 File Offset: 0x00006C78
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Cards_SendConfig ");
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

		// Token: 0x0600006E RID: 110 RVA: 0x00008AEC File Offset: 0x00006CEC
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
			stringBuilder.Append(")AS Row, T.*  from Cards_SendConfig T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00008BB0 File Offset: 0x00006DB0
		public bool Delete(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Cards_SendConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
				int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
				if (num > 0)
				{
					return true;
				}
			}
			return false;
		}
	}
}
