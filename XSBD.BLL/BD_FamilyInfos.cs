using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSBD.Model;
using YunEdu.DBUtility;

namespace XSBD.BLL
{
	// Token: 0x02000003 RID: 3
	public class BD_FamilyInfos
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002850 File Offset: 0x00000A50
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from BD_FamilyInfos");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000028B8 File Offset: 0x00000AB8
		public bool Add(BD_FamilyInfos model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into BD_FamilyInfos(");
			stringBuilder.Append("Id,StudentId,ColumnId,ColumnPath,SchoolYear,Name,RelationCode,WorkUnit,Duty,TelPhone)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@StudentId,@ColumnId,@ColumnPath,@SchoolYear,@Name,@RelationCode,@WorkUnit,@Duty,@TelPhone)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 50),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@RelationCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@WorkUnit", SqlDbType.NVarChar, 250),
				new SqlParameter("@Duty", SqlDbType.NVarChar, 50),
				new SqlParameter("@TelPhone", SqlDbType.NVarChar, 20)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.StudentId;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.SchoolYear;
			array[5].Value = model.Name;
			array[6].Value = model.RelationCode;
			array[7].Value = model.WorkUnit;
			array[8].Value = model.Duty;
			array[9].Value = model.TelPhone;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002A8C File Offset: 0x00000C8C
		public bool Update(BD_FamilyInfos model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update BD_FamilyInfos set ");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("RelationCode=@RelationCode,");
			stringBuilder.Append("WorkUnit=@WorkUnit,");
			stringBuilder.Append("Duty=@Duty,");
			stringBuilder.Append("TelPhone=@TelPhone");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 50),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@RelationCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@WorkUnit", SqlDbType.NVarChar, 250),
				new SqlParameter("@Duty", SqlDbType.NVarChar, 50),
				new SqlParameter("@TelPhone", SqlDbType.NVarChar, 20),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.StudentId;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.Name;
			array[5].Value = model.RelationCode;
			array[6].Value = model.WorkUnit;
			array[7].Value = model.Duty;
			array[8].Value = model.TelPhone;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002CB4 File Offset: 0x00000EB4
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BD_FamilyInfos ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002D34 File Offset: 0x00000F34
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BD_FamilyInfos ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002D90 File Offset: 0x00000F90
		public BD_FamilyInfos GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,StudentId,ColumnId,ColumnPath,SchoolYear,Name,RelationCode,WorkUnit,Duty,TelPhone from BD_FamilyInfos ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			BD_FamilyInfos bd_FamilyInfos = new BD_FamilyInfos();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			BD_FamilyInfos result;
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

		// Token: 0x06000015 RID: 21 RVA: 0x00002E48 File Offset: 0x00001048
		public BD_FamilyInfos DataRowToModel(DataRow row)
		{
			BD_FamilyInfos bd_FamilyInfos = new BD_FamilyInfos();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					bd_FamilyInfos.Id = new Guid(row["Id"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					bd_FamilyInfos.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					bd_FamilyInfos.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					bd_FamilyInfos.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					bd_FamilyInfos.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["Name"] != null)
				{
					bd_FamilyInfos.Name = row["Name"].ToString();
				}
				if (row["RelationCode"] != null)
				{
					bd_FamilyInfos.RelationCode = row["RelationCode"].ToString();
				}
				if (row["WorkUnit"] != null)
				{
					bd_FamilyInfos.WorkUnit = row["WorkUnit"].ToString();
				}
				if (row["Duty"] != null)
				{
					bd_FamilyInfos.Duty = row["Duty"].ToString();
				}
				if (row["TelPhone"] != null)
				{
					bd_FamilyInfos.TelPhone = row["TelPhone"].ToString();
				}
			}
			return bd_FamilyInfos;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003090 File Offset: 0x00001290
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,StudentId,ColumnId,ColumnPath,SchoolYear,Name,RelationCode,WorkUnit,Duty,TelPhone ");
			stringBuilder.Append(" FROM BD_FamilyInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000030F8 File Offset: 0x000012F8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,StudentId,ColumnId,ColumnPath,SchoolYear,Name,RelationCode,WorkUnit,Duty,TelPhone ");
			stringBuilder.Append(" FROM BD_FamilyInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000031A4 File Offset: 0x000013A4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM BD_FamilyInfos ");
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

		// Token: 0x06000019 RID: 25 RVA: 0x00003218 File Offset: 0x00001418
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
			stringBuilder.Append(")AS Row, T.*  from BD_FamilyInfos T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000032DC File Offset: 0x000014DC
		public bool Delete_Student(Guid StudentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BD_FamilyInfos ");
			stringBuilder.Append(" where StudentId=@StudentId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = StudentId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
