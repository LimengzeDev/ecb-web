using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000023 RID: 35
	public class ecb_New_Duty
	{
		// Token: 0x060001C4 RID: 452 RVA: 0x0001A878 File Offset: 0x00018A78
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_New_Duty");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0001A8DC File Offset: 0x00018ADC
		public bool Add(ecb_New_Duty model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_New_Duty(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GradeId,ClassId,StudentId,StudentStatus,StudentRemarks,DutyDate,Arrange,ArrangeTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GradeId,@ClassId,@StudentId,@StudentStatus,@StudentRemarks,@DutyDate,@Arrange,@ArrangeTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentStatus", SqlDbType.Int, 4),
				new SqlParameter("@StudentRemarks", SqlDbType.NVarChar, 255),
				new SqlParameter("@DutyDate", SqlDbType.NVarChar, 255),
				new SqlParameter("@Arrange", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ArrangeTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = Guid.NewGuid();
			array[4].Value = Guid.NewGuid();
			array[5].Value = Guid.NewGuid();
			array[6].Value = model.StudentStatus;
			array[7].Value = model.StudentRemarks;
			array[8].Value = model.DutyDate;
			array[9].Value = Guid.NewGuid();
			array[10].Value = model.ArrangeTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0001AAD4 File Offset: 0x00018CD4
		public bool Update(ecb_New_Duty model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_New_Duty set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("StudentStatus=@StudentStatus,");
			stringBuilder.Append("StudentRemarks=@StudentRemarks,");
			stringBuilder.Append("DutyDate=@DutyDate,");
			stringBuilder.Append("Arrange=@Arrange,");
			stringBuilder.Append("ArrangeTime=@ArrangeTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentStatus", SqlDbType.Int, 4),
				new SqlParameter("@StudentRemarks", SqlDbType.NVarChar, 255),
				new SqlParameter("@DutyDate", SqlDbType.NVarChar, 255),
				new SqlParameter("@Arrange", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ArrangeTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.ClassId;
			array[4].Value = model.StudentId;
			array[5].Value = model.StudentStatus;
			array[6].Value = model.StudentRemarks;
			array[7].Value = model.DutyDate;
			array[8].Value = model.Arrange;
			array[9].Value = model.ArrangeTime;
			array[10].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0001AD30 File Offset: 0x00018F30
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_New_Duty ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0001ADA8 File Offset: 0x00018FA8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_New_Duty ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0001AE00 File Offset: 0x00019000
		public ecb_New_Duty GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GradeId,ClassId,StudentId,StudentStatus,StudentRemarks,DutyDate,Arrange,ArrangeTime from ecb_New_Duty ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_New_Duty ecb_New_Duty = new ecb_New_Duty();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_New_Duty result;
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

		// Token: 0x060001CA RID: 458 RVA: 0x0001AEB0 File Offset: 0x000190B0
		public ecb_New_Duty DataRowToModel(DataRow row)
		{
			ecb_New_Duty ecb_New_Duty = new ecb_New_Duty();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_New_Duty.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_New_Duty.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_New_Duty.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["GradeId"] != null && row["GradeId"].ToString() != "";
				if (flag5)
				{
					ecb_New_Duty.GradeId = new Guid(row["GradeId"].ToString());
				}
				bool flag6 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag6)
				{
					ecb_New_Duty.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag7 = row["StudentId"] != null && row["StudentId"].ToString() != "";
				if (flag7)
				{
					ecb_New_Duty.StudentId = new Guid(row["StudentId"].ToString());
				}
				bool flag8 = row["StudentStatus"] != null && row["StudentStatus"].ToString() != "";
				if (flag8)
				{
					ecb_New_Duty.StudentStatus = int.Parse(row["StudentStatus"].ToString());
				}
				bool flag9 = row["StudentRemarks"] != null;
				if (flag9)
				{
					ecb_New_Duty.StudentRemarks = row["StudentRemarks"].ToString();
				}
				bool flag10 = row["DutyDate"] != null;
				if (flag10)
				{
					ecb_New_Duty.DutyDate = row["DutyDate"].ToString();
				}
				bool flag11 = row["Arrange"] != null && row["Arrange"].ToString() != "";
				if (flag11)
				{
					ecb_New_Duty.Arrange = new Guid(row["Arrange"].ToString());
				}
				bool flag12 = row["ArrangeTime"] != null && row["ArrangeTime"].ToString() != "";
				if (flag12)
				{
					ecb_New_Duty.ArrangeTime = DateTime.Parse(row["ArrangeTime"].ToString());
				}
			}
			return ecb_New_Duty;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0001B1CC File Offset: 0x000193CC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GradeId,ClassId,StudentId,StudentStatus,StudentRemarks,DutyDate,Arrange,ArrangeTime ");
			stringBuilder.Append(" FROM ecb_New_Duty ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0001B230 File Offset: 0x00019430
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GradeId,ClassId,StudentId,StudentStatus,StudentRemarks,DutyDate,Arrange,ArrangeTime ");
			stringBuilder.Append(" FROM ecb_New_Duty ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0001B2D4 File Offset: 0x000194D4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_New_Duty ");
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

		// Token: 0x060001CE RID: 462 RVA: 0x0001B344 File Offset: 0x00019544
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
			stringBuilder.Append(")AS Row, T.*  from ecb_New_Duty T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
