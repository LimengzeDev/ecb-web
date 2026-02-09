using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000013 RID: 19
	public class ecb_ClassCadre
	{
		// Token: 0x06000169 RID: 361 RVA: 0x00019688 File Offset: 0x00017888
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_ClassCadre");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x000196F0 File Offset: 0x000178F0
		public bool Add(ecb_ClassCadre model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_ClassCadre(");
			stringBuilder.Append("ID,CadreName,Remark,CreateDate,CreateUserId,OrderId,ColumnId,ColumnPath,ClassId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@CadreName,@Remark,@CreateDate,@CreateUserId,@OrderId,@ColumnId,@ColumnPath,@ClassId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CadreName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Remark", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.CadreName;
			array[2].Value = model.Remark;
			array[3].Value = model.CreateDate;
			array[4].Value = model.CreateUserId;
			array[5].Value = model.OrderId;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			array[8].Value = model.ClassId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000198A4 File Offset: 0x00017AA4
		public bool Update(ecb_ClassCadre model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_ClassCadre set ");
			stringBuilder.Append("CadreName=@CadreName,");
			stringBuilder.Append("Remark=@Remark,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("OrderId=@OrderId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CadreName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Remark", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.CadreName;
			array[1].Value = model.Remark;
			array[2].Value = model.CreateDate;
			array[3].Value = model.CreateUserId;
			array[4].Value = model.OrderId;
			array[5].Value = model.ColumnId;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.ClassId;
			array[8].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00019A98 File Offset: 0x00017C98
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassCadre ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00019B18 File Offset: 0x00017D18
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassCadre ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00019B74 File Offset: 0x00017D74
		public ecb_ClassCadre GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ClassId,CadreName,Remark,CreateDate,CreateUserId,OrderId,ColumnId,ColumnPath from ecb_ClassCadre ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_ClassCadre ecb_ClassCadre = new ecb_ClassCadre();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_ClassCadre result;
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

		// Token: 0x0600016F RID: 367 RVA: 0x00019C2C File Offset: 0x00017E2C
		public ecb_ClassCadre DataRowToModel(DataRow row)
		{
			ecb_ClassCadre ecb_ClassCadre = new ecb_ClassCadre();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ecb_ClassCadre.ID = new Guid(row["ID"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_ClassCadre.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["CadreName"] != null)
				{
					ecb_ClassCadre.CadreName = row["CadreName"].ToString();
				}
				if (row["Remark"] != null)
				{
					ecb_ClassCadre.Remark = row["Remark"].ToString();
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					ecb_ClassCadre.CreateDate = DateTime.Parse(row["CreateDate"].ToString());
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					ecb_ClassCadre.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					ecb_ClassCadre.OrderId = int.Parse(row["OrderId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_ClassCadre.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_ClassCadre.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return ecb_ClassCadre;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00019EB4 File Offset: 0x000180B4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ClassId,CadreName,Remark,CreateDate,CreateUserId,OrderId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_ClassCadre ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00019F1C File Offset: 0x0001811C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ClassId,CadreName,Remark,CreateDate,CreateUserId,OrderId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_ClassCadre ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00019FC8 File Offset: 0x000181C8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_ClassCadre ");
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

		// Token: 0x06000173 RID: 371 RVA: 0x0001A03C File Offset: 0x0001823C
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
			stringBuilder.Append(")AS Row, T.*  from ecb_ClassCadre T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0001A100 File Offset: 0x00018300
		public DataSet ExistsCadreNameList(string ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from Site_Dictionary a where a.DictTypeId='94' ");
			stringBuilder.Append(" and a.DictText not in (select CadreName from ecb_ClassCadre where ClassId='" + ClassId + "') order by DictTextOrder");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0001A148 File Offset: 0x00018348
		public DataSet GetClassCadreList(string ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.StudentId,b.ID as ConfigId,c.StudentName,c.Photo,case when b.StudentId is not null then 1 else 0 end as HaveData from ecb_ClassCadre a left join ecb_ClasscadreConfig b on a.ID=b.cadreId ");
			stringBuilder.Append(" left join JC_StudentInfos c on b.StudentId=c.ID ");
			stringBuilder.Append(" where a.ClassId='" + ClassId + "' ");
			stringBuilder.Append(" order by HaveData desc,a.OrderId,b.StudentId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0001A1A8 File Offset: 0x000183A8
		public DataSet GetStuList(string ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.StudentName,a.ID from JC_StudentInfos a ");
			stringBuilder.Append(" left join ecb_ClasscadreConfig b on a.ID=b.StudentId ");
			stringBuilder.Append(" left join ecb_ClassCadre c on b.cadreId=c.ID ");
			stringBuilder.Append(" where a.ClassId='" + ClassId + "' and b.StudentId is null ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0001A208 File Offset: 0x00018408
		public DataSet GetClassList(string GradeId, string TeacherNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select distinct b.ID,b.ClassName,b.OrderId from ");
			stringBuilder.Append(" JC_Subjects a join JC_ClassInfos b on a.ClassID=b.ID ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" and a.TeacherNo='",
				TeacherNo,
				"' and a.GradeID='",
				GradeId,
				"' order by b.OrderId"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
