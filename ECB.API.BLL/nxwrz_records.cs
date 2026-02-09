using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000066 RID: 102
	public class nxwrz_records
	{
		// Token: 0x060006D7 RID: 1751 RVA: 0x00066F2C File Offset: 0x0006512C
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

		// Token: 0x060006D8 RID: 1752 RVA: 0x00066F94 File Offset: 0x00065194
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

		// Token: 0x060006D9 RID: 1753 RVA: 0x000671E8 File Offset: 0x000653E8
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

		// Token: 0x060006DA RID: 1754 RVA: 0x000674B4 File Offset: 0x000656B4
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

		// Token: 0x060006DB RID: 1755 RVA: 0x00067534 File Offset: 0x00065734
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_records ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00067590 File Offset: 0x00065790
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

		// Token: 0x060006DD RID: 1757 RVA: 0x00067648 File Offset: 0x00065848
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

		// Token: 0x060006DE RID: 1758 RVA: 0x00067A3C File Offset: 0x00065C3C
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

		// Token: 0x060006DF RID: 1759 RVA: 0x00067AA4 File Offset: 0x00065CA4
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

		// Token: 0x060006E0 RID: 1760 RVA: 0x00067B50 File Offset: 0x00065D50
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

		// Token: 0x060006E1 RID: 1761 RVA: 0x00067BC4 File Offset: 0x00065DC4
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

		// Token: 0x060006E2 RID: 1762 RVA: 0x00067C88 File Offset: 0x00065E88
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

		// Token: 0x060006E3 RID: 1763 RVA: 0x00067D10 File Offset: 0x00065F10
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

		// Token: 0x060006E4 RID: 1764 RVA: 0x00067DB8 File Offset: 0x00065FB8
		public DataTable GetClassTable(Guid GradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("SELECT a.ID ClassId,a.ClassName ClassName,(SELECT COUNT(*) FROM JC_StudentInfos d WHERE d.ClassID=a.ID  and d.StatusCode=1) TotalCount\r\n               ,(SELECT COUNT(*) FROM JC_StudentInfos d WHERE d.ClassID=a.ID  and d.StatusCode=1) AttendanceCount  FROM   JC_ClassInfos a\r\n                WHERE  a.GradeId = '{0}'AND a.ClassTypeCode<>4  ORDER BY a.OrderId", GradeId);
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00067DFC File Offset: 0x00065FFC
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
			string sqlstring = string.Format("select count(1) FROM JC_StudentInfos c WHERE c.StatusCode=1 and ClassId='{0}' ", ClassId, Date.AddDays(-1.0));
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

		// Token: 0x060006E6 RID: 1766 RVA: 0x00067EC4 File Offset: 0x000660C4
		public DataSet GetStatWeek(int columnId, string gradeCode, Guid dutyId, string classIds = "", int Top = 0)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassIds", SqlDbType.NVarChar),
				new SqlParameter("@Top", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = gradeCode;
			array[2].Value = dutyId;
			array[3].Value = classIds;
			array[4].Value = Top;
			return DbHelperSQL.RunProcedure("UP_GetNxwrzStatWeek", array, "ds", null);
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00067F80 File Offset: 0x00066180
		public DataSet GetStatMonth(int columnId, Guid gradeId, DateTime StartTime, DateTime EndTime, int Top = 0)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@Top", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = gradeId;
			array[2].Value = StartTime;
			array[3].Value = EndTime;
			array[4].Value = Top;
			return DbHelperSQL.RunProcedure("UP_GetNxwrzStatMonth", array, "ds", null);
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00068044 File Offset: 0x00066244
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

		// Token: 0x060006E9 RID: 1769 RVA: 0x00068108 File Offset: 0x00066308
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

		// Token: 0x060006EA RID: 1770 RVA: 0x00068170 File Offset: 0x00066370
		public void SaveYDNum(Guid GradeId, Guid ItemId, DateTime Date, nxwrz_dutys modelDuty, Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("INSERT INTO nxwrz_records\r\n              (Id,ColumnId,ColumnPath,GradeId,ClassId,ItemId,Week,DutyId,UserId,CreateTime,ItemScore)\r\n            SELECT NEWID(),a.SchoolId,a.SchoolColumnPath,a.GradeId,a.ID,'{0}','{2}','{3}','{4}','{5}',\r\n                   (SELECT Count(1) FROM JC_StudentInfos v WHERE a.ID=v.ClassID) AttendanceCount \r\n            FROM   JC_ClassInfos a\r\n            WHERE  a.GradeId = '{1}'", new object[]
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

		// Token: 0x060006EB RID: 1771 RVA: 0x00068200 File Offset: 0x00066400
		public DataSet GetPushGrade(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  GradeId ");
			stringBuilder.Append(" FROM nxwrz_records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" GROUP BY GradeId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00068274 File Offset: 0x00066474
		public DataSet GetPushClass(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format("SELECT a.ClassId,c.UserID\r\n            FROM (SELECT ClassId FROM nxwrz_records WHERE {0} GROUP BY ClassId)a LEFT JOIN JC_ClassInfos\r\n            b ON a.ClassId=b.ID LEFT JOIN UserInfos c ON b.TeacherNo=c.UserNo", strWhere));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x000682AC File Offset: 0x000664AC
		public DataSet GetItemrecords(string field, string where, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format("select {2}  FROM nxwrz_items a  LEFT JOIN (SELECT * FROM dbo.nxwrz_records WHERE {0} ) b ON a.Id=b.ItemId where {1}", where, strWhere, field));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x000682E4 File Offset: 0x000664E4
		public DataSet getGradeInfo(string strWhere, int SchoolColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select distinct ID,GradeName,GradeCode,OrderId from JC_GradeInfos ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where SchoolYear=(select SchoolYear from JC_TermInfos where SchoolColumnId=",
				SchoolColumnId,
				" and IsCurrentTerm=1) and  SchoolColumnId=",
				SchoolColumnId,
				"  "
			}));
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" and ( " + strWhere + " )");
			}
			stringBuilder.Append(" order by OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x00068390 File Offset: 0x00066590
		public DataSet getClassInfo(string strWhere, int SchoolColumnId, string gradeid = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.ID,b.ClassName,b.OrderId,c.ID as GradeId from JC_ClassInfos b left join JC_GradeInfos c on b.GradeID=c.ID  ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where b.SchoolId=",
				SchoolColumnId,
				" and c.SchoolYear=(select SchoolYear from JC_TermInfos where SchoolColumnId=",
				SchoolColumnId,
				" and IsCurrentTerm=1)  "
			}));
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" and ( " + strWhere + " )");
			}
			if (gradeid.Trim() != "")
			{
				stringBuilder.Append(" and c.ID='" + gradeid + "' ");
			}
			stringBuilder.Append(" order by b.OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0006846C File Offset: 0x0006666C
		public DataSet getGradeClassInfo(string strWhere, int SchoolColumnId, string gradeid = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.ID,b.ClassName,b.OrderId,c.ID as GradeId,c.GradeName from JC_ClassInfos b left join JC_GradeInfos c on b.GradeID=c.ID  ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where b.SchoolId=",
				SchoolColumnId,
				" and c.SchoolYear=(select SchoolYear from JC_TermInfos where SchoolColumnId=",
				SchoolColumnId,
				" and IsCurrentTerm=1)  "
			}));
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" and ( " + strWhere + " )");
			}
			if (!string.IsNullOrEmpty(gradeid))
			{
				stringBuilder.Append(" and c.ID='" + gradeid + "' ");
			}
			stringBuilder.Append(" order by b.OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x0006853C File Offset: 0x0006673C
		public bool Score(nxwrz_dutys modelDuty, nxwrz_items modelItem, Guid GradeId, Guid ClassId, string value, DateTime Date, Guid UserId, bool IsAdmin)
		{
			nxwrz_records nxwrz_records = this.GetModel(Date, modelItem.Id, ClassId);
			if ((modelDuty.StartTime <= DateTime.Now && modelDuty.EndTime >= DateTime.Now) || IsAdmin)
			{
				if (nxwrz_records != null)
				{
					nxwrz_records.Week = modelDuty.WeekNum;
					nxwrz_records.DutyId = modelDuty.Id;
					int itemScore;
					if (modelItem.ItemType == 2.ToString())
					{
						nxwrz_records.ItemValue = value;
						nxwrz_records.ItemScore = 0;
						nxwrz_records.CreateTime = new DateTime?(Date);
						nxwrz_records.UserId = UserId;
						if (this.Update(nxwrz_records))
						{
							return true;
						}
					}
					else if (int.TryParse(value, out itemScore))
					{
						nxwrz_records.ItemScore = itemScore;
						nxwrz_records.ItemValue = "";
						nxwrz_records.CreateTime = new DateTime?(Date.Date);
						nxwrz_records.UserId = UserId;
						if (this.Update(nxwrz_records))
						{
							return true;
						}
					}
				}
				else
				{
					nxwrz_records = new nxwrz_records();
					nxwrz_records.Id = Guid.NewGuid();
					nxwrz_records_img model = new nxwrz_records_img().GetModel(Date, modelItem.Id, ClassId);
					if (model != null)
					{
						nxwrz_records.Id = model.RecordId;
					}
					nxwrz_records.ColumnId = modelItem.ColumnId;
					nxwrz_records.ColumnPath = modelItem.ColumnPath;
					nxwrz_records.ClassId = ClassId;
					nxwrz_records.GradeId = GradeId;
					nxwrz_records.ItemId = modelItem.Id;
					int itemScore;
					if (modelItem.ItemType == 2.ToString())
					{
						nxwrz_records.ItemValue = value;
						nxwrz_records.ItemScore = 0;
					}
					else if (int.TryParse(value, out itemScore))
					{
						nxwrz_records.ItemScore = itemScore;
					}
					nxwrz_records.Week = modelDuty.WeekNum;
					nxwrz_records.DutyId = modelDuty.Id;
					nxwrz_records.UserId = UserId;
					nxwrz_records.CreateTime = new DateTime?(Date);
					if (this.Add(nxwrz_records))
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}
