using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using NXWRZ.Model;
using YunEdu.DBUtility;

namespace NXWRZ.BLL
{
	// Token: 0x0200000F RID: 15
	public class nxwrz_records
	{
		// Token: 0x060000C7 RID: 199 RVA: 0x0000C148 File Offset: 0x0000A348
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_records");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000C1B0 File Offset: 0x0000A3B0
		public bool Add(nxwrz_records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into nxwrz_records(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GradeId,ClassId,ItemId,Week,DutyId,UserId,CreateTime,ItemValue,ItemScore,Comment)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GradeId,@ClassId,@ItemId,@Week,@DutyId,@UserId,@CreateTime,@ItemValue,@ItemScore,@Comment)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Week", SqlDbType.Int, 4),
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ItemValue", SqlDbType.NVarChar, 20),
				new SqlParameter("@ItemScore", SqlDbType.Decimal, 20),
				new SqlParameter("@Comment", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GradeId;
			array[4].Value = model.ClassId;
			array[5].Value = model.ItemId;
			array[6].Value = model.Week;
			array[7].Value = model.DutyId;
			array[8].Value = model.UserId;
			array[9].Value = model.CreateTime;
			array[10].Value = model.ItemValue;
			array[11].Value = model.ItemScore;
			array[12].Value = model.Comment;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000C404 File Offset: 0x0000A604
		public bool Update(nxwrz_records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update nxwrz_records set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("ItemId=@ItemId,");
			stringBuilder.Append("Week=@Week,");
			stringBuilder.Append("DutyId=@DutyId,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("ItemValue=@ItemValue,");
			stringBuilder.Append("ItemScore=@ItemScore,");
			stringBuilder.Append("Comment=@Comment");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Week", SqlDbType.Int, 4),
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemValue", SqlDbType.NVarChar, 20),
				new SqlParameter("@ItemScore", SqlDbType.Decimal, 20),
				new SqlParameter("@Comment", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.ClassId;
			array[4].Value = model.ItemId;
			array[5].Value = model.Week;
			array[6].Value = model.DutyId;
			array[7].Value = model.UserId;
			array[8].Value = model.CreateTime;
			array[9].Value = model.Id;
			array[10].Value = model.ItemValue;
			array[11].Value = model.ItemScore;
			array[12].Value = model.Comment;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000C6D0 File Offset: 0x0000A8D0
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000C750 File Offset: 0x0000A950
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_records ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000C7AC File Offset: 0x0000A9AC
		public nxwrz_records GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from nxwrz_records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			nxwrz_records nxwrz_records = new nxwrz_records();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_records result;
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

		// Token: 0x060000CD RID: 205 RVA: 0x0000C864 File Offset: 0x0000AA64
		public nxwrz_records DataRowToModel(DataRow row)
		{
			nxwrz_records nxwrz_records = new nxwrz_records();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					nxwrz_records.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					nxwrz_records.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					nxwrz_records.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					nxwrz_records.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					nxwrz_records.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["ItemId"] != null && row["ItemId"].ToString() != "")
				{
					nxwrz_records.ItemId = new Guid(row["ItemId"].ToString());
				}
				if (row["Week"] != null && row["Week"].ToString() != "")
				{
					nxwrz_records.Week = new int?(int.Parse(row["Week"].ToString()));
				}
				if (row["DutyId"] != null && row["DutyId"].ToString() != "")
				{
					nxwrz_records.DutyId = new Guid(row["DutyId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					nxwrz_records.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					nxwrz_records.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["ItemValue"] != null && row["ItemValue"].ToString() != "")
				{
					nxwrz_records.ItemValue = row["ItemValue"].ToString();
				}
				if (row["ItemScore"] != null && row["ItemScore"].ToString() != "")
				{
					nxwrz_records.ItemScore = int.Parse(row["ItemScore"].ToString());
				}
				if (row["Comment"] != null)
				{
					nxwrz_records.Comment = row["Comment"].ToString();
				}
			}
			return nxwrz_records;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000CC58 File Offset: 0x0000AE58
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM nxwrz_records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000CCC0 File Offset: 0x0000AEC0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM nxwrz_records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000CD6C File Offset: 0x0000AF6C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM nxwrz_records ");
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

		// Token: 0x060000D1 RID: 209 RVA: 0x0000CDE0 File Offset: 0x0000AFE0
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
			stringBuilder.Append(")AS Row, T.*  from nxwrz_records T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000CEA4 File Offset: 0x0000B0A4
		public void AddHanger(DateTime date, int Columnid)
		{
			DbHelperSQL.ExecuteSqlTran(new ArrayList
			{
				string.Format("DELETE FROM shrz_stu_out WHERE UserId IN(SELECT Id FROM JC_StudentInfos WHERE ColumnId={0} ) AND OutDate='{1}' AND CreateUserId='{2}'", Columnid, date, Guid.Empty),
				string.Format("INSERT INTO shrz_stu_out  SELECT NEWID() ID,UserId,b.ClassID,a.RoomId,'{0}' OutDate,'' Reason,'{1}' CreateTime,'{2}' CreateUserId \r\n            FROM sh_users a LEFT JOIN JC_StudentInfos b ON a.UserId=b.ID WHERE a.ColumnId='{3}' AND [Status]=1 ", new object[]
				{
					date,
					DateTime.Now,
					Guid.Empty,
					Columnid
				})
			}, null);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000CF2C File Offset: 0x0000B12C
		public nxwrz_records GetModel(DateTime dtTime, Guid ItemId, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from nxwrz_records ");
			stringBuilder.Append(string.Format(" where convert(nvarchar(10),CreateTime,120)=convert(nvarchar(10),'{0}',120) AND ItemId='{1}' AND ClassId='{2}'", dtTime.ToString("yyyy-MM-dd"), ItemId, ClassId));
			nxwrz_records nxwrz_records = new nxwrz_records();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			nxwrz_records result;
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

		// Token: 0x060000D4 RID: 212 RVA: 0x0000CFD4 File Offset: 0x0000B1D4
		public DataTable GetClassTable(Guid GradeId, DateTime Date)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("SELECT a.ID ClassId,a.ClassName ClassName,(SELECT COUNT(*) FROM JC_StudentInfos d WHERE d.ClassID=a.ID  and d.StatusCode=1) TotalCount\r\n                FROM   JC_ClassInfos a\r\n                WHERE  a.GradeId = '{0}'AND a.ClassTypeCode<>4  ORDER BY a.OrderId", GradeId);
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000D018 File Offset: 0x0000B218
		public int GetAttendanceCount(Guid GradeId, Guid ClassId, DateTime Date)
		{
			nxwrz_items model = new nxwrz_items().GetModel(GradeId, "晨跑应到人数");
			if (model != null)
			{
				string text = string.Format("select top 1 FLOOR(ItemScore) FROM nxwrz_records where CreateTime='{0}' AND ItemId='{1}' AND ClassId='{2}'", Date.ToString("yyyy-MM-dd"), model.Id, ClassId);
				object single = DbHelperSQL.GetSingle(text.ToString(), null);
				if (single != null)
				{
					return Convert.ToInt32(single);
				}
			}
			string sqlstring = string.Format("select count(1) FROM JC_StudentInfos c WHERE c.id IN(SELECT a.UserId FROM sh_users a WHERE c.ColumnId=a.ColumnId)  and c.StatusCode=1 and ClassId='{0}' AND c.ID NOT IN \r\n            (SELECT e.UserId FROM shrz_stu_out e WHERE e.ClassId='{0}' AND e.OutDate='{1}') ", ClassId, Date.AddDays(-1.0));
			object single2 = DbHelperSQL.GetSingle(sqlstring, null);
			int result;
			if (single2 == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single2);
			}
			return result;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000D0E0 File Offset: 0x0000B2E0
		public DataSet GetStatWeek(int columnId, string gradeCode, Guid dutyId, string classIds = "")
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassIds", SqlDbType.NVarChar)
			};
			array[0].Value = columnId;
			array[1].Value = gradeCode;
			array[2].Value = dutyId;
			array[3].Value = classIds;
			return DbHelperSQL.RunProcedure("UP_GetNxwrzStatWeek", array, "ds", null);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000D180 File Offset: 0x0000B380
		public bool Exists(Guid CLassId, Guid ItemId, DateTime StartTime, DateTime EndTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_records");
			stringBuilder.Append(" where CLassId=@CLassId AND  ItemId=@ItemId AND DutyId IN(SELECT Id FROM dbo.nxwrz_dutys WHERE StartTime>=@StartTime AND  EndTime <=@EndTime )");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CLassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime)
			};
			array[0].Value = CLassId;
			array[1].Value = ItemId;
			array[2].Value = StartTime;
			array[3].Value = EndTime;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000D244 File Offset: 0x0000B444
		public bool ExistsByItem(Guid ItemId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_records");
			stringBuilder.Append(" where ItemId=@ItemId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ItemId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000D2AC File Offset: 0x0000B4AC
		public void SaveYDNum(Guid GradeId, Guid ItemId, DateTime Date, nxwrz_dutys modelDuty, Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("INSERT INTO nxwrz_records\r\n              (Id,ColumnId,ColumnPath,GradeId,ClassId,ItemId,Week,DutyId,UserId,CreateTime,ItemScore)\r\n            SELECT NEWID(),a.SchoolId,a.SchoolColumnPath,a.GradeId,a.ID,'{0}','{2}','{3}','{4}','{5}',\r\n                   (\r\n                       SELECT COUNT(*)\r\n                       FROM   JC_StudentInfos c\r\n                       WHERE  c.id IN (SELECT sh_users.UserId\r\n                                       FROM   sh_users\r\n                                       WHERE  c.ColumnId = a.SchoolId)\r\n                              AND a.ID = c.ClassId  and c.StatusCode=1\r\n                              AND c.ID NOT IN (SELECT e.UserId\r\n                                               FROM   shrz_stu_out e\r\n                                               WHERE  e.ClassId = a.ID\r\n                                                      AND e.OutDate = '{6}')\r\n                   ) AttendanceCount\r\n            FROM   JC_ClassInfos a\r\n            WHERE  a.GradeId = '{1}'", new object[]
			{
				ItemId,
				GradeId,
				modelDuty.WeekNum,
				modelDuty.Id,
				UserId,
				Date,
				Date.AddDays(-1.0)
			});
			DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000D33C File Offset: 0x0000B53C
		public DataTable GetClassTables(Guid GradeId, string Date, string ClassIds)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("SELECT a.ID ClassId,a.ClassName ClassName,(SELECT COUNT(*) FROM JC_StudentInfos d WHERE d.ClassID=a.ID  and d.StatusCode=1) TotalCount FROM JC_ClassInfos a ", new object[0]);
			stringBuilder.AppendFormat(" WHERE  a.GradeId = '{0}' and (select COUNT(1)  FROM nxwrz_records  where convert(nvarchar(10),CreateTime,120)='{1}' and ItemScore<>-1 and ClassId=a.ID)>0 ", GradeId, Date);
			if (!string.IsNullOrEmpty(ClassIds))
			{
				stringBuilder.AppendFormat(" and ID in ({0})", ClassIds);
			}
			stringBuilder.Append(" ORDER BY a.OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}
	}
}
