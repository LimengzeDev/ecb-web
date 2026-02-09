using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000012 RID: 18
	public class ecb_classbrands
	{
		// Token: 0x0600014A RID: 330 RVA: 0x00017D1C File Offset: 0x00015F1C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_classbrands");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00017D84 File Offset: 0x00015F84
		public bool Add(ecb_classbrands model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_classbrands(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,SeriaNo,ClassId,Name,LastEditTime,Version,BrandsType,LastOpenTime,IsOnline,OnlineTime,PlaceId,IsTest)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@SeriaNo,@ClassId,@Name,@LastEditTime,@Version,@BrandsType,@LastOpenTime,@IsOnline,@OnlineTime,@PlaceId,@IsTest)");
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
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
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
			array[12].Value = model.PlaceId;
			array[13].Value = model.IsTest;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00018000 File Offset: 0x00016200
		public bool Update(ecb_classbrands model)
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
			stringBuilder.Append("PlaceId=@PlaceId,");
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
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsTest", SqlDbType.Int, 4)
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
			array[11].Value = model.Id;
			array[12].Value = model.PlaceId;
			array[13].Value = model.IsTest;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00018304 File Offset: 0x00016504
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_classbrands ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00018384 File Offset: 0x00016584
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_classbrands ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x000183E0 File Offset: 0x000165E0
		public ecb_classbrands GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,SeriaNo,ClassId,Name,LastEditTime,Version,BrandsType,LastOpenTime,IsOnline,OnlineTime,PlaceId,IsTest from ecb_classbrands ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_classbrands ecb_classbrands = new ecb_classbrands();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_classbrands result;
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

		// Token: 0x06000150 RID: 336 RVA: 0x00018498 File Offset: 0x00016698
		public ecb_classbrands DataRowToModel(DataRow row)
		{
			ecb_classbrands ecb_classbrands = new ecb_classbrands();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_classbrands.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_classbrands.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ecb_classbrands.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["SeriaNo"] != null)
				{
					ecb_classbrands.SeriaNo = row["SeriaNo"].ToString();
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_classbrands.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["Name"] != null)
				{
					ecb_classbrands.Name = row["Name"].ToString();
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					ecb_classbrands.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
				if (row["Version"] != null)
				{
					ecb_classbrands.Version = row["Version"].ToString();
				}
				if (row["BrandsType"] != null && row["BrandsType"].ToString() != "")
				{
					ecb_classbrands.BrandsType = new int?(int.Parse(row["BrandsType"].ToString()));
				}
				if (row["LastOpenTime"] != null && row["LastOpenTime"].ToString() != "")
				{
					ecb_classbrands.LastOpenTime = new DateTime?(DateTime.Parse(row["LastOpenTime"].ToString()));
				}
				if (row["IsOnline"] != null && row["IsOnline"].ToString() != "")
				{
					ecb_classbrands.IsOnline = new int?(int.Parse(row["IsOnline"].ToString()));
				}
				if (row["OnlineTime"] != null && row["OnlineTime"].ToString() != "")
				{
					ecb_classbrands.OnlineTime = new decimal?(decimal.Parse(row["OnlineTime"].ToString()));
				}
				if (row["PlaceId"] != null && row["PlaceId"].ToString() != "")
				{
					ecb_classbrands.PlaceId = new Guid(row["PlaceId"].ToString());
				}
				if (row["IsTest"] != null && row["IsTest"].ToString() != "")
				{
					ecb_classbrands.IsTest = int.Parse(row["IsTest"].ToString());
				}
			}
			return ecb_classbrands;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x000188A8 File Offset: 0x00016AA8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,SeriaNo,ClassId,Name,LastEditTime,Version,BrandsType,LastOpenTime,IsOnline,OnlineTime,PlaceId,IsTest ");
			stringBuilder.Append(" FROM ecb_classbrands ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00018910 File Offset: 0x00016B10
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,SeriaNo,ClassId,Name,LastEditTime,Version,BrandsType,LastOpenTime,IsOnline,OnlineTime,PlaceId,IsTest ");
			stringBuilder.Append(" FROM ecb_classbrands ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x000189BC File Offset: 0x00016BBC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_classbrands ");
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

		// Token: 0x06000154 RID: 340 RVA: 0x00018A30 File Offset: 0x00016C30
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
			stringBuilder.Append(")AS Row, T.*  from ecb_classbrands T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00018AF4 File Offset: 0x00016CF4
		public DataSet GetGradeList(string SchoolColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM dbo.JC_GradeInfos ");
			if (SchoolColumnPath.Trim() != "")
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					" where SchoolYear='",
					ecb_classbrands.getNowYear(SchoolColumnPath),
					"' AND SchoolColumnPath='",
					SchoolColumnPath,
					"'"
				}));
			}
			stringBuilder.Append(" order by OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00018B9C File Offset: 0x00016D9C
		public DataSet GetClassList(string SchoolColumnPath, Guid GradeID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM dbo.JC_ClassInfos ");
			bool flag = 1 == 0;
			stringBuilder.Append(string.Concat(new object[]
			{
				" where  SchoolColumnPath='",
				SchoolColumnPath,
				"' AND SchoolYear='",
				ecb_classbrands.getNowYear(SchoolColumnPath),
				"' AND GradeId='",
				GradeID,
				"'"
			}));
			stringBuilder.Append(" order by OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00018C44 File Offset: 0x00016E44
		public ecb_classbrands GetModel(string SeriaNo)
		{
			ecb_classbrands result;
			if (string.IsNullOrEmpty(SeriaNo))
			{
				result = null;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,SeriaNo,ClassId,Name from ecb_classbrands ");
				stringBuilder.Append(" where SeriaNo=@SeriaNo ");
				SqlParameter[] array = new SqlParameter[]
				{
					new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200)
				};
				array[0].Value = SeriaNo;
				ecb_classbrands ecb_classbrands = new ecb_classbrands();
				DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
				if (dataSet.Tables[0].Rows.Count > 0)
				{
					result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
				}
				else
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00018D14 File Offset: 0x00016F14
		public bool Exists(string SeriaNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_classbrands");
			stringBuilder.Append(" where SeriaNo=@SeriaNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200)
			};
			array[0].Value = SeriaNo;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00018D78 File Offset: 0x00016F78
		public bool ExistsClass(string ClassName, string SchoolColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_ClassInfos");
			stringBuilder.Append(" where ClassName=@ClassName and SchoolColumnPath=@SchoolColumnPath and SchoolYear='" + ecb_classbrands.getNowYear(SchoolColumnPath) + "' ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 20),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = ClassName;
			array[1].Value = SchoolColumnPath;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00018E08 File Offset: 0x00017008
		public static string getNowYear(string SchoolColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string result = "";
			stringBuilder.Append("select ");
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_TermInfos ");
			if (SchoolColumnPath != null)
			{
				stringBuilder.Append(" where  SchoolColumnPath='" + SchoolColumnPath + "' AND IsCurrentTerm=1 ");
			}
			DataTable dataTable = DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					result = dataRow["SchoolYear"].ToString();
				}
			}
			return result;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00018F10 File Offset: 0x00017110
		public bool IsExistsClass(Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_classbrands");
			stringBuilder.Append(" where ClassId=@ClassId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ClassId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00018F78 File Offset: 0x00017178
		public bool IsExistsSerialNo(string SeriaNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_classbrands");
			stringBuilder.Append(" where SeriaNo=@SeriaNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200)
			};
			array[0].Value = SeriaNo;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00018FDC File Offset: 0x000171DC
		public int AutoSetMode(string SerialNo)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SeriaNo", SqlDbType.VarChar, 200),
				new SqlParameter("@Mode", SqlDbType.Int, 4)
			};
			array[0].Value = SerialNo;
			array[1].Direction = ParameterDirection.Output;
			int num;
			return DbHelperSQL.RunProcedure("UP_AutoSetMode", array, out num, null);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00019044 File Offset: 0x00017244
		public DataSet GetSeriaNo(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.* from ecb_classbrands a left join JC_ClassInfos b on a.ClassId=b.ID ");
			stringBuilder.Append(" left join JC_GradeInfos c on b.GradeId=c.ID ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x000190AC File Offset: 0x000172AC
		public DataSet GetClassBrandInClass(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DISTINCT ClassId,b.ClassName as Name from ecb_classbrands a left join JC_ClassInfos b on a.ClassId=b.ID ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append("order by Name ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00019114 File Offset: 0x00017314
		public DataSet GetEcbList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.Id,a.ColumnId,a.ColumnPath,a.SeriaNo,a.ClassId,a.BrandsType,a.PlaceId,");
			stringBuilder.Append("case when isnull(b.ClassName,'')<>'' then b.ClassName ");
			stringBuilder.Append("when isnull(c.RoomName,'')<>'' then c.RoomName ");
			stringBuilder.Append("when isnull(d.Name,'')<>'' then d.Name ");
			stringBuilder.Append("else a.Name end as Name,");
			stringBuilder.Append("case when ISNULL(b.OrderId,'')<>'' then b.OrderId else 99 end as OrderId ");
			stringBuilder.Append("FROM ecb_classbrands a left join JC_ClassInfos b on a.ClassId=b.ID left join ecb_FunctionRoom c on a.PlaceId=c.PlaceId left join ecb_loupai_info d on a.PlaceId=d.PlaceId");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x000191C4 File Offset: 0x000173C4
		public ecb_classbrands GetModelBySeriaNo(string SeriaNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,SeriaNo,ClassId,Name,LastEditTime,Version,BrandsType,LastOpenTime,IsOnline,OnlineTime,PlaceId,IsTest  from ecb_ClassBrands ");
			stringBuilder.Append(" where SeriaNo=@SeriaNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200)
			};
			array[0].Value = SeriaNo;
			ecb_classbrands ecb_classbrands = new ecb_classbrands();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_classbrands result;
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

		// Token: 0x06000162 RID: 354 RVA: 0x0001927C File Offset: 0x0001747C
		public DataTable getBrandsInfo(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("  SELECT Columnid,Columnpath ,Name,'1' BrandsType  from ecb_place WHERE id='{0}'", ID);
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x06000163 RID: 355 RVA: 0x000192C0 File Offset: 0x000174C0
		public bool ResetBySeriaNo(string SeriaNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("UPDATE ecb_classbrands SET ClassId = NULL , BrandsType=NULL ");
			stringBuilder.Append(" where SeriaNo=@SeriaNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200)
			};
			array[0].Value = SeriaNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0001933C File Offset: 0x0001753C
		public DataSet getUpFindWebUrl(string ColumnPath, string url)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("select ID,AreaId,AreaPath,DomainName,ApiUrl from JC_Config where '{0}|' like AreaPath+'%' and ApiUrl='{1}' order by len(AreaPath) desc", ColumnPath, url);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00019370 File Offset: 0x00017570
		public DataSet getRebootRuleBySeriaNo(string SeriaNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(" declare @classId uniqueidentifier declare @brandsType int", new object[0]);
			stringBuilder.AppendFormat(" select top 1 @classId=ClassId,@brandsType=BrandsType from ecb_classbrands where SeriaNo ='{0}' order by LastEditTime desc", SeriaNo);
			stringBuilder.AppendFormat(" if @brandsType = 1", new object[0]);
			stringBuilder.AppendFormat(" begin", new object[0]);
			stringBuilder.AppendFormat(" declare @gradeId uniqueidentifier", new object[0]);
			stringBuilder.AppendFormat(" select @gradeId=GradeId from JC_ClassInfos where ID=@classId", new object[0]);
			stringBuilder.AppendFormat(" select top 1 *,@brandsType as BrandsType,@gradeId as GradeId,case when CHARINDEX(cast(@classId as varchar(36)),ids)>0 then 1", new object[0]);
			stringBuilder.AppendFormat(" when CHARINDEX(cast(@gradeId as varchar(36)),ids)>0 then 2", new object[0]);
			stringBuilder.AppendFormat(" when CHARINDEX('\"1\":\"0\"',ids)>0 then 3 when CHARINDEX('\"6\":\"0\"',ids)>0 then 4 end as weight", new object[0]);
			stringBuilder.AppendFormat(" from ecb_reboot_rule where", new object[0]);
			stringBuilder.AppendFormat(" (CHARINDEX(cast(@classId as varchar(36)),ids)>0 or CHARINDEX(cast(@gradeId as varchar(36)),ids)>0", new object[0]);
			stringBuilder.AppendFormat(" or CHARINDEX('\"1\":\"0\"',ids)>0 or CHARINDEX('\"6\":\"0\"',ids)>0) ", new object[0]);
			stringBuilder.AppendFormat(" order by weight,LastEditTime desc", new object[0]);
			stringBuilder.AppendFormat(" end", new object[0]);
			stringBuilder.AppendFormat(" else begin", new object[0]);
			stringBuilder.AppendFormat(" select top 1 *,@brandsType as BrandsType,case when CHARINDEX(cast(@classId as varchar(36)),ids)>0 then 1", new object[0]);
			stringBuilder.AppendFormat(" when CHARINDEX('\"'+cast(@brandsType as varchar(10))+'\":\"0\"',ids)>0 then 2 end as weight", new object[0]);
			stringBuilder.AppendFormat(" from ecb_reboot_rule where", new object[0]);
			stringBuilder.AppendFormat(" (CHARINDEX(cast(@classId as varchar(36)),ids)>0 or CHARINDEX('\"'+cast(@brandsType as varchar(10))+'\":\"0\"',ids)>0)", new object[0]);
			stringBuilder.AppendFormat(" order by weight,LastEditTime desc", new object[0]);
			stringBuilder.AppendFormat(" end", new object[0]);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0001950C File Offset: 0x0001770C
		public void SetOnline(string SeriaNo, bool IsOnline)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("UPDATE ecb_classbrands SET IsOnline = @IsOnline ");
			if (IsOnline)
			{
				stringBuilder.Append(",LastOpenTime=@LastOpenTime ");
			}
			stringBuilder.Append(" where SeriaNo=@SeriaNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsOnline", SqlDbType.Int),
				new SqlParameter("@LastOpenTime", SqlDbType.DateTime)
			};
			array[0].Value = SeriaNo;
			if (IsOnline)
			{
				array[1].Value = 1;
			}
			else
			{
				array[1].Value = 0;
			}
			array[2].Value = DateTime.Now;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x000195E4 File Offset: 0x000177E4
		public void SetOnlineTime(string SeriaNo, decimal Times)
		{
			if (Times > 0m)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("UPDATE ecb_classbrands SET OnlineTime = @OnlineTime ");
				stringBuilder.Append(" where SeriaNo=@SeriaNo ");
				SqlParameter[] array = new SqlParameter[]
				{
					new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200),
					new SqlParameter("@OnlineTime", SqlDbType.Decimal, 12)
				};
				array[0].Value = SeriaNo;
				array[1].Value = Times;
				int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			}
		}
	}
}
