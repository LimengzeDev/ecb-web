using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000019 RID: 25
	public class ecb_FunctionSubject
	{
		// Token: 0x0600013F RID: 319 RVA: 0x00013EDC File Offset: 0x000120DC
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_FunctionSubject");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00013F40 File Offset: 0x00012140
		public bool Add(ecb_FunctionSubject model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_FunctionSubject(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,RoomId,ClassId,SubjectCode,StaTime,EndTime,CreateUserId,CreateTime,WeekDay,Number)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@RoomId,@ClassId,@SubjectCode,@StaTime,@EndTime,@CreateUserId,@CreateTime,@WeekDay,@Number)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@StaTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@WeekDay", SqlDbType.Int, 4),
				new SqlParameter("@Number", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.RoomId;
			array[4].Value = model.ClassId;
			array[5].Value = model.SubjectCode;
			array[6].Value = model.StaTime;
			array[7].Value = model.EndTime;
			array[8].Value = model.CreateUserId;
			array[9].Value = model.CreateTime;
			array[10].Value = model.WeekDay;
			array[11].Value = model.Number;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0001415C File Offset: 0x0001235C
		public bool Update(ecb_FunctionSubject model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_FunctionSubject set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("RoomId=@RoomId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("StaTime=@StaTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("WeekDay=@WeekDay,");
			stringBuilder.Append("Number=@Number,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@StaTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@WeekDay", SqlDbType.Int, 4),
				new SqlParameter("@Number", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.RoomId;
			array[3].Value = model.ClassId;
			array[4].Value = model.SubjectCode;
			array[5].Value = model.StaTime;
			array[6].Value = model.EndTime;
			array[7].Value = model.CreateUserId;
			array[8].Value = model.CreateTime;
			array[9].Value = model.WeekDay;
			array[10].Value = model.Number;
			array[11].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000143E4 File Offset: 0x000125E4
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_FunctionSubject ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0001445C File Offset: 0x0001265C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_FunctionSubject ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000144B4 File Offset: 0x000126B4
		public ecb_FunctionSubject GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,RoomId,ClassId,SubjectCode,StaTime,EndTime,CreateUserId,CreateTime,WeekDay,Number from ecb_FunctionSubject ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_FunctionSubject ecb_FunctionSubject = new ecb_FunctionSubject();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_FunctionSubject result;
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

		// Token: 0x06000145 RID: 325 RVA: 0x00014564 File Offset: 0x00012764
		public ecb_FunctionSubject DataRowToModel(DataRow row)
		{
			ecb_FunctionSubject ecb_FunctionSubject = new ecb_FunctionSubject();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_FunctionSubject.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_FunctionSubject.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_FunctionSubject.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["RoomId"] != null && row["RoomId"].ToString() != "";
				if (flag5)
				{
					ecb_FunctionSubject.RoomId = new Guid(row["RoomId"].ToString());
				}
				bool flag6 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag6)
				{
					ecb_FunctionSubject.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag7 = row["SubjectCode"] != null;
				if (flag7)
				{
					ecb_FunctionSubject.SubjectCode = row["SubjectCode"].ToString();
				}
				bool flag8 = row["StaTime"] != null && row["StaTime"].ToString() != "";
				if (flag8)
				{
					ecb_FunctionSubject.StaTime = DateTime.Parse(row["StaTime"].ToString());
				}
				bool flag9 = row["EndTime"] != null && row["EndTime"].ToString() != "";
				if (flag9)
				{
					ecb_FunctionSubject.EndTime = DateTime.Parse(row["EndTime"].ToString());
				}
				bool flag10 = row["CreateUserId"] != null && row["CreateUserId"].ToString() != "";
				if (flag10)
				{
					ecb_FunctionSubject.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				bool flag11 = row["CreateTime"] != null && row["CreateTime"].ToString() != "";
				if (flag11)
				{
					ecb_FunctionSubject.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				bool flag12 = row["WeekDay"] != null && row["WeekDay"].ToString() != "";
				if (flag12)
				{
					ecb_FunctionSubject.WeekDay = int.Parse(row["WeekDay"].ToString());
				}
				bool flag13 = row["Number"] != null && row["Number"].ToString() != "";
				if (flag13)
				{
					ecb_FunctionSubject.Number = int.Parse(row["Number"].ToString());
				}
			}
			return ecb_FunctionSubject;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x000148F0 File Offset: 0x00012AF0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,RoomId,ClassId,SubjectCode,StaTime,EndTime,CreateUserId,CreateTime,WeekDay,Number ");
			stringBuilder.Append(" FROM ecb_FunctionSubject ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00014954 File Offset: 0x00012B54
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,RoomId,ClassId,SubjectCode,StaTime,EndTime,CreateUserId,CreateTime,WeekDay,Number ");
			stringBuilder.Append(" FROM ecb_FunctionSubject ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x000149F8 File Offset: 0x00012BF8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_FunctionSubject ");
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

		// Token: 0x06000149 RID: 329 RVA: 0x00014A68 File Offset: 0x00012C68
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
			stringBuilder.Append(")AS Row, T.*  from ecb_FunctionSubject T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00014B34 File Offset: 0x00012D34
		public DataSet GetRecordList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ClassName,DictText,StaTime,EndTime,SubjectCode,WeekDay,Number,CreateUserId,CreateTime ");
			stringBuilder.Append(" FROM dbo.ecb_FunctionSubject a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID LEFT JOIN dbo.Site_Dictionary c ON a.SubjectCode=c.DictValue AND DictTypeId=28 ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" ORDER BY StaTime DESC  ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
