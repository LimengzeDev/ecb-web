using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200000E RID: 14
	public class JC_StudentFamily
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x0000EEF8 File Offset: 0x0000DEF8
		public bool Exists(Guid FamilyId, Guid StudentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_StudentFamily");
			stringBuilder.Append(" where FamilyId=@FamilyId and StudentId=@StudentId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FamilyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = FamilyId;
			array[1].Value = StudentId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000EF80 File Offset: 0x0000DF80
		public bool Add(JC_StudentFamily model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_StudentFamily(");
			stringBuilder.Append("FamilyId,StudentId,RelationCode)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@FamilyId,@StudentId,@RelationCode)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FamilyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RelationCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = Guid.NewGuid();
			array[2].Value = model.RelationCode;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000F060 File Offset: 0x0000E060
		public bool Update(JC_StudentFamily model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_StudentFamily set ");
			stringBuilder.Append("RelationCode=@RelationCode");
			stringBuilder.Append(" where FamilyId=@FamilyId and StudentId=@StudentId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RelationCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@FamilyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.RelationCode;
			array[1].Value = model.FamilyId;
			array[2].Value = model.StudentId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000F138 File Offset: 0x0000E138
		public bool Delete(Guid FamilyId, Guid StudentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_StudentFamily ");
			stringBuilder.Append(" where FamilyId=@FamilyId and StudentId=@StudentId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FamilyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = FamilyId;
			array[1].Value = StudentId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000F1D8 File Offset: 0x0000E1D8
		public JC_StudentFamily GetModel(Guid FamilyId, Guid StudentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 FamilyId,StudentId,RelationCode from JC_StudentFamily ");
			stringBuilder.Append(" where FamilyId=@FamilyId and StudentId=@StudentId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FamilyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = FamilyId;
			array[1].Value = StudentId;
			JC_StudentFamily jc_StudentFamily = new JC_StudentFamily();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_StudentFamily result;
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

		// Token: 0x060000B5 RID: 181 RVA: 0x0000F2B4 File Offset: 0x0000E2B4
		public JC_StudentFamily DataRowToModel(DataRow row)
		{
			JC_StudentFamily jc_StudentFamily = new JC_StudentFamily();
			if (row != null)
			{
				if (row["FamilyId"] != null && row["FamilyId"].ToString() != "")
				{
					jc_StudentFamily.FamilyId = new Guid(row["FamilyId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					jc_StudentFamily.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["RelationCode"] != null)
				{
					jc_StudentFamily.RelationCode = row["RelationCode"].ToString();
				}
			}
			return jc_StudentFamily;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000F3A8 File Offset: 0x0000E3A8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select FamilyId,StudentId,RelationCode ");
			stringBuilder.Append(" FROM JC_StudentFamily ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000F410 File Offset: 0x0000E410
		public DataSet GetChilds(Guid FamilyUserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("declare @FamilyId uniqueidentifier\r\n                                            select @FamilyId=id From JC_FamilyInfos where UserId=@UserId\r\n                                            select ID StudentId,StudentName from JC_StudentInfos where id in (select StudentId from JC_StudentFamily where FamilyId=@FamilyId)\r\n                                      ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = FamilyUserId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000F46C File Offset: 0x0000E46C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" FamilyId,StudentId,RelationCode ");
			stringBuilder.Append(" FROM JC_StudentFamily ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (filedOrder.Trim() != "")
			{
				stringBuilder.Append(" order by " + filedOrder);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000F530 File Offset: 0x0000E530
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_StudentFamily ");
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

		// Token: 0x060000BA RID: 186 RVA: 0x0000F5A4 File Offset: 0x0000E5A4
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
				stringBuilder.Append("order by T.StudentId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_StudentFamily T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
