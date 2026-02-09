using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000035 RID: 53
	public class ecb_Teaching
	{
		// Token: 0x060002BF RID: 703 RVA: 0x00027898 File Offset: 0x00025A98
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_Teaching");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x000278FC File Offset: 0x00025AFC
		public bool Add(ecb_Teaching model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_Teaching(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,SubjectCode,TeacherId,PlaceId,WeekClass,WeekEvenClassNum,AlwayEvenClassNum,WXWeekClass,Message,GradeId,ClassId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@SubjectCode,@TeacherId,@PlaceId,@WeekClass,@WeekEvenClassNum,@AlwayEvenClassNum,@WXWeekClass,@Message,@GradeId,@ClassId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@WeekClass", SqlDbType.Int, 4),
				new SqlParameter("@WeekEvenClassNum", SqlDbType.Int, 4),
				new SqlParameter("@AlwayEvenClassNum", SqlDbType.Int, 4),
				new SqlParameter("@WXWeekClass", SqlDbType.Int, 4),
				new SqlParameter("@Message", SqlDbType.NVarChar, -1),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.SubjectCode;
			array[4].Value = model.TeacherId;
			array[5].Value = model.PlaceId;
			array[6].Value = model.WeekClass;
			array[7].Value = model.WeekEvenClassNum;
			array[8].Value = model.AlwayEvenClassNum;
			array[9].Value = model.WXWeekClass;
			array[10].Value = model.Message;
			array[11].Value = model.GradeId;
			array[12].Value = model.ClassId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00027B3C File Offset: 0x00025D3C
		public bool Update(ecb_Teaching model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_Teaching set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("TeacherId=@TeacherId,");
			stringBuilder.Append("PlaceId=@PlaceId,");
			stringBuilder.Append("WeekClass=@WeekClass,");
			stringBuilder.Append("WeekEvenClassNum=@WeekEvenClassNum,");
			stringBuilder.Append("AlwayEvenClassNum=@AlwayEvenClassNum,");
			stringBuilder.Append("WXWeekClass=@WXWeekClass,");
			stringBuilder.Append("Message=@Message,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@WeekClass", SqlDbType.Int, 4),
				new SqlParameter("@WeekEvenClassNum", SqlDbType.Int, 4),
				new SqlParameter("@AlwayEvenClassNum", SqlDbType.Int, 4),
				new SqlParameter("@WXWeekClass", SqlDbType.Int, 4),
				new SqlParameter("@Message", SqlDbType.NVarChar, -1),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.SubjectCode;
			array[3].Value = model.TeacherId;
			array[4].Value = model.PlaceId;
			array[5].Value = model.WeekClass;
			array[6].Value = model.WeekEvenClassNum;
			array[7].Value = model.AlwayEvenClassNum;
			array[8].Value = model.WXWeekClass;
			array[9].Value = model.Message;
			array[10].Value = model.GradeId;
			array[11].Value = model.ClassId;
			array[12].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00027DF8 File Offset: 0x00025FF8
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Teaching ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00027E70 File Offset: 0x00026070
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Teaching ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00027EC8 File Offset: 0x000260C8
		public ecb_Teaching GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,SubjectCode,TeacherId,PlaceId,WeekClass,WeekEvenClassNum,AlwayEvenClassNum,WXWeekClass,Message,GradeId,ClassId from ecb_Teaching ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_Teaching ecb_Teaching = new ecb_Teaching();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_Teaching result;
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

		// Token: 0x060002C5 RID: 709 RVA: 0x00027F78 File Offset: 0x00026178
		public ecb_Teaching DataRowToModel(DataRow row)
		{
			ecb_Teaching ecb_Teaching = new ecb_Teaching();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_Teaching.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_Teaching.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_Teaching.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["SubjectCode"] != null;
				if (flag5)
				{
					ecb_Teaching.SubjectCode = row["SubjectCode"].ToString();
				}
				bool flag6 = row["TeacherId"] != null && row["TeacherId"].ToString() != "";
				if (flag6)
				{
					ecb_Teaching.TeacherId = new Guid(row["TeacherId"].ToString());
				}
				bool flag7 = row["PlaceId"] != null && row["PlaceId"].ToString() != "";
				if (flag7)
				{
					ecb_Teaching.PlaceId = new Guid(row["PlaceId"].ToString());
				}
				bool flag8 = row["WeekClass"] != null && row["WeekClass"].ToString() != "";
				if (flag8)
				{
					ecb_Teaching.WeekClass = new int?(int.Parse(row["WeekClass"].ToString()));
				}
				bool flag9 = row["WeekEvenClassNum"] != null && row["WeekEvenClassNum"].ToString() != "";
				if (flag9)
				{
					ecb_Teaching.WeekEvenClassNum = new int?(int.Parse(row["WeekEvenClassNum"].ToString()));
				}
				bool flag10 = row["AlwayEvenClassNum"] != null && row["AlwayEvenClassNum"].ToString() != "";
				if (flag10)
				{
					ecb_Teaching.AlwayEvenClassNum = new int?(int.Parse(row["AlwayEvenClassNum"].ToString()));
				}
				bool flag11 = row["WXWeekClass"] != null && row["WXWeekClass"].ToString() != "";
				if (flag11)
				{
					ecb_Teaching.WXWeekClass = new int?(int.Parse(row["WXWeekClass"].ToString()));
				}
				bool flag12 = row["Message"] != null;
				if (flag12)
				{
					ecb_Teaching.Message = row["Message"].ToString();
				}
				bool flag13 = row["GradeId"] != null && row["GradeId"].ToString() != "";
				if (flag13)
				{
					ecb_Teaching.GradeId = new Guid(row["GradeId"].ToString());
				}
				bool flag14 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag14)
				{
					ecb_Teaching.ClassId = new Guid(row["ClassId"].ToString());
				}
			}
			return ecb_Teaching;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00028344 File Offset: 0x00026544
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,SubjectCode,TeacherId,PlaceId,WeekClass,WeekEvenClassNum,AlwayEvenClassNum,WXWeekClass,Message,GradeId,ClassId ");
			stringBuilder.Append(" FROM ecb_Teaching ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x000283A8 File Offset: 0x000265A8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,SubjectCode,TeacherId,PlaceId,WeekClass,WeekEvenClassNum,AlwayEvenClassNum,WXWeekClass,Message,GradeId,ClassId ");
			stringBuilder.Append(" FROM ecb_Teaching ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0002844C File Offset: 0x0002664C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Teaching ");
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

		// Token: 0x060002C9 RID: 713 RVA: 0x000284BC File Offset: 0x000266BC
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
			stringBuilder.Append(")AS Row, T.*  from ecb_Teaching T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00028588 File Offset: 0x00026788
		public DataSet GetListByColumnPath(string ColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT b.GradeName,c.ClassName,e.CName,e.UserName TeacherNo,f.DictText,d.Name as RoomName,WeekClass,WeekEvenClassNum,AlwayEvenClassNum,WXWeekClass,Message,a.ColumnPath  ");
			stringBuilder.Append(" FROM ecb_Teaching a   ");
			stringBuilder.Append(" LEFT JOIN dbo.JC_GradeInfos b ON a.GradeId=b.ID ");
			stringBuilder.Append(" LEFT JOIN dbo.JC_ClassInfos c ON a.ClassId=c.ID");
			stringBuilder.Append(" LEFT JOIN dbo.ecb_place d ON a.PlaceId=d.ID");
			stringBuilder.Append(" LEFT JOIN dbo.aspnet_Membership e ON a.TeacherId=e.UserId");
			stringBuilder.Append(" LEFT JOIN dbo.Site_Dictionary f ON a.SubjectCode=f.DictValue AND f.DictTypeId=28");
			stringBuilder.Append(" where a.ColumnPath+'|' LIKE '" + ColumnPath + "|%'");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
