using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200000C RID: 12
	public class ecb_ClassCadreConfig
	{
		// Token: 0x0600008B RID: 139 RVA: 0x0000A6DC File Offset: 0x000088DC
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_ClassCadreConfig");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000A740 File Offset: 0x00008940
		public bool Add(ecb_ClassCadreConfig model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_ClassCadreConfig(");
			stringBuilder.Append("ID,CadreId,ClassId,StudentId,CreateDate,CreateUserId,ColumnId,ColumnPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@CadreId,@ClassId,@StudentId,@CreateDate,@CreateUserId,@ColumnId,@ColumnPath)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CadreId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.CadreId;
			array[2].Value = model.ClassId;
			array[3].Value = model.StudentId;
			array[4].Value = model.CreateDate;
			array[5].Value = model.CreateUserId;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000A8D0 File Offset: 0x00008AD0
		public bool Update(ecb_ClassCadreConfig model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_ClassCadreConfig set ");
			stringBuilder.Append("CadreId=@CadreId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CadreId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.CadreId;
			array[1].Value = model.ClassId;
			array[2].Value = model.StudentId;
			array[3].Value = model.CreateDate;
			array[4].Value = model.CreateUserId;
			array[5].Value = model.ColumnId;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000AA9C File Offset: 0x00008C9C
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassCadreConfig ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000AB14 File Offset: 0x00008D14
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassCadreConfig ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000AB6C File Offset: 0x00008D6C
		public ecb_ClassCadreConfig GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,CadreId,ClassId,StudentId,CreateDate,CreateUserId,ColumnId,ColumnPath from ecb_ClassCadreConfig ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_ClassCadreConfig ecb_ClassCadreConfig = new ecb_ClassCadreConfig();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_ClassCadreConfig result;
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

		// Token: 0x06000091 RID: 145 RVA: 0x0000AC1C File Offset: 0x00008E1C
		public ecb_ClassCadreConfig DataRowToModel(DataRow row)
		{
			ecb_ClassCadreConfig ecb_ClassCadreConfig = new ecb_ClassCadreConfig();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_ClassCadreConfig.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["CadreId"] != null && row["CadreId"].ToString() != "";
				if (flag3)
				{
					ecb_ClassCadreConfig.CadreId = new Guid(row["CadreId"].ToString());
				}
				bool flag4 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag4)
				{
					ecb_ClassCadreConfig.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag5 = row["StudentId"] != null && row["StudentId"].ToString() != "";
				if (flag5)
				{
					ecb_ClassCadreConfig.StudentId = new Guid(row["StudentId"].ToString());
				}
				bool flag6 = row["CreateDate"] != null && row["CreateDate"].ToString() != "";
				if (flag6)
				{
					ecb_ClassCadreConfig.CreateDate = DateTime.Parse(row["CreateDate"].ToString());
				}
				bool flag7 = row["CreateUserId"] != null && row["CreateUserId"].ToString() != "";
				if (flag7)
				{
					ecb_ClassCadreConfig.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				bool flag8 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag8)
				{
					ecb_ClassCadreConfig.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag9 = row["ColumnPath"] != null;
				if (flag9)
				{
					ecb_ClassCadreConfig.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return ecb_ClassCadreConfig;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000AE90 File Offset: 0x00009090
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,CadreId,ClassId,StudentId,CreateDate,CreateUserId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_ClassCadreConfig ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000AEF4 File Offset: 0x000090F4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,CadreId,ClassId,StudentId,CreateDate,CreateUserId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_ClassCadreConfig ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000AF98 File Offset: 0x00009198
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_ClassCadreConfig ");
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

		// Token: 0x06000095 RID: 149 RVA: 0x0000B008 File Offset: 0x00009208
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_ClassCadreConfig T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000B0D4 File Offset: 0x000092D4
		public DataSet GetStudentList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,StudentName ");
			stringBuilder.Append(" FROM dbo.ecb_ClasscadreConfig a LEFT JOIN dbo.JC_StudentInfos b ON a.StudentId=b.ID ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000B138 File Offset: 0x00009338
		public bool Delete(Guid CadreId, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassCadreConfig ");
			stringBuilder.Append(" where CadreId=@CadreId AND ClassId=@ClassId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CadreId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = CadreId;
			array[1].Value = ClassId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
