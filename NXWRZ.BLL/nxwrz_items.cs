using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using NXWRZ.Model;
using YunEdu.DBUtility;

namespace NXWRZ.BLL
{
	// Token: 0x02000009 RID: 9
	public class nxwrz_items
	{
		// Token: 0x06000071 RID: 113 RVA: 0x0000742C File Offset: 0x0000562C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_items");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00007494 File Offset: 0x00005694
		public bool Add(nxwrz_items model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into nxwrz_items(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GradeCode,ItemType,Description,SortType,OrderId,Category,IsSta,DefaultValue,MinValue,MaxValue)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GradeCode,@ItemType,@Description,@SortType,@OrderId,@Category,@IsSta,@DefaultValue,@MinValue,@MaxValue)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@ItemType", SqlDbType.NVarChar, 1),
				new SqlParameter("@Description", SqlDbType.NVarChar, 50),
				new SqlParameter("@SortType", SqlDbType.NVarChar, 1),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@Category", SqlDbType.NVarChar, 1),
				new SqlParameter("@IsSta", SqlDbType.Bit, 1),
				new SqlParameter("@DefaultValue", SqlDbType.Decimal, 18),
				new SqlParameter("@MinValue", SqlDbType.Int, 4),
				new SqlParameter("@MaxValue", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GradeCode;
			array[4].Value = model.ItemType;
			array[5].Value = model.Description;
			array[6].Value = model.SortType;
			array[7].Value = model.OrderId;
			array[8].Value = model.Category;
			array[9].Value = model.IsSta;
			array[10].Value = model.DefaultValue;
			array[11].Value = model.MinValue;
			array[12].Value = model.MaxValue;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000076D4 File Offset: 0x000058D4
		public bool Update(nxwrz_items model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update nxwrz_items set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeCode=@GradeCode,");
			stringBuilder.Append("ItemType=@ItemType,");
			stringBuilder.Append("Description=@Description,");
			stringBuilder.Append("SortType=@SortType,");
			stringBuilder.Append("OrderId=@OrderId,");
			stringBuilder.Append("Category=@Category,");
			stringBuilder.Append("IsSta=@IsSta,");
			stringBuilder.Append("DefaultValue=@DefaultValue,");
			stringBuilder.Append("MinValue=@MinValue,");
			stringBuilder.Append("MaxValue=@MaxValue");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@ItemType", SqlDbType.NVarChar, 1),
				new SqlParameter("@Description", SqlDbType.NVarChar, 50),
				new SqlParameter("@SortType", SqlDbType.NVarChar, 1),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@Category", SqlDbType.NVarChar, 1),
				new SqlParameter("@IsSta", SqlDbType.Bit, 1),
				new SqlParameter("@DefaultValue", SqlDbType.Decimal, 18),
				new SqlParameter("@MinValue", SqlDbType.Int, 4),
				new SqlParameter("@MaxValue", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeCode;
			array[3].Value = model.ItemType;
			array[4].Value = model.Description;
			array[5].Value = model.SortType;
			array[6].Value = model.OrderId;
			array[7].Value = model.Category;
			array[8].Value = model.IsSta;
			array[9].Value = model.DefaultValue;
			array[10].Value = model.MinValue;
			array[11].Value = model.MaxValue;
			array[12].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000798C File Offset: 0x00005B8C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_items ");
			stringBuilder.Append(" where Id=@Id ");
			stringBuilder.Append(" delete from nxwrz_bracket_item ");
			stringBuilder.Append(" where ItemId=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00007A24 File Offset: 0x00005C24
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_items ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00007A80 File Offset: 0x00005C80
		public nxwrz_items GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GradeCode,ItemType,Description,SortType,OrderId,Category,IsSta,DefaultValue,MinValue,MaxValue from nxwrz_items ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			nxwrz_items nxwrz_items = new nxwrz_items();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_items result;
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

		// Token: 0x06000077 RID: 119 RVA: 0x00007B38 File Offset: 0x00005D38
		public nxwrz_items DataRowToModel(DataRow row)
		{
			nxwrz_items nxwrz_items = new nxwrz_items();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					nxwrz_items.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					nxwrz_items.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					nxwrz_items.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GradeCode"] != null)
				{
					nxwrz_items.GradeCode = row["GradeCode"].ToString();
				}
				if (row["ItemType"] != null)
				{
					nxwrz_items.ItemType = row["ItemType"].ToString();
				}
				if (row["Description"] != null)
				{
					nxwrz_items.Description = row["Description"].ToString();
				}
				if (row["SortType"] != null)
				{
					nxwrz_items.SortType = row["SortType"].ToString();
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					nxwrz_items.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
				if (row["Category"] != null)
				{
					nxwrz_items.Category = row["Category"].ToString();
				}
				if (row["IsSta"] != null && row["IsSta"].ToString() != "")
				{
					if (row["IsSta"].ToString() == "1" || row["IsSta"].ToString().ToLower() == "true")
					{
						nxwrz_items.IsSta = true;
					}
					else
					{
						nxwrz_items.IsSta = false;
					}
				}
				if (row["DefaultValue"] != null && row["DefaultValue"].ToString() != "")
				{
					nxwrz_items.DefaultValue = Convert.ToInt32(row["DefaultValue"].ToString());
				}
				if (row["MinValue"] != null && row["MinValue"].ToString() != "")
				{
					nxwrz_items.MinValue = Convert.ToInt32(row["MinValue"].ToString());
				}
				if (row["MaxValue"] != null && row["MaxValue"].ToString() != "")
				{
					nxwrz_items.MaxValue = Convert.ToInt32(row["MaxValue"].ToString());
				}
			}
			return nxwrz_items;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00007EDC File Offset: 0x000060DC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GradeCode,ItemType,Description,SortType,OrderId,Category,IsSta,DefaultValue,MinValue,MaxValue ");
			stringBuilder.Append(" FROM nxwrz_items ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00007F44 File Offset: 0x00006144
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GradeCode,ItemType,Description,SortType,OrderId,Category,IsSta,DefaultValue ,MinValue,MaxValue ");
			stringBuilder.Append(" FROM nxwrz_items ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00007FF0 File Offset: 0x000061F0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM nxwrz_items ");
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

		// Token: 0x0600007B RID: 123 RVA: 0x00008064 File Offset: 0x00006264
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
			stringBuilder.Append(")AS Row, T.*  from nxwrz_items T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00008128 File Offset: 0x00006328
		public bool Exists(string Description, string Category, Guid Id, string GradeCode, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (GradeCode == "")
			{
				stringBuilder.Append("select count(1) from nxwrz_items");
				stringBuilder.Append(" where [Description]=@Description AND Category=@Category AND Id !=@Id AND GradeCode=@GradeCode and ColumnId=@ColumnId ");
			}
			else
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append("select count(1) from nxwrz_items");
				stringBuilder2.Append(" where [Description]=@Description AND Category=@Category AND Id !=@Id AND GradeCode='' and ColumnId=@ColumnId ");
				SqlParameter[] array = new SqlParameter[]
				{
					new SqlParameter("@Description", SqlDbType.NVarChar, 50),
					new SqlParameter("@Category", SqlDbType.NVarChar, 1),
					new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
					new SqlParameter("@ColumnId", SqlDbType.Int)
				};
				array[0].Value = Description;
				array[1].Value = Category;
				array[2].Value = Id;
				if (DbHelperSQL.Exists(stringBuilder2.ToString(), array, null))
				{
					return true;
				}
				stringBuilder.Append("select count(1) from nxwrz_items");
				stringBuilder.Append(" where [Description]=@Description AND Category=@Category AND Id !=@Id AND GradeCode=@GradeCode and ColumnId=@ColumnId ");
			}
			SqlParameter[] array2 = new SqlParameter[]
			{
				new SqlParameter("@Description", SqlDbType.NVarChar, 50),
				new SqlParameter("@Category", SqlDbType.NVarChar, 1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array2[0].Value = Description;
			array2[1].Value = Category;
			array2[2].Value = Id;
			array2[3].Value = GradeCode;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array2, null);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000082E0 File Offset: 0x000064E0
		public nxwrz_items GetModel(int ColumnId, string GradeCode, string Des)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GradeCode,ItemType,Description,SortType,OrderId,Category,IsSta,DefaultValue ,MinValue,MaxValue from nxwrz_items ");
			stringBuilder.Append(" where ColumnId=@ColumnId and (GradeCode=@GradeCode or GradeCode='')  and  Description=@Des");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 6),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 4),
				new SqlParameter("@Des", SqlDbType.NVarChar, 50)
			};
			array[0].Value = ColumnId;
			array[1].Value = GradeCode;
			array[2].Value = Des;
			nxwrz_items nxwrz_items = new nxwrz_items();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_items result;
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

		// Token: 0x0600007E RID: 126 RVA: 0x000083D0 File Offset: 0x000065D0
		public nxwrz_items GetModel(Guid GradeId, string Des)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT a.* FROM nxwrz_items a LEFT JOIN JC_GradeInfos b ON (a.GradeCode=b.GradeCode OR a.GradeCode='')  AND a.ColumnId=b.SchoolColumnId ");
			stringBuilder.Append("WHERE b.ID=@GradeId  and  a.Description=@Des");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Des", SqlDbType.NVarChar, 50)
			};
			array[0].Value = GradeId;
			array[1].Value = Des;
			nxwrz_items nxwrz_items = new nxwrz_items();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_items result;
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

		// Token: 0x0600007F RID: 127 RVA: 0x000084A4 File Offset: 0x000066A4
		public double GetRecordSum(Guid ClassId, Guid ItemId, Guid DutyId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT SUM(ItemScore) FROM nxwrz_records ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" WHERE ClassId='",
				ClassId,
				"' AND ItemId='",
				ItemId,
				"' AND DutyId='",
				DutyId,
				"' and ItemScore <>-1"
			}));
			stringBuilder.Append(" GROUP BY DutyId");
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			double result;
			if (single == null)
			{
				result = 0.0;
			}
			else
			{
				result = Convert.ToDouble(single);
			}
			return result;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00008554 File Offset: 0x00006754
		public DataSet GetScoreList(int ColumnId, int GradeCode, Guid ItemId, Guid GradeId, string Order, DateTime StartTime, DateTime EndTime, Guid QJItemId, Guid DutyMonthId, int days)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"select ClassId,ItemId,ISNULL(CASE WHEN Description='晨跑终点缺席人数' THEN  SUM(ItemScore)+(case when ((ISNULL((SELECT SUM(ItemScore) FROM dbo.nxwrz_records r WHERE r.ClassId=nxwrz_records.ClassId AND r.ItemScore <>-1 AND ItemId='",
				QJItemId,
				"' AND DutyId IN(SELECT Id FROM dbo.nxwrz_dutys WHERE StartTime>='",
				StartTime,
				"' AND  EndTime <='",
				EndTime,
				"' )),0))-CEILING((SELECT  COUNT(*) FROM dbo.JC_StudentInfos WHERE ClassID=dbo.nxwrz_records.ClassId AND Sex=2  and StatusCode=1)*(Round(CONVERT (float,(ISNULL(COUNT(ItemScore),0)))/CONVERT (float,",
				days,
				"),2))*(3))) >0 then ((ISNULL((SELECT SUM(ItemScore) FROM dbo.nxwrz_records r WHERE r.ClassId=nxwrz_records.ClassId AND r.ItemScore <>-1 AND ItemId='",
				QJItemId,
				"' AND DutyId IN(SELECT Id FROM dbo.nxwrz_dutys WHERE StartTime>='",
				StartTime,
				"' AND  EndTime <='",
				EndTime,
				"' )),0))-(CEILING((SELECT  COUNT(*) FROM dbo.JC_StudentInfos WHERE ClassID=dbo.nxwrz_records.ClassId AND Sex=2  and StatusCode=1)*(Round(CONVERT (float,(ISNULL(COUNT(ItemScore),0)))/CONVERT (float,",
				days,
				"),2))*(3)))) else 0 end ) ELSE SUM(ItemScore) END,0)  AS Score,   "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" ISNULL((SELECT SUM(ItemScore) FROM dbo.nxwrz_records r WHERE r.ClassId=nxwrz_records.ClassId AND r.ItemScore <>-1 AND ItemId='",
				QJItemId,
				"' AND DutyId IN(SELECT Id FROM dbo.nxwrz_dutys WHERE StartTime>='",
				StartTime,
				"' AND  EndTime <='",
				EndTime,
				"' )),0) AS QJScore,(ISNULL(COUNT(ItemScore),0)) AS cpcs,(SELECT  COUNT(*) FROM dbo.JC_StudentInfos WHERE ClassID=dbo.nxwrz_records.ClassId AND Sex=2  and StatusCode=1) AS nsrs   FROM dbo.nxwrz_records  "
			}));
			stringBuilder.Append(" LEFT JOIN dbo.nxwrz_items ON dbo.nxwrz_records.ItemId = dbo.nxwrz_items.Id  ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" WHERE ItemId IN (SELECT id FROM dbo.nxwrz_items WHERE IsSta=1 AND Category=0 AND ColumnId='",
				ColumnId,
				"' AND (GradeCode ='",
				GradeCode,
				"' OR GradeCode='')) AND ItemId='",
				ItemId,
				"'  AND GradeId='",
				GradeId,
				"'   AND DutyId IN(SELECT Id FROM dbo.nxwrz_dutys WHERE StartTime>='",
				StartTime,
				"' AND  EndTime <='",
				EndTime,
				"' ) AND ItemScore <>-1   GROUP BY ClassId,Description,ItemId ORDER BY Score"
			}));
			if (Order == Convert.ToString(1))
			{
				stringBuilder.Append(" desc");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00008738 File Offset: 0x00006938
		public DataSet GetScoreList(int ColumnId, int GradeCode, Guid ItemId, Guid GradeId, string Order, DateTime StartTime, DateTime EndTime, Guid QJItemId, Guid DutyMonthId, int days, Guid FileId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"select ClassId,ItemId,ISNULL(CASE WHEN Description='晨跑终点缺席人数' THEN  SUM(ItemScore)+(case when ((ISNULL((SELECT SUM(ItemScore) FROM dbo.nxwrz_records r WHERE r.ClassId=nxwrz_records.ClassId AND r.ItemScore <>-1 AND ItemId='",
				QJItemId,
				"' AND DutyId IN(SELECT Id FROM dbo.nxwrz_dutys WHERE StartTime>='",
				StartTime,
				"' AND  EndTime <='",
				EndTime,
				"' )),0))-CEILING((SELECT SchoolGirl FROM dbo.nxwrz_File WHERE ClassID=dbo.nxwrz_records.ClassId AND FileId='",
				FileId,
				"')*(Round(CONVERT (float,(ISNULL(COUNT(ItemScore),0)))/CONVERT (float,",
				days,
				"),2))*(3))) >0 then ((ISNULL((SELECT SUM(ItemScore) FROM dbo.nxwrz_records r WHERE r.ClassId=nxwrz_records.ClassId AND r.ItemScore <>-1 AND ItemId='",
				QJItemId,
				"' AND DutyId IN(SELECT Id FROM dbo.nxwrz_dutys WHERE StartTime>='",
				StartTime,
				"' AND  EndTime <='",
				EndTime,
				"' )),0))-(CEILING((  SELECT SchoolGirl FROM dbo.nxwrz_File WHERE ClassID=dbo.nxwrz_records.ClassId AND FileId='",
				FileId,
				"')*(Round(CONVERT (float,(ISNULL(COUNT(ItemScore),0)))/CONVERT (float,",
				days,
				"),2))*(3)))) else 0 end ) ELSE SUM(ItemScore) END,0)  AS Score,   "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" ISNULL((SELECT SUM(ItemScore) FROM dbo.nxwrz_records r WHERE r.ClassId=nxwrz_records.ClassId AND r.ItemScore <>-1 AND ItemId='",
				QJItemId,
				"' AND DutyId IN(SELECT Id FROM dbo.nxwrz_dutys WHERE StartTime>='",
				StartTime,
				"' AND  EndTime <='",
				EndTime,
				"' )),0) AS QJScore,(ISNULL(COUNT(ItemScore),0)) AS cpcs,(SELECT SchoolGirl FROM dbo.nxwrz_File WHERE ClassID=dbo.nxwrz_records.ClassId AND FileId='",
				FileId,
				"') AS nsrs   FROM dbo.nxwrz_records  "
			}));
			stringBuilder.Append(" LEFT JOIN dbo.nxwrz_items ON dbo.nxwrz_records.ItemId = dbo.nxwrz_items.Id  ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" WHERE ItemId IN (SELECT id FROM dbo.nxwrz_items WHERE IsSta=1 AND Category=0 AND ColumnId='",
				ColumnId,
				"' AND (GradeCode ='",
				GradeCode,
				"' OR GradeCode='')) AND ItemId='",
				ItemId,
				"'  AND GradeId='",
				GradeId,
				"'   AND DutyId IN(SELECT Id FROM dbo.nxwrz_dutys WHERE StartTime>='",
				StartTime,
				"' AND  EndTime <='",
				EndTime,
				"' ) AND ItemScore <>-1   GROUP BY ClassId,Description,ItemId ORDER BY Score"
			}));
			if (Order == Convert.ToString(1))
			{
				stringBuilder.Append(" desc");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00008958 File Offset: 0x00006B58
		public DataSet GetScoreList(int ColumnId, int GradeCode, Guid ItemId, DateTime StartTime, DateTime EndTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) ");
			stringBuilder.Append(" FROM dbo.nxwrz_records  ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" WHERE ItemId IN (SELECT id FROM dbo.nxwrz_items WHERE IsSta=1 AND Category=0 AND ColumnId='",
				ColumnId,
				"' AND (GradeCode ='",
				GradeCode,
				"' OR GradeCode='')) AND ItemId='",
				ItemId,
				"'  AND DutyId IN(SELECT Id FROM dbo.nxwrz_dutys WHERE StartTime>='",
				StartTime,
				"' AND  EndTime <='",
				EndTime,
				"' )   GROUP BY ItemScore "
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
