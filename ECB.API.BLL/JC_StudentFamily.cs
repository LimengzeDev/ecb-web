using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000054 RID: 84
	public class JC_StudentFamily
	{
		// Token: 0x06000594 RID: 1428 RVA: 0x00052C34 File Offset: 0x00050E34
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

		// Token: 0x06000595 RID: 1429 RVA: 0x00052CBC File Offset: 0x00050EBC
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

		// Token: 0x06000596 RID: 1430 RVA: 0x00052D9C File Offset: 0x00050F9C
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

		// Token: 0x06000597 RID: 1431 RVA: 0x00052E74 File Offset: 0x00051074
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

		// Token: 0x06000598 RID: 1432 RVA: 0x00052F14 File Offset: 0x00051114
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

		// Token: 0x06000599 RID: 1433 RVA: 0x00052FF0 File Offset: 0x000511F0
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

		// Token: 0x0600059A RID: 1434 RVA: 0x000530E4 File Offset: 0x000512E4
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

		// Token: 0x0600059B RID: 1435 RVA: 0x0005314C File Offset: 0x0005134C
		public DataSet GetChilds(Guid FamilyUserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("declare @FamilyId uniqueidentifier\r\n                                            select @FamilyId=id From JC_FamilyInfos where UserId=@UserId\r\n                                            select ID StudentId,StudentName,Photo from JC_StudentInfos where id in (select StudentId from JC_StudentFamily where FamilyId=@FamilyId) order by StudentName\r\n                                      ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = FamilyUserId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x000531A8 File Offset: 0x000513A8
		public DataSet GetChildsList(Guid FamilyUserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("declare @FamilyId uniqueidentifier\r\n              select @FamilyId=id From JC_FamilyInfos where UserId=@UserId\r\n              select a.StudentId,b.StudentName,c.Photo,a.RelationCode,d.DictText RelationName,b.ClassID,e.ClassName,f.EduStageCode,c.UserName,c.DPassword,IsNull(c.IDCardNo,'') IDCardNo from JC_StudentFamily a \r\n              left join JC_StudentInfos b on a.StudentId=b.ID \r\n              left join aspnet_Membership c on a.StudentId=c.UserId\r\n              left join Site_Dictionary d on a.RelationCode=d.DictValue  and d.DictTypeId=26\r\n              left join JC_ClassInfos e on b.ClassID=e.ID\r\n              left join JC_GradeInfos f on b.GradeId=f.ID\r\n              where a.FamilyId=@FamilyId and b.ID is not null order by b.StudentName");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = FamilyUserId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x00053204 File Offset: 0x00051404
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

		// Token: 0x0600059E RID: 1438 RVA: 0x000532C8 File Offset: 0x000514C8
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

		// Token: 0x0600059F RID: 1439 RVA: 0x0005333C File Offset: 0x0005153C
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
