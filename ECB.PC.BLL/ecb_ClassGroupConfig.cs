using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200000E RID: 14
	public class ecb_ClassGroupConfig
	{
		// Token: 0x060000A7 RID: 167 RVA: 0x0000BC90 File Offset: 0x00009E90
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_ClassGroupConfig");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000BCF4 File Offset: 0x00009EF4
		public bool Add(ecb_ClassGroupConfig model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_ClassGroupConfig(");
			stringBuilder.Append("ID,GroupId,ClassId,StudentId,Type,CreateDate,CreateUserId,ColumnId,ColumnPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@GroupId,@ClassId,@StudentId,@Type,@CreateDate,@CreateUserId,@ColumnId,@ColumnPath)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Type", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.GroupId;
			array[2].Value = model.ClassId;
			array[3].Value = model.StudentId;
			array[4].Value = model.Type;
			array[5].Value = model.CreateDate;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.ColumnId;
			array[8].Value = model.ColumnPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000BEA8 File Offset: 0x0000A0A8
		public bool Update(ecb_ClassGroupConfig model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_ClassGroupConfig set ");
			stringBuilder.Append("GroupId=@GroupId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("Type=@Type,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Type", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.GroupId;
			array[1].Value = model.ClassId;
			array[2].Value = model.StudentId;
			array[3].Value = model.Type;
			array[4].Value = model.CreateDate;
			array[5].Value = model.CreateUserId;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			array[8].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000C0A4 File Offset: 0x0000A2A4
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassGroupConfig ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000C11C File Offset: 0x0000A31C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassGroupConfig ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000C174 File Offset: 0x0000A374
		public ecb_ClassGroupConfig GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,GroupId,ClassId,StudentId,Type,CreateDate,CreateUserId,ColumnId,ColumnPath from ecb_ClassGroupConfig ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_ClassGroupConfig ecb_ClassGroupConfig = new ecb_ClassGroupConfig();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_ClassGroupConfig result;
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

		// Token: 0x060000AD RID: 173 RVA: 0x0000C224 File Offset: 0x0000A424
		public ecb_ClassGroupConfig DataRowToModel(DataRow row)
		{
			ecb_ClassGroupConfig ecb_ClassGroupConfig = new ecb_ClassGroupConfig();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_ClassGroupConfig.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["GroupId"] != null && row["GroupId"].ToString() != "";
				if (flag3)
				{
					ecb_ClassGroupConfig.GroupId = new Guid(row["GroupId"].ToString());
				}
				bool flag4 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag4)
				{
					ecb_ClassGroupConfig.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag5 = row["StudentId"] != null && row["StudentId"].ToString() != "";
				if (flag5)
				{
					ecb_ClassGroupConfig.StudentId = new Guid(row["StudentId"].ToString());
				}
				bool flag6 = row["Type"] != null && row["Type"].ToString() != "";
				if (flag6)
				{
					ecb_ClassGroupConfig.Type = int.Parse(row["Type"].ToString());
				}
				bool flag7 = row["CreateDate"] != null && row["CreateDate"].ToString() != "";
				if (flag7)
				{
					ecb_ClassGroupConfig.CreateDate = DateTime.Parse(row["CreateDate"].ToString());
				}
				bool flag8 = row["CreateUserId"] != null && row["CreateUserId"].ToString() != "";
				if (flag8)
				{
					ecb_ClassGroupConfig.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				bool flag9 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag9)
				{
					ecb_ClassGroupConfig.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag10 = row["ColumnPath"] != null;
				if (flag10)
				{
					ecb_ClassGroupConfig.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return ecb_ClassGroupConfig;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000C4E8 File Offset: 0x0000A6E8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,GroupId,ClassId,StudentId,Type,CreateDate,CreateUserId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_ClassGroupConfig ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000C54C File Offset: 0x0000A74C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,GroupId,ClassId,StudentId,Type,CreateDate,CreateUserId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_ClassGroupConfig ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000C5F0 File Offset: 0x0000A7F0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_ClassGroupConfig ");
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

		// Token: 0x060000B1 RID: 177 RVA: 0x0000C660 File Offset: 0x0000A860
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
			stringBuilder.Append(")AS Row, T.*  from ecb_ClassGroupConfig T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000C72C File Offset: 0x0000A92C
		public DataSet GetStudentList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,StudentName ");
			stringBuilder.Append(" FROM dbo.ecb_ClassGroupConfig a LEFT JOIN dbo.JC_StudentInfos b ON a.StudentId=b.ID ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000C790 File Offset: 0x0000A990
		public bool Delete(Guid GroupId, int Type)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassGroupConfig ");
			stringBuilder.Append(" where GroupId=@GroupId AND Type=@Type ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Type", SqlDbType.Int, 4)
			};
			array[0].Value = GroupId;
			array[1].Value = Type;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
