using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200000A RID: 10
	public class ecb_ClassBrands
	{
		// Token: 0x06000065 RID: 101 RVA: 0x00008870 File Offset: 0x00006A70
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_ClassBrands");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000088D4 File Offset: 0x00006AD4
		public bool Add(ecb_ClassBrands model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_classbrands(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,SeriaNo,ClassId,Name,LastEditTime,Version,BrandsType,LastOpenTime,IsOnline,OnlineTime,IsTest)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@SeriaNo,@ClassId,@Name,@LastEditTime,@Version,@BrandsType,@LastOpenTime,@IsOnline,@OnlineTime,@IsTest)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 200),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Version", SqlDbType.NVarChar, 200),
				new SqlParameter("@BrandsType", SqlDbType.Int, 4),
				new SqlParameter("@LastOpenTime", SqlDbType.DateTime),
				new SqlParameter("@IsOnline", SqlDbType.Int, 4),
				new SqlParameter("@OnlineTime", SqlDbType.Decimal, 9),
				new SqlParameter("@IsTest", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.SeriaNo;
			array[4].Value = model.ClassId;
			array[5].Value = model.Name;
			array[6].Value = model.LastEditTime;
			array[7].Value = model.Version;
			array[8].Value = model.BrandsType;
			array[9].Value = model.LastOpenTime;
			array[10].Value = model.IsOnline;
			array[11].Value = model.OnlineTime;
			array[12].Value = model.IsTest;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00008B18 File Offset: 0x00006D18
		public bool Update(ecb_ClassBrands model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_classbrands set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("SeriaNo=@SeriaNo,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("LastEditTime=@LastEditTime,");
			stringBuilder.Append("Version=@Version,");
			stringBuilder.Append("BrandsType=@BrandsType,");
			stringBuilder.Append("LastOpenTime=@LastOpenTime,");
			stringBuilder.Append("IsOnline=@IsOnline,");
			stringBuilder.Append("OnlineTime=@OnlineTime,");
			stringBuilder.Append("IsTest=@IsTest");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 200),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Version", SqlDbType.NVarChar, 200),
				new SqlParameter("@BrandsType", SqlDbType.Int, 4),
				new SqlParameter("@LastOpenTime", SqlDbType.DateTime),
				new SqlParameter("@IsOnline", SqlDbType.Int, 4),
				new SqlParameter("@OnlineTime", SqlDbType.Decimal, 9),
				new SqlParameter("@IsTest", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.SeriaNo;
			array[3].Value = model.ClassId;
			array[4].Value = model.Name;
			array[5].Value = model.LastEditTime;
			array[6].Value = model.Version;
			array[7].Value = model.BrandsType;
			array[8].Value = model.LastOpenTime;
			array[9].Value = model.IsOnline;
			array[10].Value = model.OnlineTime;
			array[11].Value = model.IsTest;
			array[12].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00008DD4 File Offset: 0x00006FD4
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassBrands ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00008E4C File Offset: 0x0000704C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassBrands ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00008EA4 File Offset: 0x000070A4
		public ecb_ClassBrands GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,SeriaNo,ClassId,Name,LastEditTime,Version,BrandsType,LastOpenTime,IsOnline,OnlineTime,IsTest from ecb_classbrands ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_ClassBrands ecb_ClassBrands = new ecb_ClassBrands();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_ClassBrands result;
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

		// Token: 0x0600006B RID: 107 RVA: 0x00008F54 File Offset: 0x00007154
		public ecb_ClassBrands DataRowToModel(DataRow row)
		{
			ecb_ClassBrands ecb_ClassBrands = new ecb_ClassBrands();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_ClassBrands.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_ClassBrands.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_ClassBrands.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["SeriaNo"] != null;
				if (flag5)
				{
					ecb_ClassBrands.SeriaNo = row["SeriaNo"].ToString();
				}
				bool flag6 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag6)
				{
					ecb_ClassBrands.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag7 = row["Name"] != null;
				if (flag7)
				{
					ecb_ClassBrands.Name = row["Name"].ToString();
				}
				bool flag8 = row["LastEditTime"] != null && row["LastEditTime"].ToString() != "";
				if (flag8)
				{
					ecb_ClassBrands.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
				bool flag9 = row["Version"] != null;
				if (flag9)
				{
					ecb_ClassBrands.Version = row["Version"].ToString();
				}
				bool flag10 = row["BrandsType"] != null && row["BrandsType"].ToString() != "";
				if (flag10)
				{
					ecb_ClassBrands.BrandsType = new int?(int.Parse(row["BrandsType"].ToString()));
				}
				bool flag11 = row["LastOpenTime"] != null && row["LastOpenTime"].ToString() != "";
				if (flag11)
				{
					ecb_ClassBrands.LastOpenTime = new DateTime?(DateTime.Parse(row["LastOpenTime"].ToString()));
				}
				bool flag12 = row["IsOnline"] != null && row["IsOnline"].ToString() != "";
				if (flag12)
				{
					ecb_ClassBrands.IsOnline = new int?(int.Parse(row["IsOnline"].ToString()));
				}
				bool flag13 = row["OnlineTime"] != null && row["OnlineTime"].ToString() != "";
				if (flag13)
				{
					ecb_ClassBrands.OnlineTime = new decimal?(decimal.Parse(row["OnlineTime"].ToString()));
				}
				bool flag14 = row["IsTest"] != null && row["IsTest"].ToString() != "";
				if (flag14)
				{
					ecb_ClassBrands.IsTest = new int?(int.Parse(row["IsTest"].ToString()));
				}
			}
			return ecb_ClassBrands;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00009310 File Offset: 0x00007510
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,SeriaNo,ClassId,Name,LastEditTime,Version,BrandsType,LastOpenTime,IsOnline,OnlineTime,IsTest ");
			stringBuilder.Append(" FROM ecb_classbrands ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00009374 File Offset: 0x00007574
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,SeriaNo,ClassId,Name,LastEditTime,Version,BrandsType,LastOpenTime,IsOnline,OnlineTime,IsTest ");
			stringBuilder.Append(" FROM ecb_classbrands ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00009418 File Offset: 0x00007618
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_ClassBrands ");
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

		// Token: 0x0600006F RID: 111 RVA: 0x00009488 File Offset: 0x00007688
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_ClassBrands T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00009554 File Offset: 0x00007754
		public DataSet GetGradeList(string SchoolColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM dbo.JC_GradeInfos ");
			bool flag = SchoolColumnPath.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					" where SchoolYear='",
					ecb_ClassBrands.getNowYear(SchoolColumnPath),
					"' AND SchoolColumnPath='",
					SchoolColumnPath,
					"'"
				}));
			}
			stringBuilder.Append(" order by OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000095F8 File Offset: 0x000077F8
		public DataSet GetClassList(string SchoolColumnPath, Guid GradeID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM dbo.JC_ClassInfos ");
			StringBuilder stringBuilder2 = stringBuilder;
			string[] array = new string[7];
			array[0] = " where  SchoolColumnPath='";
			array[1] = SchoolColumnPath;
			array[2] = "' AND SchoolYear='";
			array[3] = ecb_ClassBrands.getNowYear(SchoolColumnPath);
			array[4] = "' AND GradeId='";
			int num = 5;
			Guid guid = GradeID;
			array[num] = guid.ToString();
			array[6] = "'";
			stringBuilder2.Append(string.Concat(array));
			stringBuilder.Append(" order by OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000096A4 File Offset: 0x000078A4
		public ecb_ClassBrands GetModel(string SeriaNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,SeriaNo,ClassId,Name,LastEditTime,Version,BrandsType,LastOpenTime,IsOnline,OnlineTime,IsTest from ecb_ClassBrands ");
			stringBuilder.Append(" where SeriaNo=@SeriaNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200)
			};
			array[0].Value = SeriaNo;
			ecb_ClassBrands ecb_ClassBrands = new ecb_ClassBrands();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_ClassBrands result;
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

		// Token: 0x06000073 RID: 115 RVA: 0x00009754 File Offset: 0x00007954
		public bool Exists(string SeriaNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_ClassBrands");
			stringBuilder.Append(" where SeriaNo=@SeriaNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200)
			};
			array[0].Value = SeriaNo;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000097B8 File Offset: 0x000079B8
		public bool ExistsClass(string ClassName, string SchoolColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_ClassInfos");
			stringBuilder.Append(" where ClassName=@ClassName and SchoolColumnPath=@SchoolColumnPath and SchoolYear='" + ecb_ClassBrands.getNowYear(SchoolColumnPath) + "' ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 20),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = ClassName;
			array[1].Value = SchoolColumnPath;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00009848 File Offset: 0x00007A48
		public static string getNowYear(string SchoolColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string result = "";
			stringBuilder.Append("select  * from dbo.JC_TermInfos ");
			bool flag = SchoolColumnPath != null;
			if (flag)
			{
				stringBuilder.Append(" where  SchoolColumnPath='" + SchoolColumnPath + "' AND IsCurrentTerm=1 ");
			}
			DataTable dataTable = DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
			bool flag2 = dataTable.Rows.Count > 0;
			if (flag2)
			{
				result = dataTable.Rows[0]["SchoolYear"].ToString();
			}
			return result;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000098E0 File Offset: 0x00007AE0
		public bool IsExistsClass(Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_ClassBrands");
			stringBuilder.Append(" where ClassId=@ClassId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ClassId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00009944 File Offset: 0x00007B44
		public bool IsExistsSerialNo(string SerialNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_ClassBrands");
			stringBuilder.Append(" where SeriaNo=@SerialNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 200)
			};
			array[0].Value = SerialNo;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000099A8 File Offset: 0x00007BA8
		public DataSet GetBrandsList(int columnId, string gradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.Id,ColumnId,ColumnPath,SeriaNo,ClassId,ClassName Name,LastEditTime,Version,BrandsType,LastOpenTime,IsOnline,OnlineTime,IsTest  FROM dbo.ecb_classbrands a INNER JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" where  ColumnId='",
				columnId.ToString(),
				"' AND GradeId='",
				gradeId,
				"'"
			}));
			stringBuilder.Append(" order by SeriaNo");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00009A1C File Offset: 0x00007C1C
		public DataSet GetBrandsList(string tableName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select *  FROM  " + tableName);
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by SeriaNo");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
