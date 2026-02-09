using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ClassBrand.Model;
using Newtonsoft.Json;
using YunEdu.DBUtility;

namespace ClassBrand.BLL
{
	// Token: 0x02000008 RID: 8
	public class ecb_Duty
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00004524 File Offset: 0x00002724
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_Duty");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0000458C File Offset: 0x0000278C
		public bool Add(ecb_Duty model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_Duty(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GradeId,ClassId,StudentId,DutyTime,Arrange,ArrangeTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GradeId,@ClassId,@StudentId,@DutyTime,@Arrange,@ArrangeTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DutyTime", SqlDbType.DateTime),
				new SqlParameter("@Arrange", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ArrangeTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GradeId;
			array[4].Value = model.ClassId;
			array[5].Value = model.StudentId;
			array[6].Value = model.DutyTime;
			array[7].Value = model.Arrange;
			array[8].Value = model.ArrangeTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00004750 File Offset: 0x00002950
		public bool Update(ecb_Duty model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_Duty set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("DutyTime=@DutyTime,");
			stringBuilder.Append("Arrange=@Arrange,");
			stringBuilder.Append("ArrangeTime=@ArrangeTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DutyTime", SqlDbType.DateTime),
				new SqlParameter("@Arrange", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ArrangeTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.ClassId;
			array[4].Value = model.StudentId;
			array[5].Value = model.DutyTime;
			array[6].Value = model.Arrange;
			array[7].Value = model.ArrangeTime;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000495C File Offset: 0x00002B5C
		public bool Delete(DateTime DutyTime, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Duty ");
			stringBuilder.Append(" where DutyTime=@DutyTime and ClassId=@ClassId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyTime", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = DutyTime;
			array[1].Value = ClassId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000049F8 File Offset: 0x00002BF8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Duty ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00004A54 File Offset: 0x00002C54
		public ecb_Duty GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GradeId,ClassId,StudentId,DutyTime,Arrange,ArrangeTime from ecb_Duty ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_Duty ecb_Duty = new ecb_Duty();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_Duty result;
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

		// Token: 0x06000036 RID: 54 RVA: 0x00004B0C File Offset: 0x00002D0C
		public ecb_Duty DataRowToModel(DataRow row)
		{
			ecb_Duty ecb_Duty = new ecb_Duty();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_Duty.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_Duty.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_Duty.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					ecb_Duty.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_Duty.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					ecb_Duty.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["DutyTime"] != null && row["DutyTime"].ToString() != "")
				{
					ecb_Duty.DutyTime = DateTime.Parse(row["DutyTime"].ToString());
				}
				if (row["Arrange"] != null && row["Arrange"].ToString() != "")
				{
					ecb_Duty.Arrange = new Guid(row["Arrange"].ToString());
				}
				if (row["ArrangeTime"] != null && row["ArrangeTime"].ToString() != "")
				{
					ecb_Duty.ArrangeTime = DateTime.Parse(row["ArrangeTime"].ToString());
				}
			}
			return ecb_Duty;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00004DE0 File Offset: 0x00002FE0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GradeId,ClassId,StudentId,DutyTime,Arrange,ArrangeTime ");
			stringBuilder.Append(" FROM ecb_Duty ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00004E48 File Offset: 0x00003048
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GradeId,ClassId,StudentId,DutyTime,Arrange,ArrangeTime ");
			stringBuilder.Append(" FROM ecb_Duty ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00004EF4 File Offset: 0x000030F4
		public int GetRecordCount(string bieName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Duty " + bieName);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			int result;
			if (dataSet == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(dataSet.Tables[0].Rows.Count);
			}
			return result;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00004F84 File Offset: 0x00003184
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
			stringBuilder.Append(")AS Row, T.*  from ecb_Duty T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00005048 File Offset: 0x00003248
		public string[] GetselUser(DateTime Time, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT b.StudentName,b.ID,b.UserName FROM dbo.ecb_Duty a LEFT JOIN dbo.JC_StudentInfos b ON a.StudentId=b.ID  ");
			stringBuilder.Append("  where DutyTime=@DutyTime and a.ClassId=@ClassId  ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyTime", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Time;
			array[1].Value = ClassId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			string[] array2 = new string[]
			{
				"",
				""
			};
			List<selUser> list = new List<selUser>();
			List<string> list2 = new List<string>();
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["StudentName"] != null && !string.IsNullOrEmpty(dataRow["StudentName"].ToString()))
					{
						list2.Add(dataRow["StudentName"].ToString());
						list.Add(new selUser
						{
							Name = dataRow["StudentName"].ToString(),
							UserName = dataRow["UserName"].ToString(),
							UserId = dataRow["ID"].ToString()
						});
					}
				}
				array2[0] = string.Join(",", list2);
				array2[1] = JsonConvert.SerializeObject(list, new JsonSerializerSettings
				{
					NullValueHandling = NullValueHandling.Ignore
				}).TrimStart(new char[]
				{
					'['
				}).TrimEnd(new char[]
				{
					']'
				}) + ",";
			}
			return array2;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00005298 File Offset: 0x00003498
		public ecb_Duty GetModel(DateTime Time, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GradeId,ClassId,StudentId,DutyTime,Arrange,ArrangeTime from ecb_Duty ");
			stringBuilder.Append(" where DutyTime=@DutyTime and  ClassId=@ClassId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyTime", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Time;
			array[1].Value = ClassId;
			ecb_Duty ecb_Duty = new ecb_Duty();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_Duty result;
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

		// Token: 0x0600003D RID: 61 RVA: 0x00005370 File Offset: 0x00003570
		public DataSet GetList(string tblName, int PageSize, int PageIndex, string ShowField, string strWhere, string OrderField, string[] ConnStr = null)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tblName", SqlDbType.NVarChar, -1),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@ShowField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@OrderField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@strWhere", SqlDbType.NVarChar, -1)
			};
			array[0].Value = tblName;
			array[1].Value = PageSize;
			array[2].Value = PageIndex;
			array[3].Value = ShowField;
			array[4].Value = OrderField;
			array[5].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetListByPage_Distinct", array, tblName, 3600, ConnStr);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000544C File Offset: 0x0000364C
		public DataSet GetList(DateTime Time, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT b.StudentName,b.ID,b.UserName FROM dbo.ecb_Duty a LEFT JOIN dbo.JC_StudentInfos b ON a.StudentId=b.ID  ");
			stringBuilder.Append("  where DutyTime=@DutyTime and a.ClassId=@ClassId  Order BY StudentName");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyTime", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Time;
			array[1].Value = ClassId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
