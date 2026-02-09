using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using NXWRZ.Model;
using YunEdu.DBUtility;

namespace NXWRZ.BLL
{
	// Token: 0x02000008 RID: 8
	public class nxwrz_File
	{
		// Token: 0x06000064 RID: 100 RVA: 0x00006B9C File Offset: 0x00004D9C
		public bool Add(nxwrz_File model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into nxwrz_File(");
			stringBuilder.Append("FileId,ClassId,SchoolGirl,Boarders)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@FileId,@ClassId,@SchoolGirl,@Boarders)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FileId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolGirl", SqlDbType.Int, 4),
				new SqlParameter("@Boarders", SqlDbType.Int, 4)
			};
			array[0].Value = model.FileId;
			array[1].Value = model.ClassId;
			array[2].Value = model.SchoolGirl;
			array[3].Value = model.Boarders;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00006CA8 File Offset: 0x00004EA8
		public bool Update(nxwrz_File model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update nxwrz_File set ");
			stringBuilder.Append("FileId=@FileId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("SchoolGirl=@SchoolGirl,");
			stringBuilder.Append("Boarders=@Boarders");
			stringBuilder.Append(" where ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FileId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolGirl", SqlDbType.Int, 4),
				new SqlParameter("@Boarders", SqlDbType.Int, 4)
			};
			array[0].Value = model.FileId;
			array[1].Value = model.ClassId;
			array[2].Value = model.SchoolGirl;
			array[3].Value = model.Boarders;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00006DCC File Offset: 0x00004FCC
		public bool Delete(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_File ");
			stringBuilder.Append(" where " + strWhere);
			SqlParameter[] cmdParms = new SqlParameter[0];
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), cmdParms, null);
			return num > 0;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00006E2C File Offset: 0x0000502C
		public nxwrz_File GetModel()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 FileId,ClassId,SchoolGirl,Boarders from nxwrz_File ");
			stringBuilder.Append(" where ");
			SqlParameter[] cmdParms = new SqlParameter[0];
			nxwrz_File nxwrz_File = new nxwrz_File();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), cmdParms, null);
			nxwrz_File result;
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

		// Token: 0x06000068 RID: 104 RVA: 0x00006EC0 File Offset: 0x000050C0
		public nxwrz_File DataRowToModel(DataRow row)
		{
			nxwrz_File nxwrz_File = new nxwrz_File();
			if (row != null)
			{
				if (row["FileId"] != null && row["FileId"].ToString() != "")
				{
					nxwrz_File.FileId = new Guid(row["FileId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					nxwrz_File.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["SchoolGirl"] != null && row["SchoolGirl"].ToString() != "")
				{
					nxwrz_File.SchoolGirl = new int?(int.Parse(row["SchoolGirl"].ToString()));
				}
				if (row["Boarders"] != null && row["Boarders"].ToString() != "")
				{
					nxwrz_File.Boarders = new int?(int.Parse(row["Boarders"].ToString()));
				}
			}
			return nxwrz_File;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00007030 File Offset: 0x00005230
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select FileId,ClassId,SchoolGirl,Boarders ");
			stringBuilder.Append(" FROM nxwrz_File ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00007098 File Offset: 0x00005298
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" FileId,ClassId,SchoolGirl,Boarders ");
			stringBuilder.Append(" FROM nxwrz_File ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00007144 File Offset: 0x00005344
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM nxwrz_File ");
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

		// Token: 0x0600006C RID: 108 RVA: 0x000071B8 File Offset: 0x000053B8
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
				stringBuilder.Append("order by T. desc");
			}
			stringBuilder.Append(")AS Row, T.*  from nxwrz_File T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000727C File Offset: 0x0000547C
		public DataSet GetList(int ColumnId, Guid GradeId, DateTime StartTime, DateTime EndTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT ClassId FROM dbo.nxwrz_records R LEFT JOIN dbo.JC_ClassInfos C ON R.ClassId = C.ID");
			stringBuilder.Append(string.Concat(new object[]
			{
				"  WHERE ColumnId='",
				ColumnId,
				"' AND R.GradeId='",
				GradeId,
				"' AND DutyId IN (SELECT Id FROM dbo.nxwrz_dutys WHERE StartTime>='",
				StartTime,
				"' AND EndTime <='",
				EndTime,
				"')"
			}));
			stringBuilder.Append(" GROUP BY ClassId ,OrderId ORDER BY OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000731C File Offset: 0x0000551C
		public int GetRecordCount(string tabName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM " + tabName + " ");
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

		// Token: 0x0600006F RID: 111 RVA: 0x0000739C File Offset: 0x0000559C
		public string GetTabName(string TabName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT " + TabName + " FROM dbo.nxwrz_File");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			string result;
			if (single == null)
			{
				result = "";
			}
			else
			{
				result = Convert.ToString(single);
			}
			return result;
		}
	}
}
